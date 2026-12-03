using System.Collections.Generic;
using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T08.2: Physical exit doors, real route choices, and socket-aligned room
    /// prefabs. Three unique normal rooms in a chosen order, then one Boss.
    /// All rooms remain physically joined as the player moves forward.
    /// </summary>
    public sealed class T08RandomRoomMap : MonoBehaviour
    {
        private enum RoomKind { Combat, Tech, Event, Boss }

        [Header("Optional art prefabs (same orientation, +Z is forward)")]
        public GameObject combatRoomPrefab;
        public GameObject techRoomPrefab;
        public GameObject eventRoomPrefab;
        public GameObject bossRoomPrefab;

        [Header("C01 runtime machine-room prototype (used only when art prefab is not assigned)")]
        public bool useC01Prototype = true;

        [Header("C02 authored combat room (generated via Tools menu)")]
        public bool useC02CombatPrefab = true;
        public bool useC05RoomPrefabs = true;

        [Header("Fallback module and door settings")]
        [Min(12f)] public float roomSize = 22f;
        [Min(0.5f)] public float doorTriggerRadius = 1.45f;

        private readonly List<RoomKind> remaining = new List<RoomKind>();
        private readonly List<GameObject> builtRooms = new List<GameObject>();
        private GameObject root;
        private GameObject currentRoom;
        private GameObject originalFloor;
        private bool originalFloorActive;
        private Transform player;
        private Vector3 startPosition;
        private RoomKind currentKind;
        private int roomIndex;
        private int runNumber;
        private int randomEvent;
        private bool entered;
        private bool choiceResolved;
        private bool doorsUnlocked;
        private bool transitionPending;
        private S03TechPickup pickup;
        public T07CollectibleManager Collection {get;set;}
        public string PickupPrompt(Transform actor)=>pickup!=null&&pickup.Near(actor)?"E - PICK UP "+T07CollectibleManager.ItemNames[pickup.Item]:null;
        public bool TryPickup(Transform actor)
        {
            if(pickup==null||Collection==null||!pickup.Near(actor))return false;
            Collection.Collect(pickup.Item);pickup.gameObject.SetActive(false);Destroy(pickup.gameObject);pickup=null;return true;
        }

        public bool IsBossRoom => currentKind == RoomKind.Boss;
        public bool IsTechRoom => currentKind == RoomKind.Tech;
        public bool IsCombatRoom => currentKind == RoomKind.Combat || IsBossRoom;
        public bool HasRoomChoice => entered && !IsCombatRoom && !choiceResolved;
        public bool NearTerminal(Transform actor)
        {
            if (!HasRoomChoice || currentRoom == null || actor == null) return false;
            Transform point = Socket(currentRoom.transform,"TerminalInteractPoint",new Vector3(0,0,-1.3f));
            Vector3 d=actor.position-point.position;d.y=0;
            return d.sqrMagnitude<=6.25f;
        }
        public void CompleteTechChoice()
        {
            if(HasRoomChoice && IsTechRoom) choiceResolved=true;
        }
        public bool IsCurrentRoomComplete =>
            entered && (IsCombatRoom ? RemainingEnemies == 0 : choiceResolved);

        public string RoomProgressText =>
            "Room " + (roomIndex + 1) + "/4 - " + currentKind + " | Run #" + runNumber;

        public int RemainingEnemies
        {
            get
            {
                if (!entered || !IsCombatRoom || currentRoom == null) return 0;
                int count = 0;
                EnemyChaseAI[] enemies = currentRoom.GetComponentsInChildren<EnemyChaseAI>(true);
                foreach (EnemyChaseAI enemy in enemies)
                {
                    if (enemy != null && enemy.gameObject.activeInHierarchy)
                    {
                        CombatHealth health = enemy.GetComponent<CombatHealth>();
                        if (health == null || health.CurrentHealth > 0f) count++;
                    }
                }
                return count;
            }
        }

        public string LeftDoorText => GetDoorChoice(true).ToString();
        public string RightDoorText =>
            GetDoorChoice(false).HasValue ? GetDoorChoice(false).Value.ToString() : "LOCKED";
        public bool HasRightDoor => GetDoorChoice(false).HasValue;

        public string RoomChoiceDescription => IsTechRoom
            ? "Find spare hardware in this room."
            : randomEvent == 0 ? "Market rumor: take a risk or play safe?"
                               : "AI policy change: repair or accelerate?";
        public string RoomChoiceOptionA => IsTechRoom
            ? "REPAIR KIT - Restore 25 HP"
            : randomEvent == 0 ? "TAKE RISK - Recover 40 HP, pay 10 HP"
                               : "REPAIR - Restore 20 HP";
        public string RoomChoiceOptionB => IsTechRoom
            ? "ENERGY CELL - Restore 10 HP"
            : randomEvent == 0 ? "PLAY SAFE - Restore 10 HP"
                               : "ACCELERATE - +10% attack this run";

        public void Initialize(Transform playerTransform, Vector3 origin)
        {
            player = playerTransform;
            startPosition = origin;
            originalFloor = GameObject.Find("ArenaFloor");
            if (originalFloor != null) originalFloorActive = originalFloor.activeSelf;
        }

        public void CreateNewRun()
        {
            CloseMap();
            if (originalFloor != null) originalFloor.SetActive(false);
            runNumber++;
            roomIndex = 0;
            remaining.Clear();
            remaining.Add(RoomKind.Combat);
            remaining.Add(RoomKind.Tech);
            remaining.Add(RoomKind.Event);

            int first = Random.Range(0, remaining.Count);
            currentKind = remaining[first];
            remaining.RemoveAt(first);

            root = new GameObject("T08.2 Connected Room Prefabs");
            currentRoom = InstantiateRoom(currentKind, startPosition, null);
            builtRooms.Add(currentRoom);
            entered = false;
            doorsUnlocked = false;
            transitionPending = false;
            Debug.Log("[T08.2] First room: " + currentKind +
                " | Remaining choices: " + remaining.Count);
        }

        private GameObject RoomPrefab(RoomKind kind)
        {
            GameObject assigned = kind==RoomKind.Combat?combatRoomPrefab:kind==RoomKind.Tech?techRoomPrefab:kind==RoomKind.Event?eventRoomPrefab:bossRoomPrefab;
            if(assigned!=null)return assigned;
            if(useC05RoomPrefabs)
            {
                var formal=Resources.Load<GameObject>("C05Rooms/"+kind+"Room");
                if(formal!=null)return formal;
            }
            return kind==RoomKind.Combat&&useC02CombatPrefab?Resources.Load<GameObject>("C02Rooms/CombatRoom"):null;
        }

        private GameObject InstantiateRoom(RoomKind kind, Vector3 center,
            Transform alignEntranceTo)
        {
            GameObject prefab = RoomPrefab(kind);
            GameObject module;

            if (prefab == null)
                module = useC01Prototype
                    ? C01ServerRoomBuilder.Build(kind.ToString(),
                        kind == RoomKind.Boss ? 30f : roomSize, root.transform)
                    : BuildFallback(kind);
            else
            {
                module = Instantiate(prefab, Vector3.zero, Quaternion.identity, root.transform);
                module.name = "Room Prefab - " + kind;
            }

            Transform entrance = Socket(module.transform, "Entrance",
                new Vector3(0f, 0f, -roomSize * 0.5f));
            Socket(module.transform, "ExitLeft",
                new Vector3(-roomSize * 0.23f, 0f, roomSize * 0.5f));
            Socket(module.transform, "ExitRight",
                new Vector3(roomSize * 0.23f, 0f, roomSize * 0.5f));
            Socket(module.transform, "PlayerSpawn",
                new Vector3(0f, 1f, -roomSize * 0.5f + 3f));
            Socket(module.transform, "EnemySpawnA", new Vector3(-4f, 1f, 2f));
            Socket(module.transform, "EnemySpawnB", new Vector3(4f, 1f, 4f));
            Socket(module.transform, "BossSpawn", new Vector3(0f, 1.5f, 3f));

            // Entrance and selected exit are socket aligned in world space.
            // Prefabs must use consistent +Z forward and unscaled root.
            module.transform.position = alignEntranceTo == null
                ? center
                : alignEntranceTo.position - entrance.localPosition;

            LockDoors(module, false, false);
            return module;
        }

        private Transform Socket(Transform rootTransform, string name, Vector3 fallback)
        {
            Transform found = FindChildRecursive(rootTransform, name);
            if (found != null) return found;
            GameObject marker = new GameObject(name);
            marker.transform.SetParent(rootTransform, false);
            marker.transform.localPosition = fallback;
            if (rootTransform.gameObject.name.StartsWith("Room Prefab"))
                Debug.LogWarning("[T08.2] Prefab " + rootTransform.name +
                    " is missing socket " + name + "; using fallback position.");
            return marker.transform;
        }

        private static Transform FindChildRecursive(Transform ancestor, string name)
        {
            Transform[] children = ancestor.GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
                if (child != ancestor && child.name == name) return child;
            return null;
        }

        private GameObject BuildFallback(RoomKind kind)
        {
            GameObject module = new GameObject("Fallback Room " + kind);
            module.transform.SetParent(root.transform, false);

            float h = roomSize * 0.5f;
            Block(module.transform, "Floor",
                new Vector3(0f, -0.2f, 0f),
                new Vector3(roomSize, 0.4f, roomSize), Color.gray, false);
            Block(module.transform, "West Wall",
                new Vector3(-h, 1.5f, 0f), new Vector3(0.4f, 3f, roomSize),
                Color.gray, false);
            Block(module.transform, "East Wall",
                new Vector3(h, 1.5f, 0f), new Vector3(0.4f, 3f, roomSize),
                Color.gray, false);

            // South entrance gap at local x=0, north exits at x=+-0.23*size.
            Wall(module.transform, "South West", -h, -2f, -h);
            Wall(module.transform, "South East", 2f, h, -h);
            float doorX = roomSize * 0.23f;
            float gapHalf = 1.8f;
            Wall(module.transform, "North Left", -h, -doorX - gapHalf, h);
            Wall(module.transform, "North Middle", -doorX + gapHalf,
                doorX - gapHalf, h);
            Wall(module.transform, "North Right", doorX + gapHalf, h, h);

            // These blocks are removed when a cleared room unlocks a route.
            Block(module.transform, "DoorBlockLeft",
                new Vector3(-doorX, 1.2f, h),
                new Vector3(gapHalf * 2f, 2.4f, 0.5f),
                Color.red, false);
            Block(module.transform, "DoorBlockRight",
                new Vector3(doorX, 1.2f, h),
                new Vector3(gapHalf * 2f, 2.4f, 0.5f),
                Color.red, false);

            Color accent = kind == RoomKind.Combat ? new Color(0.65f, 0.25f, 0.25f)
                : kind == RoomKind.Tech ? Color.cyan
                : kind == RoomKind.Event ? Color.yellow : Color.magenta;
            Block(module.transform, "Room Color",
                new Vector3(0f, 0.02f, 5f), new Vector3(2f, 0.1f, 2f),
                accent, true);
            Block(module.transform, "Left Route Marker",
                new Vector3(-doorX, 0.03f, h - 2f),
                new Vector3(2.3f, 0.1f, 1.7f), Color.green, true);
            Block(module.transform, "Right Route Marker",
                new Vector3(doorX, 0.03f, h - 2f),
                new Vector3(2.3f, 0.1f, 1.7f), Color.blue, true);
            return module;
        }

        private static void Wall(Transform parent, string name,
            float minX, float maxX, float z)
        {
            if (maxX <= minX) return;
            Block(parent, name, new Vector3((minX + maxX) * 0.5f, 1.5f, z),
                new Vector3(maxX - minX, 3f, 0.4f), Color.gray, false);
        }

        private static void Block(Transform parent, string name,
            Vector3 position, Vector3 scale, Color color, bool decorative)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null && renderer.material.HasProperty("_BaseColor"))
                renderer.material.SetColor("_BaseColor", color);
            if (decorative)
            {
                Collider col = obj.GetComponent<Collider>();
                if (col != null) Destroy(col);
            }
        }

        private static void LockDoors(GameObject room, bool allowLeft, bool allowRight)
        {
            Transform leftBlock = FindChildRecursive(room.transform, "DoorBlockLeft");
            Transform rightBlock = FindChildRecursive(room.transform, "DoorBlockRight");
            if (leftBlock != null) leftBlock.gameObject.SetActive(!allowLeft);
            if (rightBlock != null) rightBlock.gameObject.SetActive(!allowRight);
        }

        public void EnterCurrentRoom(Transform playerTransform)
        {
            player = playerTransform;
            entered = true;
            choiceResolved = false;
            randomEvent = Random.Range(0, 2);
            doorsUnlocked = false;
            transitionPending = false;
            LockDoors(currentRoom, false, false);

            TeleportTo(Socket(currentRoom.transform, "PlayerSpawn",
                new Vector3(0f, 1f, -roomSize * 0.5f + 3f)).position);

            if (IsCombatRoom)
            {
                if (IsBossRoom)
                    SpawnEnemy("T08 Boss", "BossSpawn", 120f, 1.5f, 20f, 1.7f, true);
                int count = IsBossRoom ? 4 : Random.Range(4,7);
                for(int i=0;i<count;i++)
                {
                    float x = IsBossRoom ? (i%2==0?-5f:5f) : (i%3-1)*3.2f;
                    float z = IsBossRoom ? (i<2?0f:5f) : 1.5f+(i/3)*3f;
                    string socket="B01Spawn"+i;
                    Socket(currentRoom.transform,socket,new Vector3(x+Random.Range(-.3f,.3f),1f,z+Random.Range(-.3f,.3f)));
                    SpawnEnemy("T08 Enemy "+(i+1),socket,30f,Random.Range(2f,2.25f),6f,Random.Range(1.3f,1.7f),false);
                }
            }
            pickup=null;
            if(!IsBossRoom && Collection!=null && Random.value<.5f)
            {
                var point=Socket(currentRoom.transform,"CollectionSpawn",new Vector3(3.5f,1f,-3.5f));
                pickup=S03TechPickup.Create(currentRoom.transform,point.position,Collection.ChooseSpawn());
            }
            Debug.Log("[T08.2] Enter " + RoomProgressText);
        }

        private void SpawnEnemy(string name, string socket, float health,
            float speed, float damage, float cooldown, bool boss)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = name;
            enemy.transform.SetParent(currentRoom.transform, true);
            enemy.transform.position = Socket(currentRoom.transform, socket,
                Vector3.zero).position;
            if (boss) enemy.transform.localScale = Vector3.one * 1.5f;

            CombatHealth hp = enemy.AddComponent<CombatHealth>();
            hp.maxHealth = health;
            hp.ResetToMaximum();

            EnemyChaseAI ai = enemy.AddComponent<EnemyChaseAI>();
            ai.target = player;
            ai.moveSpeed = speed;
            ai.attackDamage = damage;
            ai.attackCooldown = cooldown;
            ai.detectionRange = 30f;
            ai.stoppingDistance = boss ? 2f : 1.4f;
            ai.attackRange = boss ? 2.3f : 1.7f;
            R03PawnVisual.Attach(enemy, boss ? "BossPawn" : "EnemyPawn");
        }

        public void ResolveRoomChoice(int index, CombatHealth health, PlayerShooter shooter)
        {
            if (!HasRoomChoice || index < 0 || index > 1 || health == null) return;

            if (IsTechRoom)
                health.RestoreHealth(index == 0 ? 25f : 10f);
            else if (randomEvent == 0)
            {
                if (index == 0)
                {
                    health.RestoreHealth(40f);
                    health.TakeDamage(10f);
                }
                else health.RestoreHealth(10f);
            }
            else if (index == 0) health.RestoreHealth(20f);
            else if (shooter != null) shooter.attackDamage *= 1.1f;

            choiceResolved = true;
            Debug.Log("[T08.2] Room choice resolved.");
        }

        private RoomKind? GetDoorChoice(bool left)
        {
            if (remaining.Count == 0) return left ? RoomKind.Boss : (RoomKind?)null;
            if (left) return remaining[0];
            return remaining.Count > 1 ? remaining[1] : (RoomKind?)null;
        }

        public void UnlockExits()
        {
            if (!entered || !IsCurrentRoomComplete || IsBossRoom) return;
            doorsUnlocked = true;
            LockDoors(currentRoom, true, HasRightDoor);
            Debug.Log("[T08.2] Doors open: Left=" + LeftDoorText +
                " Right=" + RightDoorText);
        }

        public bool TryWalkThroughDoor(Transform playerTransform)
        {
            if (!doorsUnlocked || !entered || transitionPending || IsBossRoom)
                return false;

            Vector3 point = playerTransform.position;
            Transform left = Socket(currentRoom.transform, "ExitLeft",
                new Vector3(-roomSize * 0.23f, 0f, roomSize * 0.5f));
            Transform right = Socket(currentRoom.transform, "ExitRight",
                new Vector3(roomSize * 0.23f, 0f, roomSize * 0.5f));

            bool chooseLeft = CloseXZ(point, left.position);
            bool chooseRight = HasRightDoor && CloseXZ(point, right.position);
            if (!chooseLeft && !chooseRight) return false;

            bool leftRoute = chooseLeft;
            RoomKind? next = GetDoorChoice(leftRoute);
            if (!next.HasValue) return false;
            transitionPending = true;

            Transform selectedExit = leftRoute ? left : right;
            if (next.Value != RoomKind.Boss)
                remaining.Remove(next.Value);

            roomIndex++;
            currentKind = next.Value;
            currentRoom = InstantiateRoom(currentKind, Vector3.zero, selectedExit);
            builtRooms.Add(currentRoom);
            EnterCurrentRoom(playerTransform);
            Debug.Log("[T08.2] Physical door " + (leftRoute ? "LEFT" : "RIGHT") +
                " -> " + currentKind);
            return true;
        }

        private bool CloseXZ(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return (a - b).sqrMagnitude <= doorTriggerRadius * doorTriggerRadius;
        }

        private void TeleportTo(Vector3 position)
        {
            if (player == null) return;
            CharacterController character = player.GetComponent<CharacterController>();
            if (character != null) character.enabled = false;
            player.position = position;
            if (character != null) character.enabled = true;
        }

        public void CloseMap()
        {
            doorsUnlocked = false;
            entered = false;
            if (root != null) Destroy(root);
            root = null;
            currentRoom = null;
            pickup = null;
            builtRooms.Clear();
            remaining.Clear();
            if (originalFloor != null) originalFloor.SetActive(originalFloorActive);
        }
    }
}

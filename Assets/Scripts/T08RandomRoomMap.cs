using System;
using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T08: three shuffled room types (combat, tech reward, event) followed by a
    /// guaranteed boss room. Runtime modular rooms use primitive fallback geometry;
    /// optional prefabs may replace each room type through Inspector.
    /// Only the current room and its encounters are active at any time.
    /// </summary>
    public sealed class T08RandomRoomMap : MonoBehaviour
    {
        private enum RoomKind { Combat, Tech, Event, Boss }

        [Header("Optional room prefabs from the art team")]
        public GameObject combatRoomPrefab;
        public GameObject techRoomPrefab;
        public GameObject eventRoomPrefab;
        public GameObject bossRoomPrefab;

        [Header("Room generation")]
        [Min(12f)] public float roomSize = 22f;
        [Min(25f)] public float roomSpacing = 32f;

        private readonly RoomKind[] rooms = new RoomKind[4];
        private readonly GameObject[] modules = new GameObject[4];
        private GameObject generatedRoot;
        private Transform player;
        private Vector3 startPosition;
        private GameObject originalFloor;
        private bool floorWasActive;
        private int roomIndex;
        private bool choiceResolved;
        private bool entered;
        private int randomEvent;
        private int runNumber;

        public int RemainingEnemies
        {
            get
            {
                if (!entered || !IsCombatRoom) return 0;
                int result = 0;
                EnemyChaseAI[] all = FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None);
                foreach (EnemyChaseAI enemy in all)
                    if (enemy != null && enemy.gameObject.activeInHierarchy) result++;
                return result;
            }
        }

        public bool IsBossRoom => rooms[roomIndex] == RoomKind.Boss;
        public bool IsTechRoom => rooms[roomIndex] == RoomKind.Tech;
        public bool IsCombatRoom => rooms[roomIndex] == RoomKind.Combat || IsBossRoom;
        public bool HasRoomChoice => entered && !IsCombatRoom && !choiceResolved;
        public bool IsCurrentRoomComplete =>
            entered && (IsCombatRoom ? RemainingEnemies == 0 : choiceResolved);

        public string RoomProgressText =>
            "Room " + (roomIndex + 1) + "/4 - " + rooms[roomIndex] +
            "  |  Run #" + runNumber;

        public string RoomChoiceDescription => IsTechRoom
            ? "Find spare hardware in this room."
            : (randomEvent == 0
                ? "Market rumor: take a risk or play safe?"
                : "AI policy change: repair or accelerate?");

        public string RoomChoiceOptionA => IsTechRoom
            ? "REPAIR KIT - Restore 25 HP"
            : randomEvent == 0
                ? "TAKE RISK - Recover 40 HP, pay 10 HP"
                : "REPAIR - Restore 20 HP";

        public string RoomChoiceOptionB => IsTechRoom
            ? "ENERGY CELL - Restore 10 HP"
            : randomEvent == 0
                ? "PLAY SAFE - Restore 10 HP"
                : "ACCELERATE - +10% attack this run";

        public void Initialize(Transform playerTransform, Vector3 origin)
        {
            player = playerTransform;
            startPosition = origin;
            originalFloor = GameObject.Find("ArenaFloor");
            if (originalFloor != null) floorWasActive = originalFloor.activeSelf;
        }

        public void CreateNewRun()
        {
            CloseMap();
            if (originalFloor != null) originalFloor.SetActive(false);

            roomIndex = 0;
            choiceResolved = false;
            entered = false;
            runNumber++;
            randomEvent = UnityEngine.Random.Range(0, 2);
            rooms[0] = RoomKind.Combat;
            rooms[1] = RoomKind.Tech;
            rooms[2] = RoomKind.Event;
            rooms[3] = RoomKind.Boss;

            // Fisher-Yates shuffle normal rooms; boss stays last.
            for (int i = 2; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                RoomKind temp = rooms[i];
                rooms[i] = rooms[j];
                rooms[j] = temp;
            }

            generatedRoot = new GameObject("T08 Generated Room Modules");
            for (int i = 0; i < rooms.Length; i++)
            {
                Vector3 center = RoomCenter(i);
                GameObject prefab = PrefabFor(rooms[i]);
                GameObject module = prefab != null
                    ? Instantiate(prefab, center, Quaternion.identity, generatedRoot.transform)
                    : CreateFallbackRoom(i, center);

                module.name = "T08 Room " + (i + 1) + " - " + rooms[i];
                modules[i] = module;
                module.SetActive(false);
            }

            Debug.Log("[T08] Room order: " + rooms[0] + " -> " +
                rooms[1] + " -> " + rooms[2] + " -> Boss");
        }

        private Vector3 RoomCenter(int index)
        {
            return new Vector3(startPosition.x, 0f,
                startPosition.z + index * Mathf.Max(roomSpacing, roomSize + 3f));
        }

        private GameObject PrefabFor(RoomKind kind)
        {
            switch (kind)
            {
                case RoomKind.Combat: return combatRoomPrefab;
                case RoomKind.Tech: return techRoomPrefab;
                case RoomKind.Event: return eventRoomPrefab;
                default: return bossRoomPrefab;
            }
        }

        private GameObject CreateFallbackRoom(int index, Vector3 center)
        {
            GameObject root = new GameObject("Room Module");
            root.transform.SetParent(generatedRoot.transform);
            root.transform.position = center;

            CreateBlock(root.transform, "ArenaFloor", new Vector3(0f, -0.18f, 0f),
                new Vector3(roomSize, 0.35f, roomSize),
                new Color(0.25f, 0.30f, 0.33f));
            float half = roomSize * 0.5f;
            CreateBlock(root.transform, "North Wall", new Vector3(0f, 1f, half),
                new Vector3(roomSize, 2f, 0.5f), Color.gray);
            CreateBlock(root.transform, "South Wall", new Vector3(0f, 1f, -half),
                new Vector3(roomSize, 2f, 0.5f), Color.gray);
            CreateBlock(root.transform, "West Wall", new Vector3(-half, 1f, 0f),
                new Vector3(0.5f, 2f, roomSize), Color.gray);
            CreateBlock(root.transform, "East Wall", new Vector3(half, 1f, 0f),
                new Vector3(0.5f, 2f, roomSize), Color.gray);

            Color marker = rooms[index] == RoomKind.Combat ? Color.red :
                rooms[index] == RoomKind.Tech ? Color.cyan :
                rooms[index] == RoomKind.Event ? Color.yellow : Color.magenta;
            CreateBlock(root.transform, "Room Type Marker",
                new Vector3(0f, 0.06f, 5f), new Vector3(3f, 0.12f, 3f), marker);
            return root;
        }

        private static void CreateBlock(Transform parent, string name,
            Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(parent, false);
            block.transform.localPosition = localPosition;
            block.transform.localScale = localScale;
            Renderer renderer = block.GetComponent<Renderer>();
            if (renderer != null && renderer.material.HasProperty("_BaseColor"))
                renderer.material.SetColor("_BaseColor", color);
        }

        public void EnterCurrentRoom(Transform playerTransform)
        {
            if (generatedRoot == null) return;

            for (int i = 0; i < modules.Length; i++)
                if (modules[i] != null) modules[i].SetActive(i == roomIndex);

            player = playerTransform;
            // CharacterController.Move will resume on the next Update.
            CharacterController character = player.GetComponent<CharacterController>();
            if (character != null) character.enabled = false;
            Vector3 center = RoomCenter(roomIndex);
            player.position = center + new Vector3(0f, startPosition.y, -5f);
            if (character != null) character.enabled = true;

            entered = true;
            choiceResolved = false;
            randomEvent = UnityEngine.Random.Range(0, 2);

            if (IsCombatRoom)
            {
                if (IsBossRoom)
                    SpawnEnemy("T08 Boss", center + new Vector3(0f, 1.5f, 3f),
                        120f, 1.5f, 20f, 1.7f, true);
                else
                {
                    SpawnEnemy("T08 Enemy A", center + new Vector3(-4f, 1f, 2f),
                        30f, 2.2f, 10f, 1.2f, false);
                    SpawnEnemy("T08 Enemy B", center + new Vector3(4f, 1f, 4f),
                        30f, 2.0f, 10f, 1.3f, false);
                }
            }

            Debug.Log("[T08] Entered " + RoomProgressText);
        }

        private void SpawnEnemy(string enemyName, Vector3 position,
            float health, float speed, float attack, float cooldown, bool boss)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = enemyName;
            enemy.transform.SetParent(modules[roomIndex].transform, true);
            enemy.transform.position = position;
            if (boss) enemy.transform.localScale = Vector3.one * 1.5f;

            CombatHealth hp = enemy.AddComponent<CombatHealth>();
            hp.maxHealth = health;
            hp.ResetToMaximum();

            EnemyChaseAI ai = enemy.AddComponent<EnemyChaseAI>();
            ai.target = player;
            ai.moveSpeed = speed;
            ai.attackDamage = attack;
            ai.attackCooldown = cooldown;
            ai.detectionRange = 30f;
            ai.stoppingDistance = boss ? 2f : 1.4f;
            ai.attackRange = boss ? 2.3f : 1.7f;
        }

        public void ResolveRoomChoice(int index, CombatHealth health, PlayerShooter shooter)
        {
            if (!HasRoomChoice || index < 0 || index > 1 || health == null) return;

            if (IsTechRoom)
                RestoreHealth(health, index == 0 ? 25f : 10f);
            else if (randomEvent == 0)
            {
                if (index == 0)
                {
                    RestoreHealth(health, 40f);
                    health.TakeDamage(10f);
                }
                else RestoreHealth(health, 10f);
            }
            else if (index == 0)
                RestoreHealth(health, 20f);
            else if (shooter != null)
                shooter.attackDamage *= 1.1f;

            choiceResolved = true;
            Debug.Log("[T08] " + RoomProgressText + " choice resolved.");
        }

        private static void RestoreHealth(CombatHealth health, float amount)
        {
            health.RestoreHealth(amount);
        }

        public void AdvanceRoom()
        {
            if (!entered || !IsCurrentRoomComplete || IsBossRoom) return;
            if (modules[roomIndex] != null) modules[roomIndex].SetActive(false);
            roomIndex++;
            entered = false;
        }

        public void CloseMap()
        {
            if (generatedRoot != null) Destroy(generatedRoot);
            generatedRoot = null;
            for (int i = 0; i < modules.Length; i++) modules[i] = null;
            if (originalFloor != null) originalFloor.SetActive(floorWasActive);
        }
    }
}

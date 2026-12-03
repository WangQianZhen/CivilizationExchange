using UnityEngine;
using UnityEngine.SceneManagement;

namespace CivilizationExchange
{
    /// <summary>
    /// T05.2 runtime-only repair: guarantee a damageable Player, enabled
    /// PlayerShooter, chasing training dummy and boss in Battle_T03.
    /// </summary>
    public sealed class T05BattleBootstrap : MonoBehaviour
    {
        private const string TargetScene = "Battle_T03";
        private CombatHealth playerHealth;
        private PlayerShooter shooter;
        private bool initialized;
        private T06GameFlow gameFlow;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeOnSceneLoad()
        {
            if (SceneManager.GetActiveScene().name != TargetScene)
                return;
            if (FindFirstObjectByType<T05BattleBootstrap>() != null)
                return;

            GameObject runner = new GameObject("T05 Runtime Battle Setup");
            runner.AddComponent<T05BattleBootstrap>();
        }

        private void Start()
        {
            TopDownPlayerController controller = FindFirstObjectByType<TopDownPlayerController>();
            if (controller == null)
            {
                Debug.LogError("[T05] Missing TopDownPlayerController in Battle_T03.");
                return;
            }

            GameObject player = controller.gameObject;
            R03PawnVisual.Attach(player, "PlayerPawn");
            playerHealth = player.GetComponent<CombatHealth>();
            if (playerHealth == null)
            {
                playerHealth = player.AddComponent<CombatHealth>();
                playerHealth.maxHealth = 100f;
                playerHealth.ResetToMaximum();
            }

            shooter = player.GetComponent<PlayerShooter>();
            if (shooter == null)
            {
                shooter = player.AddComponent<PlayerShooter>();
                Debug.Log("[T05] PlayerShooter was missing; attached automatically.");
            }

            // A disabled component explains movement working while click has no effect.
            if (!shooter.enabled)
            {
                shooter.enabled = true;
                Debug.Log("[T05] Re-enabled PlayerShooter.");
            }
            if (shooter.worldCamera == null)
                shooter.worldCamera = Camera.main;

            // T08 now owns enemy encounters. Disable any legacy T04
            // dummy saved into the old scene to avoid ghost enemies.
            GameObject legacyDummy = GameObject.Find("T04 Training Dummy");
            if (legacyDummy != null) legacyDummy.SetActive(false);
            GameObject legacyBoss = GameObject.Find("T05 Boss");
            if (legacyBoss != null) legacyBoss.SetActive(false);

            initialized = true;
            gameFlow = gameObject.AddComponent<T06GameFlow>();
            gameFlow.Initialize(this, controller, shooter, playerHealth);
            Debug.Log("[T08] Combat loop ready with modular rooms.");
        }

        public void ResetBattle(Transform playerTarget)
        {
            EnsureEnemy("T04 Training Dummy", new Vector3(4f, 1.05f, 4f),
                30f, 2.2f, 10f, 1.2f, 1.4f, 1.7f, playerTarget);
            EnsureEnemy("T05 Boss", new Vector3(-5f, 1.5f, 5f),
                120f, 1.5f, 20f, 1.7f, 2f, 2.3f, playerTarget);
        }

        private static void EnsureEnemy(string objectName, Vector3 position,
            float maxHp, float speed, float damage, float cooldown,
            float stopDistance, float range, Transform target)
        {
            GameObject enemy = GameObject.Find(objectName);
            if (enemy == null)
            {
                enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                enemy.name = objectName;
                enemy.transform.position = position;
                if (objectName == "T05 Boss")
                    enemy.transform.localScale = Vector3.one * 1.5f;
                Debug.Log("[T05] Spawned missing enemy: " + objectName);
            }

            enemy.transform.position = position;
            CombatHealth health = enemy.GetComponent<CombatHealth>();
            if (health == null)
            {
                health = enemy.AddComponent<CombatHealth>();
                health.maxHealth = maxHp;
                health.ResetToMaximum();
            }
            else
            {
                health.maxHealth = maxHp;
                health.ResetToMaximum();
            }

            EnemyChaseAI ai = enemy.GetComponent<EnemyChaseAI>();
            if (ai == null) ai = enemy.AddComponent<EnemyChaseAI>();
            ai.enabled = true;
            ai.target = target;
            ai.moveSpeed = speed;
            ai.attackDamage = damage;
            ai.attackCooldown = cooldown;
            ai.stoppingDistance = stopDistance;
            ai.attackRange = range;
            ai.detectionRange = 25f;
        }

        private void OnGUI()
        {
            if (!initialized || gameFlow != null) return;

            bool alive = playerHealth != null;
            int enemies = FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None).Length;
            int shots = shooter != null ? shooter.ShotsFired : 0;
            bool mouseAvailable = UnityEngine.InputSystem.Mouse.current != null;

            GUI.Box(new Rect(12f, 12f, 340f, 144f), "Civilization Exchange - T05.2");
            GUI.Label(new Rect(22f, 36f, 320f, 21f),
                "Player HP: " + (alive ? playerHealth.CurrentHealth.ToString("0") : "0"));
            GUI.Label(new Rect(22f, 57f, 320f, 21f), "Enemies remaining: " + enemies);
            GUI.Label(new Rect(22f, 78f, 320f, 21f),
                "Shots fired: " + shots + " | Mouse detected: " + mouseAvailable);
            GUI.Label(new Rect(22f, 99f, 320f, 21f),
                "Attack: left-click OR J key (click Game view first)");
            GUI.Label(new Rect(22f, 120f, 320f, 21f),
                "Last attack: " + (shooter != null ? shooter.LastShotInput : "NO SHOOTER"));

            if (!alive)
                GUI.Box(new Rect(Screen.width / 2f - 150f, 48f, 300f, 48f),
                    "T05 TEST: DEFEAT");
            else if (enemies == 0)
                GUI.Box(new Rect(Screen.width / 2f - 150f, 48f, 300f, 48f),
                    "T05 TEST: VICTORY");
        }
    }
}

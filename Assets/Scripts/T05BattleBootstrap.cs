using UnityEngine;
using UnityEngine.SceneManagement;

namespace CivilizationExchange
{
    /// <summary>
    /// T05 workshop bootstrap. Enables a playable chase-and-boss test
    /// in Battle_T03 without an Editor menu, Tag or manual component setup.
    /// This only runs when the active scene is named Battle_T03.
    /// </summary>
    public sealed class T05BattleBootstrap : MonoBehaviour
    {
        private const string TargetScene = "Battle_T03";
        private CombatHealth playerHealth;
        private bool playerWasPresent;
        private bool initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeOnSceneLoad()
        {
            if (SceneManager.GetActiveScene().name != TargetScene)
                return;

            GameObject runner = new GameObject("T05 Runtime Battle Setup");
            runner.AddComponent<T05BattleBootstrap>();
        }

        private void Start()
        {
            TopDownPlayerController controller = FindFirstObjectByType<TopDownPlayerController>();
            if (controller == null)
            {
                Debug.LogWarning("[T05] Player controller not found in Battle_T03.");
                return;
            }

            GameObject player = controller.gameObject;
            playerWasPresent = true;
            playerHealth = player.GetComponent<CombatHealth>();

            if (playerHealth == null)
            {
                playerHealth = player.AddComponent<CombatHealth>();
                playerHealth.maxHealth = 100f;
                // AddComponent calls Awake immediately; set starting HP to 100
                // before gameplay begins by adding an initialization API below.
                playerHealth.ResetToMaximum();
            }

            GameObject dummy = GameObject.Find("T04 Training Dummy");
            if (dummy != null)
            {
                CombatHealth dummyHealth = dummy.GetComponent<CombatHealth>();
                if (dummyHealth == null)
                {
                    dummyHealth = dummy.AddComponent<CombatHealth>();
                    dummyHealth.maxHealth = 30f;
                    dummyHealth.ResetToMaximum();
                }

                EnemyChaseAI chase = dummy.GetComponent<EnemyChaseAI>();
                if (chase == null)
                    chase = dummy.AddComponent<EnemyChaseAI>();
                chase.target = player.transform;
            }
            else
            {
                Debug.LogWarning("[T05] T04 Training Dummy is missing.");
            }

            if (GameObject.Find("T05 Boss") == null)
            {
                GameObject boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                boss.name = "T05 Boss";
                boss.transform.position = new Vector3(-5f, 1.5f, 5f);
                boss.transform.localScale = Vector3.one * 1.5f;

                CombatHealth bossHealth = boss.AddComponent<CombatHealth>();
                bossHealth.maxHealth = 120f;
                bossHealth.ResetToMaximum();

                EnemyChaseAI bossChase = boss.AddComponent<EnemyChaseAI>();
                bossChase.target = player.transform;
                bossChase.moveSpeed = 1.5f;
                bossChase.stoppingDistance = 2f;
                bossChase.attackRange = 2.3f;
                bossChase.attackDamage = 20f;
                bossChase.attackCooldown = 1.7f;
                bossChase.detectionRange = 25f;

                // URP may use a material that does not expose _Color;
                // color is cosmetic and is not needed for functionality.
                Renderer renderer = boss.GetComponent<Renderer>();
                if (renderer != null && renderer.material.HasProperty("_BaseColor"))
                    renderer.material.SetColor("_BaseColor", new Color(0.78f, 0.24f, 0.25f));
            }

            initialized = true;
            Debug.Log("[T05] Enemy chase, Player HP and test Boss are ready.");
        }

        private void OnGUI()
        {
            if (!initialized) return;

            bool alive = playerHealth != null;
            int remainingEnemies = FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None).Length;

            GUI.Box(new Rect(12f, 12f, 300f, 104f), "Civilization Exchange - T05");
            string hp = alive
                ? playerHealth.CurrentHealth.ToString("0") + "/" + playerHealth.maxHealth.ToString("0")
                : "0/100";
            GUI.Label(new Rect(22f, 36f, 270f, 22f), "Player HP: " + hp);
            GUI.Label(new Rect(22f, 56f, 270f, 22f), "Remaining enemies: " + remainingEnemies);
            GUI.Label(new Rect(22f, 76f, 270f, 22f), "WASD: move    Left-click: fire");

            if (playerWasPresent && !alive)
                GUI.Box(new Rect(Screen.width / 2f - 150f, 50f, 300f, 48f), "T05 TEST: DEFEAT");
            else if (alive && remainingEnemies == 0)
                GUI.Box(new Rect(Screen.width / 2f - 150f, 50f, 300f, 48f), "T05 TEST: VICTORY");
        }
    }
}

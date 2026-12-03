using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T06 MVP: Office -> Battle -> Result -> Office, within Battle_T03.
    /// This avoids new scene assets and Build Profile dependencies during the workshop.
    /// </summary>
    public sealed class T06GameFlow : MonoBehaviour
    {
        private enum Phase { Office, Battle, Result }

        private Phase phase = Phase.Office;
        private T05BattleBootstrap setup;
        private TopDownPlayerController controller;
        private PlayerShooter shooter;
        private CombatHealth playerHealth;
        private Transform playerTransform;
        private Vector3 originalPosition;
        private bool initialized;
        private bool victory;
        private int completedRuns;
        private int victories;
        private int defeats;

        public void Initialize(T05BattleBootstrap source, TopDownPlayerController player,
            PlayerShooter playerShooter, CombatHealth health)
        {
            setup = source;
            controller = player;
            shooter = playerShooter;
            playerHealth = health;
            playerTransform = player.transform;
            originalPosition = playerTransform.position;

            // Player stays available after defeat so we can restart without
            // reloading a scene or destroying saved GameObjects.
            playerHealth.maxHealth = 100f;
            playerHealth.destroyOnDeath = false;
            playerHealth.ResetToMaximum();

            initialized = true;
            EnterOffice();
        }

        private void SetGameplayEnabled(bool enabled)
        {
            if (controller != null) controller.enabled = enabled;
            if (shooter != null) shooter.enabled = enabled;

            EnemyChaseAI[] enemies =
                FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None);
            foreach (EnemyChaseAI enemy in enemies)
                enemy.enabled = enabled;
        }

        private void EnterOffice()
        {
            phase = Phase.Office;
            Time.timeScale = 0f;
            SetGameplayEnabled(false);
        }

        private void BeginMission()
        {
            if (setup == null || playerHealth == null || playerTransform == null) return;

            Time.timeScale = 1f;
            playerTransform.position = originalPosition;
            playerHealth.ResetToMaximum();
            setup.ResetBattle(playerTransform);
            phase = Phase.Battle;
            SetGameplayEnabled(true);

            Debug.Log("[T06] Mission started.");
        }

        private void Update()
        {
            if (!initialized || phase != Phase.Battle) return;

            if (playerHealth == null || playerHealth.CurrentHealth <= 0f)
            {
                FinishMission(false);
                return;
            }

            // T06 currently counts the two T05 practice enemies.
            if (FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None).Length == 0)
                FinishMission(true);
        }

        private void FinishMission(bool succeeded)
        {
            phase = Phase.Result;
            victory = succeeded;
            completedRuns++;
            if (victory) victories++;
            else defeats++;

            SetGameplayEnabled(false);
            Time.timeScale = 0f;
            Debug.Log("[T06] Mission " + (victory ? "SUCCESS" : "FAILED") +
                ". Runs: " + completedRuns);
        }

        private void OnGUI()
        {
            if (!initialized) return;

            float width = Mathf.Min(420f, Screen.width - 24f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(20f, (Screen.height - 280f) * 0.5f);

            if (phase == Phase.Office)
            {
                GUI.Box(new Rect(x, y, width, 240f), "OFFICE - Civilization Exchange");
                GUI.Label(new Rect(x + 20f, y + 42f, width - 40f, 28f),
                    "President's Office - Prototype");
                GUI.Label(new Rect(x + 20f, y + 78f, width - 40f, 22f),
                    "Choose mission: AI industry (demo)");
                GUI.Label(new Rect(x + 20f, y + 112f, width - 40f, 24f),
                    "Completed: " + completedRuns + "   Wins: " + victories +
                    "   Losses: " + defeats);
                if (GUI.Button(new Rect(x + 20f, y + 160f, width - 40f, 48f),
                    "START MISSION"))
                    BeginMission();
            }
            else if (phase == Phase.Battle)
            {
                int count = FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None).Length;
                GUI.Box(new Rect(12f, 12f, 295f, 105f), "BATTLE - Mission in progress");
                GUI.Label(new Rect(22f, 40f, 275f, 24f),
                    "Player HP: " + (playerHealth != null ?
                        playerHealth.CurrentHealth.ToString("0") : "0"));
                GUI.Label(new Rect(22f, 65f, 275f, 24f), "Enemies left: " + count);
                GUI.Label(new Rect(22f, 90f, 275f, 20f), "WASD / Left-click or J");
            }
            else if (phase == Phase.Result)
            {
                GUI.Box(new Rect(x, y, width, 240f),
                    victory ? "MISSION SUCCESS" : "MISSION FAILED");
                GUI.Label(new Rect(x + 20f, y + 58f, width - 40f, 26f),
                    victory ? "Enemies cleared. Report to the President."
                            : "Mission failed. The President is displeased.");
                GUI.Label(new Rect(x + 20f, y + 100f, width - 40f, 24f),
                    "Runs: " + completedRuns + "  Wins: " + victories +
                    "  Losses: " + defeats);
                if (GUI.Button(new Rect(x + 20f, y + 158f, width - 40f, 50f),
                    "RETURN TO OFFICE"))
                    EnterOffice();
            }
        }

        private void OnDestroy()
        {
            // Avoid leaving the editor or a different scene paused.
            Time.timeScale = 1f;
        }
    }
}

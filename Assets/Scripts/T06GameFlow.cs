using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T06 MVP: Office -> Battle -> Result -> Office, within Battle_T03.
    /// This avoids new scene assets and Build Profile dependencies during the workshop.
    /// </summary>
    public sealed class T06GameFlow : MonoBehaviour
    {
        private enum Phase { Office, Reward, Battle, Result }

        private Phase phase = Phase.Office;
        private T05BattleBootstrap setup;
        private TopDownPlayerController controller;
        private PlayerShooter shooter;
        private CombatHealth playerHealth;
        private Transform playerTransform;
        private Vector3 originalPosition;
        private bool initialized;
        private bool victory;
        private T07CollectibleManager collectibles;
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

            collectibles = gameObject.AddComponent<T07CollectibleManager>();
            collectibles.Initialize(controller, shooter);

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
            if (collectibles != null) collectibles.ResetRunEffects();
            phase = Phase.Office;
            Time.timeScale = 0f;
            SetGameplayEnabled(false);
        }

        private void BeginMission()
        {
            if (setup == null || playerHealth == null || playerTransform == null) return;

            // Prepare the new battle, then pause for the T07 reward choice.
            if (collectibles != null) collectibles.ResetRunEffects();
            Time.timeScale = 1f;
            playerTransform.position = originalPosition;
            playerHealth.ResetToMaximum();
            setup.ResetBattle(playerTransform);
            SetGameplayEnabled(false);
            phase = Phase.Reward;
            Time.timeScale = 0f;

            Debug.Log("[T07] Choose one technology collectible before battle.");
        }

        private void SelectCollectible(int index)
        {
            if (phase != Phase.Reward || collectibles == null) return;

            collectibles.ChooseForRun(index);
            Time.timeScale = 1f;
            phase = Phase.Battle;
            SetGameplayEnabled(true);
            Debug.Log("[T07] Battle started with " + collectibles.CurrentItemName);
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

            // Only a successful run adds the chosen item to the office
            // collection; a failed run loses the item.
            if (collectibles != null) collectibles.FinalizeRun(victory);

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
                GUI.Label(new Rect(x + 20f, y + 105f, width - 40f, 24f),
                    "Completed: " + completedRuns + "   Wins: " + victories +
                    "   Losses: " + defeats);
                GUI.Label(new Rect(x + 20f, y + 132f, width - 40f, 24f),
                    "Collection: " + (collectibles != null ?
                        collectibles.CollectionSummary : "None"));
                if (GUI.Button(new Rect(x + 20f, y + 160f, width - 40f, 48f),
                    "START MISSION"))
                    BeginMission();
            }
            else if (phase == Phase.Reward)
            {
                GUI.Box(new Rect(x, y - 28f, width, 302f),
                    "T07 - CHOOSE ONE TECHNOLOGY");
                GUI.Label(new Rect(x + 20f, y + 4f, width - 40f, 26f),
                    "Temporary bonus for this mission:");
                if (GUI.Button(new Rect(x + 20f, y + 44f, width - 40f, 54f),
                    "1. ENHANCED CHIP - Damage +20%"))
                    SelectCollectible(0);
                if (GUI.Button(new Rect(x + 20f, y + 108f, width - 40f, 54f),
                    "2. OVERCLOCK MODULE - Attack cooldown -20%"))
                    SelectCollectible(1);
                if (GUI.Button(new Rect(x + 20f, y + 172f, width - 40f, 54f),
                    "3. MOTION CHIP - Movement speed +20%"))
                    SelectCollectible(2);
                GUI.Label(new Rect(x + 20f, y + 242f, width - 40f, 22f),
                    "Success = add to collection; failure = lost.");
            }
            else if (phase == Phase.Battle)
            {
                int count = FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None).Length;
                GUI.Box(new Rect(12f, 12f, 340f, 132f), "BATTLE - Mission in progress");
                GUI.Label(new Rect(22f, 40f, 275f, 24f),
                    "Player HP: " + (playerHealth != null ?
                        playerHealth.CurrentHealth.ToString("0") : "0"));
                GUI.Label(new Rect(22f, 65f, 275f, 24f), "Enemies left: " + count);
                GUI.Label(new Rect(22f, 90f, 310f, 20f),
                    "Equipped: " + (collectibles != null ?
                        collectibles.CurrentItemName : "None"));
                GUI.Label(new Rect(22f, 112f, 310f, 20f),
                    "WASD / Left-click or J");
            }
            else if (phase == Phase.Result)
            {
                GUI.Box(new Rect(x, y, width, 240f),
                    victory ? "MISSION SUCCESS" : "MISSION FAILED");
                GUI.Label(new Rect(x + 20f, y + 58f, width - 40f, 26f),
                    victory ? "Enemies cleared. Report to the President."
                            : "Mission failed. The President is displeased.");
                GUI.Label(new Rect(x + 20f, y + 96f, width - 40f, 24f),
                    "Item: " + (collectibles != null ?
                        collectibles.CurrentItemName : "None"));
                GUI.Label(new Rect(x + 20f, y + 123f, width - 40f, 24f),
                    victory ? "Collectible added to office collection."
                            : "Collectible lost; no new collection record.");
                GUI.Label(new Rect(x + 20f, y + 144f, width - 40f, 24f),
                    "Runs: " + completedRuns + "  Wins: " + victories +
                    "  Losses: " + defeats);
                if (GUI.Button(new Rect(x + 20f, y + 179f, width - 40f, 43f),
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

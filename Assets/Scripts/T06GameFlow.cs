using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T06 MVP: Office -> Battle -> Result -> Office, within Battle_T03.
    /// This avoids new scene assets and Build Profile dependencies during the workshop.
    /// </summary>
    public sealed class T06GameFlow : MonoBehaviour
    {
        private enum Phase { Office, Reward, Battle, RoomClear, Result }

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
        private T08RandomRoomMap map;
        private T09StockMarket stockMarket;
        private T10PresidentialFavor presidentialFavor;
        private string tradeQuantity = "1";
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
            // Prefer a scene-authored map component so the art team can
            // assign room prefab references in the Inspector before Play.
            map = FindFirstObjectByType<T08RandomRoomMap>();
            if (map == null) map = gameObject.AddComponent<T08RandomRoomMap>();
            map.Initialize(playerTransform, originalPosition);
            stockMarket = gameObject.AddComponent<T09StockMarket>();
            presidentialFavor = gameObject.AddComponent<T10PresidentialFavor>();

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
            if (map != null) map.CloseMap();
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
            if (map != null) map.CreateNewRun();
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
            EnterMapRoom();
            Debug.Log("[T07] Battle started with " + collectibles.CurrentItemName);
        }

        private void EnterMapRoom()
        {
            if (map == null) return;
            Time.timeScale = 1f;
            map.EnterCurrentRoom(playerTransform);
            phase = Phase.Battle;
            SetGameplayEnabled(true);
        }

        private void GoToNextRoom()
        {
            // Removed button-only progression. Walking through a physical door
            // now calls map.TryWalkThroughDoor() in Update.
        }

        private void ApplyRoomChoice(int index)
        {
            if (phase != Phase.Battle || map == null || !map.HasRoomChoice) return;
            map.ResolveRoomChoice(index, playerHealth, shooter);
        }

        private void Update()
        {
            if (!initialized) return;
            if (phase == Phase.RoomClear)
            {
                if (map != null && map.TryWalkThroughDoor(playerTransform))
                {
                    phase = Phase.Battle;
                    SetGameplayEnabled(true);
                }
                return;
            }
            if (phase != Phase.Battle) return;

            if (playerHealth == null || playerHealth.CurrentHealth <= 0f)
            {
                FinishMission(false);
                return;
            }

            if (map != null && map.IsCurrentRoomComplete)
            {
                if (map.IsBossRoom)
                    FinishMission(true);
                else
                {
                    phase = Phase.RoomClear;
                    // Keep time running and movement enabled: the user must
                    // physically walk into a newly unlocked exit.
                    if (map != null) map.UnlockExits();
                }
            }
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
            if (stockMarket != null) stockMarket.ApplyMissionResult(victory);
            if (presidentialFavor != null)
                presidentialFavor.ApplyMissionResult(victory, stockMarket);

            SetGameplayEnabled(false);
            Time.timeScale = 0f;
            Debug.Log("[T06] Mission " + (victory ? "SUCCESS" : "FAILED") +
                ". Runs: " + completedRuns);
        }

        private void TradeShares(bool isBuy)
        {
            if (phase != Phase.Office || stockMarket == null) return;
            if (!int.TryParse(tradeQuantity, out int quantity) || quantity <= 0)
            {
                stockMarket.ReportInvalidQuantity();
                return;
            }

            if (isBuy) stockMarket.Buy(quantity);
            else stockMarket.Sell(quantity);
        }

        private void OnGUI()
        {
            if (!initialized) return;

            float width = Mathf.Min(420f, Screen.width - 24f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(12f, (Screen.height - 520f) * 0.5f);

            if (phase == Phase.Office)
            {
                GUI.Box(new Rect(x, y, width, 500f), "OFFICE - Civilization Exchange");
                GUI.Label(new Rect(x + 20f, y + 30f, width - 40f, 24f),
                    "President's Office | Fictional AI Sector");
                GUI.Label(new Rect(x + 20f, y + 60f, width - 40f, 22f),
                    "Runs: " + completedRuns + "   Wins: " + victories +
                    "   Losses: " + defeats);
                GUI.Label(new Rect(x + 20f, y + 83f, width - 40f, 24f),
                    "Collection: " + (collectibles != null ?
                        collectibles.CollectionSummary : "None"));

                if (stockMarket != null)
                {
                    GUI.Label(new Rect(x + 20f, y + 117f, width - 40f, 25f),
                        "Company: " + stockMarket.CompanyName + " (fictional)");
                    GUI.Label(new Rect(x + 20f, y + 143f, width - 40f, 24f),
                        "Share price: $" + stockMarket.PriceText +
                        "     Owned: " + stockMarket.Shares);
                    GUI.Label(new Rect(x + 20f, y + 168f, width - 40f, 24f),
                        "Cash: $" + stockMarket.CashText +
                        "     Portfolio: $" + stockMarket.NetWorthText);

                    GUI.Label(new Rect(x + 20f, y + 205f, 100f, 24f),
                        "Quantity:");
                    tradeQuantity = GUI.TextField(
                        new Rect(x + 105f, y + 202f, 100f, 29f),
                        tradeQuantity, 6);
                    if (GUI.Button(new Rect(x + 218f, y + 200f, 79f, 33f),
                        "BUY"))
                        TradeShares(true);
                    if (GUI.Button(new Rect(x + 303f, y + 200f, 79f, 33f),
                        "SELL"))
                        TradeShares(false);

                    GUI.Label(new Rect(x + 20f, y + 245f, width - 40f, 42f),
                        stockMarket.LastMessage);
                    GUI.Label(new Rect(x + 20f, y + 293f, width - 40f, 24f),
                        "Mission win: price +10% | loss: price -10%");
                }

                if (presidentialFavor != null)
                {
                    GUI.Label(new Rect(x + 20f, y + 327f, width - 40f, 23f),
                        "PRESIDENT FAVOR: " + presidentialFavor.Favor +
                        "/100 (" + presidentialFavor.CurrentStatus + ")");
                    GUI.Label(new Rect(x + 20f, y + 351f, width - 40f, 23f),
                        presidentialFavor.LastPolicyMessage);
                }

                if (GUI.Button(new Rect(x + 20f, y + 418f, width - 40f, 52f),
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
                int count = map != null ? map.RemainingEnemies : 0;
                GUI.Box(new Rect(12f, 12f, 340f, 160f), "BATTLE - Random Room Map");
                GUI.Label(new Rect(22f, 38f, 310f, 22f),
                    map != null ? map.RoomProgressText : "Room loading");
                GUI.Label(new Rect(22f, 60f, 310f, 22f),
                    "Player HP: " + (playerHealth != null ?
                        playerHealth.CurrentHealth.ToString("0") : "0"));
                GUI.Label(new Rect(22f, 82f, 310f, 22f), "Enemies left: " + count);
                GUI.Label(new Rect(22f, 104f, 310f, 22f),
                    "Equipped: " + (collectibles != null ?
                        collectibles.CurrentItemName : "None"));
                GUI.Label(new Rect(22f, 126f, 310f, 22f),
                    "WASD / Left-click or J");

                if (map != null && map.HasRoomChoice)
                {
                    GUI.Box(new Rect(x, y, width, 235f),
                        map.IsTechRoom ? "TECH REWARD ROOM" : "RANDOM EVENT ROOM");
                    GUI.Label(new Rect(x + 16f, y + 40f, width - 32f, 26f),
                        map.RoomChoiceDescription);
                    if (GUI.Button(new Rect(x + 20f, y + 82f, width - 40f, 52f),
                        map.RoomChoiceOptionA))
                        ApplyRoomChoice(0);
                    if (GUI.Button(new Rect(x + 20f, y + 148f, width - 40f, 52f),
                        map.RoomChoiceOptionB))
                        ApplyRoomChoice(1);
                }
            }
            else if (phase == Phase.RoomClear)
            {
                GUI.Box(new Rect(12f, 12f, 390f, 150f), "ROOM COMPLETE - OPEN DOORS");
                GUI.Label(new Rect(22f, 40f, 368f, 24f),
                    map != null ? map.RoomProgressText : "");
                GUI.Label(new Rect(22f, 67f, 368f, 24f),
                    "LEFT (green): " + (map != null ? map.LeftDoorText : ""));
                GUI.Label(new Rect(22f, 91f, 368f, 24f),
                    "RIGHT (blue): " + (map != null ? map.RightDoorText : ""));
                GUI.Label(new Rect(22f, 118f, 368f, 24f),
                    "WALK to a door in the north (+Z) wall to continue.");
            }
            else if (phase == Phase.Result)
            {
                GUI.Box(new Rect(x, y, width, 394f),
                    victory ? "MISSION SUCCESS" : "MISSION FAILED");
                GUI.Label(new Rect(x + 20f, y + 40f, width - 40f, 26f),
                    victory ? "Enemies cleared. Report to the President."
                            : "Mission failed. The President is displeased.");
                GUI.Label(new Rect(x + 20f, y + 73f, width - 40f, 24f),
                    "Item: " + (collectibles != null ?
                        collectibles.CurrentItemName : "None"));
                GUI.Label(new Rect(x + 20f, y + 100f, width - 40f, 24f),
                    victory ? "Collectible added to office collection."
                            : "Collectible lost; no new collection record.");
                GUI.Label(new Rect(x + 20f, y + 131f, width - 40f, 24f),
                    "Runs: " + completedRuns + "  Wins: " + victories +
                    "  Losses: " + defeats);
                if (stockMarket != null)
                {
                    GUI.Label(new Rect(x + 20f, y + 160f, width - 40f, 24f),
                        stockMarket.LastPriceChangeText);
                    GUI.Label(new Rect(x + 20f, y + 186f, width - 40f, 24f),
                        "Cash: $" + stockMarket.CashText +
                        "  Total assets: $" + stockMarket.NetWorthText);
                }
                if (presidentialFavor != null)
                {
                    GUI.Label(new Rect(x + 20f, y + 228f, width - 40f, 23f),
                        presidentialFavor.LastFavorChange);
                    GUI.Label(new Rect(x + 20f, y + 255f, width - 40f, 42f),
                        presidentialFavor.LastPolicyMessage);
                    GUI.Label(new Rect(x + 20f, y + 299f, width - 40f, 23f),
                        "Current favor: " + presidentialFavor.Favor +
                        "/100   Policy events: " + presidentialFavor.PolicyEventCount);
                }
                if (GUI.Button(new Rect(x + 20f, y + 334f, width - 40f, 45f),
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

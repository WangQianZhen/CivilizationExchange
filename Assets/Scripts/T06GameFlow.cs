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
        private bool eventOpen, combatReward;
        private S01RunSkills skills;
        private int[] offers;
        private T07CollectibleManager collectibles;
        private T08RandomRoomMap map;
        private T09StockMarket stockMarket;
        private T10PresidentialFavor presidentialFavor;
        private O01OfficeUI officeUI;
        private T11NewsSystem newsSystem;
        private T12LocalSave save;
        public string SaveStatus=>save!=null?save.Status:"Save unavailable";
        public void SaveProgress(){if(save!=null)save.Write();}
        public void ResetProgress(){if(IsOffice && save!=null)save.Reset();}
        public void RestoreCounters(int wins,int losses){victories=wins;defeats=losses;completedRuns=wins+losses;}
        public bool IsOffice => initialized && phase == Phase.Office;
        public int CompletedRuns => completedRuns;
        public int Victories => victories;
        public int Defeats => defeats;
        public void StartMissionFromOffice()
        {
            if (IsOffice) BeginMission();
        }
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
            skills = player.gameObject.AddComponent<S01RunSkills>();
            // Prefer a scene-authored map component so the art team can
            // assign room prefab references in the Inspector before Play.
            map = FindFirstObjectByType<T08RandomRoomMap>();
            if (map == null) map = gameObject.AddComponent<T08RandomRoomMap>();
            map.Initialize(playerTransform, originalPosition);
            map.Collection=collectibles;
            stockMarket = gameObject.AddComponent<T09StockMarket>();
            presidentialFavor = gameObject.AddComponent<T10PresidentialFavor>();
            newsSystem = gameObject.AddComponent<T11NewsSystem>();
            gameObject.AddComponent<T13Audio>();
            save=gameObject.AddComponent<T12LocalSave>();
            save.Initialize(this,stockMarket,presidentialFavor,newsSystem,collectibles);

            initialized = true;
            officeUI = gameObject.AddComponent<O01OfficeUI>();
            officeUI.Initialize(this, stockMarket, presidentialFavor,
                collectibles, newsSystem);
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
            eventOpen = false;
            offers = null;
            if (skills != null) skills.ResetRun();
            CombatProjectile.ClearAll();
            phase = Phase.Office;
            T13Audio.Music(false);
            Time.timeScale = 0f;
            SetGameplayEnabled(false);
            if (officeUI != null && newsSystem != null && newsSystem.HasUnreadNews)
                officeUI.OpenNewsOnReturn();
        }

        private void BeginMission()
        {
            if (setup == null || playerHealth == null || playerTransform == null) return;

            if (collectibles != null) collectibles.ResetRunEffects();
            skills.ResetRun();
            offers=null; eventOpen=false; combatReward=false;
            Time.timeScale=1f;
            playerTransform.position=originalPosition;
            playerHealth.ResetToMaximum();
            if(map!=null)map.CreateNewRun();
            EnterMapRoom();
            T13Audio.Music(true);
        }

        private void OpenSkills(bool combat)
        {
            CombatProjectile.ClearAll();
            combatReward=combat;
            offers=skills.Offer();
            phase=Phase.Reward;
            SetGameplayEnabled(false);
            Time.timeScale=0f;
        }

        private void SelectSkill(int id)
        {
            if(phase!=Phase.Reward || offers==null)return;
            if(id>=0 && System.Array.IndexOf(offers,id)<0)return;
            if(id<0 && offers.Length!=0)return;
            if(id>=0)skills.Choose(id);
            T13Audio.Cue("Select");
            offers=null;
            if(!combatReward)map.CompleteTechChoice();
            combatReward=false;
            phase=Phase.RoomClear;
            map.UnlockExits();
            Time.timeScale=1f;
            SetGameplayEnabled(true);
        }

        private void EnterMapRoom()
        {
            if (map == null) return;
            Time.timeScale = 1f;
            map.EnterCurrentRoom(playerTransform);
            playerTransform.GetComponent<R04PawnMotion>()?.PlaySpawn();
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
            eventOpen = false;
            Time.timeScale = 1f;
            SetGameplayEnabled(true);
        }

        private void Update()
        {
            if (!initialized) return;
            if (phase == Phase.RoomClear)
            {
                if(C03Interact.Pressed() && map!=null && map.TryPickup(playerTransform)){T13Audio.Cue("Pickup");SaveProgress();return;}
                if (map != null && map.TryWalkThroughDoor(playerTransform))
                {
                    CombatProjectile.ClearAll();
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

            if(!eventOpen && C03Interact.Pressed() && map!=null && map.TryPickup(playerTransform)){T13Audio.Cue("Pickup");SaveProgress();return;}
            if(map != null && map.HasRoomChoice && !eventOpen &&
                map.NearTerminal(playerTransform) && C03Interact.Pressed())
            {
                if(map.IsTechRoom) OpenSkills(false);
                else {eventOpen=true;SetGameplayEnabled(false);Time.timeScale=0f;}
                return;
            }
            if(eventOpen) return;
            if (map != null && map.IsCurrentRoomComplete)
            {
                if (map.IsBossRoom)
                    FinishMission(true);
                else if(map.IsCombatRoom) OpenSkills(true);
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
            CombatProjectile.ClearAll();
            phase = Phase.Result;
            T13Audio.StopMusic();
            T13Audio.Cue(succeeded?"Success":"Failed");
            victory = succeeded;
            completedRuns++;
            if (victory) victories++;
            else defeats++;

            // Only a successful run adds the chosen item to the office
            // collection; a failed run loses the item.
            // Physical collectibles are handled separately in S03.
            if (stockMarket != null) stockMarket.ApplyMissionResult(victory);
            if (presidentialFavor != null)
                presidentialFavor.ApplyMissionResult(victory, stockMarket);
            if (newsSystem != null)
                newsSystem.ResolveForRun(completedRuns, stockMarket, presidentialFavor);

            SaveProgress();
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

            if (isBuy) {if(stockMarket.Buy(quantity))SaveProgress();}
            else if(stockMarket.Sell(quantity))SaveProgress();
        }

        private GUISkin battleSkin;
        private void OnGUI()
        {
            if(!initialized || phase==Phase.Office)return;
            GUISkin previous=GUI.skin;
            if(battleSkin==null)battleSkin=T13BattleStyle.Make(previous);
            GUI.skin=battleSkin;
            try { DrawBattleUI(); } finally { GUI.skin=previous; }
        }
        private void DrawBattleUI()
        {
            if (!initialized || phase == Phase.Office) return;

            if((phase==Phase.Battle&&!eventOpen)||phase==Phase.RoomClear)
            {
                string prompt=map!=null?map.PickupPrompt(playerTransform):null;
                if(prompt!=null)GUI.Box(new Rect(Screen.width*.5f-150,Screen.height-90,300,40),prompt);
            }
            float width = Mathf.Min(640f, Screen.width - 24f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(12f, (Screen.height - 520f) * 0.5f);

            if (phase == Phase.Reward)
            {
                GUI.Box(new Rect(x,y,width,300f),"TECHNOLOGY UPGRADE");
                if(offers!=null)
                {
                    for(int i=0;i<offers.Length;i++)
                    {
                        int id=offers[i];
                        if(GUI.Button(new Rect(x+20,y+40+i*73,width-40,64),skills.Description(id)))SelectSkill(id);
                    }
                    if(offers.Length==0 && GUI.Button(new Rect(x+20,y+50,width-40,60),"ALL MAXED - CONTINUE"))SelectSkill(-1);
                }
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
                T13BattleStyle.Bar(new Rect(190,65,140,12),playerHealth!=null?playerHealth.CurrentHealth/playerHealth.maxHealth:0);
                GUI.Label(new Rect(22f, 82f, 310f, 22f), "Enemies left: " + count);
                GUI.Label(new Rect(22f, 104f, 310f, 22f),
                    "Skills: " + skills.Summary);
                GUI.Label(new Rect(22f, 126f, 310f, 22f),
                    "WASD / Left-click or J");

                if(map != null && map.HasRoomChoice && !eventOpen)
                    GUI.Label(new Rect(x,y+80,width,35),map.NearTerminal(playerTransform)?"E - INTERACT":"Approach central terminal");
                if (map != null && eventOpen)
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
                T13BattleStyle.Stripe(new Rect(x+12,y+25,width-24,3),victory?new Color(.3f,.8f,.65f):new Color(.9f,.35f,.3f));
                GUI.Label(new Rect(x + 20f, y + 40f, width - 40f, 26f),
                    victory ? "Enemies cleared. Report to the President."
                            : "Mission failed. The President is displeased.");
                GUI.Label(new Rect(x + 20f, y + 73f, width - 40f, 24f),
                    "Skills: " + skills.Summary);
                GUI.Label(new Rect(x + 20f, y + 100f, width - 40f, 24f),
                    "Picked up collection items are retained.");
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
            if(battleSkin!=null)Destroy(battleSkin);
        }
    }
}

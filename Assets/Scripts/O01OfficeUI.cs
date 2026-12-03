using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CivilizationExchange
{
    /// <summary>
    /// O01: self-contained runtime uGUI Office shell. No scene YAML edits.
    /// B teammate can later replace these runtime visuals with authored prefabs.
    /// </summary>
    public sealed class O01OfficeUI : MonoBehaviour
    {
        private static readonly Color Background = new Color(.055f,.085f,.115f,1f);
        private static readonly Color Sidebar = new Color(.09f,.14f,.18f,1f);
        private static readonly Color Surface = new Color(.13f,.19f,.23f,1f);
        private static readonly Color TextColor = new Color(0.94f, 0.95f, 0.97f, 1f);
        private static readonly Color Secondary = new Color(0.72f, 0.78f, 0.82f, 1f);
        private static readonly Color Accent = new Color(.24f,.55f,.53f,1f);

        private readonly string[] tabNames =
            { "OVERVIEW", "STOCK MARKET", "NEWS INTELLIGENCE", "TECH COLLECTION", "MISSIONS" };
        private readonly GameObject[] pages = new GameObject[5];
        private Button[] navigation = new Button[5];
        private T06GameFlow flow;
        private T09StockMarket market;
        private T10PresidentialFavor favor;
        private T07CollectibleManager collectibles;
        private T11NewsSystem newsSystem;
        private Text newsHistoryText;
        private Text newsReadStatus;
        private Canvas canvas;
        private Font font;
        private Text overviewText;
        private Text presidentState;
        private Text saveState;
        private bool confirmReset;
        private R06PresidentPortrait portrait;
        private Text marketText;
        private Text feedbackText;
        private Text collectionText;
        private readonly Text[] collectionStates=new Text[6];
        private readonly Image[] collectionCards=new Image[6];
        private Text newsText;
        private Text missionText;
        private InputField quantityInput;
        private int selectedTab;

        public void Initialize(T06GameFlow gameFlow, T09StockMarket stock,
            T10PresidentialFavor president, T07CollectibleManager items,
            T11NewsSystem news)
        {
            flow = gameFlow;
            market = stock;
            favor = president;
            collectibles = items;
            newsSystem = news;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureEventSystem();
            BuildUI();
            ShowPage(0);
        }

        private void EnsureEventSystem()
        {
            EventSystem existing = FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                if (existing.GetComponent<BaseInputModule>() == null)
                    existing.gameObject.AddComponent<InputSystemUIInputModule>();
                return;
            }

            GameObject system = new GameObject("O01 UI EventSystem");
            system.AddComponent<EventSystem>();
            system.AddComponent<InputSystemUIInputModule>();
        }

        private static RectTransform Rect(GameObject go, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        private static GameObject Panel(string name, Transform parent,
            Vector2 min, Vector2 max, Vector2 omin, Vector2 omax, Color fill)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = omin;
            rt.offsetMax = omax;
            go.GetComponent<Image>().color = fill;
            return go;
        }

        private Text Label(string name, Transform parent, string message,
            int size, Color color, Vector2 min, Vector2 max,
            Vector2 omin, Vector2 omax, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = omin;
            rect.offsetMax = omax;
            Text text = go.GetComponent<Text>();
            text.font = font;
            text.text = message;
            text.color = color;
            text.fontSize = size;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private Button MakeButton(string name, Transform parent,
            string title, Vector2 min, Vector2 max, Vector2 omin,
            Vector2 omax, Action callback, Color color)
        {
            GameObject root = Panel(name, parent, min, max, omin, omax, color);
            Button btn = root.AddComponent<Button>();
            btn.targetGraphic = root.GetComponent<Image>();
            ColorBlock colors = btn.colors;
            colors.normalColor = color;
            colors.highlightedColor = Accent;
            colors.pressedColor = new Color(0.21f, 0.45f, 0.41f, 1f);
            colors.selectedColor = color;
            btn.colors = colors;
            Label("Label", root.transform, title, 20, TextColor,
                Vector2.zero, Vector2.one, new Vector2(8, 4),
                new Vector2(-8, -4), TextAnchor.MiddleCenter);
            btn.onClick.AddListener(() => callback());
            return btn;
        }

        private void BuildUI()
        {
            GameObject canvasGo = new GameObject("O01 OfficeCanvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            GameObject background = Panel("Background", canvasGo.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Background);
            GameObject sidebar = Panel("Navigation", background.transform,
                new Vector2(0, 0), new Vector2(0, 1),
                Vector2.zero, new Vector2(285, 0), Sidebar);
            Label("ProjectTitle", sidebar.transform, "CIVILIZATION\nEXCHANGE",
                26, TextColor, new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(24, -115), new Vector2(-16, -28));
            Label("SidebarSubtitle", sidebar.transform, "PRESIDENTIAL OFFICE",
                15, Secondary, new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(24, -154), new Vector2(-16, -122));
            for (int i = 0; i < pages.Length; i++)
            {
                int tab = i;
                navigation[i] = MakeButton("Nav" + i, sidebar.transform, tabNames[i],
                    new Vector2(0, 1), new Vector2(1, 1),
                    new Vector2(20, -237 - i * 73),
                    new Vector2(-20, -181 - i * 73),
                    () => ShowPage(tab), Surface);
            }

            GameObject body = Panel("Content", background.transform,
                Vector2.zero, Vector2.one, new Vector2(310, 30),
                new Vector2(-32, -30), Background);
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i] = Panel("Page_" + tabNames[i], body.transform,
                    Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Background);
                Label("PageTitle", pages[i].transform, tabNames[i], 33,
                    TextColor, new Vector2(0, 1), new Vector2(1, 1),
                    new Vector2(28, -82), new Vector2(-28, -26));
            }
            BuildOverview();
            BuildMarket();
            BuildNews();
            BuildCollection();
            BuildMissions();
        }

        private GameObject ContentCard(GameObject page, string title)
        {
            GameObject card = Panel("ContentCard", page.transform,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(28, 65), new Vector2(-28, -115), Surface);
            Panel("AccentRule",card.transform,new Vector2(0,1),new Vector2(1,1),new Vector2(24,-72),new Vector2(-24,-69),Accent);
            Label("CardHeading", card.transform, title, 23, TextColor,
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(24, -66), new Vector2(-24, -20));
            return card;
        }

        private void BuildOverview()
        {
            GameObject card = ContentCard(pages[0], "OFFICE STATUS");
            overviewText = Label("OverviewData", card.transform, "", 24, TextColor,
                Vector2.zero, Vector2.one,
                new Vector2(28, 25), new Vector2(-360, -90));
            var panel=Panel("PresidentPortrait",card.transform,new Vector2(1,0),new Vector2(1,1),new Vector2(-330,55),new Vector2(-24,-86),Sidebar);
            var imageGo=new GameObject("President view",typeof(RectTransform),typeof(RawImage));
            imageGo.transform.SetParent(panel.transform,false);
            var rt=imageGo.GetComponent<RectTransform>();rt.anchorMin=new Vector2(0,.18f);rt.anchorMax=Vector2.one;rt.offsetMin=new Vector2(12,8);rt.offsetMax=new Vector2(-12,-8);
            portrait=gameObject.AddComponent<R06PresidentPortrait>();portrait.Initialize(imageGo.GetComponent<RawImage>());
            presidentState=Label("PresidentState",panel.transform,"",20,TextColor,Vector2.zero,new Vector2(1,.18f),Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter);
            saveState=Label("SaveStatus",pages[0].transform,"",16,Secondary,new Vector2(0,0),new Vector2(1,0),new Vector2(28,9),new Vector2(-550,53));
            MakeButton("ResetSave",pages[0].transform,"RESET SAVE",new Vector2(1,0),new Vector2(1,0),new Vector2(-510,7),new Vector2(-280,57),()=>{
                if(!confirmReset){confirmReset=true;return;}confirmReset=false;flow.ResetProgress();RefreshData();
            },new Color(.45f,.24f,.24f));
            MakeButton("GoMission", pages[0].transform, "VIEW MISSION",
                new Vector2(1, 0), new Vector2(1, 0),
                new Vector2(-265, 7), new Vector2(-28, 57),
                () => ShowPage(4), Accent);
        }

        private void BuildMarket()
        {
            GameObject card = ContentCard(pages[1], "FICTIONAL MARKET / AETHER DYNAMICS");
            marketText = Label("MarketData", card.transform, "", 23, TextColor,
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(30, -260), new Vector2(-30, -88));

            Label("QuantityLabel", card.transform, "QUANTITY", 19, Secondary,
                new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(32, 218), new Vector2(180, 262));
            GameObject inputBox = Panel("QuantityInput", card.transform,
                new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(180, 212), new Vector2(350, 262), Color.white);
            quantityInput = inputBox.AddComponent<InputField>();
            quantityInput.contentType = InputField.ContentType.IntegerNumber;
            quantityInput.characterLimit = 6;
            Text inputText = Label("InputText", inputBox.transform, "1",
                23, Color.black, Vector2.zero, Vector2.one,
                new Vector2(12, 4), new Vector2(-12, -4),
                TextAnchor.MiddleLeft);
            quantityInput.textComponent = inputText;
            quantityInput.text = "1";
            Text placeholder = Label("Placeholder", inputBox.transform, "SHARES",
                19, Color.gray, Vector2.zero, Vector2.one,
                new Vector2(12, 4), new Vector2(-12, -4),
                TextAnchor.MiddleLeft);
            quantityInput.placeholder = placeholder;

            MakeButton("Buy", card.transform, "BUY",
                new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(370, 212), new Vector2(490, 262),
                () => Trade(true), Accent);
            MakeButton("Sell", card.transform, "SELL",
                new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(505, 212), new Vector2(625, 262),
                () => Trade(false), new Color(0.42f, 0.49f, 0.57f, 1f));
            feedbackText = Label("TradeFeedback", card.transform, "", 18,
                Secondary, new Vector2(0, 0), new Vector2(1, 0),
                new Vector2(30, 125), new Vector2(-30, 203));
        }

        private void BuildNews()
        {
            GameObject card = ContentCard(pages[2], "NEWS / FICTIONAL INDUSTRY");
            newsReadStatus = Label("NewsStatus", card.transform, "", 18,
                Accent, new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(30, -108), new Vector2(-30, -75));
            newsText = Label("LatestBulletin", card.transform, "", 21,
                TextColor, new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(30, -295), new Vector2(-30, -113));
            Label("HistoryTitle", card.transform, "RECENT BULLETINS", 20,
                Secondary, new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(30, -338), new Vector2(-30, -299));
            newsHistoryText = Label("History", card.transform, "", 17,
                TextColor, Vector2.zero, Vector2.one,
                new Vector2(30, 95), new Vector2(-30, -341));
            MakeButton("ReadButton", card.transform, "MARK AS READ",
                new Vector2(1, 0), new Vector2(1, 0),
                new Vector2(-240, 18), new Vector2(-30, 76),
                () => { if (newsSystem != null) newsSystem.MarkRead(); flow.SaveProgress(); RefreshData(); },
                Accent);
        }

        private void BuildCollection()
        {
            GameObject card = ContentCard(pages[3], "TECH COLLECTION");
            collectionText=Label("CollectionData",card.transform,"",22,TextColor,new Vector2(0,1),new Vector2(1,1),new Vector2(30,-105),new Vector2(-30,-70));
            for(int i=0;i<6;i++)
            {
                int col=i%3,row=i/3;
                var tile=Panel("Collection_"+i,card.transform,new Vector2(col/3f,.08f+(1-row)*.36f),new Vector2((col+1)/3f,.08f+(2-row)*.36f),new Vector2(16,8),new Vector2(-16,-8),Sidebar);
                collectionCards[i]=tile.GetComponent<Image>();
                Label("Name",tile.transform,T07CollectibleManager.ItemNames[i],28,TextColor,new Vector2(0,.4f),Vector2.one,Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter);
                collectionStates[i]=Label("State",tile.transform,"LOCKED",20,Secondary,Vector2.zero,new Vector2(1,.4f),Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter);
            }
        }

        private void BuildMissions()
        {
            GameObject card = ContentCard(pages[4], "MISSION DISPATCH");
            missionText = Label("MissionDescription", card.transform,
                "AI SECTOR OPERATION\n\n3 random normal rooms + 1 final Boss.\n" +
                "Acquire skills inside combat and technology rooms.\n" +
                "Victory: stock +10%, presidential favor +15.\n" +
                "Failure: stock -10%, presidential favor -15.",
                23, TextColor, new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(30, -300), new Vector2(-30, -90));
            MakeButton("StartMission", card.transform, "START MISSION",
                new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(30, 45), new Vector2(330, 110),
                () => flow.StartMissionFromOffice(), Accent);
        }

        private void Trade(bool buying)
        {
            if (flow == null || !flow.IsOffice || market == null) return;
            int amount;
            if (!int.TryParse(quantityInput.text, out amount) || amount <= 0)
                market.ReportInvalidQuantity();
            else if (buying) {if(market.Buy(amount))flow.SaveProgress();}
            else if(market.Sell(amount))flow.SaveProgress();
            RefreshData();
        }

        public void OpenNewsOnReturn()
        {
            if (pages[2] != null) ShowPage(2);
        }

        private void ShowPage(int index)
        {
            confirmReset=false;
            selectedTab = index;
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].SetActive(i == index);
                navigation[i].GetComponent<Image>().color =
                    i == index ? Accent : Surface;
            }
            RefreshData();
        }

        private void RefreshData()
        {
            if (market == null || favor == null || collectibles == null) return;
            if(saveState!=null)saveState.text=confirmReset?"Click RESET SAVE again to confirm.":flow.SaveStatus;
            if(presidentState!=null)presidentState.text="PRESIDENT / "+(favor.Favor>=75?"PLEASED":favor.Favor<=24?"DISPLEASED":"NEUTRAL");
            overviewText.text =
                "VIRTUAL ASSETS: $" + market.NetWorthText + "\n\n" +
                "PRESIDENT FAVOR: " + favor.Favor + "/100  -  " + favor.CurrentStatus +
                "\n\nMISSIONS: " + flow.CompletedRuns +
                "   WINS: " + flow.Victories + "   LOSSES: " + flow.Defeats +
                "\n\nTECH COLLECTION: " + collectibles.CollectionSummary +
                "\n\nLATEST POLICY: " + favor.LastPolicyMessage;

            marketText.text =
                market.CompanyName + "  (FICTIONAL)\n\n" +
                "SHARE PRICE: $" + market.PriceText + "\n" +
                "AVAILABLE CASH: $" + market.CashText + "\n" +
                "OWNED SHARES: " + market.Shares + "\n" +
                "TOTAL ASSETS: $" + market.NetWorthText;
            feedbackText.text = market.LastMessage;
            collectionText.text="COLLECTED "+collectibles.Count+"/6";
            for(int i=0;i<6;i++)
            {
                bool unlocked=collectibles.IsCollected(i);
                collectionCards[i].color=unlocked?new Color(.18f,.35f,.38f):Sidebar;
                collectionStates[i].text=unlocked?"COLLECTED":"LOCKED";
                collectionStates[i].color=unlocked?new Color(.55f,.9f,.75f):Secondary;
            }
            if (newsSystem != null && newsSystem.HasNews)
            {
                T11NewsSystem.NewsRecord latest = newsSystem.Latest;
                newsReadStatus.text = newsSystem.HasUnreadNews ?
                    "NEW BULLETIN" : "ALL NEWS READ";
                newsText.text = "RUN #" + latest.Run + " / " + latest.Category + "\\n" +
                    latest.Title + "\\n" + latest.Body + "\\n" +
                    latest.Effect + "\\n" +
                    "STOCK: $" + latest.PriceBefore.ToString("N2") +
                    " -> $" + latest.PriceAfter.ToString("N2");
                System.Text.StringBuilder archive = new System.Text.StringBuilder();
                int visible = Mathf.Min(7, newsSystem.History.Count);
                for (int i = 0; i < visible; i++)
                {
                    T11NewsSystem.NewsRecord item = newsSystem.History[i];
                    archive.Append("#").Append(item.Run).Append(" / ")
                        .Append(item.Category).Append(" / ")
                        .Append(item.Title).Append(" / ")
                        .Append(item.Effect).Append("\\n");
                }
                newsHistoryText.text = archive.ToString();
            }
            else
            {
                newsReadStatus.text = "NO BULLETINS YET";
                newsText.text = "Complete a mission to generate the first fictional news story.";
                newsHistoryText.text = "History will appear after your first mission.";
            }
        }

        private void Update()
        {
            if (canvas == null || flow == null) return;
            bool show = flow.IsOffice;
            if (canvas.gameObject.activeSelf != show)
            {
                canvas.gameObject.SetActive(show);
                if (show) ShowPage(selectedTab);
            }
            if(portrait!=null)portrait.SetVisible(show && selectedTab==0);
            if (show) RefreshData();
        }

        private void OnDestroy()
        {
            if (canvas != null) Destroy(canvas.gameObject);
        }
    }
}

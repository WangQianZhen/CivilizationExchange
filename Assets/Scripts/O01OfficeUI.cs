using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CivilizationExchange
{
    public sealed class O01OfficeUI : MonoBehaviour
    {
        private T06GameFlow flow;
        private T09StockMarket market;
        private T10PresidentialFavor favor;
        private T07CollectibleManager collectibles;
        private T11NewsSystem news;
        private Canvas canvas;
        private R06PresidentPortrait portrait;
        private GameObject layout;
        private readonly Dictionary<string,Transform> nodes=new Dictionary<string,Transform>();
        private readonly GameObject[] pages=new GameObject[5];
        private readonly Button[] nav=new Button[5];
        private readonly Button[] items=new Button[6];
        private InputField quantity;
        private CEMarketChart chart;
        private int selectedTab, selectedItem;
        public bool PanelOpen {get;private set;}
        public void OpenOfficePanel(int index){PanelOpen=true;canvas.gameObject.SetActive(true);ShowPage(index);}
        public void CloseOfficePanel(){PanelOpen=false;if(canvas!=null)canvas.gameObject.SetActive(false);if(portrait!=null)portrait.SetVisible(false);}
        private bool confirmReset;
        private float nextRefresh;
        private CanvasGroup transition;
        private float fadeStarted;
        public void Initialize(T06GameFlow gameFlow,T09StockMarket stock,T10PresidentialFavor president,T07CollectibleManager collection,T11NewsSystem newsSystem)
        {
            flow=gameFlow;market=stock;favor=president;collectibles=collection;news=newsSystem;
            EnsureEventSystem();
            var g=new GameObject("CE OfficeCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            g.transform.SetParent(transform,false);canvas=g.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
            var scaler=g.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var prefab=Resources.Load<GameObject>("CE_UI/Office/OfficeLayout");
            layout=prefab!=null?Instantiate(prefab,g.transform,false):CEOfficeLayout.Build();
            layout.transform.SetParent(g.transform,false);
            Index();
            if(!Valid())
            {
                layout.SetActive(false);Destroy(layout);layout=CEOfficeLayout.Build();layout.transform.SetParent(g.transform,false);Index();
                Debug.LogWarning("[CE UI] Incomplete OfficeLayout prefab; using generated fallback.");
            }
            for(int i=0;i<5;i++){int k=i;pages[i]=nodes["Page"+i].gameObject;nav[i]=Get<Button>("Nav"+i);nav[i].onClick.AddListener(()=>ShowPage(k));}
            for(int i=0;i<6;i++){int k=i;items[i]=Get<Button>("Item"+i);items[i].onClick.AddListener(()=>{selectedItem=k;RefreshData();});}
            quantity=Get<InputField>("Quantity");chart=Get<CEMarketChart>("PriceChart");
            quantity.onValueChanged.AddListener(_=>RefreshOrder());
            Bind("Buy",()=>Trade(true));Bind("Sell",()=>Trade(false));
            Bind("ReadButton",()=>{news.MarkRead();flow.SaveProgress();RefreshData();});
            Bind("ResetSave",()=>{if(!confirmReset){confirmReset=true;RefreshData();return;}confirmReset=false;flow.ResetProgress();RefreshData();});
            Bind("GoMission",()=>ShowPage(4));Bind("StartMission",()=>flow.StartMissionFromOffice());
            portrait=gameObject.AddComponent<R06PresidentPortrait>();portrait.Initialize(Get<RawImage>("PresidentView"));
            ShowPage(0);CloseOfficePanel();
        }
        private void Index(){nodes.Clear();foreach(var t in layout.GetComponentsInChildren<Transform>(true))if(!nodes.ContainsKey(t.name))nodes.Add(t.name,t);}
        private T Get<T>(string n) where T:Component=>nodes.TryGetValue(n,out var t)?t.GetComponent<T>():null;
        private bool Valid()
        {
            for(int i=0;i<5;i++)if(!nodes.ContainsKey("Page"+i)||Get<Button>("Nav"+i)==null)return false;
            for(int i=0;i<6;i++)if(Get<Button>("Item"+i)==null||Get<Text>("ItemState"+i)==null||Get<Text>("ItemIcon"+i)==null)return false;
            foreach(string n in new[]{"Buy","Sell","ReadButton","ResetSave","GoMission","StartMission"})if(Get<Button>(n)==null)return false;
            foreach(string n in new[]{"AssetsValue","CashShares","PresidentState","OverviewReport","OverviewNews","SaveStatus","Price","MarketData","OrderValue","Feedback","NewsStatus","NewsHeadline","NewsBody","NewsEffect","NewsHistory","CollectionCount","ItemDetail"})if(Get<Text>(n)==null)return false;
            return Get<InputField>("Quantity")!=null&&Get<RawImage>("PresidentView")!=null&&Get<CEMarketChart>("PriceChart")!=null&&Get<Image>("FavorFill")!=null;
        }
        private void Bind(string n,Action a)=>Get<Button>(n).onClick.AddListener(()=>a());
        private void Put(string n,string value){var t=Get<Text>(n);if(t!=null&&t.text!=value)t.text=value;}
        private void EnsureEventSystem()
        {
            var existing=FindFirstObjectByType<EventSystem>();
            if(existing!=null){if(existing.GetComponent<BaseInputModule>()==null)existing.gameObject.AddComponent<InputSystemUIInputModule>();return;}
            new GameObject("CE UI EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
        }
        public void OpenNewsOnReturn(){if(layout!=null)ShowPage(2);}
        private void ShowPage(int index)
        {
            confirmReset=false;selectedTab=index;
            for(int i=0;i<5;i++){pages[i].SetActive(i==index);var c=i==index?CEUITheme.Hex("37594F"):CEUITheme.Ink;CEUITheme.ButtonStyle(nav[i],c);nav[i].image.color=c;}
            transition=pages[index].GetComponent<CanvasGroup>();if(transition==null)transition=pages[index].AddComponent<CanvasGroup>();fadeStarted=Time.unscaledTime;transition.alpha=0;
            RefreshData();
        }
        private void Trade(bool buying)
        {
            if(!flow.IsOffice)return;
            if(!int.TryParse(quantity.text,out int count)||count<=0)market.ReportInvalidQuantity();
            else if(buying?market.Buy(count):market.Sell(count))flow.SaveProgress();
            RefreshData();
        }
        private void RefreshOrder()
        {
            if(quantity==null||market==null)return;
            Put("OrderValue",int.TryParse(quantity.text,out int q)&&q>0?"ORDER VALUE\n$"+(market.SharePrice*q).ToString("N2"):"ENTER A VALID QUANTITY");
        }
        private void RefreshData()
        {
            if(market==null||favor==null||collectibles==null||layout==null)return;
            Put("AssetsValue","$"+market.NetWorthText);
            Put("CashShares","CASH $"+market.CashText+"   /   SHARES "+market.Shares);
            Put("PresidentState",favor.Favor+"/100  /  "+(favor.Favor>=75?"PLEASED":favor.Favor<=24?"DISPLEASED":"NEUTRAL"));
            Get<Image>("FavorFill").fillAmount=Mathf.Clamp01(favor.Favor/100f);
            Put("OverviewReport","MISSIONS "+flow.CompletedRuns+"   /   WINS "+flow.Victories+"   /   LOSSES "+flow.Defeats+"\nHARDWARE RECOVERED "+collectibles.Count+"/6\n"+favor.LastPolicyMessage);
            Put("OverviewNews",news.HasNews?news.Latest.Title:"NO BULLETINS — AWAITING FIELD REPORT");
            Put("SaveStatus",confirmReset?"CLICK RESET SAVE AGAIN TO CONFIRM":flow.SaveStatus);
            Put("Price","$"+market.PriceText);
            Put("MarketData","CASH $"+market.CashText+"    /    SHARES "+market.Shares+"\nTOTAL ASSETS $"+market.NetWorthText);
            Put("Feedback",market.LastMessage);RefreshOrder();chart.SetPrices(news,market.SharePrice);
            Put("CollectionCount","RECOVERED HARDWARE  /  "+collectibles.Count+" OF 6");
            for(int i=0;i<6;i++)
            {
                bool unlocked=collectibles.IsCollected(i);Put("ItemState"+i,unlocked?"COLLECTED":"LOCKED");
                Get<Text>("ItemIcon"+i).color=unlocked?CEUITheme.Paper:CEUITheme.Edge;
                Get<Text>("ItemState"+i).color=unlocked?CEUITheme.Green:CEUITheme.Paper;
                var c=i==selectedItem?CEUITheme.Hex("37594F"):CEUITheme.Steel;CEUITheme.ButtonStyle(items[i],c);items[i].image.color=c;
            }
            string[] details={"Central processing hardware.","Parallel computation hardware.","Volatile memory module.","Solid-state data storage.","Specialized AI accelerator.","Enterprise computation unit."};
            Put("ItemDetail","CE-00"+(selectedItem+1)+" / "+T07CollectibleManager.ItemNames[selectedItem]+"\n"+(collectibles.IsCollected(selectedItem)?details[selectedItem]:"ARCHIVE ACCESS RESTRICTED — recover this item in a mission."));
            if(news.HasNews)
            {
                var n=news.Latest;Put("NewsStatus","ISSUE "+n.Run+" / "+n.Category+" / "+(news.HasUnreadNews?"BREAKING":"ARCHIVED"));
                Put("NewsHeadline",n.Title);Put("NewsBody",n.Body);Put("NewsEffect",n.Effect+"\nSTOCK $"+n.PriceBefore.ToString("N2")+" -> $"+n.PriceAfter.ToString("N2"));
                var sb=new System.Text.StringBuilder();for(int i=0;i<Mathf.Min(7,news.History.Count);i++){var row=news.History[i];sb.Append("#").Append(row.Run).Append(" / ").Append(row.Category).Append("\n").Append(row.Title).Append("\n\n");}Put("NewsHistory",sb.ToString());
            }
            else{Put("NewsStatus","NO BULLETINS");Put("NewsHeadline","AWAITING INTELLIGENCE");Put("NewsBody","Complete a mission to generate the first bulletin.");Put("NewsEffect","");Put("NewsHistory","No archived reports.");}
        }
        private void Update()
        {
            if(canvas==null||flow==null)return;bool show=flow.IsOffice&&PanelOpen;
            if(canvas.gameObject.activeSelf!=show){canvas.gameObject.SetActive(show);if(show)ShowPage(selectedTab);}
            if(portrait!=null)portrait.SetVisible(show&&selectedTab==0);
            if(!show)return;
            if(transition!=null)transition.alpha=Mathf.Clamp01((Time.unscaledTime-fadeStarted)/.2f);
            if(Time.unscaledTime>=nextRefresh){nextRefresh=Time.unscaledTime+.2f;RefreshData();}
        }
        private void OnDestroy(){if(canvas!=null)Destroy(canvas.gameObject);}
    }
}

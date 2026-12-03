using UnityEngine;
using UnityEngine.UI;
namespace CivilizationExchange
{
    // The same layout builds editable assets in the editor and a runtime fallback.
    public static class CEOfficeLayout
    {
        static Vector2 V(float x,float y)=>new Vector2(x,y);
        static GameObject P(Transform t,string n,float x,float y,float w,float h,Color c)
        {
            return CEUITheme.Panel(t,n,V(x,y),V(x+w,y+h),V(3,3),V(-3,-3),c);
        }
        static Text T(Transform t,string n,string text,int size,float x,float y,float w,float h,Color c,string role="Body")
        {
            return CEUITheme.Text(t,n,text,size,c,V(x,y),V(x+w,y+h),V(8,4),V(-8,-4),role);
        }
        static Button B(Transform t,string n,string text,float x,float y,float w,float h,Color c)
        {
            var g=P(t,n,x,y,w,h,c);var btn=g.AddComponent<Button>();btn.targetGraphic=g.GetComponent<Image>();CEUITheme.ButtonStyle(btn,c);
            var label=T(g.transform,"Caption",text,24,0,0,1,1,CEUITheme.Ivory,"Display");label.alignment=TextAnchor.MiddleCenter;return btn;
        }
        static GameObject Card(Transform t,string n,string heading,float x,float y,float w,float h,Color? color=null)
        {
            var g=P(t,n,x,y,w,h,color??CEUITheme.Steel);CEUITheme.Frame(g,CEUITheme.Edge);
            T(g.transform,"Heading",heading,20,.02f,.84f,.96f,.14f,color.HasValue?CEUITheme.Ink:CEUITheme.Paper,"Display");return g;
        }
        public static GameObject Build()
        {
            var root=new GameObject("CE Office Layout",typeof(RectTransform));CEUITheme.Place(root.GetComponent<RectTransform>(),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            P(root.transform,"Background",0,0,1,1,CEUITheme.Ink).GetComponent<Image>().raycastTarget=false;
            var head=P(root.transform,"Header",.012f,.89f,.976f,.098f,CEUITheme.Steel);
            T(head.transform,"Seal","[ CE ]  FEDERAL MARKET AUTHORITY",23,.01f,.60f,.65f,.35f,CEUITheme.Paper,"Display");
            T(head.transform,"Brand","CIVILIZATION EXCHANGE",40,.01f,.03f,.75f,.57f,CEUITheme.Ivory,"Display");
            T(head.transform,"Clearance","AUTHORIZED PERSONNEL ONLY",18,.75f,.22f,.24f,.5f,CEUITheme.Amber,"Data");
            var nav=P(root.transform,"Navigation",.012f,.055f,.175f,.83f,CEUITheme.Steel);
            T(nav.transform,"NavTitle","DIRECTORATE / 04",20,.03f,.88f,.94f,.1f,CEUITheme.Paper,"Data");
            string[] names={"OVERVIEW","MARKET","INTELLIGENCE","ARCHIVE","OPERATIONS"};
            for(int i=0;i<5;i++)B(nav.transform,"Nav"+i,"0"+(i+1)+"  "+names[i],.03f,.75f-i*.13f,.94f,.105f,CEUITheme.Ink);
            T(nav.transform,"NavFooter","STATE PROPERTY\nDO NOT DISTRIBUTE",19,.04f,.035f,.92f,.12f,CEUITheme.Paper,"Data");
            var body=P(root.transform,"Content",.194f,.055f,.794f,.83f,CEUITheme.Ink);
            for(int i=0;i<5;i++)
            {
                var page=P(body.transform,"Page"+i,0,0,1,1,CEUITheme.Ink);
                T(page.transform,"PageTitle",names[i],40,.01f,.90f,.98f,.10f,CEUITheme.Ivory,"Display");
                if(i==0)Overview(page.transform);else if(i==1)Market(page.transform);else if(i==2)News(page.transform);else if(i==3)Archive(page.transform);else Operations(page.transform);
            }
            T(root.transform,"Status","CE / ADMINISTRATION OS    |    SIMULATED ECONOMY    |    SYSTEM ONLINE",17,.015f,.005f,.97f,.043f,CEUITheme.Green,"Data");
            return root;
        }
        static void Overview(Transform t)
        {
            var assets=Card(t,"Assets","01 / FEDERAL ACCOUNT",.01f,.59f,.56f,.29f);
            T(assets.transform,"AssetsValue","$10,000.00",52,.02f,.34f,.96f,.47f,CEUITheme.Ivory,"Data");
            T(assets.transform,"CashShares","",24,.02f,.04f,.96f,.28f,CEUITheme.Green,"Data");
            var pres=Card(t,"President","02 / PRESIDENTIAL APPROVAL",.58f,.30f,.41f,.58f);
            var view=new GameObject("PresidentView",typeof(RectTransform),typeof(RawImage));view.transform.SetParent(pres.transform,false);CEUITheme.Place(view.GetComponent<RectTransform>(),V(.20f,.26f),V(.80f,.83f),Vector2.zero,Vector2.zero);
            T(pres.transform,"PresidentState","NEUTRAL",24,.03f,.13f,.94f,.12f,CEUITheme.Ivory,"Display");
            var gauge=P(pres.transform,"Gauge",.04f,.055f,.92f,.06f,CEUITheme.Ink);var fill=P(gauge.transform,"FavorFill",0,0,1,1,CEUITheme.Paper).GetComponent<Image>();fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;
            var report=Card(t,"Report","03 / FIELD REPORT",.01f,.30f,.56f,.28f);
            T(report.transform,"OverviewReport","",23,.02f,.04f,.96f,.76f,CEUITheme.Ivory);
            var news=Card(t,"Latest","THE CIVILIZATION TIMES",.01f,.09f,.98f,.20f,CEUITheme.Paper);
            T(news.transform,"OverviewNews","",28,.02f,.03f,.96f,.77f,CEUITheme.Ink,"Display");
            B(t,"ResetSave","RESET SAVE",.01f,.005f,.24f,.075f,CEUITheme.Red);T(t,"SaveStatus","",17,.26f,.005f,.40f,.075f,CEUITheme.Paper);
            B(t,"GoMission","VIEW OPERATIONS",.67f,.005f,.32f,.075f,CEUITheme.Hex("37594F"));
        }
        static void Market(Transform t)
        {
            var chart=Card(t,"ChartPanel","ADX / AETHER DYNAMICS — SIMULATED EQUITY",.01f,.38f,.98f,.50f);
            T(chart.transform,"Price","",43,.02f,.63f,.96f,.19f,CEUITheme.Ivory,"Data");
            var g=new GameObject("PriceChart",typeof(RectTransform),typeof(CEMarketChart));g.transform.SetParent(chart.transform,false);CEUITheme.Place(g.GetComponent<RectTransform>(),V(.035f,.16f),V(.965f,.62f),Vector2.zero,Vector2.zero);g.GetComponent<CEMarketChart>().raycastTarget=false;
            T(chart.transform,"ChartNote","COMPLETED MISSION CLOSING PRICES / OLDEST TO NEWEST",16,.02f,.02f,.96f,.12f,CEUITheme.Paper,"Data");
            var orders=Card(t,"Orders","ORDER TERMINAL",.01f,.01f,.98f,.36f);
            T(orders.transform,"MarketData","",24,.02f,.46f,.96f,.35f,CEUITheme.Ivory,"Data");
            var input=P(orders.transform,"Quantity",.02f,.20f,.19f,.23f,CEUITheme.Paper);var field=input.AddComponent<InputField>();field.contentType=InputField.ContentType.IntegerNumber;field.characterLimit=6;field.textComponent=T(input.transform,"InputText","1",25,0,0,1,1,CEUITheme.Ink,"Data");field.text="1";field.targetGraphic=input.GetComponent<Image>();
            B(orders.transform,"Buy","BUY",.23f,.20f,.19f,.23f,CEUITheme.Hex("37594F"));B(orders.transform,"Sell","SELL",.44f,.20f,.19f,.23f,CEUITheme.Red);
            T(orders.transform,"OrderValue","",19,.65f,.20f,.33f,.23f,CEUITheme.Paper,"Data");
            T(orders.transform,"Feedback","",18,.02f,.015f,.96f,.17f,CEUITheme.Green);
        }
        static void News(Transform t)
        {
            var paper=Card(t,"Newspaper","THE CIVILIZATION TIMES",.01f,.23f,.63f,.65f,CEUITheme.Paper);
            T(paper.transform,"NewsStatus","",20,.02f,.73f,.96f,.10f,CEUITheme.Red,"Data");
            T(paper.transform,"NewsHeadline","",38,.02f,.46f,.96f,.25f,CEUITheme.Ink,"Display");
            T(paper.transform,"NewsBody","",25,.02f,.20f,.96f,.25f,CEUITheme.Ink);
            T(paper.transform,"NewsEffect","",21,.02f,.025f,.96f,.17f,CEUITheme.Ink,"Data");
            var hist=Card(t,"Bulletins","INTELLIGENCE ARCHIVE",.65f,.23f,.34f,.65f);
            T(hist.transform,"NewsHistory","",19,.02f,.025f,.96f,.80f,CEUITheme.Ivory);
            B(t,"ReadButton","MARK AS READ",.65f,.12f,.34f,.09f,CEUITheme.Hex("37594F"));
        }
        static void Archive(Transform t)
        {
            T(t,"CollectionCount","0 / 6",25,.01f,.82f,.98f,.07f,CEUITheme.Green,"Data");
            string[] names={"CPU","GPU","RAM","SSD","AI CHIP","SERVER"};
            for(int i=0;i<6;i++)
            {
                float x=.01f+(i%3)*.33f,y=.32f+(1-i/3)*.24f;
                var btn=B(t,"Item"+i,"",x,y,.32f,.23f,CEUITheme.Steel);
                var tile=btn.transform;T(tile,"ItemIcon"+i,new[]{"[ CPU ]","[ GPU ]","[ |||| ]","[ SSD ]","[ AI ]","[ ::: ]"}[i],38,.04f,.43f,.92f,.52f,CEUITheme.Paper,"Data");
                T(tile,"ItemName",names[i],24,.04f,.19f,.92f,.25f,CEUITheme.Ivory,"Display");
                T(tile,"ItemState"+i,"LOCKED",17,.04f,.01f,.92f,.18f,CEUITheme.Paper,"Data");
            }
            var detail=Card(t,"Detail","RECOVERED HARDWARE / FILE RECORD",.01f,.01f,.98f,.30f);
            T(detail.transform,"ItemDetail","",26,.02f,.04f,.96f,.76f,CEUITheme.Ivory);
        }
        static void Operations(Transform t)
        {
            var doc=Card(t,"Dossier","DOCUMENT CE-004 / CLASSIFIED",.01f,.26f,.98f,.62f,CEUITheme.Paper);
            T(doc.transform,"OperationTitle","AI SECTOR OPERATION",48,.02f,.62f,.96f,.20f,CEUITheme.Ink,"Display");
            T(doc.transform,"Brief","Complete three randomized rooms and the final challenge. Recover hardware and report to the administration.",27,.02f,.35f,.96f,.23f,CEUITheme.Ink);
            for(int i=0;i<4;i++){var card=P(doc.transform,"Route"+i,.02f+i*.24f,.07f,.23f,.23f,i==3?CEUITheme.Red:CEUITheme.Edge);var text=T(card.transform,"RouteLabel",i==3?"FINAL":"ROOM 0"+(i+1),24,0,0,1,1,CEUITheme.Ivory,"Display");text.alignment=TextAnchor.MiddleCenter;}
            T(t,"Settlement","SUCCESS: STOCK +10% / FAVOR +15\nFAILURE: STOCK -10% / FAVOR -15\nBase settlement before news and policy effects.",24,.01f,.02f,.64f,.22f,CEUITheme.Ivory);
            B(t,"StartMission","AUTHORIZE MISSION",.66f,.04f,.33f,.14f,CEUITheme.Red);
        }
    }
}

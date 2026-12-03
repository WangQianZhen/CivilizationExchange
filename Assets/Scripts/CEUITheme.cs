using UnityEngine;
using UnityEngine.UI;
namespace CivilizationExchange
{
    public static class CEUITheme
    {
        public static readonly Color Ink=Hex("101619"), Steel=Hex("263238"), Edge=Hex("46565E"), Ivory=Hex("E0D9C6"), Paper=Hex("C7B995"), Green=Hex("75BFA0"), Red=Hex("B7473F"), Amber=Hex("D6A653");
        public static Color Hex(string value){ColorUtility.TryParseHtmlString("#"+value,out var c);return c;}
        public static Font FontFor(string role)
        {
            var f=Resources.Load<Font>("CE_UI/Fonts/"+role);
            return f!=null?f:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        public static GameObject Panel(Transform parent,string name,Vector2 min,Vector2 max,Vector2 low,Vector2 high,Color color)
        {
            var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);
            Place(g.GetComponent<RectTransform>(),min,max,low,high);g.GetComponent<Image>().color=color;return g;
        }
        public static void Place(RectTransform t,Vector2 min,Vector2 max,Vector2 low,Vector2 high)
        {t.anchorMin=min;t.anchorMax=max;t.offsetMin=low;t.offsetMax=high;}
        public static Text Text(Transform parent,string name,string value,int size,Color color,Vector2 min,Vector2 max,Vector2 low,Vector2 high,string role="Body")
        {
            var g=new GameObject(name,typeof(RectTransform),typeof(Text));g.transform.SetParent(parent,false);Place(g.GetComponent<RectTransform>(),min,max,low,high);
            var t=g.GetComponent<Text>();t.font=FontFor(role);t.fontSize=size;t.color=color;t.text=value;t.raycastTarget=false;
            t.fontStyle=role=="Display"?FontStyle.Bold:FontStyle.Normal;return t;
        }
        public static void Frame(GameObject g,Color color)
        {
            var outline=g.AddComponent<Outline>();outline.effectColor=color;outline.effectDistance=new Vector2(1,-1);
        }
        public static void ButtonStyle(Button button,Color color)
        {
            var c=button.colors;c.normalColor=color;c.highlightedColor=Color.Lerp(color,Ivory,.22f);c.pressedColor=Color.Lerp(color,Ink,.35f);c.selectedColor=color;c.fadeDuration=.12f;button.colors=c;
        }
    }
}

using UnityEngine;
namespace CivilizationExchange
{
    public static class T13BattleStyle
    {
        public static GUISkin Make(GUISkin original)
        {
            var s=Object.Instantiate(original);
            s.box.fontSize=17;s.box.fontStyle=FontStyle.Bold;s.box.normal.textColor=new Color(.68f,.9f,.92f);
            s.label.fontSize=15;s.label.normal.textColor=new Color(.91f,.95f,.96f);
            s.button.fontSize=16;s.button.wordWrap=true;
            s.button.normal.textColor=new Color(.75f,.93f,.94f);
            s.button.hover.textColor=Color.white;s.button.active.textColor=Color.white;
            return s;
        }
        public static void Stripe(Rect rect,Color color)
        {Color old=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;}
        public static void Bar(Rect rect,float fraction)
        {Stripe(rect,new Color(.12f,.19f,.23f));rect.width*=Mathf.Clamp01(fraction);Stripe(rect,new Color(.35f,.8f,.65f));}
    }
}

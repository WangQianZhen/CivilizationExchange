using UnityEngine;
namespace CivilizationExchange
{
    public static class OF3DLayout
    {
        static Material Mat(string hex){var m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard"));ColorUtility.TryParseHtmlString("#"+hex,out var c);m.color=c;return m;}
        static GameObject Box(Transform p,string n,Vector3 pos,Vector3 size,Material m,bool solid=true)
        {var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=m;g.GetComponent<Collider>().enabled=solid;return g;}
        static Transform Node(Transform p,string n,Vector3 pos){var g=new GameObject(n);g.transform.SetParent(p,false);g.transform.localPosition=pos;return g.transform;}
        static void Sign(Transform p,string text,Vector3 pos,Color color)
        {var t=Node(p,"Sign",pos);t.localRotation=Quaternion.identity;var label=t.gameObject.AddComponent<TextMesh>();label.text=text;label.fontSize=64;label.characterSize=.095f;label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;label.color=color;}
        public static GameObject Build()
        {
            var g=new GameObject("OF3D Presidential Office");var p=g.transform;
            var floor=Mat("263238");var wall=Mat("182127");var wood=Mat("514039");var gold=Mat("B69B63");var red=Mat("773B36");var teal=Mat("397A72");var paper=Mat("C7B995");var black=Mat("101619");var blue=Mat("203D62");
            Box(p,"Floor",new Vector3(0,-.25f,0),new Vector3(26,.5f,26),floor);
            Box(p,"North wall",new Vector3(0,2.6f,12.8f),new Vector3(26,5.2f,.4f),wall);
            Box(p,"South low wall",new Vector3(0,.45f,-12.8f),new Vector3(26,.9f,.4f),wall);
            foreach(int side in new[]{-1,1})Box(p,"Side low wall",new Vector3(side*12.8f,.65f,0),new Vector3(.4f,1.3f,26),wall);
            for(int i=-12;i<=12;i+=2){Box(p,"Floor seam",new Vector3(i,.006f,0),new Vector3(.025f,.012f,25),wall,false);Box(p,"Floor seam",new Vector3(0,.006f,i),new Vector3(25,.012f,.025f),wall,false);}
            Box(p,"Central carpet",new Vector3(0,.025f,-2),new Vector3(4,.045f,21),red,false);
            foreach(int s in new[]{-1,1})Box(p,"Carpet gold edge",new Vector3(s*1.88f,.055f,-2),new Vector3(.07f,.025f,21),gold,false);
            Box(p,"President desk",new Vector3(0,.75f,8),new Vector3(6,1.5f,1.7f),wood);
            Box(p,"Desk gold lip",new Vector3(0,1.54f,8),new Vector3(6.15f,.10f,1.85f),gold,false);
            Box(p,"Back wall panel",new Vector3(0,2.7f,12.48f),new Vector3(10,4.8f,.14f),wood,false);
            foreach(int s in new[]{-1,1})
            {
                float x=s*3.1f;Box(p,"Flag pole",new Vector3(x-s*1.1f,3,12.1f),new Vector3(.09f,3.8f,.09f),gold,false);
                Box(p,s<0?"National flag":"Administration flag",new Vector3(x,3.25f,12.06f),new Vector3(2.1f,2.7f,.09f),s<0?blue:red,false);
                Box(p,"Flag fringe",new Vector3(x,1.93f,11.98f),new Vector3(2.1f,.12f,.1f),gold,false);
                var emblem=Box(p,"Flag diamond",new Vector3(x,3.35f,11.98f),new Vector3(.63f,.63f,.08f),gold,false);emblem.transform.localRotation=Quaternion.Euler(0,0,45);
                Box(p,"Flag pedestal",new Vector3(x,2.84f,11.98f),new Vector3(.90f,.13f,.08f),gold,false);
                Box(p,"Flag stem",new Vector3(x,3.03f,11.98f),new Vector3(.23f,.35f,.08f),gold,false);
                Box(p,"Gold pilaster",new Vector3(s*5,2.6f,12.3f),new Vector3(.12f,4.6f,.14f),gold,false);
            }
            Sign(p,"FEDERAL MARKET AUTHORITY",new Vector3(0,4.6f,12.05f),new Color(.9f,.78f,.52f));
            Node(p,"PresidentAnchor",new Vector3(0,0,10));
            Node(p,"Station0",new Vector3(0,0,6.1f));Sign(p,"01 PRESIDENT",new Vector3(0,1.8f,7.0f),Color.white);
            for(int i=1;i<=2;i++)
            {
                float x=i==1?-8:8;var c=i==1?teal:paper;
                Box(p,"Terminal desk",new Vector3(x,.65f,7.8f),new Vector3(5,1.3f,2.4f),wood);
                for(int j=-1;j<=1;j++){Box(p,"Monitor",new Vector3(x+j*1.45f,1.9f,8.4f),new Vector3(1.35f,1.15f,.22f),black,false);Box(p,"Display",new Vector3(x+j*1.45f,1.9f,8.26f),new Vector3(1.2f,.9f,.04f),c,false);}
                Node(p,"Station"+i,new Vector3(x,0,5.6f));Sign(p,i==1?"02 MARKET":"03 INTELLIGENCE",new Vector3(x,2.7f,8.1f),Color.white);
            }
            for(int i=0;i<6;i++){float x=-10+(i%2)*2.5f,z=-7+(i/2)*2.8f;Box(p,"Archive plinth "+i,new Vector3(x,.65f,z),new Vector3(2.1f,1.3f,2.2f),black);Box(p,"Archive top "+i,new Vector3(x,1.32f,z),new Vector3(2.12f,.08f,2.22f),teal,false);Node(p,"Display"+i,new Vector3(x,1.65f,z));}
            Node(p,"Station3",new Vector3(-5.8f,0,-4.2f));Sign(p,"04 ARCHIVE",new Vector3(-8.75f,2.6f,-.6f),Color.white);
            Box(p,"Dispatch console",new Vector3(8,.9f,-4.5f),new Vector3(5,1.8f,4),wood);
            Box(p,"Dispatch screen",new Vector3(8,2.1f,-3.7f),new Vector3(4,1.25f,.22f),red,false);
            Node(p,"Station4",new Vector3(5,0,-4.5f));Sign(p,"05 OPERATIONS",new Vector3(8,3,-3.9f),Color.white);
            Node(p,"Spawn",new Vector3(0,0,-10));
            for(int i=0;i<5;i++)
            {
                var station=p.Find("Station"+i);
                var marker=Box(p,"Interaction marker "+i,station.localPosition+new Vector3(0,.035f,0),new Vector3(1.3f,.04f,1.3f),i==4?red:i==2?paper:teal,false);
                marker.transform.localRotation=Quaternion.Euler(0,45,0);
            }
            foreach(float x in new[]{-7f,7f,0f}){var l=Node(p,"Office light",new Vector3(x,5,4)).gameObject.AddComponent<Light>();l.type=LightType.Point;l.range=16;l.intensity=5;l.color=new Color(1,.85f,.66f);}
            return g;
        }
    }
}

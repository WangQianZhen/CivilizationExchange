using UnityEngine;
namespace CivilizationExchange
{
    public sealed class S03TechPickup:MonoBehaviour
    {
        public int Item{get;private set;}
        private Transform art;
        private Vector3 origin;
        private Material board,metal,gold;
        public bool Near(Transform actor){if(actor==null)return false;Vector3 d=actor.position-transform.position;d.y=0;return d.sqrMagnitude<=4f;}
        public static S03TechPickup Create(Transform room,Vector3 pos,int item)
        {
            var g=new GameObject("S03 "+T07CollectibleManager.ItemNames[item]);g.transform.SetParent(room,true);g.transform.position=pos;
            var p=g.AddComponent<S03TechPickup>();p.Item=item;p.Build();return p;
        }
        private Material Mat(Color c){var s=Shader.Find("Universal Render Pipeline/Lit");if(s==null)s=Shader.Find("Standard");var m=new Material(s);m.color=c;return m;}
        private void Piece(Vector3 pos,Vector3 scale,Material mat)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.transform.SetParent(art,false);g.transform.localPosition=pos;g.transform.localScale=scale;
            var col=g.GetComponent<Collider>();col.enabled=false;Destroy(col);g.GetComponent<Renderer>().sharedMaterial=mat;
        }
        private void Build()
        {
            board=Mat(new Color(.16f,.46f,.36f));metal=Mat(new Color(.38f,.42f,.48f));gold=Mat(new Color(.9f,.65f,.22f));
            art=new GameObject("Paper hardware").transform;art.SetParent(transform,false);origin=art.localPosition;
            float w=Item==1?1.35f:Item==2?1.45f:Item==3?1.1f:.95f;
            float d=Item==2?.38f:Item==1?.65f:.8f;
            if(Item==5){Piece(new Vector3(0,.3f,0),new Vector3(.75f,1.2f,.65f),metal);for(int i=0;i<4;i++)Piece(new Vector3(0,-.1f+i*.25f,.34f),new Vector3(.55f,.09f,.05f),gold);}
            else
            {
                Piece(Vector3.zero,new Vector3(w,.12f,d),gold);
                Piece(new Vector3(0,.08f,0),new Vector3(w*.95f,.08f,d*.95f),board);
                int chips=Item==2?4:Item==1?2:1;
                for(int i=0;i<chips;i++)Piece(new Vector3((i-(chips-1)*.5f)*w/chips,.16f,0),new Vector3(w/chips*.7f,.1f,d*.65f),metal);
                for(int i=0;i<6;i++)Piece(new Vector3(-w*.42f+i*w*.168f,.12f,-d*.44f),new Vector3(.06f,.05f,.13f),gold);
            }
            var ring=new GameObject("Gold ring");ring.transform.SetParent(transform,false);ring.transform.localPosition=Vector3.down*.85f;
            var line=ring.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=40;line.startWidth=line.endWidth=.045f;line.sharedMaterial=gold;
            for(int i=0;i<40;i++){float a=i*Mathf.PI*2/40;line.SetPosition(i,new Vector3(Mathf.Cos(a)*.8f,0,Mathf.Sin(a)*.8f));}
        }
        private void Update(){if(art==null)return;art.localPosition=origin+Vector3.up*(.15f*Mathf.Sin(Time.time*3));art.Rotate(0,65f*Time.deltaTime,0);}
        private void OnDestroy(){if(board!=null)Destroy(board);if(metal!=null)Destroy(metal);if(gold!=null)Destroy(gold);}
    }
}

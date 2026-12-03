using UnityEngine;
namespace CivilizationExchange
{
    public sealed class B01EnergyFx : MonoBehaviour
    {
        private Material material;
        private LineRenderer line;
        private float remaining, duration;
        private Color tint;
        private bool expanding;
        private static B01EnergyFx Create(Vector3 pos,Color color,int count,float width)
        {
            var g=new GameObject("Energy visual");g.transform.position=pos;
            var f=g.AddComponent<B01EnergyFx>();f.line=g.AddComponent<LineRenderer>();
            f.line.useWorldSpace=false;f.line.positionCount=count;f.line.startWidth=f.line.endWidth=width;
            Shader shader=Shader.Find("Sprites/Default");
            if(shader!=null){f.material=new Material(shader);f.line.sharedMaterial=f.material;}
            f.tint=color;f.line.startColor=f.line.endColor=color;return f;
        }
        public static void Sweep(Vector3 pos,Vector3 direction,float radius,Color color)
        {
            var f=Create(pos+Vector3.up*.15f,color,31,.25f);
            f.transform.rotation=Quaternion.LookRotation(direction.sqrMagnitude>.001f?direction:Vector3.forward);
            for(int i=0;i<31;i++){float a=Mathf.Lerp(-75,75,i/30f)*Mathf.Deg2Rad;f.line.SetPosition(i,new Vector3(Mathf.Sin(a)*radius,0,Mathf.Cos(a)*radius));}
            f.line.widthCurve=new AnimationCurve(new Keyframe(0,.02f),new Keyframe(.5f,1),new Keyframe(1,.02f));
            f.remaining=f.duration=.25f;
            T13Audio.Cue("Sweep");
        }
        public static void Pulse(Vector3 pos,float radius,Color color)
        {
            var f=Create(pos,color,41,.15f);
            for(int i=0;i<41;i++){float a=i*Mathf.PI*2/40;f.line.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius));}
            f.expanding=true;f.transform.localScale=Vector3.one*.55f;
            f.remaining=f.duration=.35f;
            T13Audio.Cue("Pulse");
        }
        public static GameObject Chip(Transform parent)
        {
            var f=Create(parent.position,Color.cyan,5,.12f);
            f.transform.SetParent(parent,false);
            for(int i=0;i<5;i++){float a=i*Mathf.PI/2;f.line.SetPosition(i,new Vector3(Mathf.Cos(a)*.25f,0,Mathf.Sin(a)*.25f));}
            return f.gameObject;
        }
        private void Update(){if(duration<=0)return;remaining-=Time.unscaledDeltaTime;if(remaining<=0){Destroy(gameObject);return;}if(expanding)transform.localScale=Vector3.one*Mathf.Lerp(.55f,1f,1f-remaining/duration);Color c=tint;c.a*=remaining/duration;line.startColor=line.endColor=c;}
        private void OnDestroy(){if(material!=null)Destroy(material);}
    }
}

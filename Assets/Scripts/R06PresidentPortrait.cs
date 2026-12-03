using UnityEngine;
using UnityEngine.UI;
namespace CivilizationExchange
{
    public sealed class R06PresidentPortrait:MonoBehaviour
    {
        private GameObject stage;
        private Camera cam;
        private RenderTexture target;
        private Transform pawn,hair;
        private Vector3 baseScale;
        private Quaternion hairRotation;
        private readonly System.Collections.Generic.List<Transform> eyes=new System.Collections.Generic.List<Transform>();
        private readonly System.Collections.Generic.List<Vector3> eyeScales=new System.Collections.Generic.List<Vector3>();
        public void Initialize(RawImage image)
        {
            var prefab=Resources.Load<GameObject>("R03Pawns/PresidentPawn");
#if UNITY_EDITOR
            if(prefab==null)
            {
                foreach(string id in UnityEditor.AssetDatabase.FindAssets("PresidentPawn t:Prefab",new[]{"Assets/Art/R02Pawns"}))
                {
                    string path=UnityEditor.AssetDatabase.GUIDToAssetPath(id);
                    if(System.IO.Path.GetFileNameWithoutExtension(path)!="PresidentPawn")continue;
                    prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prefab!=null)break;
                }
            }
#endif
            if(prefab==null){Debug.LogWarning("[R06] PresidentPawn missing; run R02 generator.");return;}
            stage=new GameObject("R06 isolated portrait stage");stage.transform.position=new Vector3(0,-1000,0);
            pawn=Instantiate(prefab,stage.transform,false).transform;baseScale=pawn.localScale;
            foreach(var c in pawn.GetComponentsInChildren<Collider>(true))c.enabled=false;
            foreach(var t in pawn.GetComponentsInChildren<Transform>(true))
            {
                if(t.name.StartsWith("RoundEye")||t.name.StartsWith("Pupil")){eyes.Add(t);eyeScales.Add(t.localScale);}
                if(t.name=="MessyGoldenHair"){hair=t;hairRotation=t.localRotation;}
            }
            var cameraGo=new GameObject("Portrait camera");cameraGo.transform.SetParent(stage.transform,false);cameraGo.transform.localPosition=new Vector3(0,1.45f,6);cameraGo.transform.localRotation=Quaternion.Euler(0,180,0);
            cam=cameraGo.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=1.85f;cam.nearClipPlane=.1f;cam.farClipPlane=12;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.10f,.14f,.19f);
            target=new RenderTexture(384,512,24);target.Create();cam.targetTexture=target;image.texture=target;image.raycastTarget=false;
            var lightGo=new GameObject("Portrait light");lightGo.transform.SetParent(stage.transform,false);lightGo.transform.localPosition=new Vector3(0,3,3);var light=lightGo.AddComponent<Light>();light.type=LightType.Point;light.range=10;light.intensity=8;
        }
        public void SetVisible(bool visible){if(stage!=null&&stage.activeSelf!=visible)stage.SetActive(visible);}
        private void Update()
        {
            if(pawn==null||!stage.activeSelf)return;float t=Time.unscaledTime;
            pawn.localScale=Vector3.Scale(baseScale,new Vector3(1,1+.035f*Mathf.Sin(t*2),1));
            pawn.localRotation=Quaternion.Euler(0,0,2f*Mathf.Sin(t*2));
            float p=t%3.1f;float blink=p<.14f?Mathf.Max(.08f,Mathf.Abs(p/.07f-1)):1;
            for(int i=0;i<eyes.Count;i++){Vector3 s=eyeScales[i];s.y*=blink;eyes[i].localScale=s;}
            if(hair!=null)hair.localRotation=hairRotation*Quaternion.Euler(0,0,4*Mathf.Sin(t*4));
        }
        private void OnDestroy(){if(cam!=null)cam.targetTexture=null;if(target!=null){target.Release();Destroy(target);}if(stage!=null)Destroy(stage);}
    }
}

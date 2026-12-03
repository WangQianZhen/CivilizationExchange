using UnityEngine;
using UnityEngine.InputSystem;
namespace CivilizationExchange
{
 public sealed class OF3DOffice:MonoBehaviour
 {
  private GameObject room;
  private TopDownPlayerController player;
  private O01OfficeUI ui;
  private T07CollectibleManager collection;
  private T06GameFlow flow;
  private Transform[] stations=new Transform[5];
  private GameObject[] displays=new GameObject[6];
  private bool previousAim;
  private bool active;
  private int nearest=-1;
  private float height;
  private Vector3 origin;
  public bool IsActive=>active;
  public void Initialize(T06GameFlow f,TopDownPlayerController p,O01OfficeUI u,T07CollectibleManager c)
  {flow=f;player=p;ui=u;collection=c;previousAim=p.aimTowardMouse;var cc=p.GetComponent<CharacterController>();height=cc.height*.5f-cc.center.y+.05f;}
  public void Enter()
  {
   if(room==null)
   {
    var prefab=Resources.Load<GameObject>("OF3D/Office");
    room=prefab!=null?Instantiate(prefab):OF3DLayout.Build();
    bool valid=room.transform.Find("Spawn")!=null&&room.transform.Find("PresidentAnchor")!=null;
    for(int i=0;i<5;i++)valid&=room.transform.Find("Station"+i)!=null;
    for(int i=0;i<6;i++)valid&=room.transform.Find("Display"+i)!=null;
    if(!valid){room.SetActive(false);Destroy(room);room=OF3DLayout.Build();}
    origin=new Vector3(0,0,150);room.transform.position=origin;
    for(int i=0;i<5;i++)stations[i]=room.transform.Find("Station"+i);
    var anchor=room.transform.Find("PresidentAnchor");
    var npc=Resources.Load<GameObject>("R03Pawns/PresidentPawn");
#if UNITY_EDITOR
    if(npc==null)foreach(var id in UnityEditor.AssetDatabase.FindAssets("PresidentPawn t:Prefab",new[]{"Assets/Art/R02Pawns"}))
    {var path=UnityEditor.AssetDatabase.GUIDToAssetPath(id);if(System.IO.Path.GetFileNameWithoutExtension(path)=="PresidentPawn"){npc=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);if(npc!=null)break;}}
#endif
    if(npc!=null)
    {
     var model=Instantiate(npc,anchor,false);model.transform.localRotation=Quaternion.Euler(0,180,0);
     foreach(var col in model.GetComponentsInChildren<Collider>(true))col.enabled=false;
     var motion=model.AddComponent<OF3DPresidentIdle>();motion.Initialize();
    }
    else
    {
     var model=GameObject.CreatePrimitive(PrimitiveType.Capsule);model.name="President placeholder";model.transform.SetParent(anchor,false);model.transform.localPosition=Vector3.up;model.GetComponent<Collider>().enabled=false;
    }
   }
   room.SetActive(true);active=true;nearest=-1;ui.CloseOfficePanel();
   player.aimTowardMouse=false;
   var ccPlayer=player.GetComponent<CharacterController>();ccPlayer.enabled=false;player.transform.position=room.transform.Find("Spawn").position+Vector3.up*height;ccPlayer.enabled=true;
   player.GetComponent<CombatHealth>()?.ResetToMaximum();
   player.enabled=true;Time.timeScale=1f;SnapCamera();RefreshDisplays();
  }
  public void Leave()
  {
   active=false;nearest=-1;ui.CloseOfficePanel();if(room!=null)room.SetActive(false);player.aimTowardMouse=previousAim;
  }
  private void SnapCamera()
  {
   var follow=FindFirstObjectByType<TopDownCameraFollow>();if(follow==null)return;
   follow.transform.position=player.transform.position+follow.offset;
   if(follow.lookAtTarget)follow.transform.rotation=Quaternion.LookRotation(player.transform.position-follow.transform.position,Vector3.up);
  }
  private void RefreshDisplays()
  {
   for(int i=0;i<6;i++)
   {
    bool owned=collection.IsCollected(i);
    if(owned&&displays[i]==null){var anchor=room.transform.Find("Display"+i);displays[i]=S03TechPickup.Create(anchor,anchor.position,i).gameObject;var ring=displays[i].transform.Find("Gold ring");if(ring!=null)ring.gameObject.SetActive(false);}
    if(displays[i]!=null)displays[i].SetActive(owned);
   }
  }
  private void Update()
  {
   if(!active||!flow.IsOffice)return;
   if(ui.PanelOpen)
   {
    player.enabled=false;
    if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame){ui.CloseOfficePanel();Time.timeScale=1;player.enabled=true;RefreshDisplays();}
    return;
   }
   player.enabled=true;Time.timeScale=1;
   nearest=-1;float best=2.6f*2.6f;
   for(int i=0;i<5;i++){var delta=player.transform.position-stations[i].position;delta.y=0;if(delta.sqrMagnitude<best){best=delta.sqrMagnitude;nearest=i;}}
   if(nearest>=0&&C03Interact.Pressed()){ui.OpenOfficePanel(nearest);player.enabled=false;Time.timeScale=0;}
  }
  private void OnGUI()
  {
   if(!active||!flow.IsOffice||ui.PanelOpen)return;
   GUI.Box(new Rect(16,16,280,70),"PRESIDENTIAL OFFICE\nWASD / E - INTERACT");
   if(nearest>=0)GUI.Box(new Rect(Screen.width*.5f-170,Screen.height-80,340,45),"E — "+new[]{"PRESIDENT","MARKET","INTELLIGENCE","ARCHIVE","OPERATIONS"}[nearest]);
  }
  private void OnDestroy(){if(room!=null)Destroy(room);}
 }
 public sealed class OF3DPresidentIdle:MonoBehaviour
 {
  private Vector3 scale;private Transform hair;private Quaternion hairRotation;
  private readonly System.Collections.Generic.List<Transform> eyes=new System.Collections.Generic.List<Transform>();
  private readonly System.Collections.Generic.List<Vector3> eyeScales=new System.Collections.Generic.List<Vector3>();
  public void Initialize(){scale=transform.localScale;foreach(var t in GetComponentsInChildren<Transform>(true)){if(t.name.StartsWith("RoundEye")||t.name.StartsWith("Pupil")){eyes.Add(t);eyeScales.Add(t.localScale);}if(t.name=="MessyGoldenHair"){hair=t;hairRotation=t.localRotation;}}}
  private void Update(){float t=Time.time;transform.localScale=Vector3.Scale(scale,new Vector3(1,1+.025f*Mathf.Sin(t*2),1));float p=t%3.1f;float blink=p<.14f?Mathf.Max(.08f,Mathf.Abs(p/.07f-1)):1;for(int i=0;i<eyes.Count;i++){var s=eyeScales[i];s.y*=blink;eyes[i].localScale=s;}if(hair!=null)hair.localRotation=hairRotation*Quaternion.Euler(0,0,4*Mathf.Sin(t*4));}
 }
}

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CivilizationExchange.EditorTools
{
    public static class R02PawnGenerator
    {
        const string Folder = "Assets/Art/R02Pawns";
        static readonly Vector2[] Outline = {
            new Vector2(-.58f,0),new Vector2(.58f,0),new Vector2(.58f,.16f),
            new Vector2(.49f,.25f),new Vector2(.34f,.34f),new Vector2(.23f,.83f),
            new Vector2(.32f,.94f),new Vector2(.32f,1.02f),
            new Vector2(.28f,1.08f),new Vector2(.41f,1.22f),
            new Vector2(.46f,1.40f),new Vector2(.43f,1.58f),new Vector2(.33f,1.73f),
            new Vector2(.18f,1.83f),new Vector2(0,1.86f),
            new Vector2(-.18f,1.83f),new Vector2(-.33f,1.73f),
            new Vector2(-.43f,1.58f),new Vector2(-.46f,1.40f),
            new Vector2(-.41f,1.22f),new Vector2(-.28f,1.08f),
            new Vector2(-.32f,1.02f),new Vector2(-.32f,.94f),
            new Vector2(-.23f,.83f),new Vector2(-.34f,.34f),
            new Vector2(-.49f,.25f),new Vector2(-.58f,.16f)
        };
        [MenuItem("Tools/Civilization Exchange/R02/Generate Paper Pawn Prefabs")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Ensure("Assets/Art"); Ensure(Folder);
            string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/PawnSet.asset");
            // Reserve a distinct folder on every generation: no overwriting edits.
            string name=System.IO.Path.GetFileNameWithoutExtension(path);
            string set=Folder+"/"+name;
            int n=1;
            while(AssetDatabase.IsValidFolder(set)) set=Folder+"/PawnSet_"+n++;
            Ensure(set);
            var shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) { Debug.LogError("[R02] URP/Lit shader missing."); return; }
            var black=Material(set,"BlackPaper",new Color(.09f,.105f,.12f),shader);
            var white=Material(set,"IvoryPaper",new Color(.88f,.86f,.79f),shader);
            var edge=Material(set,"CardboardEdge",new Color(.48f,.32f,.18f),shader);
            var eye=Material(set,"EyeWhite",new Color(.98f,.96f,.87f),shader);
            var ink=Material(set,"Ink",new Color(.035f,.035f,.04f),shader);
            var gold=Material(set,"GoldenPaper",new Color(.91f,.65f,.16f),shader);
            Create(set,"PlayerPawn",false,false,1f,black,edge,eye,ink,gold);
            Create(set,"EnemyPawn",true,false,1f,white,edge,eye,ink,gold);
            Create(set,"BossPawn",true,false,1.7f,white,edge,eye,ink,gold);
            Create(set,"PresidentPawn",false,true,1.35f,black,edge,eye,ink,gold);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Selection.activeObject=AssetDatabase.LoadAssetAtPath<GameObject>(set+"/PlayerPawn.prefab");
            Debug.Log("[R02] Four visual-only paper pawn prefabs created in "+set);
        }
        static void Ensure(string path)
        {
            if(AssetDatabase.IsValidFolder(path))return;
            string parent=System.IO.Path.GetDirectoryName(path).Replace('\\','/');
            AssetDatabase.CreateFolder(parent,System.IO.Path.GetFileName(path));
        }
        static Material Material(string folder,string name,Color color,Shader shader)
        {
            var m=new Material(shader){name=name};
            m.SetColor("_BaseColor",color); m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",.08f);
            AssetDatabase.CreateAsset(m,folder+"/"+name+".mat");return m;
        }
        // Polygon extrusion. Ear clipping supports the concave Pawn silhouette.
        static Mesh Extrude(Vector2[] p,float depth)
        {
            int count=p.Length;var v=new List<Vector3>();var faces=new List<int>();var sides=new List<int>();
            for(int i=0;i<count;i++)v.Add(new Vector3(p[i].x,p[i].y,depth/2));
            for(int i=0;i<count;i++)v.Add(new Vector3(p[i].x,p[i].y,-depth/2));
            var ids=new List<int>();for(int i=0;i<count;i++)ids.Add(i);
            int guard=count*count;
            while(ids.Count>2&&guard-->0)
            {
                bool found=false;
                for(int j=0;j<ids.Count;j++)
                {
                    int a=ids[(j+ids.Count-1)%ids.Count],b=ids[j],c=ids[(j+1)%ids.Count];
                    if(Cross(p[b]-p[a],p[c]-p[a])<=.000001f)continue;
                    bool inside=false;
                    foreach(int k in ids)if(k!=a&&k!=b&&k!=c&&Inside(p[k],p[a],p[b],p[c])){inside=true;break;}
                    if(inside)continue;
                    faces.AddRange(new[]{a,b,c,c+count,b+count,a+count});ids.RemoveAt(j);found=true;break;
                }
                if(!found)throw new System.InvalidOperationException("Invalid paper outline");
            }
            // Independent side vertices produce crisp cut edges.
            for(int i=0;i<count;i++){
                int j=(i+1)%count,k=v.Count;
                v.Add(v[i]);v.Add(v[i+count]);v.Add(v[j+count]);v.Add(v[j]);
                sides.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
            }
            var mesh=new Mesh();mesh.SetVertices(v);mesh.subMeshCount=2;mesh.SetTriangles(faces,0);mesh.SetTriangles(sides,1);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        static bool Inside(Vector2 p,Vector2 a,Vector2 b,Vector2 c)=>Cross(b-a,p-a)>=0&&Cross(c-b,p-b)>=0&&Cross(a-c,p-c)>=0;
        static void Shape(Transform parent,string folder,string name,Vector2[] outline,float depth,Material face,Material edge,Vector3 pos)
        {
            var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=pos;
            var mesh=Extrude(outline,depth);mesh.name=name;
            AssetDatabase.CreateAsset(mesh,folder+"/"+parent.root.name+"_"+name+".asset");
            g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterials=new[]{face,edge};
        }
        static void Eye(Transform p,string name,Vector3 pos,Vector3 scale,Material mat,float angle=0)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=name;Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.transform.localRotation=Quaternion.Euler(0,0,angle);
            g.GetComponent<Renderer>().sharedMaterial=mat;
        }
        static void Create(string folder,string name,bool angry,bool hair,float scale,Material paper,Material edge,Material eye,Material ink,Material gold)
        {
            var root=new GameObject(name);var visual=new GameObject("VisualRoot");visual.transform.SetParent(root.transform,false);visual.transform.localScale=Vector3.one*scale;
            try {
                Shape(visual.transform,folder,"PawnBody",Outline,.18f,paper,edge,Vector3.zero);
                // Eyes are deliberately on both faces for top-down readability.
                foreach(int side in new[]{1,-1})
                foreach(int x in new[]{-1,1})
                {
                    string suffix=(side==1?"Front":"Back")+(x==1?"Right":"Left");
                    var pos=new Vector3(x*.16f,1.47f,side*.103f);
                    if(angry)Eye(visual.transform,"AngryEye"+suffix,pos,new Vector3(.25f,.075f,.035f),ink,-x*-32f);
                    else{
                        Eye(visual.transform,"RoundEye"+suffix,pos,new Vector3(.24f,.29f,.035f),eye);
                        Eye(visual.transform,"Pupil"+suffix,pos+new Vector3(.015f,0,side*.025f),new Vector3(.105f,.14f,.025f),ink);
                    }
                }
                if(hair){
                    Vector2[] tuft={new Vector2(-.48f,1.72f),new Vector2(-.12f,1.75f),new Vector2(.17f,1.69f),new Vector2(.49f,1.78f),new Vector2(.35f,1.91f),new Vector2(.45f,2.02f),new Vector2(.06f,1.98f),new Vector2(-.14f,2.08f),new Vector2(-.41f,1.97f),new Vector2(-.55f,1.84f)};
                    Shape(visual.transform,folder,"MessyGoldenHair",tuft,.21f,gold,edge,new Vector3(0,0,.025f));
                }
                PrefabUtility.SaveAsPrefabAsset(root,folder+"/"+name+".prefab");
            } finally {Object.DestroyImmediate(root);}
        }
    }
}
#endif

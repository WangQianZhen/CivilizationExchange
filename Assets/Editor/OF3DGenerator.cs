#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
namespace CivilizationExchange
{
 public static class OF3DGenerator
 {
  [MenuItem("Tools/Civilization Exchange/Office/Generate Editable 3D Office")]
  public static void Generate()
  {
   if(!AssetDatabase.IsValidFolder("Assets/Resources"))AssetDatabase.CreateFolder("Assets","Resources");
   if(!AssetDatabase.IsValidFolder("Assets/Resources/OF3D"))AssetDatabase.CreateFolder("Assets/Resources","OF3D");
   if(!AssetDatabase.IsValidFolder("Assets/Resources/OF3D/Materials"))AssetDatabase.CreateFolder("Assets/Resources/OF3D","Materials");
   var root=OF3DLayout.Build();
   try{
    var seen=new System.Collections.Generic.HashSet<Material>();
    foreach(var renderer in root.GetComponentsInChildren<Renderer>())foreach(var m in renderer.sharedMaterials)
     if(m!=null&&!AssetDatabase.Contains(m)&&seen.Add(m))AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/OF3D/Materials/Office.mat"));
    var path=AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/OF3D/Office.prefab");PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();Debug.Log("[OF3D] Generated "+path);
   }finally{Object.DestroyImmediate(root);}
  }
 }
}
#endif

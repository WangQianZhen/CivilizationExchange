#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
namespace CivilizationExchange.EditorTools
{
    public static class CEUIPrefabGenerator
    {
        [MenuItem("Tools/Civilization Exchange/UI/Generate Office UI Kit")]
        public static void Generate()
        {
            Ensure("Assets/Resources");Ensure("Assets/Resources/CE_UI");Ensure("Assets/Resources/CE_UI/Office");Ensure("Assets/Resources/CE_UI/Common");
            GameObject root=CEOfficeLayout.Build();
            try
            {
                string path=AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/CE_UI/Office/OfficeLayout.prefab");
                PrefabUtility.SaveAsPrefabAsset(root,path);
                foreach(string name in new[]{"Header","Navigation","Content"})
                {
                    var node=root.transform.Find(name);
                    if(node!=null)PrefabUtility.SaveAsPrefabAsset(node.gameObject,AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/CE_UI/Common/"+name+".prefab"));
                }
                var content=root.transform.Find("Content");
                for(int i=0;i<5;i++)
                {
                    var node=content.Find("Page"+i);
                    PrefabUtility.SaveAsPrefabAsset(node.gameObject,AssetDatabase.GenerateUniqueAssetPath("Assets/Resources/CE_UI/Office/Page"+i+".prefab"));
                }
                AssetDatabase.SaveAssets();AssetDatabase.Refresh();Debug.Log("[CE UI] Generated editable kit: "+path+" (original OfficeLayout is the runtime entry).");
            }
            finally{Object.DestroyImmediate(root);}
        }
        static void Ensure(string path){if(AssetDatabase.IsValidFolder(path))return;int cut=path.LastIndexOf('/');Ensure(path.Substring(0,cut));AssetDatabase.CreateFolder(path.Substring(0,cut),path.Substring(cut+1));}
    }
}
#endif

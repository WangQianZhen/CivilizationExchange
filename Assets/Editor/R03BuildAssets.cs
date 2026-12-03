#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CivilizationExchange.EditorTools
{
    public static class R03BuildAssets
    {
        [MenuItem("Tools/Civilization Exchange/R03/Prepare Pawn Build Assets")]
        public static void Prepare()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            const string root = "Assets/Resources/R03Pawns";
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder(root))
                AssetDatabase.CreateFolder("Assets/Resources", "R03Pawns");
            foreach (string name in new[]{"PlayerPawn","EnemyPawn","BossPawn","PresidentPawn"})
            {
                string target = root + "/" + name + ".prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(target) != null) continue;
                string[] ids = AssetDatabase.FindAssets(name+" t:Prefab",new[]{"Assets/Art/R02Pawns"});
                System.Array.Sort(ids,(a,b)=>string.CompareOrdinal(
                    AssetDatabase.GUIDToAssetPath(a),AssetDatabase.GUIDToAssetPath(b)));
                bool copied = false;
                foreach (string id in ids)
                {
                    string src = AssetDatabase.GUIDToAssetPath(id);
                    if (System.IO.Path.GetFileNameWithoutExtension(src)!=name) continue;
                    copied = AssetDatabase.CopyAsset(src,target);
                    if(copied) break;
                }
                if(!copied) Debug.LogWarning("[R03] Generate R02 first: "+name);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[R03] Build preparation finished. Check Resources/R03Pawns for all four prefabs.");
        }
    }
}
#endif

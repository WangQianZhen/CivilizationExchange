#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CivilizationExchange.EditorTools
{
    /// <summary>
    /// C02 creates an editable combat-room prefab and persistent URP assets.
    /// This never modifies a scene file or overwrites an existing prefab.
    /// </summary>
    public static class C05RoomPrefabGenerator
    {
        private const string Root = "Assets/Resources/C05Rooms";
        private const string MaterialRoot = "Assets/Art/C05Materials";

        [MenuItem("Tools/Civilization Exchange/C05/Generate Four Editable Rooms")]
        public static void Generate()
        {
            EnsureFolder("Assets/Resources");
            EnsureFolder(Root);
            EnsureFolder("Assets/Art");
            EnsureFolder(MaterialRoot);

            foreach(string kind in new[]{"Combat","Tech","Event","Boss"})GenerateRoom(kind);
        }
        private static void GenerateRoom(string kind)
        {
            string prefabPath=AssetDatabase.GenerateUniqueAssetPath(Root+"/"+kind+"Room.prefab");
            // If CombatRoom.prefab already exists, create a distinct revision
            // rather than silently overwriting the user's art edits.
            string materialSet = System.IO.Path.GetFileNameWithoutExtension(prefabPath);
            GameObject temporary = null;
            try
            {
                // Fixed seed makes this art-editable layout stable.
                // Regenerating produces a new numbered revision.
                int seed = 20261203;
                temporary = C01ServerRoomBuilder.Build(kind, kind=="Boss"?30f:22f, null, seed);
                temporary.name = materialSet;
                Dictionary<Material, Material> converted =
                    new Dictionary<Material, Material>();

                foreach (Renderer renderer in temporary.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] originals = renderer.sharedMaterials;
                    for (int i = 0; i < originals.Length; i++)
                    {
                        Material old = originals[i];
                        if (old == null || AssetDatabase.Contains(old)) continue;
                        if (!converted.TryGetValue(old, out Material persistent))
                        {
                            persistent = new Material(old);
                            persistent.name = old.name;
                            string assetPath = AssetDatabase.GenerateUniqueAssetPath(
                                MaterialRoot + "/" + materialSet + "_" +
                                CleanName(old.name) + ".mat");
                            AssetDatabase.CreateAsset(persistent, assetPath);
                            converted[old] = persistent;
                        }
                        originals[i] = persistent;
                    }
                    renderer.sharedMaterials = originals;
                }

                PrefabUtility.SaveAsPrefabAsset(temporary, prefabPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                GameObject created = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Selection.activeObject = created;
                EditorGUIUtility.PingObject(created);
                Debug.Log("[C05] Editable combat room created: " + prefabPath +
                    ". Edit in Prefab Mode; new combat-room variants do not replace old files.");
                if (prefabPath != Root + "/" + kind + "Room.prefab")
                    Debug.LogWarning("[C05] This is a numbered revision. T08 auto-loads " +
                        "only the original named room prefab. Assign this revision manually or " +
                        "replace the original intentionally.");
            }
            finally
            {
                if (temporary != null)
                    Object.DestroyImmediate(temporary);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            string folder = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }

        private static string CleanName(string s)
        {
            char[] chars = s.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                if (!char.IsLetterOrDigit(chars[i]) && chars[i] != '-' && chars[i] != '_')
                    chars[i] = '_';
            return new string(chars);
        }
    }
}
#endif

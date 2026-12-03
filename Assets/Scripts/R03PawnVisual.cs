using UnityEngine;

namespace CivilizationExchange
{
    // Replace only the visible model, preserving the original gameplay root.
    public sealed class R03PawnVisual : MonoBehaviour
    {
        private Transform model;
        private Camera viewCamera;

        public static void Attach(GameObject actor, string prefabName)
        {
            if (actor.GetComponent<R03PawnVisual>() != null) return;
            GameObject prefab = Resources.Load<GameObject>("R03Pawns/" + prefabName);
#if UNITY_EDITOR
            // Use the existing R02 art directly in editor Play Mode.
            if (prefab == null)
            {
                string[] ids = UnityEditor.AssetDatabase.FindAssets(
                    prefabName + " t:Prefab", new[] {"Assets/Art/R02Pawns"});
                System.Array.Sort(ids, (a,b) => string.CompareOrdinal(
                    UnityEditor.AssetDatabase.GUIDToAssetPath(a),
                    UnityEditor.AssetDatabase.GUIDToAssetPath(b)));
                foreach (string id in ids)
                {
                    string path = UnityEditor.AssetDatabase.GUIDToAssetPath(id);
                    if (System.IO.Path.GetFileNameWithoutExtension(path) != prefabName) continue;
                    prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab != null) break;
                }
            }
#endif
            if (prefab == null)
            {
                Debug.LogWarning("[R03] Missing " + prefabName +
                    ". Generate R02 prefabs or prepare R03 build assets. Keeping original model.");
                return;
            }

            Renderer[] originals = actor.GetComponentsInChildren<Renderer>(true);
            Collider col = actor.GetComponent<CharacterController>();
            if (col == null) col = actor.GetComponent<Collider>();
            float foot = -1f;
            float height = 2f;
            if (col != null)
            {
                foot = col.bounds.min.y - actor.transform.position.y;
                height = col.bounds.size.y;
            }
            GameObject instance = Instantiate(prefab, actor.transform, false);
            instance.name = "R03 " + prefabName;
            instance.transform.localPosition = new Vector3(0f,
                foot / Mathf.Max(.001f, Mathf.Abs(actor.transform.lossyScale.y)), 0f);
            float scale = height / (1.86f * Mathf.Max(.001f, Mathf.Abs(actor.transform.lossyScale.y)));
            instance.transform.localScale = Vector3.one * scale;
            foreach (Collider child in instance.GetComponentsInChildren<Collider>(true))
                child.enabled = false;
            foreach (Renderer original in originals) original.enabled = false;
            R03PawnVisual visual = actor.AddComponent<R03PawnVisual>();
            visual.model = instance.transform;
            visual.viewCamera = Camera.main;
            visual.LateUpdate();
            Debug.Log("[R03] Attached " + prefabName + " to " + actor.name);
        }

        private void LateUpdate()
        {
            if (model == null) return;
            if (viewCamera == null) viewCamera = Camera.main;
            if (viewCamera == null) return;
            // Keep a readable paper face toward the camera, independently
            // of the gameplay root's existing aiming and chasing rotations.
            Vector3 facing = -viewCamera.transform.forward;
            facing.y = 0f;
            if (facing.sqrMagnitude < .0001f)
            {
                facing = viewCamera.transform.up;
                facing.y = 0f;
            }
            if (facing.sqrMagnitude > .0001f)
                model.rotation = Quaternion.LookRotation(facing, Vector3.up);
        }
    }
}

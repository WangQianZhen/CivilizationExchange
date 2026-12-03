using UnityEngine;

namespace CivilizationExchange
{
    // Replace only the visible model, preserving the original gameplay root.
    public sealed class R03PawnVisual : MonoBehaviour
    {
        private Transform model;
        private Camera viewCamera;
        private R04PawnMotion motion;
        private Material markerMaterial;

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
            // Newly spawned colliders may still report stale world bounds
            // before the next physics sync. Read their local shape instead.
            float foot = -1f;
            float height = 2f;
            if (col is CharacterController controller)
            {
                height = controller.height;
                foot = controller.center.y - height * 0.5f;
            }
            else if (col is CapsuleCollider capsule && capsule.direction == 1)
            {
                height = capsule.height;
                foot = capsule.center.y - height * 0.5f;
            }
            else if (col != null)
            {
                Physics.SyncTransforms();
                float worldScale = Mathf.Max(.001f, Mathf.Abs(actor.transform.lossyScale.y));
                if (col.bounds.size.y > .01f)
                {
                    foot = (col.bounds.min.y - actor.transform.position.y) / worldScale;
                    height = col.bounds.size.y / worldScale;
                }
            }

            GameObject instance = Instantiate(prefab, actor.transform, false);
            instance.name = "R03 " + prefabName;
            instance.transform.localPosition = new Vector3(0f, foot, 0f);
            instance.transform.localScale = Vector3.one * (height / 1.86f);
            instance.SetActive(true);
            foreach (Collider child in instance.GetComponentsInChildren<Collider>(true))
                child.enabled = false;

            // Only remove the original visual after a usable mesh exists.
            bool valid = false;
            foreach (MeshRenderer renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
            {
                MeshFilter filter = renderer.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null ||
                    !renderer.gameObject.activeInHierarchy) continue;
                renderer.enabled = true;
                valid = true;
            }
            if (!valid)
            {
                Destroy(instance);
                Debug.LogWarning("[R03] Invalid pawn mesh; keeping visible capsule: " + actor.name);
                return;
            }

            foreach (Renderer original in originals) original.enabled = false;
            R03PawnVisual visual = actor.AddComponent<R03PawnVisual>();
            visual.model = instance.transform;
            visual.viewCamera = Camera.main;
            visual.motion = actor.AddComponent<R04PawnMotion>();
            visual.motion.Initialize(instance.transform, prefabName == "PlayerPawn");
            visual.LateUpdate();
            // A small ground ring makes white enemies readable even under
            // a dark camera angle or if their paper silhouette is occluded.
            if (prefabName == "EnemyPawn") visual.AddEnemyMarker(foot);
            Debug.Log("[R03] Attached " + prefabName + " to " + actor.name);
        }

        private void AddEnemyMarker(float foot)
        {
            var marker = new GameObject("Enemy visibility ring");
            marker.transform.SetParent(transform, false);
            marker.transform.localPosition = new Vector3(0f, foot + .06f, 0f);
            var ring = marker.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = 32;
            ring.startWidth = ring.endWidth = .055f;
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                var mat = new Material(shader);
                ring.sharedMaterial = mat;
                markerMaterial = mat;
            }
            ring.startColor = ring.endColor = new Color(1f, .55f, .3f);
            for (int i = 0; i < 32; i++)
            {
                float a = i * Mathf.PI * 2f / 32;
                ring.SetPosition(i, new Vector3(Mathf.Cos(a)*.72f,0f,Mathf.Sin(a)*.72f));
            }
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
            {
                Quaternion facingRotation = Quaternion.LookRotation(facing, Vector3.up);
                if (motion != null) motion.RenderPose(facingRotation);
                else model.rotation = facingRotation;
            }
        }

        private void OnDestroy()
        {
            if (markerMaterial != null) Destroy(markerMaterial);
        }
    }
}

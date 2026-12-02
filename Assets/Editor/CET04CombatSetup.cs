#if UNITY_EDITOR
using CivilizationExchange;
using UnityEditor;
using UnityEngine;

namespace CivilizationExchange.EditorTools
{
    /// <summary>
    /// Extends the existing T03 scene without editing the scene file in Git.
    /// Save the scene and commit it locally after checking the result.
    /// </summary>
    public static class CET04CombatSetup
    {
        [MenuItem("Civilization Exchange/Add T04 Combat to Current Scene")]
        public static void AddCombat()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null || player.GetComponent<TopDownPlayerController>() == null)
            {
                EditorUtility.DisplayDialog(
                    "T03 scene required",
                    "Open Battle_T03.unity (or use the Create T03 Test Scene menu) first.",
                    "OK");
                return;
            }

            if (player.GetComponent<PlayerShooter>() == null)
            {
                Undo.AddComponent<PlayerShooter>(player);
            }

            GameObject existing = GameObject.Find("T04 Training Dummy");
            if (existing == null)
            {
                GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Undo.RegisterCreatedObjectUndo(enemy, "Add T04 Training Dummy");
                enemy.name = "T04 Training Dummy";
                enemy.transform.position = new Vector3(4f, 1.05f, 4f);
                CombatHealth health = enemy.AddComponent<CombatHealth>();
                health.maxHealth = 30f;
            }

            EditorUtility.DisplayDialog(
                "T04 ready",
                "PlayerShooter and a 30 HP dummy are ready. Save the scene, press Play, and click to shoot. The dummy disappears after three hits (default damage 10).",
                "OK");
        }
    }
}
#endif

#if UNITY_EDITOR
using CivilizationExchange;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CivilizationExchange.EditorTools
{
    public static class CEQuickStartScene
    {
        [MenuItem("Civilization Exchange/Create T03 Test Scene")]
        public static void CreateT03Scene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            const string folder = "Assets/Scenes";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            const string scenePath = folder + "/Battle_T03.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null &&
                !EditorUtility.DisplayDialog(
                    "Scene already exists",
                    "Battle_T03.unity already exists. Replace it?",
                    "Replace", "Cancel"))
                return;

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "ArenaFloor";
            floor.transform.localScale = new Vector3(2.5f, 1f, 2.5f);

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1.05f, 0f);

            // CharacterController handles collisions; remove primitive collider.
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController characterController =
                player.AddComponent<CharacterController>();
            characterController.center = Vector3.zero;
            characterController.height = 2f;
            characterController.radius = 0.45f;
            player.AddComponent<TopDownPlayerController>();

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 60f;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.position = player.transform.position +
                new Vector3(0f, 13f, -10f);

            TopDownCameraFollow follow =
                cameraObject.AddComponent<TopDownCameraFollow>();
            follow.target = player.transform;
            player.GetComponent<TopDownPlayerController>().worldCamera = camera;

            GameObject lightObject = new GameObject("Directional Light");
            Light sunlight = lightObject.AddComponent<Light>();
            sunlight.type = LightType.Directional;
            sunlight.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.SaveScene(scene, scenePath);
            Selection.activeGameObject = player;
            EditorGUIUtility.PingObject(player);
            Debug.Log("[CivilizationExchange] Created " + scenePath +
                      ". Press Play and use WASD + mouse to test.");
        }
    }
}
#endif


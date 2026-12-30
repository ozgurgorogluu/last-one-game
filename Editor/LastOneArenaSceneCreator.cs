#if UNITY_EDITOR
using System.IO;
using LastOne;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastOne.Editor
{
    public static class LastOneArenaSceneCreator
    {
        private const string SceneFolder = "Assets/LastOne/Scenes";
        private const string ScenePath = SceneFolder + "/LastOneArena.unity";

        [MenuItem("Last One/Create Playable Arena Scene")]
        public static void CreateArenaScene()
        {
            Directory.CreateDirectory(SceneFolder);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var arenaRoot = new GameObject("LAST ONE - Industrial Arena");
            var greybox = arenaRoot.AddComponent<ArenaGreyboxBuilder>();
            var dressing = arenaRoot.AddComponent<CinematicArenaDressing>();
            var obstacles = arenaRoot.AddComponent<CinematicObstacleCourse>();

            // Build in edit mode so the geometry is visible immediately in the saved scene.
            greybox.Build();
            dressing.Build();
            obstacles.Build();

            CreateLighting();
            CreateCamera();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = arenaRoot;
            Debug.Log("LAST ONE arena scene created at " + ScenePath +
                      ". Open it and press Play to test the scene.");
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Arena Key Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Arena Player View Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 38f, -76f);
            cameraObject.transform.rotation = Quaternion.LookRotation(
                new Vector3(0f, 5f, 0f) - cameraObject.transform.position);

            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 55f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 300f;
            camera.clearFlags = CameraClearFlags.Skybox;
            cameraObject.AddComponent<AudioListener>();
        }
    }
}
#endif

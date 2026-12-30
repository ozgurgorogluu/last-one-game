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

        [MenuItem("Last One/Build Arena Scene")]
        public static void BuildArenaScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/LastOne"))
            {
                Debug.LogError("Assets/LastOne folder is missing. Import the Last One scripts first.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(SceneFolder))
                AssetDatabase.CreateFolder("Assets/LastOne", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("LAST ONE - Industrial Arena");

            // These builders create their geometry immediately and save it into the scene.
            root.AddComponent<ArenaGreyboxBuilder>().Build();
            root.AddComponent<CinematicArenaDressing>().Build();
            root.AddComponent<CinematicObstacleCourse>().Build();

            CreateDirectionalLight();
            CreateOverviewCamera();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = root;
            Debug.Log("Arena scene saved: " + ScenePath);
        }

        private static void CreateDirectionalLight()
        {
            GameObject go = new GameObject("Arena Directional Light");
            go.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
        }

        private static void CreateOverviewCamera()
        {
            GameObject go = new GameObject("Arena Overview Camera");
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0f, 43f, -82f);
            go.transform.rotation = Quaternion.LookRotation(
                new Vector3(0f, 3f, 0f) - go.transform.position);
            Camera camera = go.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 300f;
            camera.clearFlags = CameraClearFlags.Skybox;
            go.AddComponent<AudioListener>();
        }
    }
}
#endif

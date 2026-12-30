#if UNITY_EDITOR
using LastOne;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastOne.Editor
{
    /// <summary>
    /// One-click editor setup for the first complete local multiplayer prototype scene.
    /// Run from the Unity menu: Last One > Build Complete Prototype.
    /// </summary>
    public static class LastOneArenaSceneCreator
    {
        private const string ScenePath = "Assets/Scenes/Arena_Prototype.unity";
        private const string PrefabFolder = "Assets/LastOne/Prefabs";
        private const string PlayerPrefabPath = PrefabFolder + "/LastOnePlayer.prefab";

        [MenuItem("Last One/Build Complete Prototype")]
        public static void BuildCompletePrototype()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder("Assets/LastOne");
            EnsureFolder(PrefabFolder);

            GameObject playerPrefab = CreatePlayerPrefab();
            if (playerPrefab == null)
            {
                Debug.LogError("LAST ONE: Player prefab could not be created. Scene setup stopped.");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject arena = new GameObject("LAST ONE - Industrial Arena");
            arena.AddComponent<ArenaGreyboxBuilder>().Build();
            arena.AddComponent<CinematicArenaDressing>().Build();
            arena.AddComponent<CinematicObstacleCourse>().Build();

            CreateDirectionalLight();
            CreateNetworkSystems(playerPrefab);
            CreateSpectatorCamera();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError("LAST ONE: Could not save " + ScenePath);
                return;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("LAST ONE READY: Arena, player prefab, NetworkManager and Build Settings saved. "
                + "Use Play Mode and press Play only after setting a valid transport endpoint for remote clients.");
        }

        private static GameObject CreatePlayerPrefab()
        {
            GameObject player = new GameObject("LAST ONE Player");
            player.transform.position = new Vector3(0f, 1.5f, 0f);

            player.AddComponent<NetworkObject>();
            player.AddComponent<NetworkTransform>();

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2.4f;
            controller.radius = 0.42f;
            controller.center = new Vector3(0f, 1.2f, 0f);
            controller.stepOffset = 0.35f;
            controller.slopeLimit = 48f;

            NetworkPlayerMotor motor = player.AddComponent<NetworkPlayerMotor>();
            player.AddComponent<NetworkKnockbackReceiver>();
            player.AddComponent<ContestantCharacterVisual>();
            player.AddComponent<PlayerPlacement>();

            GameObject cameraObject = new GameObject("Owner Camera");
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 4.2f, -7.5f);
            cameraObject.transform.localRotation = Quaternion.identity;
            Camera playerCamera = cameraObject.AddComponent<Camera>();
            playerCamera.fieldOfView = 68f;
            playerCamera.nearClipPlane = 0.1f;
            playerCamera.farClipPlane = 250f;
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCameraRig rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            OwnerCameraBinder binder = player.AddComponent<OwnerCameraBinder>();

            SetReference(motor, "cameraRoot", cameraObject.transform);
            SetReference(binder, "playerCamera", playerCamera);
            SetReference(binder, "rig", rig);

            PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);
            Object.DestroyImmediate(player);
            AssetDatabase.Refresh();

            return AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        }

        private static void CreateNetworkSystems(GameObject playerPrefab)
        {
            GameObject networkRoot = new GameObject("Network Systems");
            UnityTransport transport = networkRoot.AddComponent<UnityTransport>();
            NetworkManager manager = networkRoot.AddComponent<NetworkManager>();
            manager.NetworkConfig.NetworkTransport = transport;
            manager.NetworkConfig.PlayerPrefab = playerPrefab;

            // Local host testing defaults. Public matchmaking/server hosting is not configured here.
            transport.SetConnectionData("127.0.0.1", 7777, "0.0.0.0");

            networkRoot.AddComponent<LastOneNetworkBootstrap>();

            GameObject matchObject = new GameObject("Match Manager");
            matchObject.AddComponent<NetworkObject>();
            matchObject.AddComponent<LastOneMatchManager>();

            GameObject spawnObject = new GameObject("Player Spawn Ring");
            spawnObject.transform.position = Vector3.zero;
            spawnObject.AddComponent<NetworkObject>();
            spawnObject.AddComponent<PlayerSpawnRing>();
        }

        private static void CreateSpectatorCamera()
        {
            GameObject go = new GameObject("Spectator Camera");
            go.tag = "Untagged";
            go.transform.position = new Vector3(0f, 43f, -82f);
            go.transform.rotation = Quaternion.LookRotation(
                new Vector3(0f, 3f, 0f) - go.transform.position);

            Camera camera = go.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 300f;
            camera.enabled = false;
            go.AddComponent<SpectatorCameraController>();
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

        private static void SetReference(Object target, string propertyName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning("LAST ONE: Serialized field not found: " + propertyName);
                return;
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folder = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            if (!string.IsNullOrEmpty(parent) && AssetDatabase.IsValidFolder(parent))
                AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
#endif

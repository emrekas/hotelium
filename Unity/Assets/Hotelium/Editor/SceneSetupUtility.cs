using System.IO;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Build;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.UI;
using Hotelium.Presentation.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Hotelium.Editor
{
    /// <summary>
    /// One-click editor helper generating the playable Main.unity scene wired to Hotelium components.
    /// </summary>
    public static class SceneSetupUtility
    {
        private const string ScenePath = "Assets/Hotelium/Scenes/Main.unity";

        [MenuItem("Hotelium/Create Main Scene")]
        public static void CreateMainScene()
        {
            string dir = Path.GetDirectoryName(ScenePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RoomPalette.SkyDayColor;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 200f;
            cam.fieldOfView = 38f;
            var camController = camGo.AddComponent<IsometricCameraController>();

            // Lighting
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = RoomPalette.SunDayColor;
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            RenderSettings.ambientLight = RoomPalette.AmbientDayColor;

            // EventSystem (for WP-08 uGUI)
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // Composition root & world systems
            var appGo = new GameObject("HoteliumApp");
            var bootstrap = appGo.AddComponent<GameBootstrap>();
            var simHost = appGo.AddComponent<SimulationHost>();
            var overlay = appGo.AddComponent<OverlayController>();
            var dayNight = appGo.AddComponent<DayNightController>();
            var gridRenderer = appGo.AddComponent<GridRenderer>();
            var worldView = appGo.AddComponent<HotelWorldView>();
            var exteriorBuilder = appGo.AddComponent<ExteriorEnvironmentBuilder>();
            var agentManager = appGo.AddComponent<AgentProxyManager>();
            var guestManager = appGo.AddComponent<GuestProxyManager>();
            var taxiView = appGo.AddComponent<TaxiShuttleView>();
            var feedbackSystem = appGo.AddComponent<WorldFeedbackSystem>();
            var buildTool = appGo.AddComponent<BuildToolController>();
            var uiRoot = appGo.AddComponent<HoteliumUiRoot>();

            SetRef(simHost, "_bootstrap", bootstrap);

            SetRef(dayNight, "_simulationHost", simHost);
            SetRef(dayNight, "_sunLight", light);
            SetRef(dayNight, "_targetCamera", cam);

            SetRef(worldView, "_simulationHost", simHost);
            SetRef(worldView, "_gridRenderer", gridRenderer);
            SetRef(worldView, "_overlayController", overlay);
            SetRef(worldView, "_buildToolController", buildTool);
            SetRef(worldView, "_cameraController", camController);
            SetRef(worldView, "_dayNightController", dayNight);
            SetRef(worldView, "_feedbackSystem", feedbackSystem);

            SetRef(exteriorBuilder, "_worldView", worldView);
            SetRef(exteriorBuilder, "_dayNightController", dayNight);

            SetRef(agentManager, "_simulationHost", simHost);
            SetRef(agentManager, "_worldView", worldView);

            SetRef(guestManager, "_simulationHost", simHost);
            SetRef(guestManager, "_worldView", worldView);

            SetRef(taxiView, "_guestManager", guestManager);
            SetRef(taxiView, "_worldView", worldView);
            SetRef(taxiView, "_dayNightController", dayNight);

            SetRef(feedbackSystem, "_simulationHost", simHost);
            SetRef(feedbackSystem, "_worldView", worldView);
            SetRef(feedbackSystem, "_agentManager", agentManager);
            SetRef(feedbackSystem, "_guestManager", guestManager);

            SetRef(buildTool, "_simulationHost", simHost);
            SetRef(buildTool, "_worldView", worldView);
            SetRef(buildTool, "_raycastCamera", cam);

            SetRef(uiRoot, "_bootstrap", bootstrap);
            SetRef(uiRoot, "_simulationHost", simHost);
            SetRef(uiRoot, "_buildTool", buildTool);
            SetRef(uiRoot, "_overlayController", overlay);
            SetRef(uiRoot, "_cameraController", camController);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.Refresh();
            Debug.Log("[Hotelium] Created and registered " + ScenePath);
        }

        private static void SetRef(Object target, string fieldName, Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}

using System.IO;
using Hotelium.Presentation.Audio;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Build;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.UI;
using Hotelium.Presentation.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Hotelium.Editor
{
    /// <summary>
    /// One-click editor helper generating the playable Main.unity scene wired to Hotelium components,
    /// URP lighting, trilight ambient bounce, audio manager, and post-processing.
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
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = RoomPalette.SkyDayColor;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 200f;
            cam.fieldOfView = 38f;
            var camController = camGo.AddComponent<IsometricCameraController>();

            // Lighting (warm golden afternoon key + cool sky / warm equator / ground trilight bounce)
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = RoomPalette.SunDayColor;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(38f, -35f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = RoomPalette.CoolAmbientSkyColor;
            RenderSettings.ambientEquatorColor = RoomPalette.WarmEquatorColor;
            RenderSettings.ambientGroundColor = RoomPalette.GroundBounceColor;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 42f;
            RenderSettings.fogEndDistance = 128f;
            RenderSettings.fogColor = RoomPalette.SkyHorizonColor;

            // EventSystem (for uGUI)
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
            appGo.AddComponent<HoteliumAudioManager>();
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

            UrpSetupUtility.ConfigureUrpAndPostProcessing();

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

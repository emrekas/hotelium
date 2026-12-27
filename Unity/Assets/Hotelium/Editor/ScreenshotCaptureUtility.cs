using System.IO;
using System.Reflection;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.UI;
using Hotelium.Presentation.World;
using Hotelium.Simulation.Clock;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Hotelium.Editor
{
    /// <summary>
    /// Captures four crisp 1280x720 multi-angle verification frames into Unity/Assets/Captures/:
    ///   01_gameplay_ne.png — full golden afternoon isometric overview (NE facing)
    ///   02_gameplay_nw.png — same view rotated 90 degrees (NW facing) proving zero vanishing rooms
    ///   03_closeup.png     — close-up of Reception + HK + Guest Room silhouettes, windows &amp; contact shadows
    ///   04_evening.png     — 19:30 cozy sunset/evening view with Forward+ glowing windows &amp; streetlamps
    /// Disables async shader compilation and runs warm-up frames so every shader renders crisply on frame 1.
    /// </summary>
    public static class ScreenshotCaptureUtility
    {
        private const string ScenePath = "Assets/Hotelium/Scenes/Main.unity";
        private const int CaptureWidth = 1280;
        private const int CaptureHeight = 720;

        [MenuItem("Hotelium/Capture Gameplay Screenshots")]
        public static void CaptureGameplayFrames()
        {
            if (GraphicsSettings.defaultRenderPipeline == null)
            {
                UrpSetupUtility.ConfigureUrpAndPostProcessing();
            }

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            else
            {
                SceneSetupUtility.CreateMainScene();
            }

            string outputDir = Path.Combine(UnityEngine.Application.dataPath, "Captures");
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            GameBootstrap bootstrap = Object.FindAnyObjectByType<GameBootstrap>();
            if (bootstrap == null)
            {
                Debug.LogError("[Hotelium] ScreenshotCaptureUtility: GameBootstrap not found in Main.unity.");
                return;
            }

            bootstrap.InitializeIfNeeded();
            CommandResult startRes = bootstrap.StartLocalDemoGame(
                bootstrap.DefaultDemoPropertyId,
                42UL,
                bootstrap.DefaultStartMode,
                SimulationSpeed.VeryFast4x);
            if (!startRes.IsSuccess)
            {
                Debug.LogError("[Hotelium] ScreenshotCaptureUtility: Failed to start demo hotel: " + startRes.ErrorMessage);
                return;
            }

            IGameApplicationService game = bootstrap.Game;
            // Advance until 14:30 (MinuteOfDay >= 870) so Receptionist (shift 14:00-22:00) is actively on-shift
            // and guests are walking through reception, doors & guest rooms.
            for (int i = 0; i < 1200; i++)
            {
                game.Advance(0.15f);
                if (i >= 180 && game.GetKpiSummary().MinuteOfDay >= 870)
                {
                    break;
                }
            }

            game.SetSpeed(SimulationSpeed.Normal1x);

            HotelWorldView worldView = Object.FindAnyObjectByType<HotelWorldView>();
            ExteriorEnvironmentBuilder exterior = Object.FindAnyObjectByType<ExteriorEnvironmentBuilder>();
            AgentProxyManager agentMgr = Object.FindAnyObjectByType<AgentProxyManager>();
            GuestProxyManager guestMgr = Object.FindAnyObjectByType<GuestProxyManager>();
            TaxiShuttleView taxiView = Object.FindAnyObjectByType<TaxiShuttleView>();
            DayNightController dayNight = Object.FindAnyObjectByType<DayNightController>();

            if (worldView != null)
            {
                worldView.ForceRefresh();
            }

            FloorGridReadModel grid = game.GetGridView();
            float tileSize = worldView != null ? worldView.TileSize : 1f;
            float worldW = grid != null ? grid.Width * tileSize : 20f;
            float worldH = grid != null ? grid.Height * tileSize : 16f;
            float entranceX = grid != null ? (grid.EntranceX + 0.5f) * tileSize : 10f;

            if (exterior != null && grid != null)
            {
                exterior.BuildExterior(grid.Width, grid.Height, grid.EntranceX, grid.EntranceY, tileSize);
            }

            if (agentMgr != null)
            {
                agentMgr.SyncAgents();
            }

            if (guestMgr != null)
            {
                guestMgr.SyncGuests();
            }

            if (taxiView != null)
            {
                taxiView.ShowParkedForCapture(new Vector3(entranceX, 0f, -2.85f * tileSize));
            }

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                Debug.LogError("[Hotelium] ScreenshotCaptureUtility: Main Camera not found.");
                return;
            }

            cam.allowHDR = true;
            UniversalAdditionalCameraData camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null)
            {
                camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            }

            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            float savedFov = cam.fieldOfView;
            float savedNear = cam.nearClipPlane;
            float savedFar = cam.farClipPlane;
            RenderTexture savedRt = cam.targetTexture;
            bool prevAsync = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;

            try
            {
                cam.nearClipPlane = cam.orthographic ? -60f : 1.2f;
                cam.farClipPlane = cam.orthographic ? 200f : 180f;
                Vector3 centerFocus = new Vector3(worldW * 0.5f, 0f, worldH * 0.42f);

                // 01: Standard golden afternoon isometric overview (tighter 30deg FOV matching Big Ambitions).
                if (dayNight != null) dayNight.ForceApplyHour(14.5f);
                PositionCamera(cam, centerFocus, yaw: 34f, pitch: 42f, distance: Mathf.Max(worldW, worldH) * 1.42f, fov: 30f);
                if (worldView != null) worldView.ApplyCameraCutawayImmediate(cam);
                RenderToPng(cam, Path.Combine(outputDir, "01_gameplay_ne.png"), warmupFrames: 3);

                // 02: Same golden afternoon overview rotated 90 degrees (NW facing).
                PositionCamera(cam, centerFocus, yaw: 124f, pitch: 42f, distance: Mathf.Max(worldW, worldH) * 1.42f, fov: 30f);
                if (worldView != null) worldView.ApplyCameraCutawayImmediate(cam);
                RenderToPng(cam, Path.Combine(outputDir, "02_gameplay_nw.png"), warmupFrames: 1);

                // 03: Close-up of Reception + silhouettes, windows, wall corners & contact shadows.
                if (dayNight != null) dayNight.ForceApplyHour(15.0f);
                Vector3 closeupTarget = FindReceptionCloseupTarget(grid, tileSize, entranceX);
                PositionCamera(cam, closeupTarget, yaw: 28f, pitch: 35f, distance: 9.2f, fov: 32f);
                if (worldView != null) worldView.ApplyCameraCutawayImmediate(cam);
                RenderToPng(cam, Path.Combine(outputDir, "03_closeup.png"), warmupFrames: 1);

                // 04: Cozy 19:30 sunset/evening with Forward+ warm room lights, streetlamps & glowing windows.
                if (dayNight != null) dayNight.ForceApplyHour(19.5f);
                PositionCamera(cam, centerFocus, yaw: 34f, pitch: 40f, distance: Mathf.Max(worldW, worldH) * 1.38f, fov: 30f);
                if (worldView != null) worldView.ApplyCameraCutawayImmediate(cam);
                RenderToPng(cam, Path.Combine(outputDir, "04_evening.png"), warmupFrames: 2);
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation = prevAsync;
                cam.targetTexture = savedRt;
                cam.transform.position = savedPos;
                cam.transform.rotation = savedRot;
                cam.fieldOfView = savedFov;
                cam.nearClipPlane = savedNear;
                cam.farClipPlane = savedFar;
            }

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            Debug.Log("[Hotelium] Captured 4 gameplay frames to " + outputDir);
        }

        private static Vector3 FindReceptionCloseupTarget(FloorGridReadModel grid, float tileSize, float fallbackX)
        {
            if (grid != null && grid.Rooms != null)
            {
                for (int i = 0; i < grid.Rooms.Count; i++)
                {
                    PlacedRoomDto r = grid.Rooms[i];
                    if (r.Category == Hotelium.Domain.Common.RoomCategory.Reception)
                    {
                        return new Vector3(
                            (r.X + r.Width * 0.55f) * tileSize,
                            0.35f,
                            (r.Y + r.Height * 0.65f) * tileSize);
                    }
                }
            }

            return new Vector3(fallbackX, 0.35f, 3.0f * tileSize);
        }

        private static void PositionCamera(
            UnityEngine.Camera cam,
            Vector3 focus,
            float yaw,
            float pitch,
            float distance,
            float fov)
        {
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            cam.transform.position = focus + rot * new Vector3(0f, 0f, -distance);
            cam.transform.rotation = rot;
            cam.fieldOfView = fov;
        }

        [MenuItem("Hotelium/Capture HUD Screenshots")]
        public static void CaptureHudFrames()
        {
            if (GraphicsSettings.defaultRenderPipeline == null)
            {
                UrpSetupUtility.ConfigureUrpAndPostProcessing();
            }

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            else
            {
                SceneSetupUtility.CreateMainScene();
            }

            string outputDir = Path.Combine(UnityEngine.Application.dataPath, "Captures");
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            GameBootstrap bootstrap = Object.FindAnyObjectByType<GameBootstrap>();
            HoteliumUiRoot uiRoot = Object.FindAnyObjectByType<HoteliumUiRoot>();
            if (bootstrap == null || uiRoot == null)
            {
                Debug.LogError("[Hotelium] CaptureHudFrames: GameBootstrap or HoteliumUiRoot not found in Main.unity.");
                return;
            }

            bootstrap.InitializeIfNeeded();
            CommandResult startRes = bootstrap.StartLocalDemoGame(
                bootstrap.DefaultDemoPropertyId,
                42UL,
                bootstrap.DefaultStartMode,
                SimulationSpeed.Normal1x);
            if (!startRes.IsSuccess)
            {
                Debug.LogError("[Hotelium] CaptureHudFrames: Failed to start demo hotel: " + startRes.ErrorMessage);
                return;
            }

            IGameApplicationService game = bootstrap.Game;
            game.AdvanceDays(2); // Spawn first executive decision so decision alert banner is visible too!
            game.SetSpeed(SimulationSpeed.Normal1x);

            HotelWorldView worldView = Object.FindAnyObjectByType<HotelWorldView>();
            ExteriorEnvironmentBuilder exterior = Object.FindAnyObjectByType<ExteriorEnvironmentBuilder>();
            DayNightController dayNight = Object.FindAnyObjectByType<DayNightController>();
            if (worldView != null) worldView.ForceRefresh();

            FloorGridReadModel grid = game.GetGridView();
            float tileSize = worldView != null ? worldView.TileSize : 1f;
            float worldW = grid != null ? grid.Width * tileSize : 20f;
            float worldH = grid != null ? grid.Height * tileSize : 16f;
            if (exterior != null && grid != null)
            {
                exterior.BuildExterior(grid.Width, grid.Height, grid.EntranceX, grid.EntranceY, tileSize);
            }

            // Initialize HoteliumUiRoot in Edit Mode via reflection (no runtime verification hooks).
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            typeof(HoteliumUiRoot).GetMethod("Awake", flags)?.Invoke(uiRoot, null);
            typeof(HoteliumUiRoot).GetMethod("OnEnable", flags)?.Invoke(uiRoot, null);
            uiRoot.EnterGameplayFromMenu(keepCurrentSpeed: true);
            uiRoot.RefreshAll();

            Canvas canvas = uiRoot.GetComponentInChildren<Canvas>(true);
            if (canvas == null)
            {
                Debug.LogError("[Hotelium] CaptureHudFrames: UI Canvas not found after initializing HoteliumUiRoot.");
                return;
            }

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                Debug.LogError("[Hotelium] CaptureHudFrames: Main Camera not found.");
                return;
            }

            cam.allowHDR = true;
            UniversalAdditionalCameraData camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

            RenderMode savedRenderMode = canvas.renderMode;
            UnityEngine.Camera savedWorldCam = canvas.worldCamera;
            float savedPlaneDist = canvas.planeDistance;
            float savedNear = cam.nearClipPlane;
            float savedFar = cam.farClipPlane;
            bool prevAsync = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;

            const int hudW = 1920;
            const int hudH = 1080;

            try
            {
                cam.nearClipPlane = 0.3f;
                cam.farClipPlane = 180f;
                Vector3 centerFocus = new Vector3(worldW * 0.5f, 0f, worldH * 0.42f);
                if (dayNight != null) dayNight.ForceApplyHour(13.0f);
                PositionCamera(cam, centerFocus, yaw: 34f, pitch: 42f, distance: Mathf.Max(worldW, worldH) * 1.42f, fov: 30f);
                if (worldView != null) worldView.ApplyCameraCutawayImmediate(cam);

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 1.0f;

                RectTransform canvasRt = canvas.GetComponent<RectTransform>();
                BottomBuildBarView bottomBar = Object.FindAnyObjectByType<BottomBuildBarView>();

                // 1) Main Gameplay HUD
                uiRoot.RefreshAll();
                ForceSettleLayout(canvasRt);
                RenderToPng(cam, Path.Combine(outputDir, "hud_01_main.png"), warmupFrames: 2, width: hudW, height: hudH);

                // 2) Categorized Build Bar open
                if (bottomBar != null) bottomBar.SetBuildTrayOpen(true);
                uiRoot.RefreshAll();
                ForceSettleLayout(canvasRt);
                RenderToPng(cam, Path.Combine(outputDir, "hud_02_build_tray.png"), warmupFrames: 2, width: hudW, height: hudH);

                // 3) Research Panel open
                if (bottomBar != null) bottomBar.SetBuildTrayOpen(false);
                uiRoot.OpenResearchTab();
                uiRoot.RefreshAll();
                ForceSettleLayout(canvasRt);
                RenderToPng(cam, Path.Combine(outputDir, "hud_03_research.png"), warmupFrames: 2, width: hudW, height: hudH);

                // 4) World Map Panel open
                uiRoot.OpenWorldMapTab();
                uiRoot.RefreshAll();
                ForceSettleLayout(canvasRt);
                RenderToPng(cam, Path.Combine(outputDir, "hud_04_worldmap.png"), warmupFrames: 2, width: hudW, height: hudH);
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation = prevAsync;
                canvas.renderMode = savedRenderMode;
                canvas.worldCamera = savedWorldCam;
                canvas.planeDistance = savedPlaneDist;
                cam.nearClipPlane = savedNear;
                cam.farClipPlane = savedFar;
            }

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            Debug.Log("[Hotelium] Captured 4 HUD frames (1920x1080) to " + outputDir);
        }

        private static void ForceSettleLayout(RectTransform root)
        {
            for (int pass = 0; pass < 3; pass++)
            {
                Canvas.ForceUpdateCanvases();
                if (root != null) LayoutRebuilder.ForceRebuildLayoutImmediate(root);
            }
            Canvas.ForceUpdateCanvases();
        }

        private static void RenderToPng(UnityEngine.Camera cam, string filePath, int warmupFrames, int width = CaptureWidth, int height = CaptureHeight)
        {
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4
            };
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);

            RenderTexture prevActive = RenderTexture.active;
            try
            {
                cam.targetTexture = rt;
                for (int i = 0; i < warmupFrames; i++)
                {
                    cam.Render();
                    GL.Flush();
                }

                cam.Render();
                GL.Flush();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(filePath, tex.EncodeToPNG());
            }
            finally
            {
                cam.targetTexture = null;
                RenderTexture.active = prevActive;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
            }
        }
    }
}

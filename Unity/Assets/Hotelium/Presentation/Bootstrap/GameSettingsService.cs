using System;
using Hotelium.Presentation.Audio;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.World;
using UnityEngine;

namespace Hotelium.Presentation.Bootstrap
{
    /// <summary>
    /// PlayerPrefs-backed display, camera, and gameplay settings service.
    /// Applies settings immediately and persists them across sessions without overriding CLI window flags.
    /// </summary>
    public static class GameSettingsService
    {
        private const string PrefDisplayMode = "Hotelium.Settings.DisplayMode";
        private const string PrefResWidth = "Hotelium.Settings.ResWidth";
        private const string PrefResHeight = "Hotelium.Settings.ResHeight";
        private const string PrefHasDisplayOverride = "Hotelium.Settings.HasDisplayOverride";
        private const string PrefVSync = "Hotelium.Settings.VSync";
        private const string PrefTargetFps = "Hotelium.Settings.TargetFps";
        private const string PrefQualityLevel = "Hotelium.Settings.QualityLevel";
        private const string PrefCamPanMult = "Hotelium.Settings.CamPanMult";
        private const string PrefCamZoomMult = "Hotelium.Settings.CamZoomMult";
        private const string PrefCamOrtho = "Hotelium.Settings.CamOrtho";
        private const string PrefShowWalls = "Hotelium.Settings.ShowWalls";
        private const string PrefShowLabels = "Hotelium.Settings.ShowLabels";
        private const string PrefAutoWallCutaway = "Hotelium.Settings.AutoWallCutaway";

        public const float DefaultMusicVolume = 0.45f;
        public const float DefaultSfxVolume = 0.75f;
        public const int DefaultVSync = 1;
        public const int DefaultTargetFps = -1;
        public const float DefaultCamPanMult = 1.0f;
        public const float DefaultCamZoomMult = 1.0f;
        public const bool DefaultCamOrtho = false;
        public const bool DefaultShowWalls = true;
        public const bool DefaultShowLabels = true;
        public const bool DefaultAutoWallCutaway = true;

        public static FullScreenMode DisplayMode
        {
            get
            {
                int raw = PlayerPrefs.GetInt(PrefDisplayMode, (int)Screen.fullScreenMode);
                return Enum.IsDefined(typeof(FullScreenMode), raw)
                    ? (FullScreenMode)raw
                    : Screen.fullScreenMode;
            }
        }

        public static int ResolutionWidth
        {
            get { return PlayerPrefs.GetInt(PrefResWidth, Screen.width); }
        }

        public static int ResolutionHeight
        {
            get { return PlayerPrefs.GetInt(PrefResHeight, Screen.height); }
        }

        public static bool VSyncEnabled
        {
            get { return PlayerPrefs.GetInt(PrefVSync, DefaultVSync) != 0; }
        }

        public static int TargetFps
        {
            get { return PlayerPrefs.GetInt(PrefTargetFps, DefaultTargetFps); }
        }

        public static int QualityLevel
        {
            get
            {
                int saved = PlayerPrefs.GetInt(PrefQualityLevel, -1);
                if (saved >= 0 && saved < QualitySettings.names.Length)
                {
                    return saved;
                }

                return QualitySettings.GetQualityLevel();
            }
        }

        public static float CameraPanMultiplier
        {
            get { return Mathf.Clamp(PlayerPrefs.GetFloat(PrefCamPanMult, DefaultCamPanMult), 0.5f, 2.0f); }
        }

        public static float CameraZoomMultiplier
        {
            get { return Mathf.Clamp(PlayerPrefs.GetFloat(PrefCamZoomMult, DefaultCamZoomMult), 0.5f, 2.0f); }
        }

        public static bool CameraOrthographic
        {
            get { return PlayerPrefs.GetInt(PrefCamOrtho, DefaultCamOrtho ? 1 : 0) != 0; }
        }

        public static bool ShowWalls
        {
            get { return PlayerPrefs.GetInt(PrefShowWalls, DefaultShowWalls ? 1 : 0) != 0; }
        }

        public static bool ShowLabels
        {
            get { return PlayerPrefs.GetInt(PrefShowLabels, DefaultShowLabels ? 1 : 0) != 0; }
        }

        public static bool AutoWallCutaway
        {
            get { return PlayerPrefs.GetInt(PrefAutoWallCutaway, DefaultAutoWallCutaway ? 1 : 0) != 0; }
        }

        public static void ApplyStartupSettings(IsometricCameraController cam, OverlayController overlay)
        {
            bool vsync = VSyncEnabled;
            QualitySettings.vSyncCount = vsync ? 1 : 0;
            UnityEngine.Application.targetFrameRate = TargetFps;

            int savedQuality = PlayerPrefs.GetInt(PrefQualityLevel, -1);
            if (savedQuality >= 0 && savedQuality < QualitySettings.names.Length)
            {
                QualitySettings.SetQualityLevel(savedQuality, true);
            }

            if (PlayerPrefs.GetInt(PrefHasDisplayOverride, 0) == 1 && !HasCliDisplayOverride())
            {
                int w = Mathf.Max(640, PlayerPrefs.GetInt(PrefResWidth, Screen.width));
                int h = Mathf.Max(360, PlayerPrefs.GetInt(PrefResHeight, Screen.height));
                Screen.SetResolution(w, h, DisplayMode);
            }

            if (cam != null)
            {
                cam.SetSpeedMultipliers(CameraPanMultiplier, CameraZoomMultiplier);
                cam.SetOrthographic(CameraOrthographic);
            }

            if (overlay != null)
            {
                overlay.SetWallsHidden(!ShowWalls);
                overlay.SetLabelsVisible(ShowLabels);
                overlay.WallDuckingEnabled = AutoWallCutaway;
            }
        }

        public static void SetDisplayMode(FullScreenMode mode)
        {
            PlayerPrefs.SetInt(PrefDisplayMode, (int)mode);
            PlayerPrefs.SetInt(PrefHasDisplayOverride, 1);
            if (!PlayerPrefs.HasKey(PrefResWidth)) PlayerPrefs.SetInt(PrefResWidth, Screen.width);
            if (!PlayerPrefs.HasKey(PrefResHeight)) PlayerPrefs.SetInt(PrefResHeight, Screen.height);
            PlayerPrefs.Save();

            int w = Mathf.Max(640, PlayerPrefs.GetInt(PrefResWidth, Screen.width));
            int h = Mathf.Max(360, PlayerPrefs.GetInt(PrefResHeight, Screen.height));
            Screen.SetResolution(w, h, mode);
        }

        public static void SetResolution(int width, int height)
        {
            int w = Mathf.Max(640, width);
            int h = Mathf.Max(360, height);
            PlayerPrefs.SetInt(PrefResWidth, w);
            PlayerPrefs.SetInt(PrefResHeight, h);
            PlayerPrefs.SetInt(PrefHasDisplayOverride, 1);
            PlayerPrefs.Save();

            Screen.SetResolution(w, h, DisplayMode);
        }

        public static void SetVSync(bool enabled)
        {
            PlayerPrefs.SetInt(PrefVSync, enabled ? 1 : 0);
            PlayerPrefs.Save();
            QualitySettings.vSyncCount = enabled ? 1 : 0;
        }

        public static void SetTargetFps(int fps)
        {
            PlayerPrefs.SetInt(PrefTargetFps, fps);
            PlayerPrefs.Save();
            UnityEngine.Application.targetFrameRate = fps;
        }

        public static void SetQualityLevel(int index)
        {
            if (index < 0 || index >= QualitySettings.names.Length)
            {
                return;
            }

            PlayerPrefs.SetInt(PrefQualityLevel, index);
            PlayerPrefs.Save();
            QualitySettings.SetQualityLevel(index, true);
        }

        public static void SetCameraPanMultiplier(float multiplier, IsometricCameraController cam)
        {
            float clamped = Mathf.Clamp(multiplier, 0.5f, 2.0f);
            PlayerPrefs.SetFloat(PrefCamPanMult, clamped);
            PlayerPrefs.Save();
            if (cam != null)
            {
                cam.SetSpeedMultipliers(clamped, CameraZoomMultiplier);
            }
        }

        public static void SetCameraZoomMultiplier(float multiplier, IsometricCameraController cam)
        {
            float clamped = Mathf.Clamp(multiplier, 0.5f, 2.0f);
            PlayerPrefs.SetFloat(PrefCamZoomMult, clamped);
            PlayerPrefs.Save();
            if (cam != null)
            {
                cam.SetSpeedMultipliers(CameraPanMultiplier, clamped);
            }
        }

        public static void SetCameraOrthographic(bool orthographic, IsometricCameraController cam)
        {
            PlayerPrefs.SetInt(PrefCamOrtho, orthographic ? 1 : 0);
            PlayerPrefs.Save();
            if (cam != null)
            {
                cam.SetOrthographic(orthographic);
            }
        }

        public static void SetShowWalls(bool visible, OverlayController overlay)
        {
            PlayerPrefs.SetInt(PrefShowWalls, visible ? 1 : 0);
            PlayerPrefs.Save();
            if (overlay != null)
            {
                overlay.SetWallsHidden(!visible);
            }
        }

        public static void SetShowLabels(bool visible, OverlayController overlay)
        {
            PlayerPrefs.SetInt(PrefShowLabels, visible ? 1 : 0);
            PlayerPrefs.Save();
            if (overlay != null)
            {
                overlay.SetLabelsVisible(visible);
            }
        }

        public static void SetAutoWallCutaway(bool enabled, OverlayController overlay)
        {
            PlayerPrefs.SetInt(PrefAutoWallCutaway, enabled ? 1 : 0);
            PlayerPrefs.Save();
            if (overlay != null)
            {
                overlay.WallDuckingEnabled = enabled;
            }
        }

        public static void ResetToDefaults(IsometricCameraController cam, OverlayController overlay)
        {
            PlayerPrefs.DeleteKey(PrefDisplayMode);
            PlayerPrefs.DeleteKey(PrefResWidth);
            PlayerPrefs.DeleteKey(PrefResHeight);
            PlayerPrefs.DeleteKey(PrefHasDisplayOverride);
            PlayerPrefs.SetInt(PrefVSync, DefaultVSync);
            PlayerPrefs.SetInt(PrefTargetFps, DefaultTargetFps);
            PlayerPrefs.DeleteKey(PrefQualityLevel);
            PlayerPrefs.SetFloat(PrefCamPanMult, DefaultCamPanMult);
            PlayerPrefs.SetFloat(PrefCamZoomMult, DefaultCamZoomMult);
            PlayerPrefs.SetInt(PrefCamOrtho, DefaultCamOrtho ? 1 : 0);
            PlayerPrefs.SetInt(PrefShowWalls, DefaultShowWalls ? 1 : 0);
            PlayerPrefs.SetInt(PrefShowLabels, DefaultShowLabels ? 1 : 0);
            PlayerPrefs.SetInt(PrefAutoWallCutaway, DefaultAutoWallCutaway ? 1 : 0);
            PlayerPrefs.Save();

            QualitySettings.vSyncCount = DefaultVSync;
            UnityEngine.Application.targetFrameRate = DefaultTargetFps;

            if (cam != null)
            {
                cam.SetSpeedMultipliers(DefaultCamPanMult, DefaultCamZoomMult);
                cam.SetOrthographic(DefaultCamOrtho);
            }

            if (overlay != null)
            {
                overlay.SetWallsHidden(!DefaultShowWalls);
                overlay.SetLabelsVisible(DefaultShowLabels);
                overlay.WallDuckingEnabled = DefaultAutoWallCutaway;
            }

            HoteliumAudioManager audio = HoteliumAudioManager.Instance;
            if (audio != null)
            {
                audio.SetMusicVolume(DefaultMusicVolume);
                audio.SetSfxVolume(DefaultSfxVolume);
                if (audio.Muted)
                {
                    audio.ToggleMute();
                }
            }
        }

        private static bool HasCliDisplayOverride()
        {
            try
            {
                string[] args = Environment.GetCommandLineArgs();
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    if (string.Equals(arg, "-batchmode", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(arg, "-screen-width", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(arg, "-screen-height", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(arg, "-screen-fullscreen", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }

            return false;
        }
    }
}

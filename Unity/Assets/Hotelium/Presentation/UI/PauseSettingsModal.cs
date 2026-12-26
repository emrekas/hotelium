using System;
using System.Collections.Generic;
using Hotelium.Presentation.Audio;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.World;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Dual-mode modal: ESC Pause + Settings (left pause rail + 4-tab settings) in gameplay,
    /// or standalone Settings-only modal when opened from the Main Menu.
    /// </summary>
    public sealed class PauseSettingsModal : MonoBehaviour
    {
        private enum SettingsTab
        {
            Audio,
            Display,
            Gameplay,
            Controls
        }

        private HoteliumUiRoot _root;
        private GameObject _backdropGo;
        private RectTransform _modalRt;
        private GameObject _pauseRailGo;
        private GameObject _railDividerGo;
        private Text _headerTitle;
        private Button _btnClose;

        private bool _isPauseMode;
        private Action _onClosed;
        private SettingsTab _activeTab = SettingsTab.Audio;

        private Button _tabAudio;
        private Button _tabDisplay;
        private Button _tabGameplay;
        private Button _tabControls;

        private GameObject _audioPane;
        private GameObject _displayPane;
        private GameObject _gameplayPane;
        private GameObject _controlsPane;

        // Audio controls
        private Button _btnMuteToggle;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Text _musicValLabel;
        private Text _sfxValLabel;
        private HoteliumAudioManager _subscribedAudio;

        // Display controls
        private Button _btnModeFullscreen;
        private Button _btnModeBorderless;
        private Button _btnModeWindowed;
        private readonly List<(int w, int h, Button btn)> _resButtons = new List<(int w, int h, Button btn)>();
        private Button _btnVsyncOn;
        private Button _btnVsyncOff;
        private readonly List<(int fps, Button btn)> _fpsButtons = new List<(int fps, Button btn)>();
        private readonly List<Button> _qualityButtons = new List<Button>();

        // Gameplay controls
        private Slider _panSlider;
        private Text _panValLabel;
        private Slider _zoomSlider;
        private Text _zoomValLabel;
        private Button _btnProjPersp;
        private Button _btnProjOrtho;
        private Button _btnWallsOn;
        private Button _btnWallsOff;
        private Button _btnLabelsOn;
        private Button _btnLabelsOff;
        private Button _btnCutawayOn;
        private Button _btnCutawayOff;

        public bool IsOpen => _backdropGo != null && _backdropGo.activeSelf;
        public bool IsPauseMode => _isPauseMode;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform backdrop = UiFactory.CreateModalBackdrop("PauseSettingsBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            _modalRt = UiFactory.CreatePanel(
                "PauseSettingsModal",
                backdrop,
                UiTheme.BgPanelSolid,
                UiTheme.BorderStrong,
                1.5f,
                true,
                12,
                true);
            _modalRt.anchorMin = new Vector2(0.5f, 0.5f);
            _modalRt.anchorMax = new Vector2(0.5f, 0.5f);
            _modalRt.pivot = new Vector2(0.5f, 0.5f);
            _modalRt.sizeDelta = new Vector2(900f, 600f);

            RectTransform fill = UiFactory.GetPanelFill(_modalRt);
            RectTransform outerCol = UiFactory.CreateColumn("Layout", fill, 12f, new RectOffset(20, 20, 16, 18));
            UiFactory.Stretch(outerCol);

            // Header
            RectTransform header = UiFactory.CreateRow("Header", outerCol, 8f, TextAnchor.MiddleLeft);
            _headerTitle = UiFactory.CreateLabel(
                "Title",
                header,
                "PAUSED  \u00B7  SETTINGS",
                UiTheme.FontTitle,
                UiTheme.TextPrimary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            _headerTitle.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_headerTitle.gameObject, flexWidth: 1f, minHeight: 34f, prefHeight: 34f);

            _btnClose = UiFactory.CreateButton(
                "Close",
                header,
                "Resume [Esc]",
                UiTheme.BtnNeutral,
                UiTheme.TextSecondary,
                OnCloseClicked,
                11,
                116f,
                30f,
                UiTheme.BorderSubtle,
                FontStyle.Bold);

            UiFactory.CreateDivider(outerCol, UiTheme.BorderSubtle);

            // Body: left pause rail + vertical divider + right settings column
            RectTransform bodyRow = UiFactory.CreateRow("BodyRow", outerCol, 14f, TextAnchor.UpperLeft);
            UiFactory.SetLayout(bodyRow.gameObject, flexHeight: 1f);

            BuildPauseRail(bodyRow);

            RectTransform railDiv = UiFactory.CreateRect("RailDivider", bodyRow);
            UiFactory.AddImage(railDiv.gameObject, UiTheme.BorderSubtle, false);
            UiFactory.SetLayout(railDiv.gameObject, minWidth: 1f, prefWidth: 1f, flexHeight: 1f);
            _railDividerGo = railDiv.gameObject;

            BuildSettingsColumn(bodyRow);

            EnsureAudioSubscription();
            SwitchTab(SettingsTab.Audio);
            _backdropGo.SetActive(false);
        }

        private void BuildPauseRail(RectTransform parent)
        {
            RectTransform railCol = UiFactory.CreateColumn("PauseRail", parent, 8f, new RectOffset(0, 2, 2, 2));
            UiFactory.SetLayout(railCol.gameObject, minWidth: 224f, prefWidth: 232f, flexHeight: 1f);
            _pauseRailGo = railCol.gameObject;

            Text hdr = UiFactory.CreateLabel("SectionHdr", railCol, "GAME MENU", 10, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            hdr.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(hdr.gameObject, minHeight: 18f, prefHeight: 18f);

            UiFactory.CreateButton(
                "ResumeBtn",
                railCol,
                "Resume Game",
                UiIcons.Play,
                UiTheme.SuccessBtn,
                UiTheme.TextPrimary,
                () => _root.ResumeFromPauseMenu(),
                13,
                0f,
                40f,
                UiTheme.Success,
                FontStyle.Bold,
                14f);

            UiFactory.CreateButton(
                "SaveLoadBtn",
                railCol,
                "Save / Load Game",
                UiIcons.Save,
                UiTheme.AccentSoft,
                UiTheme.TextPrimary,
                () => _root.OpenSaveLoadFromPause(),
                12,
                0f,
                38f,
                UiTheme.BorderAccent,
                FontStyle.Bold,
                14f);

            UiFactory.CreateButton(
                "SwitchPropertyBtn",
                railCol,
                "Switch Property",
                UiIcons.Building,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                () => _root.OpenPropertyBrowserFromPause(),
                12,
                0f,
                38f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                14f);

            UiFactory.CreateButton(
                "CreditsBtn",
                railCol,
                "Credits",
                UiIcons.InfoCircle,
                UiTheme.BtnNeutral,
                UiTheme.Info,
                () => _root.OpenCreditsModal(),
                12,
                0f,
                36f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                13f);

            RectTransform spacer = UiFactory.CreateRect("Spacer", railCol);
            UiFactory.SetLayout(spacer.gameObject, flexHeight: 1f);

            UiFactory.CreateDivider(railCol, UiTheme.BorderSubtle);

            UiFactory.CreateButton(
                "MainMenuBtn",
                railCol,
                "Main Menu",
                UiIcons.Menu,
                UiTheme.WarningBtn,
                UiTheme.TextPrimary,
                () => _root.ReturnToMainMenu(),
                12,
                0f,
                38f,
                UiTheme.Warning,
                FontStyle.Bold,
                13f);

            UiFactory.CreateButton(
                "QuitBtn",
                railCol,
                "Quit to Desktop",
                UiTheme.DangerBg,
                UiTheme.Danger,
                () => _root.QuitGame(),
                12,
                0f,
                38f,
                UiTheme.Danger,
                FontStyle.Bold);
        }

        private void BuildSettingsColumn(RectTransform parent)
        {
            RectTransform col = UiFactory.CreateColumn("SettingsColumn", parent, 10f);
            UiFactory.SetLayout(col.gameObject, flexWidth: 1f, flexHeight: 1f);

            // 4-Tab Strip
            RectTransform tabs = UiFactory.CreateRow("TabStrip", col, 6f);
            _tabAudio = UiFactory.CreateButton("TabAudio", tabs, "Audio", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SwitchTab(SettingsTab.Audio), 12, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiFactory.SetLayout(_tabAudio.gameObject, flexWidth: 1f);
            _tabDisplay = UiFactory.CreateButton("TabDisplay", tabs, "Display", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SwitchTab(SettingsTab.Display), 12, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiFactory.SetLayout(_tabDisplay.gameObject, flexWidth: 1f);
            _tabGameplay = UiFactory.CreateButton("TabGameplay", tabs, "Gameplay", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SwitchTab(SettingsTab.Gameplay), 12, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiFactory.SetLayout(_tabGameplay.gameObject, flexWidth: 1f);
            _tabControls = UiFactory.CreateButton("TabControls", tabs, "Controls", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SwitchTab(SettingsTab.Controls), 12, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiFactory.SetLayout(_tabControls.gameObject, flexWidth: 1f);

            // Content container
            RectTransform contentHost = UiFactory.CreateRect("TabContent", col);
            UiFactory.SetLayout(contentHost.gameObject, flexHeight: 1f);

            _audioPane = BuildAudioPane(contentHost);
            _displayPane = BuildDisplayPane(contentHost);
            _gameplayPane = BuildGameplayPane(contentHost);
            _controlsPane = BuildControlsPane(contentHost);

            // Settings Footer
            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);
            RectTransform footer = UiFactory.CreateRow("SettingsFooter", col, 8f, TextAnchor.MiddleLeft);
            Text hint = UiFactory.CreateLabel("Hint", footer, "Changes save automatically.", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft);
            hint.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(hint.gameObject, flexWidth: 1f, minHeight: 24f, prefHeight: 24f);

            UiFactory.CreateButton(
                "ResetDefaultsBtn",
                footer,
                "Reset Defaults",
                UiTheme.WarningBtn,
                UiTheme.TextPrimary,
                OnResetDefaultsClicked,
                11,
                132f,
                30f,
                UiTheme.Warning,
                FontStyle.Bold);
        }

        private GameObject BuildAudioPane(RectTransform parent)
        {
            RectTransform pane = UiFactory.CreateColumn("AudioPane", parent, 10f, new RectOffset(2, 2, 2, 2));
            UiFactory.Stretch(pane);

            // Master Mute Card
            RectTransform muteCard = UiFactory.CreateCard("MuteCard", pane, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(14, 14, 12, 12), 6f, horizontal: true);
            RectTransform muteTextCol = UiFactory.CreateColumn("Text", muteCard, 2f);
            UiFactory.SetLayout(muteTextCol.gameObject, flexWidth: 1f);
            Text muteTitle = UiFactory.CreateLabel("Title", muteTextCol, "Master Audio", UiTheme.FontBody, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            muteTitle.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(muteTitle.gameObject, minHeight: 20f, prefHeight: 20f);
            Text muteSub = UiFactory.CreateLabel("Sub", muteTextCol, "Mute all procedural ambient music and UI/world sound effects.", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft);
            muteSub.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(muteSub.gameObject, minHeight: 16f, prefHeight: 16f);
            _btnMuteToggle = UiFactory.CreateButton("MuteToggle", muteCard, "Mute All", UiIcons.SoundOn, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnMuteToggleClicked, 11, 116f, 32f, UiTheme.BorderSubtle, FontStyle.Bold, 13f);

            // Music Slider Card
            RectTransform musicCard = UiFactory.CreateCard("MusicCard", pane, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(14, 14, 12, 12), 8f);
            RectTransform musicHdr = UiFactory.CreateRow("Hdr", musicCard, 6f, TextAnchor.MiddleLeft);
            Text musicLbl = UiFactory.CreateLabel("Lbl", musicHdr, "Music Volume", UiTheme.FontBody, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            musicLbl.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(musicLbl.gameObject, flexWidth: 1f, minHeight: 20f, prefHeight: 20f);
            _musicValLabel = UiFactory.CreateLabel("Val", musicHdr, "70%", UiTheme.FontBody, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            _musicValLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_musicValLabel.gameObject, minWidth: 52f, prefWidth: 56f, minHeight: 20f, prefHeight: 20f);
            _musicSlider = UiFactory.CreateSlider("MusicSlider", musicCard, 0f, 1f, GameSettingsService.DefaultMusicVolume, OnMusicSliderChanged, false, 22f);

            // SFX Slider Card
            RectTransform sfxCard = UiFactory.CreateCard("SfxCard", pane, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(14, 14, 12, 12), 8f);
            RectTransform sfxHdr = UiFactory.CreateRow("Hdr", sfxCard, 6f, TextAnchor.MiddleLeft);
            Text sfxLbl = UiFactory.CreateLabel("Lbl", sfxHdr, "Sound Effects Volume", UiTheme.FontBody, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            sfxLbl.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(sfxLbl.gameObject, flexWidth: 1f, minHeight: 20f, prefHeight: 20f);
            _sfxValLabel = UiFactory.CreateLabel("Val", sfxHdr, "80%", UiTheme.FontBody, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            _sfxValLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_sfxValLabel.gameObject, minWidth: 52f, prefWidth: 56f, minHeight: 20f, prefHeight: 20f);
            _sfxSlider = UiFactory.CreateSlider("SfxSlider", sfxCard, 0f, 1f, GameSettingsService.DefaultSfxVolume, OnSfxSliderChanged, false, 22f);

            return pane.gameObject;
        }

        private GameObject BuildDisplayPane(RectTransform parent)
        {
            RectTransform scroll = UiFactory.CreateScrollView("DisplayScroll", parent, out RectTransform content, out _, 10f);
            UiFactory.Stretch(scroll);

            // Display Mode
            RectTransform modeCard = CreateSectionCard(content, "DISPLAY MODE");
            RectTransform modeRow = UiFactory.CreateRow("ModeRow", modeCard, 6f);
            _btnModeFullscreen = CreateFlexToggleButton(modeRow, "Fullscreen", () =>
            {
                GameSettingsService.SetDisplayMode(FullScreenMode.ExclusiveFullScreen);
                RefreshDisplayUi();
            });
            _btnModeBorderless = CreateFlexToggleButton(modeRow, "Borderless", () =>
            {
                GameSettingsService.SetDisplayMode(FullScreenMode.FullScreenWindow);
                RefreshDisplayUi();
            });
            _btnModeWindowed = CreateFlexToggleButton(modeRow, "Windowed", () =>
            {
                GameSettingsService.SetDisplayMode(FullScreenMode.Windowed);
                RefreshDisplayUi();
            });

            // Resolution
            RectTransform resCard = CreateSectionCard(content, "RESOLUTION");
            (int w, int h)[] presets =
            {
                (1280, 720),
                (1600, 900),
                (1920, 1080),
                (2560, 1440),
                (3840, 2160)
            };
            RectTransform resRow1 = UiFactory.CreateRow("ResRow1", resCard, 6f);
            RectTransform resRow2 = UiFactory.CreateRow("ResRow2", resCard, 6f);
            _resButtons.Clear();
            for (int i = 0; i < presets.Length; i++)
            {
                int w = presets[i].w;
                int h = presets[i].h;
                RectTransform targetRow = i < 3 ? resRow1 : resRow2;
                Button btn = CreateFlexToggleButton(targetRow, w + "\u00D7" + h, () =>
                {
                    GameSettingsService.SetResolution(w, h);
                    RefreshDisplayUi();
                });
                _resButtons.Add((w, h, btn));
            }

            // VSync
            RectTransform vsyncCard = CreateSectionCard(content, "VSYNC");
            RectTransform vsyncRow = UiFactory.CreateRow("VSyncRow", vsyncCard, 6f);
            _btnVsyncOn = CreateFlexToggleButton(vsyncRow, "On", () =>
            {
                GameSettingsService.SetVSync(true);
                RefreshDisplayUi();
            });
            _btnVsyncOff = CreateFlexToggleButton(vsyncRow, "Off", () =>
            {
                GameSettingsService.SetVSync(false);
                RefreshDisplayUi();
            });

            // Target FPS
            RectTransform fpsCard = CreateSectionCard(content, "FRAME RATE CAP");
            RectTransform fpsRow = UiFactory.CreateRow("FpsRow", fpsCard, 6f);
            int[] fpsChoices = { 30, 60, 120, -1 };
            _fpsButtons.Clear();
            for (int i = 0; i < fpsChoices.Length; i++)
            {
                int fps = fpsChoices[i];
                string label = fps < 0 ? "Uncapped" : fps.ToString();
                Button btn = CreateFlexToggleButton(fpsRow, label, () =>
                {
                    GameSettingsService.SetTargetFps(fps);
                    RefreshDisplayUi();
                });
                _fpsButtons.Add((fps, btn));
            }

            // Quality
            string[] names = QualitySettings.names;
            if (names != null && names.Length > 0)
            {
                RectTransform qualCard = CreateSectionCard(content, "GRAPHICS QUALITY");
                _qualityButtons.Clear();
                RectTransform currentRow = null;
                for (int i = 0; i < names.Length; i++)
                {
                    if (i % 3 == 0)
                    {
                        currentRow = UiFactory.CreateRow("QualRow_" + (i / 3), qualCard, 6f);
                    }

                    int idx = i;
                    Button btn = CreateFlexToggleButton(currentRow, names[i], () =>
                    {
                        GameSettingsService.SetQualityLevel(idx);
                        RefreshDisplayUi();
                    });
                    _qualityButtons.Add(btn);
                }
            }

            return scroll.gameObject;
        }

        private GameObject BuildGameplayPane(RectTransform parent)
        {
            RectTransform scroll = UiFactory.CreateScrollView("GameplayScroll", parent, out RectTransform content, out _, 10f);
            UiFactory.Stretch(scroll);

            // Camera Pan Speed
            RectTransform panCard = CreateSectionCard(content, "CAMERA PAN SPEED");
            RectTransform panHdr = UiFactory.CreateRow("Hdr", panCard, 6f, TextAnchor.MiddleLeft);
            Text panDesc = UiFactory.CreateLabel("Desc", panHdr, "Multiplier for WASD and Arrow key panning", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft);
            panDesc.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(panDesc.gameObject, flexWidth: 1f, minHeight: 18f, prefHeight: 18f);
            _panValLabel = UiFactory.CreateLabel("Val", panHdr, "1.00\u00D7", UiTheme.FontBody, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            _panValLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_panValLabel.gameObject, minWidth: 56f, prefWidth: 60f, minHeight: 20f, prefHeight: 20f);
            _panSlider = UiFactory.CreateSlider("PanSlider", panCard, 0.5f, 2.0f, GameSettingsService.DefaultCamPanMult, v =>
            {
                GameSettingsService.SetCameraPanMultiplier(v, _root != null ? _root.CameraController : null);
                if (_panValLabel != null) _panValLabel.text = GameSettingsService.CameraPanMultiplier.ToString("0.00") + "\u00D7";
            }, false, 22f);

            // Camera Zoom Speed
            RectTransform zoomCard = CreateSectionCard(content, "CAMERA ZOOM SPEED");
            RectTransform zoomHdr = UiFactory.CreateRow("Hdr", zoomCard, 6f, TextAnchor.MiddleLeft);
            Text zoomDesc = UiFactory.CreateLabel("Desc", zoomHdr, "Multiplier for mouse wheel zoom responsiveness", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft);
            zoomDesc.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(zoomDesc.gameObject, flexWidth: 1f, minHeight: 18f, prefHeight: 18f);
            _zoomValLabel = UiFactory.CreateLabel("Val", zoomHdr, "1.00\u00D7", UiTheme.FontBody, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            _zoomValLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_zoomValLabel.gameObject, minWidth: 56f, prefWidth: 60f, minHeight: 20f, prefHeight: 20f);
            _zoomSlider = UiFactory.CreateSlider("ZoomSlider", zoomCard, 0.5f, 2.0f, GameSettingsService.DefaultCamZoomMult, v =>
            {
                GameSettingsService.SetCameraZoomMultiplier(v, _root != null ? _root.CameraController : null);
                if (_zoomValLabel != null) _zoomValLabel.text = GameSettingsService.CameraZoomMultiplier.ToString("0.00") + "\u00D7";
            }, false, 22f);

            // Projection
            RectTransform projCard = CreateSectionCard(content, "CAMERA PROJECTION");
            RectTransform projRow = UiFactory.CreateRow("ProjRow", projCard, 6f);
            _btnProjPersp = CreateFlexToggleButton(projRow, "Perspective", () =>
            {
                GameSettingsService.SetCameraOrthographic(false, _root != null ? _root.CameraController : null);
                RefreshGameplayUi();
            });
            _btnProjOrtho = CreateFlexToggleButton(projRow, "Orthographic", () =>
            {
                GameSettingsService.SetCameraOrthographic(true, _root != null ? _root.CameraController : null);
                RefreshGameplayUi();
            });

            // Show Walls
            RectTransform wallsCard = CreateSectionCard(content, "SHOW WALLS");
            RectTransform wallsRow = UiFactory.CreateRow("WallsRow", wallsCard, 6f);
            _btnWallsOn = CreateFlexToggleButton(wallsRow, "Visible", () =>
            {
                GameSettingsService.SetShowWalls(true, _root != null ? _root.OverlayController : null);
                RefreshGameplayUi();
            });
            _btnWallsOff = CreateFlexToggleButton(wallsRow, "Hidden", () =>
            {
                GameSettingsService.SetShowWalls(false, _root != null ? _root.OverlayController : null);
                RefreshGameplayUi();
            });

            // Room Labels
            RectTransform labelsCard = CreateSectionCard(content, "ROOM LABELS");
            RectTransform labelsRow = UiFactory.CreateRow("LabelsRow", labelsCard, 6f);
            _btnLabelsOn = CreateFlexToggleButton(labelsRow, "Visible", () =>
            {
                GameSettingsService.SetShowLabels(true, _root != null ? _root.OverlayController : null);
                RefreshGameplayUi();
            });
            _btnLabelsOff = CreateFlexToggleButton(labelsRow, "Hidden", () =>
            {
                GameSettingsService.SetShowLabels(false, _root != null ? _root.OverlayController : null);
                RefreshGameplayUi();
            });

            // Auto Wall Cutaway
            RectTransform cutCard = CreateSectionCard(content, "AUTO WALL CUTAWAY");
            RectTransform cutRow = UiFactory.CreateRow("CutRow", cutCard, 6f);
            _btnCutawayOn = CreateFlexToggleButton(cutRow, "Enabled", () =>
            {
                GameSettingsService.SetAutoWallCutaway(true, _root != null ? _root.OverlayController : null);
                RefreshGameplayUi();
            });
            _btnCutawayOff = CreateFlexToggleButton(cutRow, "Disabled", () =>
            {
                GameSettingsService.SetAutoWallCutaway(false, _root != null ? _root.OverlayController : null);
                RefreshGameplayUi();
            });

            return scroll.gameObject;
        }

        private GameObject BuildControlsPane(RectTransform parent)
        {
            RectTransform scroll = UiFactory.CreateScrollView("ControlsScroll", parent, out RectTransform content, out _, 6f);
            UiFactory.Stretch(scroll);

            AddBindingRow(content, "WASD / Arrows", "Pan camera across the hotel plot");
            AddBindingRow(content, "Right / Mid Drag", "Drag-pan the camera smoothly");
            AddBindingRow(content, "Mouse Wheel", "Zoom camera in and out");
            AddBindingRow(content, "Q / E", "Rotate camera \u00B145\u00B0 around focus point");
            AddBindingRow(content, "Space", "Pause or resume simulation time");
            AddBindingRow(content, "1 / 2 / 3", "Set simulation speed (1\u00D7 / 2\u00D7 / 4\u00D7)");
            AddBindingRow(content, "F1 \u2013 F6", "Open Finance, Market, Loans, Staff, Reviews, Progression");
            AddBindingRow(content, "0 / 6", "Toggle walls visibility / room labels");
            AddBindingRow(content, "7 / 8 / 9", "Cycle Quality / Condition / Connectivity overlays");
            AddBindingRow(content, "R / Tab", "Rotate placement ghost / cycle door side");
            AddBindingRow(content, "Ctrl+Z / Ctrl+Y", "Undo / Redo last build command");
            AddBindingRow(content, "Esc", "Close active modal, tool, drawer, or toggle Pause Menu");

            return scroll.gameObject;
        }

        private static RectTransform CreateSectionCard(RectTransform parent, string heading)
        {
            RectTransform card = UiFactory.CreateCard(heading + "_Card", parent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(12, 12, 10, 10), 6f);
            Text hdr = UiFactory.CreateLabel("Hdr", card, heading, 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            hdr.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(hdr.gameObject, minHeight: 16f, prefHeight: 16f);
            return card;
        }

        private static Button CreateFlexToggleButton(RectTransform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            Button btn = UiFactory.CreateButton("Btn_" + label, parent, label, UiTheme.BtnNeutral, UiTheme.TextSecondary, onClick, 11, 0f, 30f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiFactory.SetLayout(btn.gameObject, flexWidth: 1f);
            return btn;
        }

        private static void AddBindingRow(RectTransform parent, string keyText, string description)
        {
            RectTransform card = UiFactory.CreateCard("Bind_" + keyText, parent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 7, 7), 10f, horizontal: true);
            RectTransform badge = UiFactory.CreateBadge("Key", card, keyText, UiTheme.AccentSoft, UiTheme.Info, 10, 22f);
            UiFactory.SetLayout(badge.gameObject, minWidth: 132f, prefWidth: 140f, minHeight: 22f, prefHeight: 22f);
            Text desc = UiFactory.CreateLabel("Desc", card, description, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft);
            desc.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(desc.gameObject, flexWidth: 1f, minHeight: 22f, prefHeight: 22f);
        }

        public void OpenAsPauseMenu()
        {
            if (_backdropGo == null) return;
            _isPauseMode = true;
            _onClosed = null;
            _modalRt.sizeDelta = new Vector2(900f, 600f);
            _pauseRailGo.SetActive(true);
            _railDividerGo.SetActive(true);
            _headerTitle.text = "PAUSED  \u00B7  SETTINGS";
            UiFactory.SetButtonText(_btnClose, "Resume [Esc]");

            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            EnsureAudioSubscription();
            SwitchTab(_activeTab);
            RefreshSettingsUi();
        }

        public void OpenAsSettingsOnly(Action onClosed = null)
        {
            if (_backdropGo == null) return;
            _isPauseMode = false;
            _onClosed = onClosed;
            _modalRt.sizeDelta = new Vector2(680f, 580f);
            _pauseRailGo.SetActive(false);
            _railDividerGo.SetActive(false);
            _headerTitle.text = "SETTINGS";
            UiFactory.SetButtonText(_btnClose, "Close [Esc]");

            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            EnsureAudioSubscription();
            SwitchTab(_activeTab);
            RefreshSettingsUi();
        }

        public void Close(bool invokeOnClosed = true)
        {
            if (_backdropGo != null && _backdropGo.activeSelf)
            {
                _backdropGo.SetActive(false);
            }

            Action cb = _onClosed;
            _onClosed = null;
            if (invokeOnClosed && cb != null)
            {
                cb();
            }
        }

        public void RefreshSettingsUi()
        {
            SyncAudioUi();
            RefreshDisplayUi();
            RefreshGameplayUi();
        }

        private void SwitchTab(SettingsTab tab)
        {
            _activeTab = tab;
            if (_audioPane != null) _audioPane.SetActive(tab == SettingsTab.Audio);
            if (_displayPane != null) _displayPane.SetActive(tab == SettingsTab.Display);
            if (_gameplayPane != null) _gameplayPane.SetActive(tab == SettingsTab.Gameplay);
            if (_controlsPane != null) _controlsPane.SetActive(tab == SettingsTab.Controls);

            StyleTab(_tabAudio, tab == SettingsTab.Audio);
            StyleTab(_tabDisplay, tab == SettingsTab.Display);
            StyleTab(_tabGameplay, tab == SettingsTab.Gameplay);
            StyleTab(_tabControls, tab == SettingsTab.Controls);
        }

        private static void StyleTab(Button btn, bool active)
        {
            if (btn == null) return;
            UiFactory.SetButtonStyle(
                btn,
                active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private static void StyleChoice(Button btn, bool active)
        {
            if (btn == null) return;
            UiFactory.SetButtonStyle(
                btn,
                active ? UiTheme.AccentSoft : UiTheme.BtnNeutral,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void RefreshDisplayUi()
        {
            FullScreenMode mode = GameSettingsService.DisplayMode;
            StyleChoice(_btnModeFullscreen, mode == FullScreenMode.ExclusiveFullScreen);
            StyleChoice(_btnModeBorderless, mode == FullScreenMode.FullScreenWindow);
            StyleChoice(_btnModeWindowed, mode == FullScreenMode.Windowed);

            int curW = GameSettingsService.ResolutionWidth;
            int curH = GameSettingsService.ResolutionHeight;
            for (int i = 0; i < _resButtons.Count; i++)
            {
                var entry = _resButtons[i];
                StyleChoice(entry.btn, entry.w == curW && entry.h == curH);
            }

            bool vsync = GameSettingsService.VSyncEnabled;
            StyleChoice(_btnVsyncOn, vsync);
            StyleChoice(_btnVsyncOff, !vsync);

            int fps = GameSettingsService.TargetFps;
            for (int i = 0; i < _fpsButtons.Count; i++)
            {
                var entry = _fpsButtons[i];
                StyleChoice(entry.btn, entry.fps == fps);
            }

            int qual = GameSettingsService.QualityLevel;
            for (int i = 0; i < _qualityButtons.Count; i++)
            {
                StyleChoice(_qualityButtons[i], i == qual);
            }
        }

        private void RefreshGameplayUi()
        {
            float pan = GameSettingsService.CameraPanMultiplier;
            float zoom = GameSettingsService.CameraZoomMultiplier;
            if (_panSlider != null) _panSlider.SetValueWithoutNotify(pan);
            if (_panValLabel != null) _panValLabel.text = pan.ToString("0.00") + "\u00D7";
            if (_zoomSlider != null) _zoomSlider.SetValueWithoutNotify(zoom);
            if (_zoomValLabel != null) _zoomValLabel.text = zoom.ToString("0.00") + "\u00D7";

            IsometricCameraController cam = _root != null ? _root.CameraController : null;
            bool ortho = cam != null ? cam.IsOrthographic : GameSettingsService.CameraOrthographic;
            StyleChoice(_btnProjPersp, !ortho);
            StyleChoice(_btnProjOrtho, ortho);

            OverlayController overlay = _root != null ? _root.OverlayController : null;
            bool showWalls = overlay != null ? !overlay.WallsHidden : GameSettingsService.ShowWalls;
            bool showLabels = overlay != null ? overlay.LabelsVisible : GameSettingsService.ShowLabels;
            bool cutaway = overlay != null ? overlay.WallDuckingEnabled : GameSettingsService.AutoWallCutaway;

            StyleChoice(_btnWallsOn, showWalls);
            StyleChoice(_btnWallsOff, !showWalls);
            StyleChoice(_btnLabelsOn, showLabels);
            StyleChoice(_btnLabelsOff, !showLabels);
            StyleChoice(_btnCutawayOn, cutaway);
            StyleChoice(_btnCutawayOff, !cutaway);
        }

        private void OnEnable()
        {
            EnsureAudioSubscription();
            SyncAudioUi();
        }

        private void OnDisable()
        {
            UnsubscribeAudio();
        }

        private void EnsureAudioSubscription()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr == null || ReferenceEquals(mgr, _subscribedAudio)) return;
            UnsubscribeAudio();
            _subscribedAudio = mgr;
            _subscribedAudio.OnAudioSettingsChanged += SyncAudioUi;
        }

        private void UnsubscribeAudio()
        {
            if (_subscribedAudio != null)
            {
                _subscribedAudio.OnAudioSettingsChanged -= SyncAudioUi;
                _subscribedAudio = null;
            }
        }

        private void SyncAudioUi()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            bool muted = mgr != null && mgr.Muted;
            float music = mgr != null ? mgr.MusicVolume : GameSettingsService.DefaultMusicVolume;
            float sfx = mgr != null ? mgr.SfxVolume : GameSettingsService.DefaultSfxVolume;

            if (_musicSlider != null) _musicSlider.SetValueWithoutNotify(music);
            if (_sfxSlider != null) _sfxSlider.SetValueWithoutNotify(sfx);
            if (_musicValLabel != null) _musicValLabel.text = Mathf.RoundToInt(music * 100f) + "%";
            if (_sfxValLabel != null) _sfxValLabel.text = Mathf.RoundToInt(sfx * 100f) + "%";

            if (_btnMuteToggle != null)
            {
                UiFactory.SetButtonStyle(
                    _btnMuteToggle,
                    muted ? UiTheme.DangerBtn : UiTheme.BtnNeutral,
                    muted ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                    muted ? UiTheme.Danger : UiTheme.BorderSubtle,
                    muted ? "Unmute" : "Mute All");
                UiFactory.SetButtonIcon(
                    _btnMuteToggle,
                    muted ? UiIcons.SoundOff : UiIcons.SoundOn,
                    muted ? UiTheme.TextPrimary : UiTheme.TextSecondary);
            }
        }

        private void OnMuteToggleClicked()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr == null) return;
            EnsureAudioSubscription();
            mgr.ToggleMute();
            SyncAudioUi();
        }

        private void OnMusicSliderChanged(float value)
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr == null) return;
            EnsureAudioSubscription();
            mgr.SetMusicVolume(value);
            if (_musicValLabel != null) _musicValLabel.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        private void OnSfxSliderChanged(float value)
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr == null) return;
            EnsureAudioSubscription();
            mgr.SetSfxVolume(value);
            if (_sfxValLabel != null) _sfxValLabel.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        private void OnResetDefaultsClicked()
        {
            GameSettingsService.ResetToDefaults(
                _root != null ? _root.CameraController : null,
                _root != null ? _root.OverlayController : null);
            RefreshSettingsUi();
            if (_root != null) _root.RefreshAll();
        }

        private void OnCloseClicked()
        {
            if (_isPauseMode)
            {
                if (_root != null) _root.ResumeFromPauseMenu();
            }
            else
            {
                Close(true);
                if (_root != null) _root.SyncInputBlocking();
            }
        }
    }
}

using Hotelium.Presentation.World;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Persistent bottom-right world lens and view-toggle pod inspired by Mad Games Tycoon 2's
    /// heatmap filter buttons (Quality, Condition, Occupancy, Connectivity, Maintenance + Walls/Labels).
    /// </summary>
    public sealed class WorldLensBarView : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Button[] _lensButtons;
        private OverlayMode[] _lensModes;
        private Color[] _lensColors;
        private Button _btnWalls;
        private Button _btnLabels;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform pod = UiFactory.CreatePanel(
                "WorldLensBar",
                parent,
                UiTheme.BgPanelDark,
                UiTheme.BorderStrong,
                1.5f,
                true,
                12,
                true);
            pod.anchorMin = new Vector2(1f, 0f);
            pod.anchorMax = new Vector2(1f, 0f);
            pod.pivot = new Vector2(1f, 0f);
            pod.anchoredPosition = new Vector2(-12f, UiTheme.BottomMargin);
            pod.sizeDelta = new Vector2(UiTheme.LiveSidebarWidth, UiTheme.WorldLensBarHeight);

            RectTransform fill = UiFactory.GetPanelFill(pod);
            var hlg = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(8, 8, 6, 6);
            hlg.spacing = 4f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _lensModes = new[]
            {
                OverlayMode.Quality,
                OverlayMode.RoomCondition,
                OverlayMode.Occupancy,
                OverlayMode.Connectivity,
                OverlayMode.Maintenance
            };

            _lensColors = new[]
            {
                UiTheme.AccentGold,
                UiTheme.Success,
                UiTheme.Info,
                UiTheme.CatStaff,
                UiTheme.Warning
            };

            Sprite[] icons =
            {
                UiIcons.Star,
                UiIcons.Broom,
                UiIcons.Bed,
                UiIcons.Door,
                UiIcons.Wrench
            };

            string[] titles =
            {
                "Quality Heatmap",
                "Cleanliness & Wear",
                "Occupancy",
                "Connectivity",
                "Maintenance"
            };

            string[] bodies =
            {
                "Inspect room decor & star ratings",
                "Inspect dirty & worn guest rooms",
                "See occupied, free, and closed rooms",
                "Verify corridor & reception access",
                "Spot Out-of-Service & Out-of-Order rooms"
            };

            string[] hotkeys = { "7", "8", null, null, null };

            _lensButtons = new Button[_lensModes.Length];
            for (int i = 0; i < _lensModes.Length; i++)
            {
                OverlayMode captured = _lensModes[i];
                Color col = _lensColors[i];
                Button btn = UiFactory.CreateButton(
                    "Lens_" + captured,
                    fill,
                    string.Empty,
                    icons[i],
                    UiTheme.BtnNeutral,
                    col,
                    () => OnLensClicked(captured),
                    10,
                    30f,
                    38f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold,
                    16f);
                UiTooltipTrigger.Attach(btn.gameObject, titles[i], bodies[i], hotkeys[i]);
                _lensButtons[i] = btn;
            }

            UiFactory.CreateDivider(fill, UiTheme.BorderStrong, 1f, false);

            _btnWalls = UiFactory.CreateButton(
                "ToggleWallsBtn",
                fill,
                string.Empty,
                UiIcons.Walls,
                UiTheme.AccentSoft,
                UiTheme.Info,
                OnWallsClicked,
                10,
                28f,
                38f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                15f);
            UiTooltipTrigger.Attach(_btnWalls.gameObject, "Toggle Walls", "Show or hide interior walls", "0");

            _btnLabels = UiFactory.CreateButton(
                "ToggleLabelsBtn",
                fill,
                string.Empty,
                UiIcons.Labels,
                UiTheme.AccentSoft,
                UiTheme.Info,
                OnLabelsClicked,
                10,
                28f,
                38f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                15f);
            UiTooltipTrigger.Attach(_btnLabels.gameObject, "Toggle Labels", "Show or hide room name tags", "6");

            Refresh(OverlayMode.None, false, true);
        }

        public void Refresh(OverlayMode mode, bool wallsHidden, bool labelsVisible)
        {
            if (_lensButtons != null)
            {
                for (int i = 0; i < _lensButtons.Length && i < _lensModes.Length; i++)
                {
                    bool active = mode == _lensModes[i];
                    Color col = _lensColors[i];
                    Color bg = active
                        ? Color.Lerp(UiTheme.BgCard, col, 0.34f)
                        : UiTheme.BtnNeutral;
                    Color iconCol = active ? UiTheme.TextPrimary : col;
                    Color border = active ? UiTheme.BorderAccent : UiTheme.BorderSubtle;
                    UiFactory.SetButtonStyle(_lensButtons[i], bg, iconCol, border);
                }
            }

            if (_btnWalls != null)
            {
                bool wallsOn = !wallsHidden;
                UiFactory.SetButtonStyle(
                    _btnWalls,
                    wallsOn ? UiTheme.AccentSoft : UiTheme.BtnNeutral,
                    wallsOn ? UiTheme.TextPrimary : UiTheme.TextMuted,
                    wallsOn ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            }

            if (_btnLabels != null)
            {
                UiFactory.SetButtonStyle(
                    _btnLabels,
                    labelsVisible ? UiTheme.AccentSoft : UiTheme.BtnNeutral,
                    labelsVisible ? UiTheme.TextPrimary : UiTheme.TextMuted,
                    labelsVisible ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            }
        }

        private void OnLensClicked(OverlayMode mode)
        {
            if (_root == null || _root.OverlayController == null)
            {
                return;
            }

            OverlayMode next = _root.OverlayController.CurrentMode == mode ? OverlayMode.None : mode;
            _root.OverlayController.SetMode(next);
        }

        private void OnWallsClicked()
        {
            if (_root != null)
            {
                _root.ToggleWallsOverlay();
            }
        }

        private void OnLabelsClicked()
        {
            if (_root != null)
            {
                _root.ToggleLabelsOverlay();
            }
        }
    }
}

using System;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Presentation.Audio;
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
        public event Action OnOpenResearchRequested;

        private HoteliumUiRoot _root;
        private Button[] _lensButtons;
        private OverlayMode[] _lensModes;
        private Color[] _lensColors;
        private Button _btnWalls;
        private Button _btnLabels;

        // Floor Switcher docked directly above WorldLensBar
        private HotelWorldView _worldView;
        private RectTransform _floorBarFill;
        private Button _btnFloorDown;
        private Button _btnFloorUp;
        private Button _btnAddFloor;
        private Text _floorReadout;
        private readonly System.Collections.Generic.List<Button> _floorButtons = new System.Collections.Generic.List<Button>();
        private int _cachedUnlockedFloors = -1;
        private int _cachedMaxFloors = -1;
        private bool _cachedNextResearchUnlocked;
        private decimal _cachedNextFloorCost = -1m;
        private int _cachedActiveFloor = -1;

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

            BuildFloorSwitcher(parent);
            Refresh(OverlayMode.None, false, true);
        }

        private void BuildFloorSwitcher(RectTransform parent)
        {
            RectTransform bar = UiFactory.CreatePanel(
                "FloorSwitcherBar",
                parent,
                UiTheme.BgPanelDark,
                UiTheme.BorderStrong,
                1.5f,
                true,
                10,
                true);
            bar.anchorMin = new Vector2(1f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(1f, 0f);
            bar.anchoredPosition = new Vector2(-12f, UiTheme.BottomMargin + UiTheme.WorldLensBarHeight + 8f);
            bar.sizeDelta = new Vector2(UiTheme.LiveSidebarWidth, 38f);

            _floorBarFill = UiFactory.GetPanelFill(bar);
            var hlg = _floorBarFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 4, 4);
            hlg.spacing = 3f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _btnFloorDown = UiFactory.CreateButton(
                "FloorDownBtn",
                _floorBarFill,
                string.Empty,
                UiIcons.ArrowDown,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                () => StepFloor(-1),
                9,
                24f,
                28f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                12f);
            UiTooltipTrigger.Attach(_btnFloorDown.gameObject, "Floor Down", "Switch to lower floor", "PgDn / [");

            _floorReadout = UiFactory.CreateLabel("FloorReadout", _floorBarFill, "F1", 10, UiTheme.TextSecondary, TextAnchor.MiddleCenter, FontStyle.Bold);
            _floorReadout.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_floorReadout.gameObject, minWidth: 22f, prefWidth: 24f);

            _btnFloorUp = UiFactory.CreateButton(
                "FloorUpBtn",
                _floorBarFill,
                string.Empty,
                UiIcons.ArrowUp,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                () => StepFloor(1),
                9,
                24f,
                28f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                12f);
            UiTooltipTrigger.Attach(_btnFloorUp.gameObject, "Floor Up", "Switch to upper floor", "PgUp / ]");

            UiFactory.CreateDivider(_floorBarFill, UiTheme.BorderStrong, 1f, false);

            _btnAddFloor = UiFactory.CreateButton(
                "AddFloorBtn",
                _floorBarFill,
                "+F2",
                UiTheme.AccentSoft,
                UiTheme.TextPrimary,
                OnAddFloorClicked,
                9,
                74f,
                28f,
                UiTheme.BorderAccent,
                FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnAddFloor.gameObject, "Build Floor", "Unlock an additional floor above");
        }

        private void OnDisable()
        {
            if (_worldView != null)
            {
                _worldView.OnActiveFloorChanged -= HandleActiveFloorChanged;
                _worldView.OnGridSynced -= HandleGridSynced;
            }
        }

        private void EnsureWorldView()
        {
            if (_worldView != null)
            {
                return;
            }

            _worldView = FindAnyObjectByType<HotelWorldView>();
            if (_worldView != null)
            {
                _worldView.OnActiveFloorChanged -= HandleActiveFloorChanged;
                _worldView.OnActiveFloorChanged += HandleActiveFloorChanged;
                _worldView.OnGridSynced -= HandleGridSynced;
                _worldView.OnGridSynced += HandleGridSynced;
            }
        }

        private void HandleActiveFloorChanged(int floorIndex)
        {
            RefreshFloorSwitcher();
        }

        private void HandleGridSynced(FloorGridReadModel grid)
        {
            RefreshFloorSwitcher();
        }

        public void Refresh(OverlayMode mode, bool wallsHidden, bool labelsVisible)
        {
            if (_lensButtons != null)
            {
                for (int i = 0; i < _lensButtons.Length && i < _lensModes.Length; i++)
                {
                    bool active = mode == _lensModes[i];
                    Color col = _lensColors[i];
                    Color bg = active ? UiTheme.AccentSoft : Color.clear;
                    Color iconCol = active ? col : UiTheme.TextSecondary;
                    Color border = active ? UiTheme.AccentPrimary : Color.clear;
                    UiFactory.SetButtonStyle(_lensButtons[i], bg, iconCol, border);
                }
            }

            if (_btnWalls != null)
            {
                bool wallsOn = !wallsHidden;
                UiFactory.SetButtonStyle(
                    _btnWalls,
                    wallsOn ? UiTheme.AccentSoft : Color.clear,
                    wallsOn ? UiTheme.TextPrimary : UiTheme.TextMuted,
                    wallsOn ? UiTheme.AccentPrimary : Color.clear);
            }

            if (_btnLabels != null)
            {
                UiFactory.SetButtonStyle(
                    _btnLabels,
                    labelsVisible ? UiTheme.AccentSoft : Color.clear,
                    labelsVisible ? UiTheme.TextPrimary : UiTheme.TextMuted,
                    labelsVisible ? UiTheme.AccentPrimary : Color.clear);
            }

            RefreshFloorSwitcher();
        }

        public void RefreshFloorSwitcher()
        {
            if (_floorBarFill == null)
            {
                return;
            }

            EnsureWorldView();
            FloorGridReadModel grid = _worldView != null ? _worldView.CurrentGrid : null;
            if (grid == null && _root != null && _root.Game != null && _root.Game.HasActiveGame)
            {
                grid = _root.Game.GetGridView();
            }

            int unlocked = grid != null ? Mathf.Max(1, grid.UnlockedFloors) : 1;
            int maxFloors = grid != null ? Mathf.Max(unlocked, grid.MaxFloors) : 1;
            int activeFloor = _worldView != null ? Mathf.Clamp(_worldView.ActiveFloorIndex, 0, unlocked - 1) : 0;
            bool researchUnlocked = grid != null && grid.NextFloorResearchUnlocked;
            decimal nextCost = grid != null ? grid.NextFloorCost : 0m;

            bool needsRebuild = unlocked != _cachedUnlockedFloors ||
                                maxFloors != _cachedMaxFloors;
            if (needsRebuild)
            {
                for (int i = 0; i < _floorButtons.Count; i++)
                {
                    if (_floorButtons[i] != null)
                    {
                        Destroy(_floorButtons[i].gameObject);
                    }
                }
                _floorButtons.Clear();

                int insertBase = _btnFloorDown != null ? _btnFloorDown.transform.GetSiblingIndex() + 1 : 1;
                int maxButtons = Mathf.Min(unlocked, 4);
                for (int i = 0; i < maxButtons; i++)
                {
                    int captured = i;
                    Button fb = UiFactory.CreateButton(
                        "FloorBtn_" + i,
                        _floorBarFill,
                        "F" + (i + 1),
                        UiTheme.BtnNeutral,
                        UiTheme.TextSecondary,
                        () => SelectFloor(captured),
                        9,
                        24f,
                        26f,
                        UiTheme.BorderSubtle,
                        FontStyle.Bold);
                    fb.transform.SetSiblingIndex(insertBase + i);
                    _floorButtons.Add(fb);
                }

                _cachedUnlockedFloors = unlocked;
                _cachedMaxFloors = maxFloors;
            }

            if (_floorReadout != null)
            {
                bool showCompactReadout = unlocked > 4;
                _floorReadout.gameObject.SetActive(showCompactReadout);
                _floorReadout.text = "F" + (activeFloor + 1) + "/" + unlocked;
            }

            for (int i = 0; i < _floorButtons.Count; i++)
            {
                bool isActive = i == activeFloor;
                UiFactory.SetButtonStyle(
                    _floorButtons[i],
                    isActive ? UiTheme.AccentPrimary : UiTheme.BtnNeutral,
                    isActive ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                    isActive ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            }

            if (_btnFloorDown != null)
            {
                _btnFloorDown.interactable = activeFloor > 0;
            }

            if (_btnFloorUp != null)
            {
                _btnFloorUp.interactable = activeFloor < unlocked - 1;
            }

            if (_btnAddFloor != null)
            {
                bool canShowAdd = unlocked < maxFloors;
                _btnAddFloor.gameObject.SetActive(canShowAdd);
                if (canShowAdd && (needsRebuild || researchUnlocked != _cachedNextResearchUnlocked || nextCost != _cachedNextFloorCost || activeFloor != _cachedActiveFloor))
                {
                    int nextFloorNum = unlocked + 1;
                    if (researchUnlocked)
                    {
                        string sym = "\u20AC";
                        if (_root != null && _root.Game != null && _root.Game.HasActiveGame)
                        {
                            sym = _root.Game.GetKpiSummary().CurrencySymbol;
                        }

                        string costText = nextCost >= 1000m
                            ? (sym + Mathf.RoundToInt((float)(nextCost / 1000m)) + "k")
                            : (sym + Mathf.RoundToInt((float)nextCost));
                        UiFactory.SetButtonStyle(
                            _btnAddFloor,
                            UiTheme.SuccessBtn,
                            UiTheme.TextPrimary,
                            UiTheme.Success,
                            "+F" + nextFloorNum + " " + costText);
                        UiTooltipTrigger.Attach(
                            _btnAddFloor.gameObject,
                            "Construct Floor " + nextFloorNum,
                            "Build floor " + nextFloorNum + " for " + UiTheme.FormatMoney(nextCost, sym));
                    }
                    else
                    {
                        UiFactory.SetButtonStyle(
                            _btnAddFloor,
                            UiTheme.CatResearchBg,
                            UiTheme.CatResearch,
                            UiTheme.CatResearch,
                            "F" + nextFloorNum + " (R&D)");
                        UiTooltipTrigger.Attach(
                            _btnAddFloor.gameObject,
                            "Floor " + nextFloorNum + " Locked",
                            "Research required — click to open R&D tree");
                    }
                }
            }

            _cachedNextResearchUnlocked = researchUnlocked;
            _cachedNextFloorCost = nextCost;
            _cachedActiveFloor = activeFloor;
        }

        private void StepFloor(int delta)
        {
            EnsureWorldView();
            if (_worldView == null)
            {
                return;
            }

            int next = _worldView.ActiveFloorIndex + delta;
            _worldView.SetActiveFloor(next);
            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }
        }

        private void SelectFloor(int floorIndex)
        {
            EnsureWorldView();
            if (_worldView == null)
            {
                return;
            }

            _worldView.SetActiveFloor(floorIndex);
            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }
        }

        private void OnAddFloorClicked()
        {
            EnsureWorldView();
            if (_root == null || _root.Game == null || !_root.Game.HasActiveGame)
            {
                return;
            }

            FloorGridReadModel grid = _root.Game.GetGridView();
            if (grid == null || grid.UnlockedFloors >= grid.MaxFloors)
            {
                return;
            }

            if (!grid.NextFloorResearchUnlocked)
            {
                if (HoteliumAudioManager.Instance != null)
                {
                    HoteliumAudioManager.Instance.PlayUiClick();
                }

                Action handler = OnOpenResearchRequested;
                if (handler != null)
                {
                    handler();
                }
                return;
            }

            int newFloorIndex = grid.UnlockedFloors;
            CommandResult result = _root.Game.ConstructNewFloor();
            if (!result.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null)
                {
                    HoteliumAudioManager.Instance.PlayError();
                }
                _root.ShowToast(result.ErrorMessage, ToastSeverity.Error);
                return;
            }

            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }

            _root.NotifyStateChanged();
            if (_root.SimulationHost != null)
            {
                _root.SimulationHost.MarkDirty();
            }

            if (_worldView != null)
            {
                _worldView.SetActiveFloor(newFloorIndex);
            }

            _root.ShowToast("Floor " + (newFloorIndex + 1) + " constructed!", ToastSeverity.Success);
            RefreshFloorSwitcher();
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

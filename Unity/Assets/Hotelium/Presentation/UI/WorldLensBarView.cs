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

        private const int MinVisibleFloors = 5;

        private HoteliumUiRoot _root;
        private Button[] _lensButtons;
        private OverlayMode[] _lensModes;
        private Color[] _lensColors;
        private Button _btnWalls;
        private Button _btnLabels;

        // Right-edge diegetic brass hotel elevator panel
        private HotelWorldView _worldView;
        private GameObject _elevatorPanelGo;
        private RectTransform _elevatorButtonsRoot;
        private readonly System.Collections.Generic.List<Button> _elevatorButtons = new System.Collections.Generic.List<Button>();
        private int _cachedUnlockedFloors = -1;
        private int _cachedMaxFloors = -1;
        private bool _cachedNextResearchUnlocked;
        private decimal _cachedNextFloorCost = -1m;
        private int _cachedActiveFloor = -1;
        private bool _cachedElevatorSuppressed;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            // Compact bottom-right World Lens Pod (238 x 44px)
            RectTransform pod = UiFactory.CreatePanel(
                "WorldLensBar",
                parent,
                UiTheme.BgPanelDark,
                UiTheme.BorderBrassDim,
                1f,
                true,
                5,
                true);
            pod.anchorMin = new Vector2(1f, 0f);
            pod.anchorMax = new Vector2(1f, 0f);
            pod.pivot = new Vector2(1f, 0f);
            pod.anchoredPosition = new Vector2(-16f, 12f);
            pod.sizeDelta = new Vector2(238f, 44f);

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
                OverlayMode.None,
                OverlayMode.RoomCondition,
                OverlayMode.Quality,
                OverlayMode.Occupancy
            };

            _lensColors = new[]
            {
                UiTheme.AccentGold,
                UiTheme.Success,
                UiTheme.AccentPrimary,
                UiTheme.Info
            };

            Sprite[] icons =
            {
                UiIcons.Eye,
                UiIcons.Broom,
                UiIcons.Star,
                UiIcons.Bed
            };

            string[] titles =
            {
                "Normal View",
                "Cleanliness & Wear",
                "Quality Heatmap",
                "Occupancy"
            };

            string[] bodies =
            {
                "Standard Grand Boutique architectural view",
                "Inspect dirty & worn guest rooms",
                "Inspect room decor & star ratings",
                "See occupied, free, and closed rooms"
            };

            string[] hotkeys = { null, "8", "7", null };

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
                    30f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold,
                    15f);
                UiTooltipTrigger.Attach(btn.gameObject, titles[i], bodies[i], hotkeys[i]);
                _lensButtons[i] = btn;
            }

            UiFactory.CreateDivider(fill, UiTheme.BorderBrassDim, 1f, false);

            _btnWalls = UiFactory.CreateButton(
                "ToggleWallsBtn",
                fill,
                string.Empty,
                UiIcons.Walls,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                OnWallsClicked,
                10,
                30f,
                30f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                14f);
            UiTooltipTrigger.Attach(_btnWalls.gameObject, "Toggle Walls", "Show or hide interior walls", "0");

            _btnLabels = UiFactory.CreateButton(
                "ToggleLabelsBtn",
                fill,
                string.Empty,
                UiIcons.Labels,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                OnLabelsClicked,
                10,
                30f,
                30f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                14f);
            UiTooltipTrigger.Attach(_btnLabels.gameObject, "Toggle Labels", "Show or hide room name tags", "6");

            BuildFloorElevatorPanel(parent);
            Refresh(OverlayMode.None, false, true);
        }

        public void SetElevatorVisible(bool visible)
        {
            _cachedElevatorSuppressed = !visible;
            if (_elevatorPanelGo != null)
            {
                _elevatorPanelGo.SetActive(visible);
            }
        }

        private void BuildFloorElevatorPanel(RectTransform parent)
        {
            RectTransform panel = UiFactory.CreatePanel(
                "FloorElevatorPanel",
                parent,
                UiTheme.BgPanelDark,
                UiTheme.BorderBrass,
                2f,
                true,
                5,
                true);
            panel.anchorMin = new Vector2(1f, 0.5f);
            panel.anchorMax = new Vector2(1f, 0.5f);
            panel.pivot = new Vector2(1f, 0.5f);
            panel.anchoredPosition = new Vector2(-16f, 0f);
            panel.sizeDelta = new Vector2(66f, 272f);
            _elevatorPanelGo = panel.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(panel);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 0f, new RectOffset(0, 0, 0, 0));
            UiFactory.Stretch(col);

            // Top Royal Navy header plate (22px)
            RectTransform plate = UiFactory.CreateRect("FloorPlate", col);
            UiFactory.AddImage(plate.gameObject, UiTheme.BgPanelHeader, false);
            UiFactory.SetLayout(plate.gameObject, minHeight: 22f, prefHeight: 22f);

            Text title = UiFactory.CreateLabel("Title", plate, "FLOOR", 10, UiTheme.AccentGold, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.Stretch(title.rectTransform);

            // 1px bottom brass hairline
            RectTransform line = UiFactory.CreateRect("Hairline", col);
            UiFactory.AddImage(line.gameObject, UiTheme.BorderBrassDim, false);
            UiFactory.SetLayout(line.gameObject, minHeight: 1f, prefHeight: 1f);

            // Vertical stack of beveled elevator floor buttons (F5 down to F1)
            _elevatorButtonsRoot = UiFactory.CreateColumn("Floors", col, 6f, new RectOffset(7, 7, 8, 8));
            UiFactory.SetLayout(_elevatorButtonsRoot.gameObject, flexHeight: 1f);
            var vlg = _elevatorButtonsRoot.GetComponent<VerticalLayoutGroup>();
            if (vlg != null)
            {
                vlg.childAlignment = TextAnchor.MiddleCenter;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;
            }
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
                    Color bg = active ? UiTheme.AccentPrimary : UiTheme.BtnNeutral;
                    Color iconCol = active ? UiTheme.TextDarkInk : col;
                    Color border = active ? UiTheme.AccentGold : UiTheme.BorderSubtle;
                    UiFactory.SetButtonStyle(_lensButtons[i], bg, iconCol, border);
                }
            }

            if (_btnWalls != null)
            {
                bool wallsOn = !wallsHidden;
                UiFactory.SetButtonStyle(
                    _btnWalls,
                    wallsOn ? UiTheme.BgPanelHeader : Color.clear,
                    wallsOn ? UiTheme.AccentGold : UiTheme.TextMuted,
                    wallsOn ? UiTheme.BorderBrassDim : Color.clear);
            }

            if (_btnLabels != null)
            {
                UiFactory.SetButtonStyle(
                    _btnLabels,
                    labelsVisible ? UiTheme.BgPanelHeader : Color.clear,
                    labelsVisible ? UiTheme.AccentGold : UiTheme.TextMuted,
                    labelsVisible ? UiTheme.BorderBrassDim : Color.clear);
            }

            RefreshFloorSwitcher();
        }

        public void RefreshFloorSwitcher()
        {
            if (_elevatorButtonsRoot == null)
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
            int maxFloors = grid != null ? Mathf.Max(unlocked, grid.MaxFloors) : MinVisibleFloors;
            int activeFloor = _worldView != null ? Mathf.Clamp(_worldView.ActiveFloorIndex, 0, unlocked - 1) : 0;
            bool researchUnlocked = grid != null && grid.NextFloorResearchUnlocked;
            decimal nextCost = grid != null ? grid.NextFloorCost : 0m;

            bool needsRebuild = unlocked != _cachedUnlockedFloors ||
                                maxFloors != _cachedMaxFloors ||
                                researchUnlocked != _cachedNextResearchUnlocked ||
                                nextCost != _cachedNextFloorCost ||
                                activeFloor != _cachedActiveFloor;
            if (!needsRebuild && _elevatorButtons.Count > 0)
            {
                return;
            }

            _cachedUnlockedFloors = unlocked;
            _cachedMaxFloors = maxFloors;
            _cachedNextResearchUnlocked = researchUnlocked;
            _cachedNextFloorCost = nextCost;
            _cachedActiveFloor = activeFloor;

            UiFactory.ClearChildren(_elevatorButtonsRoot);
            _elevatorButtons.Clear();

            string sym = "\u20AC";
            if (_root != null && _root.Game != null && _root.Game.HasActiveGame)
            {
                sym = _root.Game.GetKpiSummary().CurrencySymbol;
            }

            int topFloorNumber = Mathf.Max(MinVisibleFloors, unlocked);
            if (maxFloors > 0 && topFloorNumber > maxFloors)
            {
                topFloorNumber = Mathf.Max(MinVisibleFloors, maxFloors);
            }
            int bottomFloorNumber = Mathf.Max(1, topFloorNumber - MinVisibleFloors + 1);

            for (int floorNum = topFloorNumber; floorNum >= bottomFloorNumber; floorNum--)
            {
                int floorIndex = floorNum - 1;
                if (floorIndex < unlocked)
                {
                    bool isActive = floorIndex == activeFloor;
                    int captured = floorIndex;
                    Button fb = UiFactory.CreateButton(
                        "Elevator_F" + floorNum,
                        _elevatorButtonsRoot,
                        "F" + floorNum,
                        isActive ? UiTheme.AccentPrimary : UiTheme.BtnNeutral,
                        isActive ? UiTheme.TextDarkInk : UiTheme.TextPrimary,
                        () => SelectFloor(captured),
                        12,
                        48f,
                        38f,
                        isActive ? UiTheme.AccentGold : UiTheme.BorderBrassDim,
                        FontStyle.Bold);
                    UiTooltipTrigger.Attach(
                        fb.gameObject,
                        "Floor " + floorNum,
                        isActive ? "Currently viewing Floor " + floorNum : "Switch to Floor " + floorNum,
                        "PgUp / PgDn");
                    _elevatorButtons.Add(fb);
                }
                else if (floorIndex == unlocked && floorIndex < maxFloors)
                {
                    if (researchUnlocked)
                    {
                        Button buildBtn = UiFactory.CreateButton(
                            "Elevator_AddF" + floorNum,
                            _elevatorButtonsRoot,
                            "+F" + floorNum,
                            UiTheme.SuccessBtn,
                            UiTheme.TextPrimary,
                            OnAddFloorClicked,
                            11,
                            48f,
                            38f,
                            UiTheme.Success,
                            FontStyle.Bold);
                        UiTooltipTrigger.Attach(
                            buildBtn.gameObject,
                            "Construct Floor " + floorNum,
                            "Build floor " + floorNum + " for " + UiTheme.FormatMoney(nextCost, sym));
                        _elevatorButtons.Add(buildBtn);
                    }
                    else
                    {
                        Button lockBtn = UiFactory.CreateButton(
                            "Elevator_LockF" + floorNum,
                            _elevatorButtonsRoot,
                            "F" + floorNum + "\nR&D",
                            UiTheme.WarningBg,
                            UiTheme.AccentGold,
                            OnAddFloorClicked,
                            9,
                            48f,
                            38f,
                            UiTheme.BorderBrassDim,
                            FontStyle.Bold);
                        UiTooltipTrigger.Attach(
                            lockBtn.gameObject,
                            "Floor " + floorNum + " Locked",
                            "Requires Research \u2014 click to open R&D tree");
                        _elevatorButtons.Add(lockBtn);
                    }
                }
                else
                {
                    Button disabledBtn = UiFactory.CreateButton(
                        "Elevator_DisabledF" + floorNum,
                        _elevatorButtonsRoot,
                        "F" + floorNum,
                        UiTheme.BtnDisabled,
                        UiTheme.TextDisabled,
                        null,
                        11,
                        48f,
                        38f,
                        UiTheme.BorderSubtle,
                        FontStyle.Bold);
                    disabledBtn.interactable = false;
                    UiTooltipTrigger.Attach(
                        disabledBtn.gameObject,
                        "Floor " + floorNum,
                        "Build lower floors first");
                    _elevatorButtons.Add(disabledBtn);
                }
            }

            if (_elevatorPanelGo != null)
            {
                _elevatorPanelGo.SetActive(!_cachedElevatorSuppressed);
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
            if (_root.OverlayController == null) return;
            OverlayMode next = (mode != OverlayMode.None && _root.OverlayController.CurrentMode == mode)
                ? OverlayMode.None
                : mode;
            _root.OverlayController.SetMode(next);
            Refresh(next, _root.OverlayController.WallsHidden, _root.OverlayController.LabelsVisible);
            if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
        }

        private void OnWallsClicked()
        {
            if (_root.OverlayController == null) return;
            _root.ToggleWallsOverlay();
            if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
        }

        private void OnLabelsClicked()
        {
            if (_root.OverlayController == null) return;
            _root.ToggleLabelsOverlay();
            if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
        }
    }
}
using System;
using System.Collections.Generic;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.World;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Hotelium.Presentation.Build
{
    public enum BuildToolMode
    {
        Select = 0,
        PlaceRoom = 1,
        Demolish = 2
    }

    /// <summary>
    /// Handles room selection, click-drag room placement with live green/red ghost preview & cost label,
    /// door auto-picking & cycling, orientation rotation, and demolition via <see cref="IGameApplicationService"/>.
    /// Zero business rules live here — authoritative validation and ledger charges execute inside Application/Domain.
    /// </summary>
    public sealed class BuildToolController : MonoBehaviour
    {
        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private HotelWorldView _worldView;
        [SerializeField] private UnityEngine.Camera _raycastCamera;

        private BalanceConfig _previewCostFallback;
        private BuildToolMode _mode = BuildToolMode.Select;
        private RoomCategory _activeCategory = RoomCategory.GuestRoom;
        private RoomTypeId? _activeRoomTypeId;
        private bool _rotated;
        private int _doorCycleIndex;
        private bool _isDragging;
        private GridCoord _dragStartTile;
        private GridCoord _hoverTile;
        private bool _hasHoverTile;
        private RoomRect? _previewRect;
        private DoorPlacement[] _previewDoors = Array.Empty<DoorPlacement>();
        private bool _ghostIsValid;
        private decimal _estimatedCost;
        private string _ghostStatusMessage = string.Empty;

        private GameObject _ghostRoot;
        private GameObject _ghostBox;
        private Renderer _ghostBoxRenderer;
        private GameObject _ghostDoorMarker;
        private Renderer _ghostDoorRenderer;
        private TextMesh _ghostLabel;

        public BuildToolMode CurrentMode { get { return _mode; } }
        public RoomCategory ActiveCategory { get { return _activeCategory; } }
        public RoomTypeId? ActiveRoomTypeId { get { return _activeRoomTypeId; } }
        public PlacedRoomId? SelectedRoomId { get; private set; }
        public EmployeeId? SelectedEmployeeId { get; private set; }
        public ReservationId? SelectedGuestId { get; private set; }
        public bool IsRotated { get { return _rotated; } }
        public bool GhostIsValid { get { return _ghostIsValid; } }
        public decimal EstimatedCost { get { return _estimatedCost; } }
        public string GhostStatusMessage { get { return _ghostStatusMessage; } }

        public event Action<PlacedRoomId?> OnRoomSelected;
        public event Action<EmployeeId?> OnEmployeeSelected;
        public event Action<ReservationId?> OnGuestSelected;
        public event Action<BuildToolMode> OnModeChanged;
        public event Action<CommandResult> OnCommandFeedback;
        public event Action<RoomRect?, decimal, bool, string> OnGhostUpdated;

        private void Awake()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();
            if (_raycastCamera == null) _raycastCamera = UnityEngine.Camera.main;

            _previewCostFallback = BalanceConfig.CreateDefault();
            EnsureGhostObjects();
            SetGhostVisible(false);
        }

        private void OnEnable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnEscapePressed += HandleEscape;
            }
        }

        private void OnDisable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnEscapePressed -= HandleEscape;
            }
        }

        private void Update()
        {
            if (_raycastCamera == null)
            {
                _raycastCamera = UnityEngine.Camera.main;
                if (_raycastCamera == null)
                {
                    return;
                }
            }

            bool textFocused = SimulationHost.IsTextInputFocused();
            if (!textFocused && _mode == BuildToolMode.PlaceRoom)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    RotateOrientation();
                }

                if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.T))
                {
                    CycleDoorSide();
                }
            }

            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (pointerOverUi && !_isDragging)
            {
                SetGhostVisible(false);
                return;
            }

            _hasHoverTile = TryGetHoveredTile(out _hoverTile);

            switch (_mode)
            {
                case BuildToolMode.Select:
                    SetGhostVisible(false);
                    UpdateSelectMode(pointerOverUi);
                    break;
                case BuildToolMode.PlaceRoom:
                    UpdatePlaceRoomMode(pointerOverUi);
                    break;
                case BuildToolMode.Demolish:
                    UpdateDemolishMode(pointerOverUi);
                    break;
            }

            // Face world-space ghost label gently toward camera.
            if (_ghostLabel != null && _ghostLabel.gameObject.activeInHierarchy)
            {
                _ghostLabel.transform.rotation = Quaternion.LookRotation(
                    _ghostLabel.transform.position - _raycastCamera.transform.position,
                    Vector3.up);
            }
        }

        public void SetSelectMode()
        {
            _isDragging = false;
            SetModeInternal(BuildToolMode.Select);
            SetGhostVisible(false);
        }

        public void SetPlaceRoomMode(RoomCategory category, RoomTypeId? roomTypeId = null)
        {
            _isDragging = false;
            _activeCategory = category;
            _activeRoomTypeId = roomTypeId;
            _doorCycleIndex = 0;

            if (category == RoomCategory.GuestRoom && (!_activeRoomTypeId.HasValue || _activeRoomTypeId.Value.IsEmpty))
            {
                _activeRoomTypeId = FindDefaultGuestRoomTypeId();
            }

            SetModeInternal(BuildToolMode.PlaceRoom);
        }

        public void SetDemolishMode()
        {
            _isDragging = false;
            SetModeInternal(BuildToolMode.Demolish);
        }

        public void CancelBuildTool()
        {
            _isDragging = false;
            SetModeInternal(BuildToolMode.Select);
            SetGhostVisible(false);
        }

        public void RotateOrientation()
        {
            _rotated = !_rotated;
            _doorCycleIndex++;
        }

        public void CycleDoorSide()
        {
            _doorCycleIndex++;
        }

        public void ClearSelection()
        {
            if (SelectedRoomId.HasValue)
            {
                SelectedRoomId = null;
                NotifyRoomSelected(null);
            }

            if (SelectedEmployeeId.HasValue)
            {
                SelectedEmployeeId = null;
                NotifyEmployeeSelected(null);
            }

            if (SelectedGuestId.HasValue)
            {
                SelectedGuestId = null;
                NotifyGuestSelected(null);
            }
        }

        private void HandleEscape()
        {
            if (_mode != BuildToolMode.Select || _isDragging)
            {
                CancelBuildTool();
            }
            else if (SelectedRoomId.HasValue || SelectedEmployeeId.HasValue || SelectedGuestId.HasValue)
            {
                ClearSelection();
            }
        }

        private void SetModeInternal(BuildToolMode nextMode)
        {
            if (_mode == nextMode)
            {
                return;
            }

            _mode = nextMode;
            Action<BuildToolMode> handler = OnModeChanged;
            if (handler != null)
            {
                handler(_mode);
            }
        }

        private void UpdateSelectMode(bool pointerOverUi)
        {
            if (pointerOverUi || !Input.GetMouseButtonDown(0))
            {
                return;
            }

            // Raycast employees and guests FIRST (small collider radius) before rooms.
            Ray ray = _raycastCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit[] hits = Physics.SphereCastAll(ray, 0.16f, 200f);
            float bestDist = float.MaxValue;
            EmployeeId? pickedEmployee = null;
            ReservationId? pickedGuest = null;

            for (int i = 0; i < hits.Length; i++)
            {
                Transform t = hits[i].transform;
                if (t == null) continue;

                var empTarget = t.GetComponentInParent<EmployeePickerTarget>();
                if (empTarget != null && !empTarget.EmployeeId.IsEmpty && hits[i].distance < bestDist)
                {
                    bestDist = hits[i].distance;
                    pickedEmployee = empTarget.EmployeeId;
                    pickedGuest = null;
                    continue;
                }

                var guestTarget = t.GetComponentInParent<GuestPickerTarget>();
                if (guestTarget != null && !guestTarget.ReservationId.IsEmpty && hits[i].distance < bestDist)
                {
                    bestDist = hits[i].distance;
                    pickedGuest = guestTarget.ReservationId;
                    pickedEmployee = null;
                }
            }

            if (pickedEmployee.HasValue)
            {
                SelectEmployee(pickedEmployee.Value);
                return;
            }

            if (pickedGuest.HasValue)
            {
                SelectGuest(pickedGuest.Value);
                return;
            }

            if (!_hasHoverTile || _worldView == null)
            {
                ClearSelection();
                return;
            }

            PlacedRoomDto hitRoom = _worldView.GetRoomDtoAt(_hoverTile);
            PlacedRoomId? nextRoom = hitRoom != null ? hitRoom.Id : (PlacedRoomId?)null;
            SelectRoom(nextRoom);
        }

        private void SelectEmployee(EmployeeId id)
        {
            if (SelectedRoomId.HasValue)
            {
                SelectedRoomId = null;
                NotifyRoomSelected(null);
            }

            if (SelectedGuestId.HasValue)
            {
                SelectedGuestId = null;
                NotifyGuestSelected(null);
            }

            SelectedEmployeeId = id;
            NotifyEmployeeSelected(id);
        }

        private void SelectGuest(ReservationId id)
        {
            if (SelectedRoomId.HasValue)
            {
                SelectedRoomId = null;
                NotifyRoomSelected(null);
            }

            if (SelectedEmployeeId.HasValue)
            {
                SelectedEmployeeId = null;
                NotifyEmployeeSelected(null);
            }

            SelectedGuestId = id;
            NotifyGuestSelected(id);
        }

        private void SelectRoom(PlacedRoomId? roomId)
        {
            if (SelectedEmployeeId.HasValue)
            {
                SelectedEmployeeId = null;
                NotifyEmployeeSelected(null);
            }

            if (SelectedGuestId.HasValue)
            {
                SelectedGuestId = null;
                NotifyGuestSelected(null);
            }

            SelectedRoomId = roomId;
            NotifyRoomSelected(roomId);
        }

        private void UpdatePlaceRoomMode(bool pointerOverUi)
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            FloorGridReadModel grid = _worldView != null ? _worldView.CurrentGrid : null;
            if (game == null || !game.HasActiveGame || grid == null)
            {
                SetGhostVisible(false);
                return;
            }

            if (!_hasHoverTile)
            {
                if (!_isDragging)
                {
                    SetGhostVisible(false);
                }

                return;
            }

            if (!pointerOverUi && Input.GetMouseButtonDown(0))
            {
                _isDragging = true;
                _dragStartTile = ClampToGrid(_hoverTile, grid);
            }

            GridCoord clampedHover = ClampToGrid(_hoverTile, grid);
            RoomRect rect = _isDragging
                ? BuildDraggedRect(_dragStartTile, clampedHover, grid)
                : BuildSingleHoverRect(clampedHover, grid);

            EvaluatePlacementPreview(game, grid, rect);
            RenderPlaceGhost(grid, rect, game.GetKpiSummary().CurrencySymbol);

            if (_isDragging && Input.GetMouseButtonUp(0))
            {
                _isDragging = false;
                var cmd = new PlaceRoomCommand(
                    _activeCategory,
                    rect,
                    _previewDoors,
                    _activeCategory == RoomCategory.GuestRoom ? _activeRoomTypeId : null);

                CommandResult<PlacedRoomId> result = game.PlaceRoom(cmd);
                if (!result.IsSuccess)
                {
                    Debug.LogWarning("[Hotelium] PlaceRoom rejected: " + result.ErrorMessage);
                }
                else if (_simulationHost != null)
                {
                    _simulationHost.MarkDirty();
                }

                Action<CommandResult> feedbackHandler = OnCommandFeedback;
                if (feedbackHandler != null)
                {
                    feedbackHandler(result);
                }
            }
        }

        private void UpdateDemolishMode(bool pointerOverUi)
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame || _worldView == null || !_hasHoverTile)
            {
                SetGhostVisible(false);
                return;
            }

            PlacedRoomDto target = _worldView.GetRoomDtoAt(_hoverTile);
            if (target == null)
            {
                SetGhostVisible(false);
                NotifyGhostUpdated(null, 0m, false, string.Empty);
                return;
            }

            float tileSize = _worldView.TileSize;
            var rect = new RoomRect(target.X, target.Y, target.Width, target.Height);
            SetGhostVisible(true);
            _ghostDoorMarker.SetActive(false);

            _ghostBox.transform.localPosition = new Vector3((rect.X + rect.Width * 0.5f) * tileSize, 0.38f, (rect.Y + rect.Height * 0.5f) * tileSize);
            _ghostBox.transform.localScale = new Vector3(rect.Width * tileSize + 0.04f, 0.78f, rect.Height * tileSize + 0.04f);
            _ghostBoxRenderer.sharedMaterial = RoomPalette.GetTransparent(RoomPalette.GhostDemolishColor);

            string symbol = game.GetKpiSummary().CurrencySymbol;
            string status = target.IsOccupied
                ? "CANNOT DEMOLISH: Occupied"
                : "Demolish " + target.Label + " (Refund " + symbol + target.DemolishRefund.ToString("N0") + ")";

            _ghostLabel.gameObject.SetActive(true);
            _ghostLabel.transform.localPosition = new Vector3((rect.X + rect.Width * 0.5f) * tileSize, 1.35f, (rect.Y + rect.Height * 0.5f) * tileSize);
            _ghostLabel.text = status;
            _ghostLabel.color = target.IsOccupied ? Color.red : new Color(1f, 0.86f, 0.65f, 1f);

            NotifyGhostUpdated(rect, target.DemolishRefund, !target.IsOccupied, status);

            if (!pointerOverUi && Input.GetMouseButtonDown(0))
            {
                CommandResult<DemolishRoomResultDto> result = game.DemolishRoom(new DemolishRoomCommand(target.Id));
                if (result.IsSuccess)
                {
                    if (SelectedRoomId.HasValue && SelectedRoomId.Value == target.Id)
                    {
                        ClearSelection();
                    }

                    if (_simulationHost != null)
                    {
                        _simulationHost.MarkDirty();
                    }
                }
                else
                {
                    Debug.LogWarning("[Hotelium] Demolish rejected: " + result.ErrorMessage);
                }

                Action<CommandResult> feedbackHandler = OnCommandFeedback;
                if (feedbackHandler != null)
                {
                    feedbackHandler(result);
                }
            }
        }

        private RoomRect BuildSingleHoverRect(GridCoord hover, FloorGridReadModel grid)
        {
            GetMinSizeAndCost(out int minW, out int minH, out _, out _);
            int w = _rotated ? minH : minW;
            int h = _rotated ? minW : minH;
            int x = Mathf.Clamp(hover.X, 0, Mathf.Max(0, grid.Width - w));
            int y = Mathf.Clamp(hover.Y, 0, Mathf.Max(0, grid.Height - h));
            return new RoomRect(x, y, Mathf.Min(w, grid.Width), Mathf.Min(h, grid.Height));
        }

        private static RoomRect BuildDraggedRect(GridCoord start, GridCoord end, FloorGridReadModel grid)
        {
            int minX = Mathf.Clamp(Mathf.Min(start.X, end.X), 0, grid.Width - 1);
            int maxX = Mathf.Clamp(Mathf.Max(start.X, end.X), 0, grid.Width - 1);
            int minY = Mathf.Clamp(Mathf.Min(start.Y, end.Y), 0, grid.Height - 1);
            int maxY = Mathf.Clamp(Mathf.Max(start.Y, end.Y), 0, grid.Height - 1);
            return new RoomRect(minX, minY, (maxX - minX) + 1, (maxY - minY) + 1);
        }

        private void EvaluatePlacementPreview(IGameApplicationService game, FloorGridReadModel grid, RoomRect rect)
        {
            _previewRect = rect;
            GetMinSizeAndCost(out int minW, out int minH, out decimal costPerTile, out decimal fixtureCost);
            _estimatedCost = costPerTile * rect.Area + fixtureCost;

            if (_activeCategory == RoomCategory.Corridor)
            {
                _previewDoors = Array.Empty<DoorPlacement>();
            }
            else
            {
                List<DoorPlacement> validCandidates = FindValidDoorCandidates(grid, rect, _activeCategory);
                if (validCandidates.Count > 0)
                {
                    int idx = Mathf.Abs(_doorCycleIndex) % validCandidates.Count;
                    _previewDoors = new[] { validCandidates[idx] };
                }
                else
                {
                    _previewDoors = Array.Empty<DoorPlacement>();
                }
            }

            if (!rect.IsWithinBounds(grid.Width, grid.Height))
            {
                SetPreviewInvalid("Out of bounds");
                return;
            }

            bool satisfiesMin = (rect.Width >= minW && rect.Height >= minH) ||
                                (rect.Width >= minH && rect.Height >= minW);
            if (!satisfiesMin)
            {
                SetPreviewInvalid("Min size " + minW + "x" + minH);
                return;
            }

            if (_activeCategory == RoomCategory.GuestRoom && (!_activeRoomTypeId.HasValue || _activeRoomTypeId.Value.IsEmpty))
            {
                SetPreviewInvalid("No room type selected");
                return;
            }

            for (int ty = rect.Y; ty < rect.Top; ty++)
            {
                for (int tx = rect.X; tx < rect.Right; tx++)
                {
                    if (_worldView.GetRoomDtoAt(new GridCoord(tx, ty)) != null)
                    {
                        SetPreviewInvalid("Overlaps existing room");
                        return;
                    }
                }
            }

            if (_activeCategory != RoomCategory.Corridor && _previewDoors.Length == 0)
            {
                SetPreviewInvalid(_activeCategory == RoomCategory.Reception
                    ? "Needs door to Corridor/Entrance"
                    : "Needs door to Corridor");
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            if (kpi.CashBalance < _estimatedCost)
            {
                SetPreviewInvalid("Insufficient cash");
                return;
            }

            _ghostIsValid = true;
            _ghostStatusMessage = _activeCategory + " " + rect.Width + "x" + rect.Height + " — " + kpi.CurrencySymbol + _estimatedCost.ToString("N0");
            NotifyGhostUpdated(rect, _estimatedCost, true, _ghostStatusMessage);
        }

        private void SetPreviewInvalid(string reason)
        {
            _ghostIsValid = false;
            _ghostStatusMessage = "INVALID: " + reason;
            NotifyGhostUpdated(_previewRect, _estimatedCost, false, _ghostStatusMessage);
        }

        private List<DoorPlacement> FindValidDoorCandidates(FloorGridReadModel grid, RoomRect rect, RoomCategory category)
        {
            var candidates = new List<DoorPlacement>();
            var entrance = new GridCoord(grid.EntranceX, grid.EntranceY);

            // Inspect all 4 perimeter edges for adjacent Corridor (or Entrance for Reception).
            for (int x = rect.X; x < rect.Right; x++)
            {
                TryAddDoorCandidate(grid, entrance, category, new GridCoord(x, rect.Y), new GridCoord(x, rect.Y - 1), candidates);
                TryAddDoorCandidate(grid, entrance, category, new GridCoord(x, rect.Top - 1), new GridCoord(x, rect.Top), candidates);
            }

            for (int y = rect.Y; y < rect.Top; y++)
            {
                TryAddDoorCandidate(grid, entrance, category, new GridCoord(rect.X, y), new GridCoord(rect.X - 1, y), candidates);
                TryAddDoorCandidate(grid, entrance, category, new GridCoord(rect.Right - 1, y), new GridCoord(rect.Right, y), candidates);
            }

            return candidates;
        }

        private void TryAddDoorCandidate(
            FloorGridReadModel grid,
            GridCoord entrance,
            RoomCategory category,
            GridCoord edgeTile,
            GridCoord adjacentTile,
            List<DoorPlacement> candidates)
        {
            if (adjacentTile.X < 0 || adjacentTile.X >= grid.Width ||
                adjacentTile.Y < 0 || adjacentTile.Y >= grid.Height)
            {
                return;
            }

            PlacedRoomDto adjRoom = _worldView.GetRoomDtoAt(adjacentTile);
            bool isCorridor = adjRoom != null && adjRoom.Category == RoomCategory.Corridor;
            bool isEntrance = category == RoomCategory.Reception && adjacentTile == entrance && adjRoom == null;

            if (isCorridor || isEntrance)
            {
                candidates.Add(new DoorPlacement(edgeTile, adjacentTile));
            }
        }

        private void RenderPlaceGhost(FloorGridReadModel grid, RoomRect rect, string currencySymbol)
        {
            SetGhostVisible(true);
            float tileSize = _worldView.TileSize;
            float height = _activeCategory == RoomCategory.Corridor ? 0.14f : 0.72f;

            _ghostBox.transform.localPosition = new Vector3(
                (rect.X + rect.Width * 0.5f) * tileSize,
                height * 0.5f + 0.03f,
                (rect.Y + rect.Height * 0.5f) * tileSize);
            _ghostBox.transform.localScale = new Vector3(rect.Width * tileSize, height, rect.Height * tileSize);
            _ghostBoxRenderer.sharedMaterial = RoomPalette.GetTransparent(
                _ghostIsValid ? RoomPalette.GhostValidColor : RoomPalette.GhostInvalidColor);

            if (_previewDoors.Length > 0)
            {
                DoorPlacement door = _previewDoors[0];
                Vector3 edgeCenter = _worldView.GridToWorldCenter(door.RoomEdgeTile.X, door.RoomEdgeTile.Y);
                Vector3 adjCenter = _worldView.GridToWorldCenter(door.AdjacentTile.X, door.AdjacentTile.Y);
                Vector3 mid = (edgeCenter + adjCenter) * 0.5f;
                Vector3 dir = (adjCenter - edgeCenter).normalized;

                _ghostDoorMarker.SetActive(true);
                _ghostDoorMarker.transform.localPosition = new Vector3(mid.x, 0.36f, mid.z);
                _ghostDoorMarker.transform.localRotation = Quaternion.LookRotation(dir, Vector3.up);
                _ghostDoorRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.DoorConnectedColor);
            }
            else
            {
                _ghostDoorMarker.SetActive(false);
            }

            _ghostLabel.gameObject.SetActive(true);
            _ghostLabel.transform.localPosition = new Vector3(
                (rect.X + rect.Width * 0.5f) * tileSize,
                height + 0.55f,
                (rect.Y + rect.Height * 0.5f) * tileSize);
            _ghostLabel.text = _ghostStatusMessage + (_previewDoors.Length > 0 ? "  [R rotate | Tab door]" : "  [R rotate]");
            _ghostLabel.color = _ghostIsValid ? new Color(0.75f, 1.0f, 0.78f, 1f) : new Color(1.0f, 0.72f, 0.72f, 1f);
        }

        private void GetMinSizeAndCost(out int minWidth, out int minHeight, out decimal costPerTile, out decimal fixtureKitCost)
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (_activeCategory == RoomCategory.GuestRoom && game != null && game.HasActiveGame)
            {
                IReadOnlyList<RoomTypeViewDto> types = game.GetRoomTypesView();
                if (types != null)
                {
                    for (int i = 0; i < types.Count; i++)
                    {
                        if (_activeRoomTypeId.HasValue && types[i].Id == _activeRoomTypeId.Value)
                        {
                            minWidth = types[i].MinWidth;
                            minHeight = types[i].MinHeight;
                            costPerTile = types[i].CostPerTile;
                            fixtureKitCost = types[i].FixtureKitCost;
                            return;
                        }
                    }
                }
            }

            if (_activeCategory == RoomCategory.GuestRoom)
            {
                RoomArchetypeConfig arch = _previewCostFallback.GetArchetypeConfig(RoomArchetype.StandardDouble);
                minWidth = arch.MinWidth;
                minHeight = arch.MinHeight;
                costPerTile = arch.CostPerTile;
                fixtureKitCost = arch.FixtureKitCost;
                return;
            }

            RoomCategoryCostConfig cfg = _previewCostFallback.GetCategoryCostConfig(_activeCategory);
            minWidth = cfg.MinWidth;
            minHeight = cfg.MinHeight;
            costPerTile = cfg.CostPerTile;
            fixtureKitCost = cfg.FixtureKitCost;
        }

        private RoomTypeId? FindDefaultGuestRoomTypeId()
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                return null;
            }

            IReadOnlyList<RoomTypeViewDto> types = game.GetRoomTypesView();
            if (types == null || types.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < types.Count; i++)
            {
                if (types[i].IsUnlocked && types[i].UnplacedUnitCount > 0)
                {
                    return types[i].Id;
                }
            }

            for (int i = 0; i < types.Count; i++)
            {
                if (types[i].IsUnlocked)
                {
                    return types[i].Id;
                }
            }

            return types[0].Id;
        }

        private static GridCoord ClampToGrid(GridCoord coord, FloorGridReadModel grid)
        {
            return new GridCoord(
                Mathf.Clamp(coord.X, 0, grid.Width - 1),
                Mathf.Clamp(coord.Y, 0, grid.Height - 1));
        }

        private bool TryGetHoveredTile(out GridCoord tile)
        {
            Ray ray = _raycastCamera.ScreenPointToRay(Input.mousePosition);
            var plane = new Plane(Vector3.up, Vector3.zero);
            if (plane.Raycast(ray, out float enter))
            {
                Vector3 hit = ray.GetPoint(enter);
                tile = _worldView != null
                    ? _worldView.WorldToGrid(hit)
                    : new GridCoord(Mathf.FloorToInt(hit.x), Mathf.FloorToInt(hit.z));
                return true;
            }

            tile = default(GridCoord);
            return false;
        }

        private void EnsureGhostObjects()
        {
            if (_ghostRoot != null)
            {
                return;
            }

            _ghostRoot = new GameObject("BuildGhost");
            _ghostRoot.transform.SetParent(transform, false);

            _ghostBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _ghostBox.name = "GhostFootprint";
            _ghostBox.transform.SetParent(_ghostRoot.transform, false);
            _ghostBoxRenderer = _ghostBox.GetComponent<Renderer>();
            _ghostBoxRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(_ghostBox.GetComponent<Collider>());

            _ghostDoorMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _ghostDoorMarker.name = "GhostDoor";
            _ghostDoorMarker.transform.SetParent(_ghostRoot.transform, false);
            _ghostDoorMarker.transform.localScale = new Vector3(0.68f, 0.72f, 0.22f);
            _ghostDoorRenderer = _ghostDoorMarker.GetComponent<Renderer>();
            _ghostDoorRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(_ghostDoorMarker.GetComponent<Collider>());

            var labelGo = new GameObject("GhostCostLabel");
            labelGo.transform.SetParent(_ghostRoot.transform, false);
            _ghostLabel = labelGo.AddComponent<TextMesh>();
            _ghostLabel.font = RoomPalette.GetBuiltinFont();
            _ghostLabel.fontSize = 36;
            _ghostLabel.characterSize = 0.08f;
            _ghostLabel.alignment = TextAlignment.Center;
            _ghostLabel.anchor = TextAnchor.MiddleCenter;
        }

        private void SetGhostVisible(bool visible)
        {
            if (_ghostRoot != null && _ghostRoot.activeSelf != visible)
            {
                _ghostRoot.SetActive(visible);
            }
        }

        private void NotifyRoomSelected(PlacedRoomId? id)
        {
            Action<PlacedRoomId?> handler = OnRoomSelected;
            if (handler != null)
            {
                handler(id);
            }
        }

        private void NotifyEmployeeSelected(EmployeeId? id)
        {
            Action<EmployeeId?> handler = OnEmployeeSelected;
            if (handler != null)
            {
                handler(id);
            }
        }

        private void NotifyGuestSelected(ReservationId? id)
        {
            Action<ReservationId?> handler = OnGuestSelected;
            if (handler != null)
            {
                handler(id);
            }
        }

        private void NotifyGhostUpdated(RoomRect? rect, decimal cost, bool isValid, string status)
        {
            Action<RoomRect?, decimal, bool, string> handler = OnGhostUpdated;
            if (handler != null)
            {
                handler(rect, cost, isValid, status);
            }
        }
    }
}

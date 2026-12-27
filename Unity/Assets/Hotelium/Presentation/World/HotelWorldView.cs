using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Build;
using Hotelium.Presentation.Camera;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Synchronizes immutable <see cref="FloorGridReadModel"/>, unit views, and selected room details
    /// into pooled <see cref="RoomBlockView"/> and <see cref="DoorView"/> instances.
    /// Triggers build pop-in bounce and dust bursts on newly placed rooms.
    /// </summary>
    public sealed class HotelWorldView : MonoBehaviour
    {
        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private GridRenderer _gridRenderer;
        [SerializeField] private OverlayController _overlayController;
        [SerializeField] private BuildToolController _buildToolController;
        [SerializeField] private IsometricCameraController _cameraController;
        [SerializeField] private DayNightController _dayNightController;
        [SerializeField] private WorldFeedbackSystem _feedbackSystem;
        [SerializeField] private float _tileSize = 1f;

        private readonly Dictionary<PlacedRoomId, RoomBlockView> _activeRooms = new Dictionary<PlacedRoomId, RoomBlockView>();
        private readonly Stack<RoomBlockView> _roomPool = new Stack<RoomBlockView>();
        public const float FloorHeight = 3.2f;

        private readonly List<DoorView> _activeDoors = new List<DoorView>();
        private readonly List<int> _activeDoorFloors = new List<int>();
        private readonly Stack<DoorView> _doorPool = new Stack<DoorView>();
        private readonly Dictionary<GridCoord, PlacedRoomDto> _tileLookup = new Dictionary<GridCoord, PlacedRoomDto>();
        private readonly Dictionary<long, PlacedRoomDto> _floorTileLookup = new Dictionary<long, PlacedRoomDto>();
        private readonly Dictionary<UnitId, UnitViewDto> _unitLookup = new Dictionary<UnitId, UnitViewDto>();
        private readonly Dictionary<PlacedRoomId, HotelIncidentDto> _incidentByRoom = new Dictionary<PlacedRoomId, HotelIncidentDto>();
        private readonly Dictionary<UnitId, PlacedRoomId> _unitToRoom = new Dictionary<UnitId, PlacedRoomId>();

        private Transform _roomsRoot;
        private Transform _doorsRoot;
        private UnityEngine.Camera _cachedCam;
        private PlacedRoomId? _selectedRoomId;
        private int _lastGridWidth = -1;
        private int _lastGridHeight = -1;
        private bool _hasInitialSynced;

        public float TileSize { get { return _tileSize; } }
        public int ActiveFloorIndex { get; private set; }
        public FloorGridReadModel CurrentGrid { get; private set; }
        public RoomDetailDto SelectedRoomDetails { get; private set; }

        public event Action<FloorGridReadModel> OnGridSynced;
        public event Action<int> OnActiveFloorChanged;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            RoomPalette.LogRuntimeRenderingDiagnostics();
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_gridRenderer == null) _gridRenderer = FindAnyObjectByType<GridRenderer>();
            if (_overlayController == null) _overlayController = FindAnyObjectByType<OverlayController>();
            if (_buildToolController == null) _buildToolController = FindAnyObjectByType<BuildToolController>();
            if (_cameraController == null) _cameraController = FindAnyObjectByType<IsometricCameraController>();
            if (_dayNightController == null) _dayNightController = FindAnyObjectByType<DayNightController>();
            if (_feedbackSystem == null) _feedbackSystem = FindAnyObjectByType<WorldFeedbackSystem>();

            if (_roomsRoot == null)
            {
                _roomsRoot = new GameObject("Rooms").transform;
                _roomsRoot.SetParent(transform, false);
            }

            if (_doorsRoot == null)
            {
                _doorsRoot = new GameObject("Doors").transform;
                _doorsRoot.SetParent(transform, false);
            }
        }

        private void OnEnable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty += HandleStateDirty;
            }

            if (_overlayController != null)
            {
                _overlayController.OnOverlayChanged += HandleOverlayChanged;
            }

            if (_buildToolController != null)
            {
                _buildToolController.OnRoomSelected += HandleRoomSelected;
            }
        }

        private void OnDisable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= HandleStateDirty;
            }

            if (_overlayController != null)
            {
                _overlayController.OnOverlayChanged -= HandleOverlayChanged;
            }

            if (_buildToolController != null)
            {
                _buildToolController.OnRoomSelected -= HandleRoomSelected;
            }
        }

        private void Start()
        {
            ForceRefresh();
        }

        private void Update()
        {
            if (_activeRooms.Count == 0)
            {
                return;
            }

            if (_cachedCam == null)
            {
                _cachedCam = UnityEngine.Camera.main;
            }

            Vector3 camHorizForward = Vector3.forward;
            if (_cachedCam != null)
            {
                camHorizForward = _cachedCam.transform.forward;
                camHorizForward.y = 0f;
                if (camHorizForward.sqrMagnitude > 0.0001f)
                {
                    camHorizForward.Normalize();
                }
                else
                {
                    camHorizForward = Vector3.forward;
                }
            }

            Vector3 focusPoint = Vector3.zero;
            float duckRadius = 24f;
            if (_cameraController != null)
            {
                focusPoint = _cameraController.FocusPoint;
                duckRadius = Mathf.Max(18f, _cameraController.Distance * 0.95f);
            }
            else if (CurrentGrid != null)
            {
                focusPoint = new Vector3(CurrentGrid.Width * _tileSize * 0.5f, 0f, CurrentGrid.Height * _tileSize * 0.5f);
            }

            bool wallsHidden = _overlayController != null && _overlayController.WallsHidden;
            bool duckingEnabled = _overlayController == null || _overlayController.WallDuckingEnabled;
            bool labelsVisible = _overlayController == null || _overlayController.LabelsVisible;
            float dt = Time.unscaledDeltaTime;

            foreach (KeyValuePair<PlacedRoomId, RoomBlockView> kvp in _activeRooms)
            {
                if (kvp.Value != null)
                {
                    kvp.Value.UpdateWallVisibility(wallsHidden, duckingEnabled, camHorizForward, focusPoint, duckRadius, labelsVisible, dt);
                }
            }
        }

        /// <summary>
        /// Immediately snaps cutaway wall scales to match the given camera angle (used by editor captures).
        /// </summary>
        public void ApplyCameraCutawayImmediate(UnityEngine.Camera cam)
        {
            if (cam == null || _activeRooms.Count == 0)
            {
                return;
            }

            Vector3 camHorizForward = cam.transform.forward;
            camHorizForward.y = 0f;
            if (camHorizForward.sqrMagnitude > 0.0001f)
            {
                camHorizForward.Normalize();
            }
            else
            {
                camHorizForward = Vector3.forward;
            }

            bool wallsHidden = _overlayController != null && _overlayController.WallsHidden;
            bool duckingEnabled = _overlayController == null || _overlayController.WallDuckingEnabled;
            bool labelsVisible = _overlayController == null || _overlayController.LabelsVisible;

            foreach (KeyValuePair<PlacedRoomId, RoomBlockView> kvp in _activeRooms)
            {
                if (kvp.Value != null)
                {
                    kvp.Value.UpdateWallVisibility(wallsHidden, duckingEnabled, camHorizForward, Vector3.zero, 0f, labelsVisible, 10f);
                }
            }
        }

        public void ForceRefresh()
        {
            EnsureInitialized();
            HandleStateDirty();
        }

        private static long MakeFloorTileKey(int floorIndex, int x, int y)
        {
            return ((long)(floorIndex & 0xFFFF) << 40) |
                   ((long)(x & 0xFFFFF) << 20) |
                   (long)(y & 0xFFFFF);
        }

        private bool HasRoomAtTileOnFloor(int x, int y, int floorIndex)
        {
            return _floorTileLookup.ContainsKey(MakeFloorTileKey(floorIndex, x, y));
        }

        public void SetActiveFloor(int floorIndex)
        {
            int maxFloor = CurrentGrid != null ? Mathf.Max(0, CurrentGrid.UnlockedFloors - 1) : 0;
            int clamped = Mathf.Clamp(floorIndex, 0, maxFloor);
            bool changed = clamped != ActiveFloorIndex;
            ActiveFloorIndex = clamped;

            RebuildActiveFloorTileLookup();
            ApplyFloorVisibility();

            if (_gridRenderer != null)
            {
                _gridRenderer.SetFloorElevation(ActiveFloorIndex * FloorHeight, ActiveFloorIndex > 0);
            }

            if (changed)
            {
                Action<int> handler = OnActiveFloorChanged;
                if (handler != null)
                {
                    handler(ActiveFloorIndex);
                }
            }
        }

        private void RebuildActiveFloorTileLookup()
        {
            _tileLookup.Clear();
            if (CurrentGrid == null || CurrentGrid.Rooms == null)
            {
                return;
            }

            IReadOnlyList<PlacedRoomDto> rooms = CurrentGrid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoomDto dto = rooms[i];
                if (dto.FloorIndex != ActiveFloorIndex)
                {
                    continue;
                }

                for (int dy = 0; dy < dto.Height; dy++)
                {
                    for (int dx = 0; dx < dto.Width; dx++)
                    {
                        _tileLookup[new GridCoord(dto.X + dx, dto.Y + dy)] = dto;
                    }
                }
            }
        }

        private void ApplyFloorVisibility()
        {
            foreach (KeyValuePair<PlacedRoomId, RoomBlockView> kvp in _activeRooms)
            {
                RoomBlockView view = kvp.Value;
                if (view == null || view.CurrentData == null)
                {
                    continue;
                }

                int f = view.CurrentData.FloorIndex;
                bool visible = f <= ActiveFloorIndex;
                bool interactive = f == ActiveFloorIndex;
                view.SetFloorPresentation(visible, interactive);
            }

            for (int i = 0; i < _activeDoors.Count && i < _activeDoorFloors.Count; i++)
            {
                DoorView dv = _activeDoors[i];
                if (dv != null)
                {
                    bool visible = _activeDoorFloors[i] <= ActiveFloorIndex;
                    if (dv.gameObject.activeSelf != visible)
                    {
                        dv.gameObject.SetActive(visible);
                    }
                }
            }
        }

        public PlacedRoomDto GetRoomDtoAt(GridCoord coord)
        {
            return GetRoomDtoAt(coord, ActiveFloorIndex);
        }

        public PlacedRoomDto GetRoomDtoAt(GridCoord coord, int floorIndex)
        {
            if (_floorTileLookup.TryGetValue(MakeFloorTileKey(floorIndex, coord.X, coord.Y), out PlacedRoomDto room))
            {
                return room;
            }

            return null;
        }

        public UnitViewDto GetUnitView(UnitId unitId)
        {
            if (_unitLookup.TryGetValue(unitId, out UnitViewDto unit))
            {
                return unit;
            }

            return null;
        }

        public bool TryGetRoomCenter(PlacedRoomId roomId, out Vector3 worldCenter)
        {
            if (_activeRooms.TryGetValue(roomId, out RoomBlockView view) && view != null && view.CurrentData != null)
            {
                PlacedRoomDto d = view.CurrentData;
                worldCenter = new Vector3((d.X + d.Width * 0.5f) * _tileSize, d.FloorIndex * FloorHeight, (d.Y + d.Height * 0.5f) * _tileSize);
                return true;
            }

            worldCenter = Vector3.zero;
            return false;
        }

        public bool TryGetUnitRoomCenter(UnitId unitId, out Vector3 worldCenter)
        {
            foreach (KeyValuePair<PlacedRoomId, RoomBlockView> kvp in _activeRooms)
            {
                PlacedRoomDto d = kvp.Value != null ? kvp.Value.CurrentData : null;
                if (d != null && d.LinkedUnitId.HasValue && d.LinkedUnitId.Value == unitId)
                {
                    worldCenter = new Vector3((d.X + d.Width * 0.5f) * _tileSize, d.FloorIndex * FloorHeight, (d.Y + d.Height * 0.5f) * _tileSize);
                    return true;
                }
            }

            worldCenter = Vector3.zero;
            return false;
        }

        public Vector3 GridToWorldCorner(int x, int y)
        {
            return new Vector3(x * _tileSize, ActiveFloorIndex * FloorHeight, y * _tileSize);
        }

        public Vector3 GridToWorldCenter(int x, int y)
        {
            return new Vector3((x + 0.5f) * _tileSize, ActiveFloorIndex * FloorHeight, (y + 0.5f) * _tileSize);
        }

        public GridCoord WorldToGrid(Vector3 worldPos)
        {
            return new GridCoord(
                Mathf.FloorToInt(worldPos.x / _tileSize),
                Mathf.FloorToInt(worldPos.z / _tileSize));
        }

        private void HandleStateDirty()
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                return;
            }

            FloorGridReadModel grid = game.GetGridView();
            if (grid == null || grid.Width <= 0 || grid.Height <= 0)
            {
                return;
            }

            CurrentGrid = grid;

            _unitLookup.Clear();
            IReadOnlyList<UnitViewDto> units = game.GetUnitsView();
            if (units != null)
            {
                for (int i = 0; i < units.Count; i++)
                {
                    _unitLookup[units[i].Id] = units[i];
                }
            }

            if (_selectedRoomId.HasValue)
            {
                SelectedRoomDetails = game.GetRoomDetails(_selectedRoomId.Value);
                if (SelectedRoomDetails == null)
                {
                    _selectedRoomId = null;
                }
            }
            else
            {
                SelectedRoomDetails = null;
            }

            if (_gridRenderer != null)
            {
                _gridRenderer.RenderGrid(grid.Width, grid.Height, grid.EntranceX, grid.EntranceY, _tileSize);
            }

            if (_cameraController != null && (grid.Width != _lastGridWidth || grid.Height != _lastGridHeight))
            {
                _cameraController.FrameGrid(grid.Width, grid.Height, _tileSize, onlyIfFirstTime: true);
                _lastGridWidth = grid.Width;
                _lastGridHeight = grid.Height;
            }

            SyncRoomsAndDoors(grid, game.GetActiveIncidents());
            _hasInitialSynced = true;

            Action<FloorGridReadModel> handler = OnGridSynced;
            if (handler != null)
            {
                handler(grid);
            }
        }

        private void SyncRoomsAndDoors(FloorGridReadModel grid, IReadOnlyList<HotelIncidentDto> activeIncidents)
        {
            OverlayMode mode = _overlayController != null ? _overlayController.CurrentMode : OverlayMode.None;
            var seenIds = new HashSet<PlacedRoomId>();
            int maxFloor = Mathf.Max(0, grid.UnlockedFloors - 1);
            bool floorClamped = false;
            if (ActiveFloorIndex > maxFloor)
            {
                ActiveFloorIndex = maxFloor;
                floorClamped = true;
            }

            _tileLookup.Clear();
            _floorTileLookup.Clear();
            _unitToRoom.Clear();
            _incidentByRoom.Clear();

            for (int i = 0; i < _activeDoors.Count; i++)
            {
                DoorView dv = _activeDoors[i];
                dv.gameObject.SetActive(false);
                _doorPool.Push(dv);
            }
            _activeDoors.Clear();
            _activeDoorFloors.Clear();

            IReadOnlyList<PlacedRoomDto> rooms = grid.Rooms;
            // Pass 1: populate full per-floor tile occupancy lookup FIRST so RoomBlockView puts windows only on true exterior walls.
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoomDto dto = rooms[i];
                if (dto.LinkedUnitId.HasValue)
                {
                    _unitToRoom[dto.LinkedUnitId.Value] = dto.Id;
                }

                for (int dy = 0; dy < dto.Height; dy++)
                {
                    for (int dx = 0; dx < dto.Width; dx++)
                    {
                        _floorTileLookup[MakeFloorTileKey(dto.FloorIndex, dto.X + dx, dto.Y + dy)] = dto;
                        if (dto.FloorIndex == ActiveFloorIndex)
                        {
                            _tileLookup[new GridCoord(dto.X + dx, dto.Y + dy)] = dto;
                        }
                    }
                }
            }

            if (activeIncidents != null)
            {
                for (int i = 0; i < activeIncidents.Count; i++)
                {
                    HotelIncidentDto inc = activeIncidents[i];
                    if (inc == null || inc.Status != IncidentStatus.Active)
                    {
                        continue;
                    }

                    PlacedRoomId targetRoomId;
                    if (inc.TargetPlacedRoomId.HasValue)
                    {
                        targetRoomId = inc.TargetPlacedRoomId.Value;
                    }
                    else if (inc.TargetUnitId.HasValue && _unitToRoom.TryGetValue(inc.TargetUnitId.Value, out PlacedRoomId mappedRoom))
                    {
                        targetRoomId = mappedRoom;
                    }
                    else
                    {
                        continue;
                    }

                    if (!_incidentByRoom.TryGetValue(targetRoomId, out HotelIncidentDto existing) ||
                        inc.Severity > existing.Severity ||
                        (inc.Severity == existing.Severity && inc.EscalationDeadlineGameMinute < existing.EscalationDeadlineGameMinute))
                    {
                        _incidentByRoom[targetRoomId] = inc;
                    }
                }
            }

            // Pass 2: bind room visuals and doors against complete neighborhood occupancy.
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoomDto dto = rooms[i];
                seenIds.Add(dto.Id);

                bool isNew = false;
                if (!_activeRooms.TryGetValue(dto.Id, out RoomBlockView view))
                {
                    view = RentRoomView();
                    view.SetDayNightController(_dayNightController);
                    _activeRooms[dto.Id] = view;
                    isNew = true;
                }

                bool selected = _selectedRoomId.HasValue && _selectedRoomId.Value == dto.Id;
                Color? overlayColor = _overlayController != null
                    ? _overlayController.EvaluateRoomOverlayColor(dto, mode)
                    : null;
                string overlayLabel = _overlayController != null
                    ? _overlayController.EvaluateRoomOverlayLabel(dto, mode)
                    : null;

                int roomFloor = dto.FloorIndex;
                view.Bind(dto, _tileSize, selected, overlayColor, (tx, ty) => HasRoomAtTileOnFloor(tx, ty, roomFloor), overlayLabel);
                _incidentByRoom.TryGetValue(dto.Id, out HotelIncidentDto roomIncident);
                view.BindIncident(roomIncident);

                if (isNew && _hasInitialSynced)
                {
                    view.PlayBuildBounce();
                    if (_feedbackSystem != null)
                    {
                        Vector3 center = new Vector3((dto.X + dto.Width * 0.5f) * _tileSize, roomFloor * FloorHeight + 0.2f, (dto.Y + dto.Height * 0.5f) * _tileSize);
                        _feedbackSystem.SpawnDustBurst(center);
                    }
                }

                if (dto.Doors != null)
                {
                    for (int d = 0; d < dto.Doors.Count; d++)
                    {
                        DoorView doorView = RentDoorView();
                        bool swingOpen = dto.IsConnectedToReception && (dto.Category == RoomCategory.Reception || dto.IsOccupied);
                        doorView.Configure(dto.Doors[d], _tileSize, dto.IsConnectedToReception, swingOpen);
                        Vector3 doorPos = doorView.transform.position;
                        doorPos.y += roomFloor * FloorHeight;
                        doorView.transform.position = doorPos;
                        _activeDoors.Add(doorView);
                        _activeDoorFloors.Add(roomFloor);
                    }
                }
            }

            var toRemove = new List<PlacedRoomId>();
            foreach (KeyValuePair<PlacedRoomId, RoomBlockView> kvp in _activeRooms)
            {
                if (!seenIds.Contains(kvp.Key))
                {
                    toRemove.Add(kvp.Key);
                }
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                PlacedRoomId id = toRemove[i];
                RoomBlockView view = _activeRooms[id];
                _activeRooms.Remove(id);
                view.ResetForPool();
                view.gameObject.SetActive(false);
                _roomPool.Push(view);
            }

            ApplyFloorVisibility();
            if (_gridRenderer != null)
            {
                _gridRenderer.SetFloorElevation(ActiveFloorIndex * FloorHeight, ActiveFloorIndex > 0);
            }

            if (floorClamped)
            {
                Action<int> handler = OnActiveFloorChanged;
                if (handler != null)
                {
                    handler(ActiveFloorIndex);
                }
            }
        }

        private void HandleOverlayChanged(OverlayMode mode)
        {
            if (_overlayController == null)
            {
                return;
            }

            foreach (KeyValuePair<PlacedRoomId, RoomBlockView> kvp in _activeRooms)
            {
                Color? color = _overlayController.EvaluateRoomOverlayColor(kvp.Value.CurrentData, mode);
                string label = _overlayController.EvaluateRoomOverlayLabel(kvp.Value.CurrentData, mode);
                kvp.Value.ApplyOverlay(color, label);
            }
        }

        private void HandleRoomSelected(PlacedRoomId? roomId)
        {
            if (_selectedRoomId.HasValue && _activeRooms.TryGetValue(_selectedRoomId.Value, out RoomBlockView prevView))
            {
                prevView.SetSelected(false);
            }

            _selectedRoomId = roomId;

            if (_selectedRoomId.HasValue && _activeRooms.TryGetValue(_selectedRoomId.Value, out RoomBlockView nextView))
            {
                nextView.SetSelected(true);
            }

            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            SelectedRoomDetails = (game != null && game.HasActiveGame && _selectedRoomId.HasValue)
                ? game.GetRoomDetails(_selectedRoomId.Value)
                : null;
        }

        private RoomBlockView RentRoomView()
        {
            if (_roomPool.Count > 0)
            {
                RoomBlockView recycled = _roomPool.Pop();
                recycled.gameObject.SetActive(true);
                recycled.ResetForPool();
                return recycled;
            }

            var go = new GameObject("RoomBlockView");
            go.transform.SetParent(_roomsRoot, false);
            return go.AddComponent<RoomBlockView>();
        }

        private DoorView RentDoorView()
        {
            if (_doorPool.Count > 0)
            {
                DoorView recycled = _doorPool.Pop();
                recycled.gameObject.SetActive(true);
                return recycled;
            }

            var go = new GameObject("DoorView");
            go.transform.SetParent(_doorsRoot, false);
            return go.AddComponent<DoorView>();
        }
    }
}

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
    /// Performs zero domain mutation.
    /// </summary>
    public sealed class HotelWorldView : MonoBehaviour
    {
        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private GridRenderer _gridRenderer;
        [SerializeField] private OverlayController _overlayController;
        [SerializeField] private BuildToolController _buildToolController;
        [SerializeField] private IsometricCameraController _cameraController;
        [SerializeField] private float _tileSize = 1f;

        private readonly Dictionary<PlacedRoomId, RoomBlockView> _activeRooms = new Dictionary<PlacedRoomId, RoomBlockView>();
        private readonly Stack<RoomBlockView> _roomPool = new Stack<RoomBlockView>();
        private readonly List<DoorView> _activeDoors = new List<DoorView>();
        private readonly Stack<DoorView> _doorPool = new Stack<DoorView>();
        private readonly Dictionary<GridCoord, PlacedRoomDto> _tileLookup = new Dictionary<GridCoord, PlacedRoomDto>();
        private readonly Dictionary<UnitId, UnitViewDto> _unitLookup = new Dictionary<UnitId, UnitViewDto>();

        private Transform _roomsRoot;
        private Transform _doorsRoot;
        private PlacedRoomId? _selectedRoomId;
        private int _lastGridWidth = -1;
        private int _lastGridHeight = -1;

        public float TileSize { get { return _tileSize; } }
        public FloorGridReadModel CurrentGrid { get; private set; }
        public RoomDetailDto SelectedRoomDetails { get; private set; }

        public event Action<FloorGridReadModel> OnGridSynced;

        private void Awake()
        {
            if (_simulationHost == null) _simulationHost = FindFirstObjectByType<SimulationHost>();
            if (_gridRenderer == null) _gridRenderer = FindFirstObjectByType<GridRenderer>();
            if (_overlayController == null) _overlayController = FindFirstObjectByType<OverlayController>();
            if (_buildToolController == null) _buildToolController = FindFirstObjectByType<BuildToolController>();
            if (_cameraController == null) _cameraController = FindFirstObjectByType<IsometricCameraController>();

            _roomsRoot = new GameObject("Rooms").transform;
            _roomsRoot.SetParent(transform, false);

            _doorsRoot = new GameObject("Doors").transform;
            _doorsRoot.SetParent(transform, false);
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

        public void ForceRefresh()
        {
            HandleStateDirty();
        }

        public PlacedRoomDto GetRoomDtoAt(GridCoord coord)
        {
            if (_tileLookup.TryGetValue(coord, out PlacedRoomDto room))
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

        public Vector3 GridToWorldCorner(int x, int y)
        {
            return new Vector3(x * _tileSize, 0f, y * _tileSize);
        }

        public Vector3 GridToWorldCenter(int x, int y)
        {
            return new Vector3((x + 0.5f) * _tileSize, 0f, (y + 0.5f) * _tileSize);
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

            // Sync unit read models cache.
            _unitLookup.Clear();
            IReadOnlyList<UnitViewDto> units = game.GetUnitsView();
            if (units != null)
            {
                for (int i = 0; i < units.Count; i++)
                {
                    _unitLookup[units[i].Id] = units[i];
                }
            }

            // Refresh selected room detail read model.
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

            // Render courtyard floor grid & entrance marker.
            if (_gridRenderer != null)
            {
                _gridRenderer.RenderGrid(grid.Width, grid.Height, grid.EntranceX, grid.EntranceY, _tileSize);
            }

            // Keep camera bounds synced on startup and grid expansion.
            if (_cameraController != null && (grid.Width != _lastGridWidth || grid.Height != _lastGridHeight))
            {
                _cameraController.FrameGrid(grid.Width, grid.Height, _tileSize, onlyIfFirstTime: true);
                _lastGridWidth = grid.Width;
                _lastGridHeight = grid.Height;
            }

            SyncRoomsAndDoors(grid);

            Action<FloorGridReadModel> handler = OnGridSynced;
            if (handler != null)
            {
                handler(grid);
            }
        }

        private void SyncRoomsAndDoors(FloorGridReadModel grid)
        {
            OverlayMode mode = _overlayController != null ? _overlayController.CurrentMode : OverlayMode.None;
            var seenIds = new HashSet<PlacedRoomId>();
            _tileLookup.Clear();

            // Return all active doors to pool before re-binding clean edge markers.
            for (int i = 0; i < _activeDoors.Count; i++)
            {
                DoorView dv = _activeDoors[i];
                dv.gameObject.SetActive(false);
                _doorPool.Push(dv);
            }
            _activeDoors.Clear();

            IReadOnlyList<PlacedRoomDto> rooms = grid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoomDto dto = rooms[i];
                seenIds.Add(dto.Id);

                for (int dy = 0; dy < dto.Height; dy++)
                {
                    for (int dx = 0; dx < dto.Width; dx++)
                    {
                        _tileLookup[new GridCoord(dto.X + dx, dto.Y + dy)] = dto;
                    }
                }

                if (!_activeRooms.TryGetValue(dto.Id, out RoomBlockView view))
                {
                    view = RentRoomView();
                    _activeRooms[dto.Id] = view;
                }

                bool selected = _selectedRoomId.HasValue && _selectedRoomId.Value == dto.Id;
                Color? overlayColor = _overlayController != null
                    ? _overlayController.EvaluateRoomOverlayColor(dto, mode)
                    : null;

                view.Bind(dto, _tileSize, selected, overlayColor);

                if (dto.Doors != null)
                {
                    for (int d = 0; d < dto.Doors.Count; d++)
                    {
                        DoorView doorView = RentDoorView();
                        doorView.Configure(dto.Doors[d], _tileSize, dto.IsConnectedToReception);
                        _activeDoors.Add(doorView);
                    }
                }
            }

            // Recycle rooms that were demolished or replaced on load.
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
                view.gameObject.SetActive(false);
                _roomPool.Push(view);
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
                kvp.Value.ApplyOverlay(color);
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

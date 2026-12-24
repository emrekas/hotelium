using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Simulation;

namespace Hotelium.Application.Services
{
    internal interface IBuildUndoAction
    {
        string Description { get; }
        DomainResult Undo(SimulationEngine engine);
        DomainResult Redo(SimulationEngine engine);
    }

    internal sealed class BuildUndoStack
    {
        public const int MaxEntries = 20;

        private readonly List<IBuildUndoAction> _undo = new List<IBuildUndoAction>(MaxEntries);
        private readonly List<IBuildUndoAction> _redo = new List<IBuildUndoAction>(MaxEntries);

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;
        public string UndoDescription => _undo.Count > 0 ? _undo[_undo.Count - 1].Description : string.Empty;
        public string RedoDescription => _redo.Count > 0 ? _redo[_redo.Count - 1].Description : string.Empty;

        public void Push(IBuildUndoAction action)
        {
            if (_undo.Count >= MaxEntries)
            {
                _undo.RemoveAt(0);
            }

            _undo.Add(action);
            _redo.Clear();
        }

        public DomainResult Undo(SimulationEngine engine)
        {
            if (_undo.Count == 0)
            {
                return DomainResult.Fail("NOTHING_TO_UNDO", "No build action to undo.");
            }

            int lastIdx = _undo.Count - 1;
            IBuildUndoAction action = _undo[lastIdx];
            DomainResult res = action.Undo(engine);
            if (!res.IsSuccess)
            {
                return res;
            }

            _undo.RemoveAt(lastIdx);
            _redo.Add(action);
            return DomainResult.Ok();
        }

        public DomainResult Redo(SimulationEngine engine)
        {
            if (_redo.Count == 0)
            {
                return DomainResult.Fail("NOTHING_TO_REDO", "No build action to redo.");
            }

            int lastIdx = _redo.Count - 1;
            IBuildUndoAction action = _redo[lastIdx];
            DomainResult res = action.Redo(engine);
            if (!res.IsSuccess)
            {
                return res;
            }

            _redo.RemoveAt(lastIdx);
            _undo.Add(action);
            return DomainResult.Ok();
        }

        public void Clear()
        {
            _undo.Clear();
            _redo.Clear();
        }
    }

    internal sealed class RoomActionSnapshot
    {
        public PlacedRoomId RoomId { get; }
        public RoomCategory Category { get; }
        public RoomTypeId? RoomTypeId { get; }
        public UnitId? LinkedUnitId { get; }
        public RoomRect Bounds { get; }
        public List<DoorPlacement> Doors { get; }
        public Money BuildCostPaid { get; }
        public GridCoord WorkAnchorTile { get; }
        public List<string> InstalledFurnitureKeys { get; }

        public RoomActionSnapshot(PlacedRoom room)
        {
            RoomId = room.Id;
            Category = room.Category;
            RoomTypeId = room.RoomTypeId;
            LinkedUnitId = room.LinkedUnitId;
            Bounds = room.Bounds;
            Doors = new List<DoorPlacement>(room.Doors);
            BuildCostPaid = room.BuildCostPaid;
            WorkAnchorTile = room.WorkAnchorTile;
            InstalledFurnitureKeys = new List<string>(room.InstalledFurnitureKeys);
        }
    }

    internal sealed class PlaceRoomUndoAction : IBuildUndoAction
    {
        private readonly RoomActionSnapshot _snapshot;
        private readonly Money _costPaid;

        public string Description { get; }

        public PlaceRoomUndoAction(RoomActionSnapshot snapshot, Money costPaid)
        {
            _snapshot = snapshot;
            _costPaid = costPaid;
            Description = $"Place {snapshot.Category} ({snapshot.Bounds.Width}x{snapshot.Bounds.Height})";
        }

        public DomainResult Undo(SimulationEngine engine)
            => engine.RemovePlacedRoomExact(_snapshot.RoomId, _costPaid);

        public DomainResult Redo(SimulationEngine engine)
            => engine.RestorePlacedRoomExact(
                _snapshot.RoomId,
                _snapshot.Category,
                _snapshot.RoomTypeId,
                _snapshot.LinkedUnitId,
                _snapshot.Bounds,
                _snapshot.Doors,
                _snapshot.BuildCostPaid,
                _snapshot.WorkAnchorTile,
                _snapshot.InstalledFurnitureKeys,
                -_costPaid);
    }

    internal sealed class DemolishRoomUndoAction : IBuildUndoAction
    {
        private readonly RoomActionSnapshot _snapshot;
        private readonly Money _refundPaid;

        public string Description { get; }

        public DemolishRoomUndoAction(RoomActionSnapshot snapshot, Money refundPaid)
        {
            _snapshot = snapshot;
            _refundPaid = refundPaid;
            Description = $"Demolish {snapshot.Category} ({snapshot.Bounds.Width}x{snapshot.Bounds.Height})";
        }

        public DomainResult Undo(SimulationEngine engine)
            => engine.RestorePlacedRoomExact(
                _snapshot.RoomId,
                _snapshot.Category,
                _snapshot.RoomTypeId,
                _snapshot.LinkedUnitId,
                _snapshot.Bounds,
                _snapshot.Doors,
                _snapshot.BuildCostPaid,
                _snapshot.WorkAnchorTile,
                _snapshot.InstalledFurnitureKeys,
                -_refundPaid);

        public DomainResult Redo(SimulationEngine engine)
            => engine.RemovePlacedRoomExact(_snapshot.RoomId, _refundPaid);
    }

    internal sealed class PlaceFurnitureUndoAction : IBuildUndoAction
    {
        private readonly PlacedRoomId _roomId;
        private readonly string _itemKey;
        private readonly Money _costPaid;

        public string Description { get; }

        public PlaceFurnitureUndoAction(PlacedRoomId roomId, string itemKey, string displayName, Money costPaid)
        {
            _roomId = roomId;
            _itemKey = itemKey;
            _costPaid = costPaid;
            Description = $"Install {displayName}";
        }

        public DomainResult Undo(SimulationEngine engine)
            => engine.RemoveFurnitureExact(_roomId, _itemKey, _costPaid);

        public DomainResult Redo(SimulationEngine engine)
            => engine.AddFurnitureExact(_roomId, _itemKey, -_costPaid);
    }

    internal sealed class RemoveFurnitureUndoAction : IBuildUndoAction
    {
        private readonly PlacedRoomId _roomId;
        private readonly string _itemKey;
        private readonly Money _refundPaid;

        public string Description { get; }

        public RemoveFurnitureUndoAction(PlacedRoomId roomId, string itemKey, string displayName, Money refundPaid)
        {
            _roomId = roomId;
            _itemKey = itemKey;
            _refundPaid = refundPaid;
            Description = $"Remove {displayName}";
        }

        public DomainResult Undo(SimulationEngine engine)
            => engine.AddFurnitureExact(_roomId, _itemKey, -_refundPaid);

        public DomainResult Redo(SimulationEngine engine)
            => engine.RemoveFurnitureExact(_roomId, _itemKey, _refundPaid);
    }
}

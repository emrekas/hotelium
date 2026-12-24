using System;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    public enum OverlayMode
    {
        None = 0,
        Connectivity = 1,
        RoomCondition = 2,
        Occupancy = 3,
        Maintenance = 4,
        Quality = 5
    }

    /// <summary>
    /// Controls visual data overlays, cutaway wall visibility/ducking, and room labels
    /// (read-only visualization of DTO state).
    /// </summary>
    public sealed class OverlayController : MonoBehaviour
    {
        [SerializeField] private OverlayMode _initialMode = OverlayMode.None;
        [SerializeField] private bool _wallDuckingEnabled = true;

        public OverlayMode CurrentMode { get; private set; }
        public bool WallsHidden { get; private set; }
        public bool LabelsVisible { get; private set; } = true;

        public bool WallDuckingEnabled
        {
            get { return _wallDuckingEnabled; }
            set { _wallDuckingEnabled = value; }
        }

        public event Action<OverlayMode> OnOverlayChanged;
        public event Action<bool> OnWallsVisibilityChanged;
        public event Action<bool> OnLabelsVisibilityChanged;

        private void Awake()
        {
            CurrentMode = _initialMode;
        }

        public void SetMode(OverlayMode mode)
        {
            if (CurrentMode == mode)
            {
                return;
            }

            CurrentMode = mode;
            Action<OverlayMode> handler = OnOverlayChanged;
            if (handler != null)
            {
                handler(CurrentMode);
            }
        }

        public void ToggleWalls()
        {
            WallsHidden = !WallsHidden;
            Action<bool> handler = OnWallsVisibilityChanged;
            if (handler != null)
            {
                handler(WallsHidden);
            }
        }

        public void ToggleLabels()
        {
            LabelsVisible = !LabelsVisible;
            Action<bool> handler = OnLabelsVisibilityChanged;
            if (handler != null)
            {
                handler(LabelsVisible);
            }
        }

        public Color? EvaluateRoomOverlayColor(PlacedRoomDto room, OverlayMode mode)
        {
            if (room == null || mode == OverlayMode.None)
            {
                return null;
            }

            const float alpha = 0.45f;

            switch (mode)
            {
                case OverlayMode.Connectivity:
                    return room.IsConnectedToReception
                        ? new Color(0.18f, 0.80f, 0.38f, alpha)
                        : new Color(0.92f, 0.20f, 0.20f, alpha);

                case OverlayMode.RoomCondition:
                    if (room.Category != RoomCategory.GuestRoom || !room.Condition.HasValue)
                    {
                        return null;
                    }

                    switch (room.Condition.Value)
                    {
                        case UnitCondition.Clean:
                            return new Color(0.20f, 0.80f, 0.40f, alpha);
                        case UnitCondition.CleanToBeInspected:
                            return new Color(0.96f, 0.80f, 0.18f, alpha);
                        case UnitCondition.Dirty:
                            return new Color(0.92f, 0.34f, 0.18f, alpha);
                        default:
                            return null;
                    }

                case OverlayMode.Occupancy:
                    if (room.Category != RoomCategory.GuestRoom)
                    {
                        return null;
                    }

                    if (room.IsOccupied)
                    {
                        return new Color(0.18f, 0.56f, 0.96f, alpha);
                    }

                    return room.IsBookable
                        ? new Color(0.75f, 0.82f, 0.90f, 0.30f)
                        : new Color(0.28f, 0.30f, 0.34f, 0.52f);

                case OverlayMode.Maintenance:
                    if (room.Category != RoomCategory.GuestRoom || !room.Maintenance.HasValue)
                    {
                        return null;
                    }

                    switch (room.Maintenance.Value)
                    {
                        case MaintenanceState.None:
                            return new Color(0.22f, 0.78f, 0.42f, 0.28f);
                        case MaintenanceState.OutOfService:
                            return new Color(0.96f, 0.74f, 0.16f, alpha);
                        case MaintenanceState.OutOfOrder:
                            return new Color(0.92f, 0.20f, 0.20f, alpha);
                        case MaintenanceState.OutOfInventory:
                            return new Color(0.62f, 0.32f, 0.86f, alpha);
                        default:
                            return null;
                    }

                case OverlayMode.Quality:
                    if (room.Category == RoomCategory.Corridor)
                    {
                        return null;
                    }

                    float rawT = Mathf.InverseLerp(20f, 100f, room.RoomQualityScore);
                    float qT = Mathf.Round(rawT * 16f) / 16f;
                    Color qLow = new Color(0.86f, 0.34f, 0.20f, alpha);
                    Color qMid = new Color(0.82f, 0.86f, 0.22f, alpha);
                    Color qHigh = new Color(0.10f, 0.82f, 0.34f, alpha);
                    return qT < 0.45f
                        ? Color.Lerp(qLow, qMid, qT / 0.45f)
                        : Color.Lerp(qMid, qHigh, (qT - 0.45f) / 0.55f);

                default:
                    return null;
            }
        }
    }
}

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
    public sealed class OverlayLegendInfo
    {
        public string Title { get; }
        public Color LowColor { get; }
        public string LowLabel { get; }
        public Color MidColor { get; }
        public string MidLabel { get; }
        public Color HighColor { get; }
        public string HighLabel { get; }

        public OverlayLegendInfo(
            string title,
            Color lowColor,
            string lowLabel,
            Color midColor,
            string midLabel,
            Color highColor,
            string highLabel)
        {
            Title = title;
            LowColor = lowColor;
            LowLabel = lowLabel;
            MidColor = midColor;
            MidLabel = midLabel;
            HighColor = highColor;
            HighLabel = highLabel;
        }
    }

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
            SetWallsHidden(!WallsHidden);
        }

        public void SetWallsHidden(bool hidden)
        {
            if (WallsHidden == hidden)
            {
                return;
            }

            WallsHidden = hidden;
            Action<bool> handler = OnWallsVisibilityChanged;
            if (handler != null)
            {
                handler(WallsHidden);
            }
        }

        public void ToggleLabels()
        {
            SetLabelsVisible(!LabelsVisible);
        }

        public void SetLabelsVisible(bool visible)
        {
            if (LabelsVisible == visible)
            {
                return;
            }

            LabelsVisible = visible;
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
                    if (room.Category != RoomCategory.GuestRoom)
                    {
                        return null;
                    }

                    const float condAlpha = 0.48f;
                    float cT = Mathf.Clamp01(room.ConditionScore / 100f);
                    Color cLow = new Color(0.92f, 0.28f, 0.18f, condAlpha);
                    Color cMid = new Color(0.96f, 0.78f, 0.18f, condAlpha);
                    Color cHigh = new Color(0.16f, 0.80f, 0.38f, condAlpha);
                    Color condColor = cT < 0.5f
                        ? Color.Lerp(cLow, cMid, cT / 0.5f)
                        : Color.Lerp(cMid, cHigh, (cT - 0.5f) / 0.5f);

                    if (room.Condition.HasValue && room.Condition.Value == UnitCondition.Dirty)
                    {
                        condColor = Color.Lerp(condColor, cLow, 0.38f);
                    }

                    return condColor;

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

        public string EvaluateRoomOverlayLabel(PlacedRoomDto room, OverlayMode mode)
        {
            if (room == null || mode == OverlayMode.None)
            {
                return null;
            }

            switch (mode)
            {
                case OverlayMode.Quality:
                    if (room.Category == RoomCategory.Corridor) return null;
                    return "Q" + Mathf.RoundToInt(room.RoomQualityScore) + " " + room.RoomQualityStars + "*";

                case OverlayMode.RoomCondition:
                    if (room.Category != RoomCategory.GuestRoom) return null;
                    string suffix = string.Empty;
                    if (room.Condition.HasValue)
                    {
                        if (room.Condition.Value == UnitCondition.Dirty) suffix = " DIRTY";
                        else if (room.Condition.Value == UnitCondition.CleanToBeInspected) suffix = " INSP";
                    }

                    return Mathf.RoundToInt(room.ConditionScore) + "%" + suffix;

                case OverlayMode.Occupancy:
                    if (room.Category != RoomCategory.GuestRoom) return null;
                    return room.IsOccupied ? "OCC" : (room.IsBookable ? "FREE" : "CLOSED");

                case OverlayMode.Connectivity:
                    return room.IsConnectedToReception ? "LINK" : "NO LINK";

                case OverlayMode.Maintenance:
                    if (room.Category != RoomCategory.GuestRoom || !room.Maintenance.HasValue) return null;
                    switch (room.Maintenance.Value)
                    {
                        case MaintenanceState.None: return "OK";
                        case MaintenanceState.OutOfService: return "OOS";
                        case MaintenanceState.OutOfOrder: return "OOO";
                        case MaintenanceState.OutOfInventory: return "OOI";
                        default: return null;
                    }

                default:
                    return null;
            }
        }

        public OverlayLegendInfo GetLegend(OverlayMode mode)
        {
            switch (mode)
            {
                case OverlayMode.Quality:
                    return new OverlayLegendInfo(
                        "QUALITY",
                        new Color(0.86f, 0.34f, 0.20f, 1f), "Low",
                        new Color(0.82f, 0.86f, 0.22f, 1f), "Mid",
                        new Color(0.10f, 0.82f, 0.34f, 1f), "5*");

                case OverlayMode.RoomCondition:
                    return new OverlayLegendInfo(
                        "CONDITION",
                        new Color(0.92f, 0.28f, 0.18f, 1f), "Dirty",
                        new Color(0.96f, 0.78f, 0.18f, 1f), "Warn",
                        new Color(0.16f, 0.80f, 0.38f, 1f), "Fresh");

                case OverlayMode.Occupancy:
                    return new OverlayLegendInfo(
                        "OCCUPANCY",
                        new Color(0.28f, 0.30f, 0.34f, 1f), "Closed",
                        new Color(0.75f, 0.82f, 0.90f, 1f), "Free",
                        new Color(0.18f, 0.56f, 0.96f, 1f), "Occ");

                case OverlayMode.Connectivity:
                    return new OverlayLegendInfo(
                        "ACCESS",
                        new Color(0.92f, 0.20f, 0.20f, 1f), "No Link",
                        new Color(0.96f, 0.78f, 0.18f, 1f), "Partial",
                        new Color(0.18f, 0.80f, 0.38f, 1f), "Linked");

                case OverlayMode.Maintenance:
                    return new OverlayLegendInfo(
                        "MAINT",
                        new Color(0.92f, 0.20f, 0.20f, 1f), "OOO",
                        new Color(0.96f, 0.74f, 0.16f, 1f), "OOS",
                        new Color(0.22f, 0.78f, 0.42f, 1f), "OK");

                default:
                    return null;
            }
        }
    }
}

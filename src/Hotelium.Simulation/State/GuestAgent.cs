using System;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;

namespace Hotelium.Simulation.State
{
    /// <summary>
    /// Deterministic visual guest actor synchronized with Reservation lifecycle and BFS paths
    /// so presentation layers render lively guest arrivals, check-ins, room stays, and departures.
    /// </summary>
    public sealed class GuestAgent
    {
        public ReservationId ReservationId { get; }
        public GuestId GuestId { get; }
        public string DisplayName { get; }
        public GuestSegment Segment { get; }
        public int PartySize { get; }
        public PlacedRoomId? AssignedPlacedRoomId { get; private set; }
        public UnitId? AssignedUnitId { get; private set; }
        public string AssignedUnitNumber { get; private set; }
        public GuestVisualState VisualState { get; private set; }
        public GridCoord CurrentTile { get; private set; }
        public GridCoord TargetTile { get; private set; }
        public float MoveProgress { get; private set; }
        public float MoodScore { get; private set; }
        public int StayNights { get; }
        public decimal NightlyRate { get; }
        public int StateTimerMinutes { get; private set; }
        public int WanderCooldownMinutes { get; private set; }

        public GuestAgent(
            ReservationId reservationId,
            GuestId guestId,
            string displayName,
            GuestSegment segment,
            int partySize,
            PlacedRoomId? assignedPlacedRoomId,
            UnitId? assignedUnitId,
            string assignedUnitNumber,
            GuestVisualState visualState,
            GridCoord startTile,
            float moodScore,
            int stayNights,
            decimal nightlyRate,
            int stateTimerMinutes = 0,
            int wanderCooldownMinutes = 15,
            GridCoord? targetTile = null,
            float moveProgress = 0f)
        {
            if (reservationId.IsEmpty) throw new ArgumentException("ReservationId cannot be empty.", nameof(reservationId));
            ReservationId = reservationId;
            GuestId = guestId;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? "Guest" : displayName;
            Segment = segment;
            PartySize = Math.Max(1, partySize);
            AssignedPlacedRoomId = assignedPlacedRoomId;
            AssignedUnitId = assignedUnitId;
            AssignedUnitNumber = assignedUnitNumber ?? string.Empty;
            VisualState = visualState;
            CurrentTile = startTile;
            TargetTile = targetTile ?? startTile;
            MoveProgress = Clamp01(moveProgress);
            MoodScore = Clamp0100(moodScore);
            StayNights = Math.Max(1, stayNights);
            NightlyRate = nightlyRate;
            StateTimerMinutes = Math.Max(0, stateTimerMinutes);
            WanderCooldownMinutes = Math.Max(0, wanderCooldownMinutes);
        }

        public static GuestAgent Rehydrate(
            ReservationId reservationId,
            GuestId guestId,
            string displayName,
            GuestSegment segment,
            int partySize,
            PlacedRoomId? assignedPlacedRoomId,
            UnitId? assignedUnitId,
            string assignedUnitNumber,
            GuestVisualState visualState,
            GridCoord currentTile,
            GridCoord targetTile,
            float moveProgress,
            float moodScore,
            int stayNights,
            decimal nightlyRate,
            int stateTimerMinutes,
            int wanderCooldownMinutes)
        {
            return new GuestAgent(
                reservationId,
                guestId,
                displayName,
                segment,
                partySize,
                assignedPlacedRoomId,
                assignedUnitId,
                assignedUnitNumber,
                visualState,
                currentTile,
                moodScore,
                stayNights,
                nightlyRate,
                stateTimerMinutes,
                wanderCooldownMinutes,
                targetTile,
                moveProgress);
        }

        public void SetAssignedRoom(PlacedRoomId? placedRoomId, UnitId? unitId, string unitNumber)
        {
            AssignedPlacedRoomId = placedRoomId;
            AssignedUnitId = unitId;
            AssignedUnitNumber = unitNumber ?? string.Empty;
        }

        public void SetState(GuestVisualState state, int timerMinutes = 0)
        {
            VisualState = state;
            StateTimerMinutes = Math.Max(0, timerMinutes);
        }

        public void SetPosition(GridCoord currentTile, GridCoord targetTile, float moveProgress)
        {
            CurrentTile = currentTile;
            TargetTile = targetTile;
            MoveProgress = Clamp01(moveProgress);
        }

        public void SetMoodScore(float score)
        {
            MoodScore = Clamp0100(score);
        }

        public void AdjustMood(float delta)
        {
            MoodScore = Clamp0100(MoodScore + delta);
        }

        public void DecrementStateTimer()
        {
            if (StateTimerMinutes > 0)
            {
                StateTimerMinutes--;
            }
        }

        public void SetWanderCooldown(int minutes)
        {
            WanderCooldownMinutes = Math.Max(0, minutes);
        }

        public void DecrementWanderCooldown()
        {
            if (WanderCooldownMinutes > 0)
            {
                WanderCooldownMinutes--;
            }
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        private static float Clamp0100(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}

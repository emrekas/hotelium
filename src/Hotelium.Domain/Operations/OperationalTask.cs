using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Operations
{
    public sealed class OperationalTask
    {
        public TaskId Id { get; }
        public OperationalTaskType Type { get; }
        public EmployeeRole RequiredRole { get; }
        public int Priority { get; }
        public PlacedRoomId? TargetPlacedRoomId { get; }
        public UnitId? TargetUnitId { get; }
        public ReservationId? TargetReservationId { get; }
        public EmployeeId? AssignedEmployeeId { get; private set; }
        public float BaseDurationMinutes { get; }
        public float RemainingWorkMinutes { get; private set; }
        public OperationalTaskStatus Status { get; private set; }
        public long CreatedAtGameMinute { get; }
        public long? CompletedAtGameMinute { get; private set; }

        public OperationalTask(
            TaskId id,
            OperationalTaskType type,
            EmployeeRole requiredRole,
            int priority,
            float baseDurationMinutes,
            long createdAtGameMinute,
            PlacedRoomId? targetPlacedRoomId = null,
            UnitId? targetUnitId = null,
            ReservationId? targetReservationId = null)
        {
            if (id.IsEmpty) throw new ArgumentException("TaskId cannot be empty.", nameof(id));
            if (baseDurationMinutes <= 0f) throw new ArgumentOutOfRangeException(nameof(baseDurationMinutes), "Duration must be > 0.");

            Id = id;
            Type = type;
            RequiredRole = requiredRole;
            Priority = priority;
            BaseDurationMinutes = baseDurationMinutes;
            RemainingWorkMinutes = baseDurationMinutes;
            CreatedAtGameMinute = createdAtGameMinute;
            TargetPlacedRoomId = targetPlacedRoomId;
            TargetUnitId = targetUnitId;
            TargetReservationId = targetReservationId;
            Status = OperationalTaskStatus.Pending;
        }

        public static OperationalTask Rehydrate(
            TaskId id,
            OperationalTaskType type,
            EmployeeRole requiredRole,
            int priority,
            PlacedRoomId? targetPlacedRoomId,
            UnitId? targetUnitId,
            ReservationId? targetReservationId,
            EmployeeId? assignedEmployeeId,
            float baseDurationMinutes,
            float remainingWorkMinutes,
            OperationalTaskStatus status,
            long createdAtGameMinute,
            long? completedAtGameMinute)
        {
            return new OperationalTask(
                id, type, requiredRole, priority, baseDurationMinutes,
                createdAtGameMinute, targetPlacedRoomId, targetUnitId, targetReservationId)
            {
                AssignedEmployeeId = assignedEmployeeId,
                RemainingWorkMinutes = Math.Max(0f, remainingWorkMinutes),
                Status = status,
                CompletedAtGameMinute = completedAtGameMinute
            };
        }

        public void AssignTo(EmployeeId employeeId)
        {
            if (employeeId.IsEmpty) throw new ArgumentException("EmployeeId cannot be empty.", nameof(employeeId));
            AssignedEmployeeId = employeeId;
            Status = OperationalTaskStatus.Assigned;
        }

        public void ReleaseBackToPending()
        {
            if (Status == OperationalTaskStatus.Completed || Status == OperationalTaskStatus.Cancelled)
            {
                return;
            }

            AssignedEmployeeId = null;
            Status = OperationalTaskStatus.Pending;
        }

        public void StartWork()
        {
            if (Status == OperationalTaskStatus.Assigned || Status == OperationalTaskStatus.Pending)
            {
                Status = OperationalTaskStatus.InProgress;
            }
        }

        /// <summary>Advances task work; returns true if the task just completed.</summary>
        public bool AdvanceWork(float effectiveMinutes, long currentGameMinute)
        {
            if (Status == OperationalTaskStatus.Completed || Status == OperationalTaskStatus.Cancelled)
            {
                return false;
            }

            if (effectiveMinutes < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(effectiveMinutes), "Work minutes cannot be negative.");
            }

            Status = OperationalTaskStatus.InProgress;
            RemainingWorkMinutes = Math.Max(0f, RemainingWorkMinutes - effectiveMinutes);
            if (RemainingWorkMinutes <= 0f)
            {
                Status = OperationalTaskStatus.Completed;
                CompletedAtGameMinute = currentGameMinute;
                return true;
            }

            return false;
        }

        public void Cancel()
        {
            if (Status == OperationalTaskStatus.Completed)
            {
                return;
            }

            AssignedEmployeeId = null;
            Status = OperationalTaskStatus.Cancelled;
        }
    }
}

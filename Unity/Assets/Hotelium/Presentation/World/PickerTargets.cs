using System;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Collider marker attached to employee world proxies so BuildToolController can pick them cleanly.
    /// </summary>
    public sealed class EmployeePickerTarget : MonoBehaviour
    {
        public EmployeeId EmployeeId { get; set; }
    }

    /// <summary>
    /// Collider marker attached to guest world proxies so BuildToolController can pick them cleanly.
    /// </summary>
    public sealed class GuestPickerTarget : MonoBehaviour
    {
        public ReservationId ReservationId { get; set; }
    }

    /// <summary>
    /// Collider marker attached to hovering incident beacons so BuildToolController can pick the incident and room.
    /// </summary>
    public sealed class IncidentPickerTarget : MonoBehaviour
    {
        public Guid IncidentId { get; set; }
        public PlacedRoomId PlacedRoomId { get; set; }
    }
}

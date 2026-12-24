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
}

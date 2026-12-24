using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Reservations
{
    public readonly struct StayEventRecord
    {
        public long GameMinute { get; }
        public StayEventCode Code { get; }
        public float Delta { get; }
        public string Detail { get; }

        public StayEventRecord(long gameMinute, StayEventCode code, float delta, string detail = "")
        {
            GameMinute = gameMinute;
            Code = code;
            Delta = delta;
            Detail = detail ?? string.Empty;
        }
    }
}

using System;

namespace Hotelium.Domain.Common
{
    public interface IDomainEvent
    {
        Guid EventId { get; }
        long OccurredAtGameMinute { get; }
    }
}

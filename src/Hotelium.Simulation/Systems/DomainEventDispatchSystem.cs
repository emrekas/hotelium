namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 8: Drains accumulated IDomainEvents in FIFO order into the batch result list
    /// and forwards each event to an optional registered bus sink.
    /// </summary>
    public sealed class DomainEventDispatchSystem : ISimulationSystem
    {
        public string Name => "DomainEventDispatch";

        public void Tick(SimulationContext context)
        {
            var pending = context.PendingEvents;
            if (pending.Count == 0)
            {
                return;
            }

            var sink = context.EventSink;
            for (int i = 0; i < pending.Count; i++)
            {
                var ev = pending[i];
                context.TickBatchEvents.Add(ev);
                sink?.Invoke(ev);
            }

            pending.Clear();
        }
    }
}

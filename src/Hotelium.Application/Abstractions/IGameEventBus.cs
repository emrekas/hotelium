using System;

namespace Hotelium.Application.Abstractions
{
    public interface IGameEventBus
    {
        IDisposable Subscribe<TEvent>(Action<TEvent> handler);
        void Unsubscribe<TEvent>(Action<TEvent> handler);
        void Publish<TEvent>(TEvent evt);
    }
}

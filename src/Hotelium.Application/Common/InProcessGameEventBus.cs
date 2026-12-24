using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;

namespace Hotelium.Application.Common
{
    /// <summary>
    /// Simple single-threaded in-process event bus suitable for Unity main thread and headless tests.
    /// Supports safe subscribe/unsubscribe during event dispatch.
    /// </summary>
    public sealed class InProcessGameEventBus : IGameEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler is null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            Type eventType = typeof(TEvent);
            if (!_handlers.TryGetValue(eventType, out List<Delegate>? list))
            {
                list = new List<Delegate>();
                _handlers[eventType] = list;
            }

            list.Add(handler);
            return new SubscriptionHandle<TEvent>(this, handler);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler is null)
            {
                return;
            }

            Type eventType = typeof(TEvent);
            if (_handlers.TryGetValue(eventType, out List<Delegate>? list))
            {
                list.Remove(handler);
                if (list.Count == 0)
                {
                    _handlers.Remove(eventType);
                }
            }
        }

        public void Publish<TEvent>(TEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            Type eventType = typeof(TEvent);
            if (!_handlers.TryGetValue(eventType, out List<Delegate>? list) || list.Count == 0)
            {
                return;
            }

            Delegate[] snapshot = list.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i] is Action<TEvent> typed)
                {
                    typed(evt);
                }
            }
        }

        public void Clear()
        {
            _handlers.Clear();
        }

        private sealed class SubscriptionHandle<TEvent> : IDisposable
        {
            private InProcessGameEventBus? _bus;
            private Action<TEvent>? _handler;

            public SubscriptionHandle(InProcessGameEventBus bus, Action<TEvent> handler)
            {
                _bus = bus;
                _handler = handler;
            }

            public void Dispose()
            {
                InProcessGameEventBus? bus = _bus;
                Action<TEvent>? handler = _handler;
                if (bus != null && handler != null)
                {
                    _bus = null;
                    _handler = null;
                    bus.Unsubscribe(handler);
                }
            }
        }
    }
}

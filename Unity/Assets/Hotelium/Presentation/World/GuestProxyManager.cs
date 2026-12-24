using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Pools and updates <see cref="GuestProxyView"/> instances from <see cref="IGameApplicationService.GetGuestAgentsView"/>.
    /// Exposes guest position lookups and taxi-bay activity flag for <see cref="TaxiShuttleView"/> and <see cref="WorldFeedbackSystem"/>.
    /// </summary>
    public sealed class GuestProxyManager : MonoBehaviour
    {
        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private HotelWorldView _worldView;

        private readonly Dictionary<ReservationId, GuestProxyView> _activeGuests = new Dictionary<ReservationId, GuestProxyView>();
        private readonly Stack<GuestProxyView> _pool = new Stack<GuestProxyView>();
        private Transform _guestsRoot;

        public bool HasTaxiActivity { get; private set; }

        private void Awake()
        {
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();

            if (_guestsRoot == null)
            {
                _guestsRoot = new GameObject("Guests").transform;
                _guestsRoot.SetParent(transform, false);
            }
        }

        private void OnEnable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty += SyncGuests;
            }
        }

        private void OnDisable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= SyncGuests;
            }
        }

        private void Start()
        {
            SyncGuests();
        }

        private void Update()
        {
            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            float dt = Time.deltaTime;
            foreach (KeyValuePair<ReservationId, GuestProxyView> kvp in _activeGuests)
            {
                kvp.Value.TickVisual(dt, tileSize);
            }
        }

        public bool TryGetGuestPosition(ReservationId reservationId, out Vector3 position)
        {
            if (_activeGuests.TryGetValue(reservationId, out GuestProxyView view) && view != null)
            {
                position = view.transform.position;
                return true;
            }

            position = Vector3.zero;
            return false;
        }

        public void SyncGuests()
        {
            EnsureInitialized();
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                HasTaxiActivity = false;
                ClearAll();
                return;
            }

            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            IReadOnlyList<GuestProxyDto> guests = game.GetGuestAgentsView();
            var seen = new HashSet<ReservationId>();
            bool taxiNeeded = false;

            if (guests != null)
            {
                for (int i = 0; i < guests.Count; i++)
                {
                    GuestProxyDto dto = guests[i];
                    if (dto.VisualState == GuestVisualState.Departed)
                    {
                        continue;
                    }

                    if (dto.VisualState == GuestVisualState.TaxiArriving || dto.VisualState == GuestVisualState.LeavingToTaxi)
                    {
                        taxiNeeded = true;
                    }

                    seen.Add(dto.ReservationId);
                    if (!_activeGuests.TryGetValue(dto.ReservationId, out GuestProxyView view))
                    {
                        view = RentView();
                        _activeGuests[dto.ReservationId] = view;
                    }

                    view.Bind(dto, tileSize);
                }
            }

            HasTaxiActivity = taxiNeeded;

            var toRemove = new List<ReservationId>();
            foreach (KeyValuePair<ReservationId, GuestProxyView> kvp in _activeGuests)
            {
                if (!seen.Contains(kvp.Key))
                {
                    toRemove.Add(kvp.Key);
                }
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                ReservationId id = toRemove[i];
                GuestProxyView view = _activeGuests[id];
                _activeGuests.Remove(id);
                view.ResetState();
                view.gameObject.SetActive(false);
                _pool.Push(view);
            }
        }

        private void ClearAll()
        {
            foreach (KeyValuePair<ReservationId, GuestProxyView> kvp in _activeGuests)
            {
                kvp.Value.ResetState();
                kvp.Value.gameObject.SetActive(false);
                _pool.Push(kvp.Value);
            }

            _activeGuests.Clear();
        }

        private GuestProxyView RentView()
        {
            if (_pool.Count > 0)
            {
                GuestProxyView recycled = _pool.Pop();
                recycled.gameObject.SetActive(true);
                return recycled;
            }

            var go = new GameObject("GuestProxy");
            go.transform.SetParent(_guestsRoot, false);
            return go.AddComponent<GuestProxyView>();
        }
    }
}

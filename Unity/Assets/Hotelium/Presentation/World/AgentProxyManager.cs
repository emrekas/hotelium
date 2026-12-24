using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Pools and updates <see cref="AgentProxyView"/> instances from <see cref="IGameApplicationService.GetAgentsView"/>.
    /// </summary>
    public sealed class AgentProxyManager : MonoBehaviour
    {
        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private HotelWorldView _worldView;

        private readonly Dictionary<EmployeeId, AgentProxyView> _activeAgents = new Dictionary<EmployeeId, AgentProxyView>();
        private readonly Stack<AgentProxyView> _pool = new Stack<AgentProxyView>();
        private Transform _agentsRoot;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();

            if (_agentsRoot == null)
            {
                _agentsRoot = new GameObject("Agents").transform;
                _agentsRoot.SetParent(transform, false);
            }
        }

        private void OnEnable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty += SyncAgents;
            }
        }

        private void OnDisable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= SyncAgents;
            }
        }

        private void Start()
        {
            SyncAgents();
        }

        private void Update()
        {
            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            float dt = Time.deltaTime;
            foreach (KeyValuePair<EmployeeId, AgentProxyView> kvp in _activeAgents)
            {
                kvp.Value.TickVisual(dt, tileSize);
            }
        }

        public bool TryGetAgentPosition(EmployeeId id, out Vector3 position)
        {
            if (_activeAgents.TryGetValue(id, out AgentProxyView view) && view != null)
            {
                position = view.transform.position;
                return true;
            }

            position = Vector3.zero;
            return false;
        }

        public bool TryGetAnyAgentPositionByRole(EmployeeRole role, out Vector3 position)
        {
            foreach (KeyValuePair<EmployeeId, AgentProxyView> kvp in _activeAgents)
            {
                if (kvp.Value != null && kvp.Value.CurrentData != null && kvp.Value.CurrentData.Role == role)
                {
                    position = kvp.Value.transform.position;
                    return true;
                }
            }

            position = Vector3.zero;
            return false;
        }

        public void SyncAgents()
        {
            EnsureInitialized();
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                ClearAll();
                return;
            }

            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            IReadOnlyList<AgentProxyDto> agents = game.GetAgentsView();
            var seen = new HashSet<EmployeeId>();

            if (agents != null)
            {
                for (int i = 0; i < agents.Count; i++)
                {
                    AgentProxyDto dto = agents[i];
                    seen.Add(dto.EmployeeId);

                    if (!_activeAgents.TryGetValue(dto.EmployeeId, out AgentProxyView view))
                    {
                        view = RentView();
                        _activeAgents[dto.EmployeeId] = view;
                    }

                    view.Bind(dto, tileSize);
                }
            }

            var toRemove = new List<EmployeeId>();
            foreach (KeyValuePair<EmployeeId, AgentProxyView> kvp in _activeAgents)
            {
                if (!seen.Contains(kvp.Key))
                {
                    toRemove.Add(kvp.Key);
                }
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                EmployeeId id = toRemove[i];
                AgentProxyView view = _activeAgents[id];
                _activeAgents.Remove(id);
                view.ResetState();
                view.gameObject.SetActive(false);
                _pool.Push(view);
            }
        }

        private void ClearAll()
        {
            foreach (KeyValuePair<EmployeeId, AgentProxyView> kvp in _activeAgents)
            {
                kvp.Value.ResetState();
                kvp.Value.gameObject.SetActive(false);
                _pool.Push(kvp.Value);
            }

            _activeAgents.Clear();
        }

        private AgentProxyView RentView()
        {
            if (_pool.Count > 0)
            {
                AgentProxyView recycled = _pool.Pop();
                recycled.gameObject.SetActive(true);
                return recycled;
            }

            var go = new GameObject("AgentProxy");
            go.transform.SetParent(_agentsRoot, false);
            return go.AddComponent<AgentProxyView>();
        }
    }
}

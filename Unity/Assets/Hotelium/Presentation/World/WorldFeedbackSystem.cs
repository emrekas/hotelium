using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Build;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Listens to domain events and spawns billboarded floating feedback text (+money, Cleaned!,
    /// Repaired!, Upgraded!, +Morale!, ratings, occasional speech micro-text) and simple quad burst
    /// particles (sparkle on clean, spark on repair, dust puff on build/demolish).
    /// </summary>
    public sealed class WorldFeedbackSystem : MonoBehaviour
    {
        private sealed class FloatingItem
        {
            public GameObject Go;
            public TextMesh Mesh;
            public Vector3 StartPos;
            public float Elapsed;
            public float Duration;
            public float RiseSpeed;
            public Color BaseColor;
        }

        private sealed class ParticleQuad
        {
            public GameObject Go;
            public Renderer Rend;
            public Vector3 Velocity;
            public float Elapsed;
            public float Duration;
            public float Gravity;
            public float BaseScale;
            public Color BaseColor;
        }

        private static readonly string[] ReceptionLines =
        {
            "Welcome in!",
            "Key's ready!",
            "Enjoy your stay!",
            "Here's your card!"
        };

        private static readonly string[] HousekeeperLines =
        {
            "Sparkling clean!",
            "Fresh towels!",
            "Spotless suite!"
        };

        private static readonly string[] MaintenanceLines =
        {
            "Fixed it!",
            "Good as new!",
            "AC's humming!"
        };

        private static readonly string[] GuestHappyLines =
        {
            "Love this place!",
            "So comfy!",
            "Five stars!"
        };

        private static readonly string[] GuestUnhappyLines =
        {
            "Dirty room!",
            "Slow service!",
            "Where's my key?"
        };

        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private HotelWorldView _worldView;
        [SerializeField] private AgentProxyManager _agentManager;
        [SerializeField] private GuestProxyManager _guestManager;
        [SerializeField] private BuildToolController _buildToolController;

        private readonly List<IDisposable> _subscriptions = new List<IDisposable>();
        private readonly List<FloatingItem> _activeTexts = new List<FloatingItem>();
        private readonly List<ParticleQuad> _activeParticles = new List<ParticleQuad>();
        private readonly Dictionary<Guid, Vector3> _incidentPositions = new Dictionary<Guid, Vector3>();
        private IGameApplicationService _boundGame;
        private Transform _fxRoot;
        private UnityEngine.Camera _cachedCam;
        private int _lineCounter;

        private void Awake()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();
            if (_agentManager == null) _agentManager = FindAnyObjectByType<AgentProxyManager>();
            if (_guestManager == null) _guestManager = FindAnyObjectByType<GuestProxyManager>();
            if (_buildToolController == null) _buildToolController = FindAnyObjectByType<BuildToolController>();

            _fxRoot = new GameObject("WorldFeedback").transform;
            _fxRoot.SetParent(transform, false);
        }

        private void OnEnable()
        {
            TryBind();
            if (_simulationHost != null && _simulationHost.Bootstrap != null)
            {
                _simulationHost.Bootstrap.OnGameInitialized += HandleGameInitialized;
            }
        }

        private void OnDisable()
        {
            if (_simulationHost != null && _simulationHost.Bootstrap != null)
            {
                _simulationHost.Bootstrap.OnGameInitialized -= HandleGameInitialized;
            }

            Unbind();
        }

        private void Update()
        {
            if (_boundGame == null)
            {
                TryBind();
            }

            if (_cachedCam == null)
            {
                _cachedCam = UnityEngine.Camera.main;
            }

            float dt = Time.deltaTime;
            Quaternion billRot = _cachedCam != null
                ? Quaternion.LookRotation(_cachedCam.transform.forward, _cachedCam.transform.up)
                : Quaternion.identity;

            for (int i = _activeTexts.Count - 1; i >= 0; i--)
            {
                FloatingItem item = _activeTexts[i];
                item.Elapsed += dt;
                if (item.Elapsed >= item.Duration)
                {
                    Destroy(item.Go);
                    _activeTexts.RemoveAt(i);
                    continue;
                }

                float t = item.Elapsed / item.Duration;
                float easeOut = 1f - (1f - t) * (1f - t);
                item.Go.transform.position = item.StartPos + Vector3.up * (item.RiseSpeed * easeOut);
                item.Go.transform.rotation = billRot;

                Color c = item.BaseColor;
                c.a = t < 0.6f ? 1f : Mathf.Clamp01(1f - (t - 0.6f) / 0.4f);
                item.Mesh.color = c;
            }

            for (int i = _activeParticles.Count - 1; i >= 0; i--)
            {
                ParticleQuad p = _activeParticles[i];
                p.Elapsed += dt;
                if (p.Elapsed >= p.Duration)
                {
                    Destroy(p.Go);
                    _activeParticles.RemoveAt(i);
                    continue;
                }

                p.Velocity.y -= p.Gravity * dt;
                p.Go.transform.position += p.Velocity * dt;
                p.Go.transform.rotation = billRot;

                float t = p.Elapsed / p.Duration;
                float s = p.BaseScale * (1f - t * 0.65f);
                p.Go.transform.localScale = new Vector3(s, s, s);
                Color c = p.BaseColor;
                c.a = Mathf.Round(Mathf.Clamp01(1f - t) * 8f) / 8f; // quantized alpha bounds cached materials
                p.Rend.sharedMaterial = RoomPalette.GetTransparent(c);
            }
        }

        public void SpawnFloatingText(Vector3 worldPos, string text, Color color, float duration = 1.8f, float charSize = 0.068f, float riseDistance = 1.1f)
        {
            if (_activeTexts.Count > 40)
            {
                Destroy(_activeTexts[0].Go);
                _activeTexts.RemoveAt(0);
            }

            var go = new GameObject("FloatText");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = worldPos;

            var mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.font = RoomPalette.GetBuiltinFont();
            mesh.fontSize = 36;
            mesh.characterSize = charSize;
            mesh.fontStyle = FontStyle.Bold;
            mesh.alignment = TextAlignment.Center;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.color = color;

            _activeTexts.Add(new FloatingItem
            {
                Go = go,
                Mesh = mesh,
                StartPos = worldPos,
                Elapsed = 0f,
                Duration = duration,
                RiseSpeed = riseDistance,
                BaseColor = color
            });
        }

        public void SpawnDustBurst(Vector3 center)
        {
            SpawnQuadBurst(center, new Color(0.86f, 0.82f, 0.74f, 0.85f), 10, 1.8f, 0.24f, 0.65f, 1.5f);
        }

        public void SpawnSparkleBurst(Vector3 center)
        {
            SpawnQuadBurst(center, RoomPalette.Hex("#58D68D"), 10, 2.2f, 0.16f, 0.72f, 0.8f);
        }

        public void SpawnSparkleBurst(Vector3 center, Color color)
        {
            SpawnQuadBurst(center, color, 12, 2.4f, 0.17f, 0.78f, 0.8f);
        }

        public void SpawnRepairSparkBurst(Vector3 center)
        {
            SpawnQuadBurst(center, RoomPalette.Hex("#FF9F1A"), 10, 2.8f, 0.15f, 0.58f, 4.0f);
        }

        private void SpawnQuadBurst(Vector3 center, Color color, int count, float speed, float scale, float duration, float gravity)
        {
            if (_activeParticles.Count > 120)
            {
                return;
            }

            Material mat = RoomPalette.GetTransparent(color);
            for (int i = 0; i < count; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "BurstQuad";
                q.transform.SetParent(_fxRoot, false);
                q.transform.position = center;
                q.transform.localScale = new Vector3(scale, scale, scale);
                var rend = q.GetComponent<Renderer>();
                rend.sharedMaterial = mat;
                rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                Destroy(q.GetComponent<Collider>());

                float angle = (Mathf.PI * 2f * i) / count + UnityEngine.Random.Range(-0.2f, 0.2f);
                float horiz = speed * UnityEngine.Random.Range(0.45f, 1.0f);
                float vert = speed * UnityEngine.Random.Range(0.35f, 0.95f);

                _activeParticles.Add(new ParticleQuad
                {
                    Go = q,
                    Rend = rend,
                    Velocity = new Vector3(Mathf.Cos(angle) * horiz, vert, Mathf.Sin(angle) * horiz),
                    Elapsed = 0f,
                    Duration = duration,
                    Gravity = gravity,
                    BaseScale = scale,
                    BaseColor = color
                });
            }
        }

        private void HandleGameInitialized(IGameApplicationService game)
        {
            TryBind();
        }

        private void TryBind()
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || ReferenceEquals(game, _boundGame))
            {
                return;
            }

            Unbind();
            _boundGame = game;

            _subscriptions.Add(game.Events.Subscribe<GuestCheckedInEvent>(OnGuestCheckedIn));
            _subscriptions.Add(game.Events.Subscribe<GuestCheckedOutEvent>(OnGuestCheckedOut));
            _subscriptions.Add(game.Events.Subscribe<TaskCompletedEvent>(OnTaskCompleted));
            _subscriptions.Add(game.Events.Subscribe<FurniturePlacedEvent>(OnFurniturePlaced));
            _subscriptions.Add(game.Events.Subscribe<FurnitureRemovedEvent>(OnFurnitureRemoved));
            _subscriptions.Add(game.Events.Subscribe<EmployeeRaiseGivenEvent>(OnEmployeeRaise));
            _subscriptions.Add(game.Events.Subscribe<RoomPlacedEvent>(OnRoomPlaced));
            _subscriptions.Add(game.Events.Subscribe<RoomDemolishedEvent>(OnRoomDemolished));
            _subscriptions.Add(game.Events.Subscribe<EmployeeLowMoraleWarningEvent>(OnLowMorale));
            _subscriptions.Add(game.Events.Subscribe<CriticRevealedEvent>(OnCriticRevealed));
            _subscriptions.Add(game.Events.Subscribe<IncidentSpawnedEvent>(OnIncidentSpawned));
            _subscriptions.Add(game.Events.Subscribe<IncidentResolvedEvent>(OnIncidentResolved));
            _subscriptions.Add(game.Events.Subscribe<IncidentEscalatedEvent>(OnIncidentEscalated));
            _subscriptions.Add(game.Events.Subscribe<RoomTemplateSavedEvent>(OnRoomTemplateSaved));
        }

        private void Unbind()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _subscriptions.Clear();
            _boundGame = null;
        }

        private string GetCurrencySymbol()
        {
            if (_boundGame != null && _boundGame.HasActiveGame)
            {
                return _boundGame.GetKpiSummary().CurrencySymbol;
            }

            return "$";
        }

        private Vector3 ResolveReceptionOrFallback()
        {
            if (_agentManager != null && _agentManager.TryGetAnyAgentPositionByRole(EmployeeRole.Receptionist, out Vector3 rPos))
            {
                return rPos;
            }

            if (_worldView != null && _worldView.CurrentGrid != null)
            {
                return _worldView.GridToWorldCenter(_worldView.CurrentGrid.EntranceX, _worldView.CurrentGrid.EntranceY + 1);
            }

            return new Vector3(10f, 0f, 2f);
        }

        private void OnGuestCheckedIn(GuestCheckedInEvent evt)
        {
            Vector3 pos;
            if (_guestManager == null || !_guestManager.TryGetGuestPosition(evt.ReservationId, out pos))
            {
                if (_worldView == null || !_worldView.TryGetUnitRoomCenter(evt.UnitId, out pos))
                {
                    pos = ResolveReceptionOrFallback();
                }
            }

            string sym = GetCurrencySymbol();
            string amount = evt.NightlyRate > 0m ? "+" + sym + evt.NightlyRate.ToString("N0") : "Check-In!";
            SpawnFloatingText(pos + Vector3.up * 1.35f, amount, RoomPalette.Hex("#2ECC71"), 1.8f, 0.072f, 1.1f);

            if ((_lineCounter++ % 2) == 0)
            {
                string line = ReceptionLines[_lineCounter % ReceptionLines.Length];
                Vector3 bubblePos = ResolveReceptionOrFallback() + Vector3.up * 1.55f;
                SpawnFloatingText(bubblePos, line, new Color(1f, 0.98f, 0.90f, 1f), 1.8f, 0.052f, 0.65f);
            }
        }

        private void OnGuestCheckedOut(GuestCheckedOutEvent evt)
        {
            Vector3 pos;
            if (_guestManager == null || !_guestManager.TryGetGuestPosition(evt.ReservationId, out pos))
            {
                if (_worldView == null || !_worldView.TryGetUnitRoomCenter(evt.UnitId, out pos))
                {
                    pos = ResolveReceptionOrFallback();
                }
            }

            float stars = evt.SatisfactionScore > 5.5f ? (evt.SatisfactionScore / 20f) : evt.SatisfactionScore;
            stars = Mathf.Clamp(stars, 1f, 5f);
            bool happy = stars >= 3.5f;
            string rating = stars.ToString("F1") + "/5";
            Color col = happy ? RoomPalette.Hex("#F9C74F") : RoomPalette.Hex("#FF6B6B");
            SpawnFloatingText(pos + Vector3.up * 1.35f, rating, col, 1.8f, 0.072f, 1.15f);

            string[] pool = happy ? GuestHappyLines : GuestUnhappyLines;
            string line = pool[Mathf.Abs(_lineCounter++) % pool.Length];
            SpawnFloatingText(pos + Vector3.up * 1.72f, line, happy ? RoomPalette.Hex("#E8F8F5") : RoomPalette.Hex("#FFD6D6"), 1.8f, 0.050f, 0.65f);
        }

        private void OnTaskCompleted(TaskCompletedEvent evt)
        {
            Vector3 pos = ResolveReceptionOrFallback();
            if (evt.CompletedByEmployeeId.HasValue && _agentManager != null &&
                _agentManager.TryGetAgentPosition(evt.CompletedByEmployeeId.Value, out Vector3 ePos))
            {
                pos = ePos;
            }

            switch (evt.TaskType)
            {
                case OperationalTaskType.Cleaning:
                case OperationalTaskType.Inspection:
                    SpawnFloatingText(pos + Vector3.up * 1.32f, "Cleaned!", RoomPalette.Hex("#2ECC71"), 1.8f, 0.068f, 1.0f);
                    SpawnSparkleBurst(pos + Vector3.up * 0.55f);
                    if ((_lineCounter++ % 2) == 0)
                    {
                        SpawnFloatingText(pos + Vector3.up * 1.65f, HousekeeperLines[_lineCounter % HousekeeperLines.Length], Color.white, 1.8f, 0.050f, 0.65f);
                    }
                    break;

                case OperationalTaskType.MinorRepair:
                case OperationalTaskType.OutOfOrderRepair:
                    SpawnFloatingText(pos + Vector3.up * 1.32f, "Repaired!", RoomPalette.Hex("#FFA726"), 1.8f, 0.068f, 1.0f);
                    SpawnRepairSparkBurst(pos + Vector3.up * 0.65f);
                    if ((_lineCounter++ % 2) == 0)
                    {
                        SpawnFloatingText(pos + Vector3.up * 1.65f, MaintenanceLines[_lineCounter % MaintenanceLines.Length], RoomPalette.Hex("#FFF3CD"), 1.8f, 0.050f, 0.65f);
                    }
                    break;

                case OperationalTaskType.CheckIn:
                    SpawnFloatingText(pos + Vector3.up * 1.32f, "Key Ready!", RoomPalette.Hex("#5DADE2"), 1.6f, 0.060f, 0.85f);
                    break;
            }
        }

        private void OnFurniturePlaced(FurniturePlacedEvent evt)
        {
            if (_worldView == null || !_worldView.TryGetRoomCenter(evt.PlacedRoomId, out Vector3 pos))
            {
                return;
            }

            string bonusLabel = evt.DisplayName;
            Color bonusColor = RoomPalette.Hex("#F1C40F");

            if (_boundGame != null && _boundGame.HasActiveGame)
            {
                IReadOnlyList<FurnitureItemDto> catalog = _boundGame.GetFurnitureCatalog();
                if (catalog != null)
                {
                    for (int i = 0; i < catalog.Count; i++)
                    {
                        FurnitureItemDto item = catalog[i];
                        if (string.Equals(item.Key, evt.ItemKey, StringComparison.Ordinal))
                        {
                            bonusLabel = FormatFurnitureBonus(item);
                            bonusColor = item.ComfortBonus > 0f || item.PrestigeBonus > 0f || item.RateBonusPct > 0f
                                ? RoomPalette.Hex("#2ECC71")
                                : RoomPalette.Hex("#F1C40F");
                            break;
                        }
                    }
                }
            }

            SpawnFloatingText(pos + Vector3.up * 1.45f, bonusLabel, bonusColor, 1.85f, 0.070f, 1.15f);
            if (evt.Cost.Amount > 0m)
            {
                string sym = GetCurrencySymbol();
                SpawnFloatingText(pos + Vector3.up * 1.05f, "-" + sym + evt.Cost.Amount.ToString("N0"), RoomPalette.Hex("#FF7675"), 1.6f, 0.060f, 0.95f);
            }

            SpawnSparkleBurst(pos + Vector3.up * 0.55f);
        }

        private static string FormatFurnitureBonus(FurnitureItemDto item)
        {
            if (item == null) return "Upgraded!";
            if (item.ComfortBonus > 0f) return "+" + item.ComfortBonus.ToString("0") + " Comfort";
            if (item.CleanSpeedBonusPct > 0f) return "+" + item.CleanSpeedBonusPct.ToString("0") + "% Clean";
            if (item.CheckInSpeedBonusPct > 0f) return "+" + item.CheckInSpeedBonusPct.ToString("0") + "% Check-In";
            if (item.RepairSpeedBonusPct > 0f) return "+" + item.RepairSpeedBonusPct.ToString("0") + "% Repair";
            if (item.PrestigeBonus > 0f) return "+" + item.PrestigeBonus.ToString("0") + " Prestige";
            if (item.RateBonusPct > 0f) return "+" + item.RateBonusPct.ToString("0") + "% Rate";
            if (item.FatigueRecoveryBonusPct > 0f || item.MoraleRecoveryBonusPct > 0f)
            {
                float best = Mathf.Max(item.FatigueRecoveryBonusPct, item.MoraleRecoveryBonusPct);
                return "+" + best.ToString("0") + "% Rest";
            }

            return string.IsNullOrEmpty(item.DisplayName) ? "Upgraded!" : item.DisplayName;
        }

        private void OnFurnitureRemoved(FurnitureRemovedEvent evt)
        {
            if (_worldView != null && _worldView.TryGetRoomCenter(evt.PlacedRoomId, out Vector3 pos))
            {
                string label = "+" + GetCurrencySymbol() + evt.Refund.Amount.ToString("N0");
                SpawnFloatingText(pos + Vector3.up * 1.25f, label, RoomPalette.Hex("#A3E4D7"), 1.8f, 0.068f, 1.0f);
                SpawnDustBurst(pos + Vector3.up * 0.35f);
            }
        }

        private void OnEmployeeRaise(EmployeeRaiseGivenEvent evt)
        {
            Vector3 pos = _agentManager != null && _agentManager.TryGetAgentPosition(evt.EmployeeId, out Vector3 ePos)
                ? ePos
                : ResolveReceptionOrFallback();
            SpawnFloatingText(pos + Vector3.up * 1.40f, "+Morale!", RoomPalette.Hex("#2ECC71"), 1.8f, 0.070f, 1.1f);
            SpawnSparkleBurst(pos + Vector3.up * 0.80f);
        }

        private void OnRoomPlaced(RoomPlacedEvent evt)
        {
            if (Time.timeSinceLevelLoad < 0.8f)
            {
                return;
            }

            if (_worldView != null && _worldView.TryGetRoomCenter(evt.PlacedRoomId, out Vector3 pos))
            {
                SpawnDustBurst(pos + Vector3.up * 0.25f);
                if (_boundGame != null && _boundGame.HasActiveGame)
                {
                    RoomDetailDto detail = _boundGame.GetRoomDetails(evt.PlacedRoomId);
                    if (detail != null && detail.Room != null && detail.Room.BuildCostPaid > 0m)
                    {
                        string sym = GetCurrencySymbol();
                        SpawnFloatingText(pos + Vector3.up * 1.15f, "-" + sym + detail.Room.BuildCostPaid.ToString("N0"), RoomPalette.Hex("#FF8A7A"), 1.65f, 0.062f, 1.0f);
                    }
                }
            }
        }

        private void OnRoomDemolished(RoomDemolishedEvent evt)
        {
            Vector3 pos = ResolveReceptionOrFallback();
            if (_worldView != null && _worldView.TryGetRoomCenter(evt.PlacedRoomId, out Vector3 rPos))
            {
                pos = rPos;
            }

            string refund = "+" + GetCurrencySymbol() + evt.RefundAmount.Amount.ToString("N0");
            SpawnFloatingText(pos + Vector3.up * 1.20f, refund, RoomPalette.Hex("#F5B041"), 1.8f, 0.070f, 1.1f);
            SpawnDustBurst(pos + Vector3.up * 0.25f);
        }

        private void OnLowMorale(EmployeeLowMoraleWarningEvent evt)
        {
            Vector3 pos = _agentManager != null && _agentManager.TryGetAgentPosition(evt.EmployeeId, out Vector3 ePos)
                ? ePos
                : ResolveReceptionOrFallback();
            SpawnFloatingText(pos + Vector3.up * 1.45f, "Low Morale!", RoomPalette.Hex("#FF5252"), 2.0f, 0.068f, 0.95f);
        }

        private Vector3 ResolveIncidentPosition(Guid incidentId, UnitId? unitId, ReservationId? reservationId)
        {
            if (unitId.HasValue && _worldView != null && _worldView.TryGetUnitRoomCenter(unitId.Value, out Vector3 roomPos))
            {
                return roomPos;
            }

            if (reservationId.HasValue && _guestManager != null && _guestManager.TryGetGuestPosition(reservationId.Value, out Vector3 guestPos))
            {
                return guestPos;
            }

            if (_incidentPositions.TryGetValue(incidentId, out Vector3 cachedPos))
            {
                return cachedPos;
            }

            return ResolveReceptionOrFallback();
        }

        private void OnCriticRevealed(CriticRevealedEvent evt)
        {
            Vector3 pos;
            if (_guestManager == null || !_guestManager.TryGetGuestPosition(evt.ReservationId, out pos))
            {
                pos = ResolveReceptionOrFallback();
            }

            Color gold = RoomPalette.Hex("#FFD700");
            SpawnFloatingText(pos + Vector3.up * 1.55f, "CRITIC!", gold, 2.4f, 0.088f, 1.35f);
            SpawnSparkleBurst(pos + Vector3.up * 0.72f, gold);
        }

        private void OnIncidentSpawned(IncidentSpawnedEvent evt)
        {
            Vector3 pos = ResolveIncidentPosition(evt.IncidentId, evt.TargetUnitId, evt.TargetReservationId);
            if (_incidentPositions.Count > 64)
            {
                _incidentPositions.Clear();
            }

            _incidentPositions[evt.IncidentId] = pos;
            SpawnFloatingText(pos + Vector3.up * 1.65f, "ALERT: " + evt.Type, RoomPalette.Hex("#FF6B6B"), 2.3f, 0.072f, 1.20f);
        }

        private void OnIncidentResolved(IncidentResolvedEvent evt)
        {
            Vector3 pos = ResolveIncidentPosition(evt.IncidentId, null, null);
            _incidentPositions.Remove(evt.IncidentId);
            SpawnFloatingText(pos + Vector3.up * 1.60f, "RECOVERED!", RoomPalette.Hex("#2ECC71"), 2.1f, 0.076f, 1.15f);
            SpawnSparkleBurst(pos + Vector3.up * 0.65f);
        }

        private void OnIncidentEscalated(IncidentEscalatedEvent evt)
        {
            Vector3 pos = ResolveIncidentPosition(evt.IncidentId, evt.TargetUnitId, evt.TargetReservationId);
            _incidentPositions.Remove(evt.IncidentId);
            SpawnFloatingText(pos + Vector3.up * 1.68f, "ESCALATED!", RoomPalette.Hex("#FF3B30"), 2.3f, 0.080f, 1.25f);
            SpawnRepairSparkBurst(pos + Vector3.up * 0.70f);
        }

        private void OnRoomTemplateSaved(RoomTemplateSavedEvent evt)
        {
            Vector3 pos = ResolveReceptionOrFallback();
            if (_buildToolController == null)
            {
                _buildToolController = FindAnyObjectByType<BuildToolController>();
            }

            if (_buildToolController != null && _buildToolController.SelectedRoomId.HasValue &&
                _worldView != null && _worldView.TryGetRoomCenter(_buildToolController.SelectedRoomId.Value, out Vector3 rPos))
            {
                pos = rPos;
            }

            Color tint = RoomPalette.Hex("#58D6F7");
            SpawnFloatingText(pos + Vector3.up * 1.50f, "TEMPLATE SAVED", tint, 2.0f, 0.072f, 1.15f);
            SpawnSparkleBurst(pos + Vector3.up * 0.68f, tint);
        }
    }
}

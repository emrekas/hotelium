using System;
using System.Collections.Generic;
using System.Text;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Pooled stylized diorama representation of a single <see cref="PlacedRoomDto"/>.
    /// Renders procedural textured floor slab, cream cutaway plaster walls with dark walnut
    /// baseboard trim and dark slate top cap, recessed sky/warm-amber exterior windows registered
    /// with <see cref="DayNightController"/>, composite multi-part furniture silhouettes with contact
    /// shadows & area rugs, dirty dust quads, out-of-order pulsing sparks, build pop-in bounce,
    /// overlay tint plate, selection frame, and warning beacon.
    /// </summary>
    public sealed class RoomBlockView : MonoBehaviour
    {
        private const float WallHeight = 1.18f;
        private const float WallThickness = 0.095f;
        private const float WallOuterInset = 0.008f;
        private const float WallCapHeight = 0.06f;
        private const float WallCapInset = 0.004f;
        private const float BaseboardHeight = 0.08f;
        private const float BaseboardThickness = 0.025f;
        private const float BaseboardInset = 0.004f;
        private const float CornerEpsilon = 0.001f;
        private const float SlabBottomY = 0.006f;
        private const float CorridorTopY = 0.036f;
        private const float RoomFloorTopY = 0.056f;
        private const float RugBorderCenterY = 0.064f;
        private const float RugBorderHeight = 0.008f;
        private const float RugCenterY = 0.067f;
        private const float RugHeight = 0.010f;
        private const float DirtyOverlayY = 0.084f;
        private const float OverlayPlateY = 0.092f;
        private const float BounceDuration = 0.28f;
        private const float WallDuckHeight = 0.32f;
        private const float WallDuckDotThreshold = 0.35f;
        private const float IncidentBeaconBaseY = 1.42f;

        private const int SideSouth = 0;
        private const int SideNorth = 1;
        private const int SideWest = 2;
        private const int SideEast = 3;

        // Horizontal inward normals (pointing from wall face into the room interior):
        // dot(inwardNormal, camHorizForward) > 0.35 identifies foreground walls blocking the camera.
        private static readonly Vector3[] SideInwardNormals =
        {
            new Vector3(0f, 0f, 1f),   // South
            new Vector3(0f, 0f, -1f),  // North
            new Vector3(1f, 0f, 0f),   // West
            new Vector3(-1f, 0f, 0f)   // East
        };

        private static readonly string[] SideNames =
        {
            "Walls_South",
            "Walls_North",
            "Walls_West",
            "Walls_East"
        };

        private GameObject _structureRoot;
        private Transform[] _wallSidePivots;
        private readonly float[] _wallScaleY = { 1f, 1f, 1f, 1f };
        private bool _wallsHidden;
        private bool _labelsVisible = true;
        private GameObject _overlayPlate;
        private Renderer _overlayRenderer;
        private TextMesh _overlayReadoutMesh;
        private GameObject _selectionRoot;
        private GameObject _warningBeacon;
        private GameObject _incidentBeaconRoot;
        private GameObject _incidentBeaconVisual;
        private IncidentPickerTarget _incidentPickerTarget;
        private IncidentType? _activeIncidentType;
        private Guid? _activeIncidentId;
        private float _roomWorldW = 2f;
        private float _roomWorldH = 2f;
        private GameObject _dirtyOverlay;
        private GameObject _brokenSparksRoot;
        private Transform[] _brokenSparks;
        private Renderer _floorRenderer;
        private TextMesh _labelMesh;
        private Light _receptionLight;
        private DayNightController _dayNightController;
        private UnityEngine.Camera _cachedCam;

        private readonly List<Material> _ownedGlowMaterials = new List<Material>();
        private readonly List<Light> _ownedLights = new List<Light>();

        private string _geometrySignature = string.Empty;
        private bool _hasWarning;
        private bool _isOutOfOrder;
        private float _bounceTimer = -1f;

        public PlacedRoomId PlacedRoomId { get; private set; }
        public PlacedRoomDto CurrentData { get; private set; }

        public void SetDayNightController(DayNightController controller)
        {
            _dayNightController = controller;
            for (int i = 0; i < _ownedLights.Count; i++)
            {
                if (_ownedLights[i] != null && _dayNightController != null)
                {
                    _dayNightController.RegisterInteriorLight(_ownedLights[i], 1.75f);
                }
            }
        }

        public void ResetForPool()
        {
            _bounceTimer = -1f;
            if (_structureRoot != null)
            {
                _structureRoot.transform.localScale = Vector3.one;
            }

            for (int i = 0; i < _wallScaleY.Length; i++)
            {
                _wallScaleY[i] = 1f;
            }

            _wallsHidden = false;
            _hasWarning = false;
            _isOutOfOrder = false;
            _activeIncidentId = null;
            _activeIncidentType = null;
            CurrentData = null;

            if (_overlayPlate != null) _overlayPlate.SetActive(false);
            if (_overlayReadoutMesh != null) _overlayReadoutMesh.gameObject.SetActive(false);
            if (_selectionRoot != null) _selectionRoot.SetActive(false);
            if (_warningBeacon != null) _warningBeacon.SetActive(false);
            if (_incidentBeaconRoot != null) _incidentBeaconRoot.SetActive(false);
            if (_dirtyOverlay != null) _dirtyOverlay.SetActive(false);
            if (_brokenSparksRoot != null) _brokenSparksRoot.SetActive(false);

            ApplyWallScalesAndLabel();
        }

        public void PlayBuildBounce()
        {
            _bounceTimer = 0f;
            if (_structureRoot != null)
            {
                _structureRoot.transform.localScale = new Vector3(1f, 0.05f, 1f);
            }
        }

        public void Bind(PlacedRoomDto room, float tileSize, bool isSelected, Color? overlayColor)
        {
            Bind(room, tileSize, isSelected, overlayColor, null);
        }

        public void Bind(
            PlacedRoomDto room,
            float tileSize,
            bool isSelected,
            Color? overlayColor,
            Func<int, int, bool> hasRoomAt,
            string overlayLabel = null)
        {
            PlacedRoomId = room.Id;
            CurrentData = room;
            _hasWarning = room.HasWarning;
            _isOutOfOrder = room.Category == RoomCategory.GuestRoom &&
                            room.Maintenance.HasValue &&
                            room.Maintenance.Value == MaintenanceState.OutOfOrder;

            float worldW = room.Width * tileSize;
            float worldH = room.Height * tileSize;
            _roomWorldW = worldW;
            _roomWorldH = worldH;
            transform.position = new Vector3(room.X * tileSize, room.FloorIndex * HotelWorldView.FloorHeight, room.Y * tileSize);

            string signature = BuildGeometrySignature(room, tileSize, hasRoomAt);
            if (_structureRoot == null || signature != _geometrySignature)
            {
                _geometrySignature = signature;
                RebuildStructure(room, tileSize, worldW, worldH, hasRoomAt);
            }

            if (_floorRenderer != null)
            {
                _floorRenderer.sharedMaterial = RoomPalette.GetRoomFloorMaterial(room.Category);
            }

            if (_bounceTimer < 0f && _structureRoot != null && _structureRoot.transform.localScale != Vector3.one)
            {
                _structureRoot.transform.localScale = Vector3.one;
            }

            if (_labelMesh != null)
            {
                _labelMesh.text = FormatRoomLabel(room);
            }

            ApplyWallScalesAndLabel();

            if (_incidentBeaconRoot != null)
            {
                _incidentBeaconRoot.transform.localPosition = new Vector3(worldW * 0.5f, IncidentBeaconBaseY, worldH * 0.5f);
                if (_incidentPickerTarget != null)
                {
                    _incidentPickerTarget.PlacedRoomId = room.Id;
                }
            }

            SetSelected(isSelected);
            ApplyOverlay(overlayColor, overlayLabel);

            if (_warningBeacon != null)
            {
                _warningBeacon.SetActive(_hasWarning && !_isOutOfOrder && !_activeIncidentId.HasValue);
            }

            if (_dirtyOverlay != null)
            {
                bool isDirty = room.Category == RoomCategory.GuestRoom &&
                               room.Condition.HasValue &&
                               room.Condition.Value == UnitCondition.Dirty;
                _dirtyOverlay.SetActive(isDirty);
            }

            if (_brokenSparksRoot != null)
            {
                _brokenSparksRoot.SetActive(_isOutOfOrder);
            }
        }

        public void ApplyOverlay(Color? overlayColor, string overlayLabel = null)
        {
            if (_overlayPlate != null)
            {
                if (overlayColor.HasValue)
                {
                    _overlayPlate.SetActive(true);
                    _overlayRenderer.sharedMaterial = RoomPalette.GetTransparent(overlayColor.Value);
                }
                else
                {
                    _overlayPlate.SetActive(false);
                }
            }

            if (_overlayReadoutMesh != null)
            {
                bool showLabel = !string.IsNullOrEmpty(overlayLabel);
                _overlayReadoutMesh.gameObject.SetActive(showLabel);
                if (showLabel)
                {
                    _overlayReadoutMesh.text = overlayLabel;
                }
            }
        }

        public void SetSelected(bool selected)
        {
            if (_selectionRoot != null)
            {
                _selectionRoot.SetActive(selected);
            }
        }

        public void SetFloorPresentation(bool visible, bool interactable)
        {
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }

            if (visible)
            {
                Collider[] colliders = GetComponentsInChildren<Collider>(true);
                for (int i = 0; i < colliders.Length; i++)
                {
                    if (colliders[i] != null)
                    {
                        colliders[i].enabled = interactable;
                    }
                }
            }
        }

        public void BindIncident(HotelIncidentDto incident)
        {
            if (incident == null || incident.Status != IncidentStatus.Active)
            {
                _activeIncidentId = null;
                _activeIncidentType = null;
                if (_incidentBeaconRoot != null)
                {
                    _incidentBeaconRoot.SetActive(false);
                }

                if (_warningBeacon != null)
                {
                    _warningBeacon.SetActive(_hasWarning && !_isOutOfOrder);
                }

                return;
            }

            _activeIncidentId = incident.Id;
            if (_warningBeacon != null)
            {
                _warningBeacon.SetActive(false);
            }

            EnsureIncidentBeaconRoot();
            if (!_activeIncidentType.HasValue || _activeIncidentType.Value != incident.Type || _incidentBeaconVisual == null)
            {
                _activeIncidentType = incident.Type;
                RebuildIncidentBeaconVisual(incident.Type);
            }

            _incidentPickerTarget.IncidentId = incident.Id;
            _incidentPickerTarget.PlacedRoomId = PlacedRoomId;
            _incidentBeaconRoot.transform.localPosition = new Vector3(_roomWorldW * 0.5f, IncidentBeaconBaseY, _roomWorldH * 0.5f);
            _incidentBeaconRoot.SetActive(true);
        }

        public void UpdateWallVisibility(
            bool wallsHidden,
            bool duckingEnabled,
            Vector3 camHorizForward,
            Vector3 focusPoint,
            float duckRadius,
            bool labelsVisible,
            float dt)
        {
            _wallsHidden = wallsHidden;
            _labelsVisible = labelsVisible;

            if (_wallSidePivots != null)
            {
                // Angle-only cutaway: no distance radius cutoff so walls never pop when panning the camera.
                float lerpFactor = 1f - Mathf.Exp(-11f * Mathf.Max(0f, dt));

                for (int s = 0; s < 4; s++)
                {
                    float target;
                    if (wallsHidden)
                    {
                        target = 0f;
                    }
                    else if (duckingEnabled && Vector3.Dot(SideInwardNormals[s], camHorizForward) > WallDuckDotThreshold)
                    {
                        target = WallDuckHeight;
                    }
                    else
                    {
                        target = 1f;
                    }

                    float cur = _wallScaleY[s];
                    if (Mathf.Abs(cur - target) > 0.005f)
                    {
                        cur = Mathf.Lerp(cur, target, lerpFactor);
                    }
                    else
                    {
                        cur = target;
                    }

                    // Never drop below WallDuckHeight unless user explicitly enabled WallsHidden.
                    if (!wallsHidden && cur < WallDuckHeight)
                    {
                        cur = WallDuckHeight;
                    }

                    _wallScaleY[s] = cur;
                }
            }

            ApplyWallScalesAndLabel();
        }

        private void ApplyWallScalesAndLabel()
        {
            if (_wallSidePivots != null)
            {
                for (int s = 0; s < _wallSidePivots.Length; s++)
                {
                    Transform p = _wallSidePivots[s];
                    if (p == null) continue;
                    float sy = _wallsHidden ? _wallScaleY[s] : Mathf.Max(WallDuckHeight, _wallScaleY[s]);
                    bool show = !_wallsHidden || sy > 0.015f;
                    if (p.gameObject.activeSelf != show)
                    {
                        p.gameObject.SetActive(show);
                    }

                    if (show)
                    {
                        p.localScale = new Vector3(1f, sy, 1f);
                    }
                }
            }

            if (_labelMesh != null)
            {
                bool showLabel = _labelsVisible && !string.IsNullOrEmpty(_labelMesh.text);
                if (_labelMesh.gameObject.activeSelf != showLabel)
                {
                    _labelMesh.gameObject.SetActive(showLabel);
                }

                if (showLabel)
                {
                    float northScale = _wallSidePivots != null
                        ? (_wallsHidden ? _wallScaleY[SideNorth] : Mathf.Max(WallDuckHeight, _wallScaleY[SideNorth]))
                        : 1f;
                    Vector3 lp = _labelMesh.transform.localPosition;
                    lp.y = RoomFloorTopY + (WallHeight + WallCapHeight) * northScale + 0.032f;
                    _labelMesh.transform.localPosition = lp;
                }
            }
        }

        private void EnsureIncidentBeaconRoot()
        {
            if (_incidentBeaconRoot != null)
            {
                return;
            }

            _incidentBeaconRoot = new GameObject("IncidentBeacon");
            _incidentBeaconRoot.transform.SetParent(transform, false);
            _incidentBeaconRoot.transform.localPosition = new Vector3(_roomWorldW * 0.5f, IncidentBeaconBaseY, _roomWorldH * 0.5f);

            SphereCollider col = _incidentBeaconRoot.AddComponent<SphereCollider>();
            col.radius = 0.44f;
            col.isTrigger = false;
            _incidentPickerTarget = _incidentBeaconRoot.AddComponent<IncidentPickerTarget>();
        }

        private void RebuildIncidentBeaconVisual(IncidentType type)
        {
            if (_incidentBeaconVisual != null)
            {
                RoomPalette.SafeDestroy(_incidentBeaconVisual);
            }

            _incidentBeaconVisual = new GameObject("Visual_" + type);
            _incidentBeaconVisual.transform.SetParent(_incidentBeaconRoot.transform, false);
            Transform root = _incidentBeaconVisual.transform;

            switch (type)
            {
                case IncidentType.PlumbingLeak:
                {
                    // Bright blue droplet octahedron + tapered tip + subtle puddle halo.
                    Color blue = RoomPalette.Hex("#29B6F6");
                    Material dropMat = RoomPalette.GetEmissiveOpaque(blue, blue, 0.95f);
                    Material ringMat = RoomPalette.GetEmissiveOpaque(RoomPalette.Hex("#81D4FA"), blue, 0.55f);

                    var drop = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    drop.name = "LeakDropBody";
                    drop.transform.SetParent(root, false);
                    drop.transform.localPosition = Vector3.zero;
                    drop.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                    drop.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
                    drop.GetComponent<Renderer>().sharedMaterial = dropMat;
                    RoomPalette.SafeDestroy(drop.GetComponent<Collider>());

                    var tip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    tip.name = "LeakDropTip";
                    tip.transform.SetParent(root, false);
                    tip.transform.localPosition = new Vector3(0f, 0.19f, 0f);
                    tip.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
                    tip.transform.localScale = new Vector3(0.14f, 0.22f, 0.14f);
                    tip.GetComponent<Renderer>().sharedMaterial = dropMat;
                    RoomPalette.SafeDestroy(tip.GetComponent<Collider>());

                    CreatePropCylinder(root, "LeakHalo", new Vector3(0f, -0.24f, 0f), new Vector3(0.46f, 0.02f, 0.46f), RoomPalette.Hex("#4FC3F7"));
                    root.GetChild(root.childCount - 1).GetComponent<Renderer>().sharedMaterial = ringMat;
                    break;
                }

                case IncidentType.PowerFlicker:
                {
                    // Pulsing amber lightning flash bolt.
                    Color amber = RoomPalette.Hex("#FFB300");
                    Material flashMat = RoomPalette.GetEmissiveOpaque(amber, RoomPalette.Hex("#FF8F00"), 1.35f);

                    var upper = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    upper.name = "BoltUpper";
                    upper.transform.SetParent(root, false);
                    upper.transform.localPosition = new Vector3(-0.04f, 0.14f, 0f);
                    upper.transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
                    upper.transform.localScale = new Vector3(0.13f, 0.34f, 0.10f);
                    upper.GetComponent<Renderer>().sharedMaterial = flashMat;
                    RoomPalette.SafeDestroy(upper.GetComponent<Collider>());

                    var mid = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    mid.name = "BoltMid";
                    mid.transform.SetParent(root, false);
                    mid.transform.localPosition = new Vector3(0f, 0f, 0f);
                    mid.transform.localScale = new Vector3(0.28f, 0.10f, 0.10f);
                    mid.GetComponent<Renderer>().sharedMaterial = flashMat;
                    RoomPalette.SafeDestroy(mid.GetComponent<Collider>());

                    var lower = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    lower.name = "BoltLower";
                    lower.transform.SetParent(root, false);
                    lower.transform.localPosition = new Vector3(0.05f, -0.15f, 0f);
                    lower.transform.localRotation = Quaternion.Euler(0f, 0f, -26f);
                    lower.transform.localScale = new Vector3(0.12f, 0.32f, 0.10f);
                    lower.GetComponent<Renderer>().sharedMaterial = flashMat;
                    RoomPalette.SafeDestroy(lower.GetComponent<Collider>());
                    break;
                }

                case IncidentType.NoiseComplaint:
                {
                    // Coral "!" badge disc + crisp white exclamation bar & dot.
                    Color coral = RoomPalette.Hex("#FF6B6B");
                    Material coralMat = RoomPalette.GetEmissiveOpaque(coral, coral, 0.85f);
                    Material whiteMat = RoomPalette.GetEmissiveOpaque(Color.white, Color.white, 0.45f);

                    var badge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    badge.name = "NoiseBadge";
                    badge.transform.SetParent(root, false);
                    badge.transform.localPosition = Vector3.zero;
                    badge.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    badge.transform.localScale = new Vector3(0.48f, 0.055f, 0.48f);
                    badge.GetComponent<Renderer>().sharedMaterial = coralMat;
                    RoomPalette.SafeDestroy(badge.GetComponent<Collider>());

                    CreateBox(root, "BangBar", new Vector3(0f, 0.06f, -0.055f), new Vector3(0.09f, 0.22f, 0.04f), whiteMat);
                    CreateBox(root, "BangDot", new Vector3(0f, -0.12f, -0.055f), new Vector3(0.09f, 0.08f, 0.04f), whiteMat);
                    break;
                }

                case IncidentType.Lockout:
                {
                    // Crisp white key marker (hollow bow + shaft + two teeth).
                    Color keyCol = RoomPalette.Hex("#F7F9FC");
                    Material keyMat = RoomPalette.GetEmissiveOpaque(keyCol, keyCol, 0.55f);

                    // Hollow square key bow
                    CreateBox(root, "KeyBowTop", new Vector3(-0.18f, 0.13f, 0f), new Vector3(0.24f, 0.065f, 0.08f), keyMat);
                    CreateBox(root, "KeyBowBot", new Vector3(-0.18f, -0.13f, 0f), new Vector3(0.24f, 0.065f, 0.08f), keyMat);
                    CreateBox(root, "KeyBowL", new Vector3(-0.27f, 0f, 0f), new Vector3(0.065f, 0.20f, 0.08f), keyMat);
                    CreateBox(root, "KeyBowR", new Vector3(-0.09f, 0f, 0f), new Vector3(0.065f, 0.20f, 0.08f), keyMat);
                    // Shaft & teeth
                    CreateBox(root, "KeyShaft", new Vector3(0.11f, 0f, 0f), new Vector3(0.36f, 0.075f, 0.08f), keyMat);
                    CreateBox(root, "KeyToothA", new Vector3(0.18f, -0.10f, 0f), new Vector3(0.065f, 0.13f, 0.08f), keyMat);
                    CreateBox(root, "KeyToothB", new Vector3(0.27f, -0.08f, 0f), new Vector3(0.065f, 0.09f, 0.08f), keyMat);
                    break;
                }
            }
        }

        private void Update()
        {
            if (_bounceTimer >= 0f && _structureRoot != null)
            {
                // Use unscaledDeltaTime so rooms placed while paused never stall invisible at 0.05 scale.
                _bounceTimer += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                float t = Mathf.Clamp01(_bounceTimer / BounceDuration);
                float scale;
                if (t < 0.65f)
                {
                    float u = t / 0.65f;
                    scale = Mathf.Lerp(0.05f, 1.12f, 1f - (1f - u) * (1f - u));
                }
                else
                {
                    float u = (t - 0.65f) / 0.35f;
                    scale = Mathf.Lerp(1.12f, 1.0f, u * u * (3f - 2f * u));
                }

                _structureRoot.transform.localScale = new Vector3(1f, scale, 1f);
                if (t >= 1f)
                {
                    _structureRoot.transform.localScale = Vector3.one;
                    _bounceTimer = -1f;
                }
            }

            if (_hasWarning && !_isOutOfOrder && !_activeIncidentId.HasValue && _warningBeacon != null && _warningBeacon.activeSelf)
            {
                float bob = Mathf.Sin(Time.time * 4.5f) * 0.08f;
                Vector3 pos = _warningBeacon.transform.localPosition;
                pos.y = 1.12f + bob;
                _warningBeacon.transform.localPosition = pos;
                _warningBeacon.transform.Rotate(0f, Time.deltaTime * 65f, 0f, Space.World);
            }

            if (_activeIncidentId.HasValue && _incidentBeaconRoot != null && _incidentBeaconRoot.activeSelf)
            {
                float now = Time.time;
                Vector3 bPos = _incidentBeaconRoot.transform.localPosition;
                bPos.y = IncidentBeaconBaseY + Mathf.Sin(now * 4.2f) * 0.10f;
                _incidentBeaconRoot.transform.localPosition = bPos;

                if (_incidentBeaconVisual != null && _activeIncidentType.HasValue)
                {
                    switch (_activeIncidentType.Value)
                    {
                        case IncidentType.PowerFlicker:
                            float flash = 0.84f + Mathf.Abs(Mathf.Sin(now * 9.5f)) * 0.42f;
                            _incidentBeaconVisual.transform.localScale = new Vector3(flash, flash, flash);
                            _incidentBeaconVisual.transform.Rotate(0f, Time.deltaTime * 80f, 0f, Space.World);
                            break;

                        case IncidentType.NoiseComplaint:
                            if (_cachedCam == null)
                            {
                                _cachedCam = UnityEngine.Camera.main;
                            }

                            if (_cachedCam != null)
                            {
                                float wobble = Mathf.Sin(now * 10f) * 8f;
                                _incidentBeaconVisual.transform.rotation =
                                    Quaternion.LookRotation(_cachedCam.transform.forward, _cachedCam.transform.up) *
                                    Quaternion.Euler(0f, 0f, wobble);
                            }

                            _incidentBeaconVisual.transform.localScale = Vector3.one;
                            break;

                        case IncidentType.Lockout:
                            _incidentBeaconVisual.transform.localScale = Vector3.one;
                            _incidentBeaconVisual.transform.Rotate(0f, Time.deltaTime * 55f, 0f, Space.World);
                            break;

                        default:
                            _incidentBeaconVisual.transform.localScale = Vector3.one;
                            _incidentBeaconVisual.transform.Rotate(0f, Time.deltaTime * 48f, 0f, Space.World);
                            break;
                    }
                }
            }

            if (_isOutOfOrder && _brokenSparksRoot != null && _brokenSparksRoot.activeSelf && _brokenSparks != null)
            {
                float now = Time.time;
                for (int i = 0; i < _brokenSparks.Length; i++)
                {
                    Transform sp = _brokenSparks[i];
                    if (sp == null) continue;
                    float pulse = 0.65f + Mathf.Abs(Mathf.Sin(now * 6.5f + i * 1.4f)) * 0.75f;
                    sp.localScale = new Vector3(0.18f * pulse, 0.18f * pulse, 0.18f * pulse);
                    Vector3 p = sp.localPosition;
                    p.y = 0.85f + Mathf.Sin(now * 5.0f + i * 1.7f) * 0.14f;
                    sp.localPosition = p;
                }
            }
        }

        private void OnDisable()
        {
            CleanupOwnedDayNightResources();
        }

        private void OnDestroy()
        {
            CleanupOwnedDayNightResources();
        }

        private void CleanupOwnedDayNightResources()
        {
            if (_dayNightController != null)
            {
                for (int i = 0; i < _ownedLights.Count; i++)
                {
                    if (_ownedLights[i] != null)
                    {
                        _dayNightController.UnregisterInteriorLight(_ownedLights[i]);
                    }
                }

                for (int i = 0; i < _ownedGlowMaterials.Count; i++)
                {
                    if (_ownedGlowMaterials[i] != null)
                    {
                        _dayNightController.UnregisterGlowMaterial(_ownedGlowMaterials[i]);
                    }
                }
            }

            _ownedLights.Clear();
            _receptionLight = null;

            for (int i = 0; i < _ownedGlowMaterials.Count; i++)
            {
                if (_ownedGlowMaterials[i] != null)
                {
                    RoomPalette.SafeDestroy(_ownedGlowMaterials[i]);
                }
            }

            _ownedGlowMaterials.Clear();
        }

        private Material CreateRegisteredWindowGlassMaterial(string name)
        {
            Material mat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.GlassDayColor,
                new Color(1.45f, 1.02f, 0.45f, 1f),
                0.04f,
                name);
            _ownedGlowMaterials.Add(mat);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    mat,
                    new Color(1.55f, 1.12f, 0.50f, 1f),
                    RoomPalette.GlassDayColor,
                    RoomPalette.GlassWarmNightColor);
            }

            return mat;
        }

        private Material CreateRegisteredLampShadeMaterial(string name)
        {
            Material mat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#FFF3D0"),
                new Color(1.45f, 1.10f, 0.52f, 1f),
                0.28f,
                name);
            _ownedGlowMaterials.Add(mat);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    mat,
                    new Color(1.65f, 1.25f, 0.58f, 1f),
                    RoomPalette.Hex("#FAF1D8"),
                    RoomPalette.Hex("#FFE08A"));
            }

            return mat;
        }

        private void RegisterRoomLight(Light light, float maxIntensity)
        {
            _ownedLights.Add(light);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterInteriorLight(light, maxIntensity);
            }
        }

        private void RebuildStructure(
            PlacedRoomDto room,
            float tileSize,
            float worldW,
            float worldH,
            Func<int, int, bool> hasRoomAt)
        {
            CleanupOwnedDayNightResources();

            if (_structureRoot != null)
            {
                RoomPalette.SafeDestroy(_structureRoot);
            }

            _wallSidePivots = null;
            _bounceTimer = -1f;
            _structureRoot = new GameObject("Structure");
            _structureRoot.transform.SetParent(transform, false);
            _structureRoot.transform.localScale = Vector3.one;

            bool isCorridor = room.Category == RoomCategory.Corridor;
            float floorTopY = isCorridor ? CorridorTopY : RoomFloorTopY;
            float floorThickness = floorTopY - SlabBottomY;

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "FloorSlab";
            floor.transform.SetParent(_structureRoot.transform, false);
            floor.transform.localPosition = new Vector3(worldW * 0.5f, SlabBottomY + floorThickness * 0.5f, worldH * 0.5f);
            floor.transform.localScale = new Vector3(worldW - 0.012f, floorThickness, worldH - 0.012f);
            _floorRenderer = floor.GetComponent<Renderer>();
            _floorRenderer.sharedMaterial = RoomPalette.GetRoomFloorMaterial(room.Category);
            _floorRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            if (!isCorridor)
            {
                BuildCutawayWalls(room, tileSize, hasRoomAt);
                BuildFurnitureProps(room, tileSize, worldW, worldH);
                BuildLabel(room, worldW, worldH);

                if (room.Category == RoomCategory.Reception || room.Category == RoomCategory.GuestRoom)
                {
                    var lightGo = new GameObject("RoomWarmLight");
                    lightGo.transform.SetParent(_structureRoot.transform, false);
                    lightGo.transform.localPosition = new Vector3(worldW * 0.5f, 1.75f, worldH * 0.5f);
                    Light pt = lightGo.AddComponent<Light>();
                    pt.type = LightType.Point;
                    pt.color = new Color(1.0f, 0.86f, 0.58f, 1f);
                    pt.range = 5.0f;
                    pt.intensity = 0f;
                    pt.shadows = LightShadows.None;
                    float maxInt = room.Category == RoomCategory.Reception ? 1.8f : 1.15f;
                    if (room.Category == RoomCategory.Reception)
                    {
                        _receptionLight = pt;
                    }

                    RegisterRoomLight(pt, maxInt);
                }
            }

            _dirtyOverlay = BuildDirtyDustOverlay(room, floorTopY, worldW, worldH);
            _dirtyOverlay.SetActive(false);

            _brokenSparksRoot = BuildBrokenSparks(worldW, worldH, out _brokenSparks);
            _brokenSparksRoot.SetActive(false);

            _overlayPlate = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _overlayPlate.name = "OverlayPlate";
            _overlayPlate.transform.SetParent(_structureRoot.transform, false);
            _overlayPlate.transform.localPosition = new Vector3(worldW * 0.5f, OverlayPlateY, worldH * 0.5f);
            _overlayPlate.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _overlayPlate.transform.localScale = new Vector3(worldW - 0.06f, worldH - 0.06f, 1f);
            _overlayRenderer = _overlayPlate.GetComponent<Renderer>();
            _overlayRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(_overlayPlate.GetComponent<Collider>());
            _overlayPlate.SetActive(false);

            var readoutGo = new GameObject("OverlayReadout");
            readoutGo.transform.SetParent(_structureRoot.transform, false);
            readoutGo.transform.localPosition = new Vector3(worldW * 0.5f, OverlayPlateY + 0.04f, worldH * 0.5f);
            readoutGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _overlayReadoutMesh = readoutGo.AddComponent<TextMesh>();
            _overlayReadoutMesh.text = string.Empty;
            _overlayReadoutMesh.font = RoomPalette.GetBuiltinFont();
            _overlayReadoutMesh.fontSize = 42;
            _overlayReadoutMesh.characterSize = 0.052f;
            _overlayReadoutMesh.fontStyle = FontStyle.Bold;
            _overlayReadoutMesh.anchor = TextAnchor.MiddleCenter;
            _overlayReadoutMesh.alignment = TextAlignment.Center;
            _overlayReadoutMesh.color = Color.white;
            readoutGo.SetActive(false);

            _selectionRoot = BuildSelectionFrame(worldW, worldH);
            _selectionRoot.SetActive(false);

            _warningBeacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _warningBeacon.name = "WarningBeacon";
            _warningBeacon.transform.SetParent(_structureRoot.transform, false);
            _warningBeacon.transform.localPosition = new Vector3(worldW - 0.35f, 1.48f, worldH - 0.35f);
            _warningBeacon.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            _warningBeacon.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
            _warningBeacon.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetEmissiveOpaque(
                RoomPalette.WarningColor, RoomPalette.WarningColor, 0.8f);
            RoomPalette.SafeDestroy(_warningBeacon.GetComponent<Collider>());
            _warningBeacon.SetActive(false);
        }

        private void BuildCutawayWalls(PlacedRoomDto room, float tileSize, Func<int, int, bool> hasRoomAt)
        {
            var wallsRoot = new GameObject("Walls");
            wallsRoot.transform.SetParent(_structureRoot.transform, false);
            Material intWallMat = RoomPalette.GetInteriorWallMaterial();
            Material capMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            Material trimMat = RoomPalette.GetOpaque(RoomPalette.WallTrimColor);
            Material windowGlassMat = CreateRegisteredWindowGlassMaterial("RoomWindowGlass_" + room.Label);

            _wallSidePivots = new Transform[4];
            for (int s = 0; s < 4; s++)
            {
                var sideGo = new GameObject(SideNames[s]);
                sideGo.transform.SetParent(wallsRoot.transform, false);
                // Base pivot rests flush on top of the room floor slab (y = RoomFloorTopY) so ducking scales cleanly downward.
                sideGo.transform.localPosition = new Vector3(0f, RoomFloorTopY, 0f);
                _wallSidePivots[s] = sideGo.transform;
            }

            float worldW = room.Width * tileSize;
            float worldH = room.Height * tileSize;
            float y = WallHeight * 0.5f;
            float capY = WallHeight + WallCapHeight * 0.5f + CornerEpsilon;
            float capThickness = WallThickness - WallCapInset * 2f;
            float baseY = BaseboardInset + BaseboardHeight * 0.5f;
            float southZ = WallOuterInset + WallThickness * 0.5f;
            float northZ = worldH - WallOuterInset - WallThickness * 0.5f;
            float westX = WallOuterInset + WallThickness * 0.5f;
            float eastX = worldW - WallOuterInset - WallThickness * 0.5f;
            float innerBaseOffset = WallThickness + BaseboardThickness * 0.5f - 0.002f;

            // South edge (local y = 0, outward dy = -1): spans full corner width inside WallOuterInset.
            for (int lx = 0; lx < room.Width; lx++)
            {
                int wx = room.X + lx;
                int wy = room.Y;
                if (HasDoorOnEdge(room, wx, wy, 0, -1)) continue;
                bool outer = hasRoomAt == null ? (room.Y == 0) : !hasRoomAt(wx, wy - 1);
                bool addWindow = outer && (lx % 2 == 1 || (room.Width == 2 && lx == 0));

                float x0 = lx == 0 ? WallOuterInset : lx * tileSize;
                float x1 = lx == room.Width - 1 ? worldW - WallOuterInset : (lx + 1) * tileSize;
                float cx = (x0 + x1) * 0.5f;
                float segLen = Mathf.Max(0.05f, x1 - x0);

                float capX0 = lx == 0 ? x0 + WallCapInset : x0;
                float capX1 = lx == room.Width - 1 ? x1 - WallCapInset : x1;
                float capLen = Mathf.Max(0.04f, capX1 - capX0);
                float capCx = (capX0 + capX1) * 0.5f;

                float bX0 = lx == 0
                    ? (HasDoorOnEdge(room, room.X, room.Y, -1, 0) ? x0 + BaseboardInset : WallOuterInset + WallThickness + BaseboardInset)
                    : x0;
                float bX1 = lx == room.Width - 1
                    ? (HasDoorOnEdge(room, room.X + room.Width - 1, room.Y, 1, 0) ? x1 - BaseboardInset : worldW - WallOuterInset - WallThickness - BaseboardInset)
                    : x1;
                float baseLen = Mathf.Max(0.04f, bX1 - bX0);
                float baseCx = (bX0 + bX1) * 0.5f;

                CreateWallSegment(_wallSidePivots[SideSouth],
                    new Vector3(cx, y, southZ),
                    new Vector3(segLen, WallHeight, WallThickness),
                    new Vector3(capCx, capY, southZ),
                    new Vector3(capLen, WallCapHeight, capThickness),
                    new Vector3(baseCx, baseY, WallOuterInset + innerBaseOffset),
                    new Vector3(baseLen, BaseboardHeight, BaseboardThickness),
                    intWallMat, capMat, trimMat,
                    addWindow, 0f, windowGlassMat);
            }

            // North edge (local y = Height - 1, outward dy = +1): spans full corner width inside WallOuterInset.
            for (int lx = 0; lx < room.Width; lx++)
            {
                int wx = room.X + lx;
                int wy = room.Y + room.Height - 1;
                if (HasDoorOnEdge(room, wx, wy, 0, 1)) continue;
                bool outer = hasRoomAt == null ? false : !hasRoomAt(wx, wy + 1);
                bool addWindow = outer && (lx % 2 == 1 || (room.Width == 2 && lx == 0));

                float x0 = lx == 0 ? WallOuterInset : lx * tileSize;
                float x1 = lx == room.Width - 1 ? worldW - WallOuterInset : (lx + 1) * tileSize;
                float cx = (x0 + x1) * 0.5f;
                float segLen = Mathf.Max(0.05f, x1 - x0);

                float capX0 = lx == 0 ? x0 + WallCapInset : x0;
                float capX1 = lx == room.Width - 1 ? x1 - WallCapInset : x1;
                float capLen = Mathf.Max(0.04f, capX1 - capX0);
                float capCx = (capX0 + capX1) * 0.5f;

                float bX0 = lx == 0
                    ? (HasDoorOnEdge(room, room.X, room.Y + room.Height - 1, -1, 0) ? x0 + BaseboardInset : WallOuterInset + WallThickness + BaseboardInset)
                    : x0;
                float bX1 = lx == room.Width - 1
                    ? (HasDoorOnEdge(room, room.X + room.Width - 1, room.Y + room.Height - 1, 1, 0) ? x1 - BaseboardInset : worldW - WallOuterInset - WallThickness - BaseboardInset)
                    : x1;
                float baseLen = Mathf.Max(0.04f, bX1 - bX0);
                float baseCx = (bX0 + bX1) * 0.5f;

                CreateWallSegment(_wallSidePivots[SideNorth],
                    new Vector3(cx, y, northZ),
                    new Vector3(segLen, WallHeight, WallThickness),
                    new Vector3(capCx, capY, northZ),
                    new Vector3(capLen, WallCapHeight, capThickness),
                    new Vector3(baseCx, baseY, worldH - WallOuterInset - innerBaseOffset),
                    new Vector3(baseLen, BaseboardHeight, BaseboardThickness),
                    intWallMat, capMat, trimMat,
                    addWindow, 180f, windowGlassMat);
            }

            // West edge (local x = 0, outward dx = -1): trimmed strictly inside North/South wall thickness.
            for (int ly = 0; ly < room.Height; ly++)
            {
                int wx = room.X;
                int wy = room.Y + ly;
                if (HasDoorOnEdge(room, wx, wy, -1, 0)) continue;
                bool outer = hasRoomAt == null ? (room.X == 0) : !hasRoomAt(wx - 1, wy);
                bool addWindow = outer && (ly % 2 == 1 || (room.Height == 2 && ly == 0));

                bool hasSouthWall = ly == 0 && !HasDoorOnEdge(room, room.X, room.Y, 0, -1);
                bool hasNorthWall = ly == room.Height - 1 && !HasDoorOnEdge(room, room.X, room.Y + room.Height - 1, 0, 1);
                float z0 = ly == 0 ? (hasSouthWall ? WallOuterInset + WallThickness + CornerEpsilon : WallOuterInset) : ly * tileSize;
                float z1 = ly == room.Height - 1 ? (hasNorthWall ? worldH - WallOuterInset - WallThickness - CornerEpsilon : worldH - WallOuterInset) : (ly + 1) * tileSize;
                float cz = (z0 + z1) * 0.5f;
                float segLen = Mathf.Max(0.05f, z1 - z0);

                float capZ0 = ly == 0 ? z0 + WallCapInset : z0;
                float capZ1 = ly == room.Height - 1 ? z1 - WallCapInset : z1;
                float capLen = Mathf.Max(0.04f, capZ1 - capZ0);
                float capCz = (capZ0 + capZ1) * 0.5f;

                float bZ0 = ly == 0 ? (hasSouthWall ? WallOuterInset + WallThickness + BaseboardThickness + BaseboardInset : z0 + BaseboardInset) : z0;
                float bZ1 = ly == room.Height - 1 ? (hasNorthWall ? worldH - WallOuterInset - WallThickness - BaseboardThickness - BaseboardInset : z1 - BaseboardInset) : z1;
                float baseLen = Mathf.Max(0.04f, bZ1 - bZ0);
                float baseCz = (bZ0 + bZ1) * 0.5f;

                CreateWallSegment(_wallSidePivots[SideWest],
                    new Vector3(westX, y, cz),
                    new Vector3(WallThickness, WallHeight, segLen),
                    new Vector3(westX, capY, capCz),
                    new Vector3(capThickness, WallCapHeight, capLen),
                    new Vector3(WallOuterInset + innerBaseOffset, baseY, baseCz),
                    new Vector3(BaseboardThickness, BaseboardHeight, baseLen),
                    intWallMat, capMat, trimMat,
                    addWindow, 90f, windowGlassMat);
            }

            // East edge (local x = Width - 1, outward dx = +1): trimmed strictly inside North/South wall thickness.
            for (int ly = 0; ly < room.Height; ly++)
            {
                int wx = room.X + room.Width - 1;
                int wy = room.Y + ly;
                if (HasDoorOnEdge(room, wx, wy, 1, 0)) continue;
                bool outer = hasRoomAt == null ? false : !hasRoomAt(wx + 1, wy);
                bool addWindow = outer && (ly % 2 == 1 || (room.Height == 2 && ly == 0));

                bool hasSouthWall = ly == 0 && !HasDoorOnEdge(room, room.X + room.Width - 1, room.Y, 0, -1);
                bool hasNorthWall = ly == room.Height - 1 && !HasDoorOnEdge(room, room.X + room.Width - 1, room.Y + room.Height - 1, 0, 1);
                float z0 = ly == 0 ? (hasSouthWall ? WallOuterInset + WallThickness + CornerEpsilon : WallOuterInset) : ly * tileSize;
                float z1 = ly == room.Height - 1 ? (hasNorthWall ? worldH - WallOuterInset - WallThickness - CornerEpsilon : worldH - WallOuterInset) : (ly + 1) * tileSize;
                float cz = (z0 + z1) * 0.5f;
                float segLen = Mathf.Max(0.05f, z1 - z0);

                float capZ0 = ly == 0 ? z0 + WallCapInset : z0;
                float capZ1 = ly == room.Height - 1 ? z1 - WallCapInset : z1;
                float capLen = Mathf.Max(0.04f, capZ1 - capZ0);
                float capCz = (capZ0 + capZ1) * 0.5f;

                float bZ0 = ly == 0 ? (hasSouthWall ? WallOuterInset + WallThickness + BaseboardThickness + BaseboardInset : z0 + BaseboardInset) : z0;
                float bZ1 = ly == room.Height - 1 ? (hasNorthWall ? worldH - WallOuterInset - WallThickness - BaseboardThickness - BaseboardInset : z1 - BaseboardInset) : z1;
                float baseLen = Mathf.Max(0.04f, bZ1 - bZ0);
                float baseCz = (bZ0 + bZ1) * 0.5f;

                CreateWallSegment(_wallSidePivots[SideEast],
                    new Vector3(eastX, y, cz),
                    new Vector3(WallThickness, WallHeight, segLen),
                    new Vector3(eastX, capY, capCz),
                    new Vector3(capThickness, WallCapHeight, capLen),
                    new Vector3(worldW - WallOuterInset - innerBaseOffset, baseY, baseCz),
                    new Vector3(BaseboardThickness, BaseboardHeight, baseLen),
                    intWallMat, capMat, trimMat,
                    addWindow, -90f, windowGlassMat);
            }
        }

        private static void CreateWallSegment(
            Transform parent,
            Vector3 bodyPos, Vector3 bodyScale,
            Vector3 capPos, Vector3 capScale,
            Vector3 basePos, Vector3 baseScale,
            Material wallMat, Material capMat, Material trimMat,
            bool addWindow, float yawDegrees, Material glassMat)
        {
            CreateBox(parent, "Wall", bodyPos, bodyScale, wallMat);
            CreateBox(parent, "WallCap", capPos, capScale, capMat);
            CreateBox(parent, "Baseboard", basePos, baseScale, trimMat);

            if (!addWindow)
            {
                return;
            }

            // Recessed double-sided framed window scaled for 1.18m walls (protrudes cleanly off wall face with zero Z-clip).
            var win = new GameObject("Window");
            win.transform.SetParent(parent, false);
            win.transform.localPosition = new Vector3(bodyPos.x, WallHeight * 0.56f, bodyPos.z);
            win.transform.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);

            float glassDepth = WallThickness + 0.024f;
            float frameDepth = WallThickness + 0.048f;

            // Glass pane (cool sky-tinted by day, warm amber glow at dusk/night)
            CreateBox(win.transform, "WindowGlass", Vector3.zero, new Vector3(0.52f, 0.48f, glassDepth), glassMat);
            // Crisp dark-walnut mullions, outer frame & protruding sill (stays clean on both sides of wall)
            CreateBox(win.transform, "MullionV", Vector3.zero, new Vector3(0.032f, 0.48f, frameDepth + 0.012f), trimMat);
            CreateBox(win.transform, "MullionH", Vector3.zero, new Vector3(0.52f, 0.03f, frameDepth + 0.012f), trimMat);
            CreateBox(win.transform, "FrameTop", new Vector3(0f, 0.255f, 0f), new Vector3(0.60f, 0.044f, frameDepth), trimMat);
            CreateBox(win.transform, "FrameBot", new Vector3(0f, -0.255f, 0f), new Vector3(0.64f, 0.050f, frameDepth + 0.046f), trimMat);
            CreateBox(win.transform, "FrameL", new Vector3(-0.28f, 0.0015f, 0f), new Vector3(0.045f, 0.465f, frameDepth), trimMat);
            CreateBox(win.transform, "FrameR", new Vector3(0.28f, 0.0015f, 0f), new Vector3(0.045f, 0.465f, frameDepth), trimMat);
        }

        private void BuildFurnitureProps(PlacedRoomDto room, float tileSize, float worldW, float worldH)
        {
            var propsRoot = new GameObject("Props");
            propsRoot.transform.SetParent(_structureRoot.transform, false);

            var counts = CountFurniture(room.InstalledFurnitureKeys);

            switch (room.Category)
            {
                case RoomCategory.Reception:
                    BuildReceptionProps(propsRoot.transform, counts, worldW, worldH);
                    break;
                case RoomCategory.GuestRoom:
                    BuildGuestRoomProps(propsRoot.transform, counts, room.RoomTypeCode, tileSize, worldW, worldH);
                    break;
                case RoomCategory.HousekeepingRoom:
                    BuildHousekeepingProps(propsRoot.transform, counts, worldW, worldH);
                    break;
                case RoomCategory.StaffRoom:
                    BuildStaffRoomProps(propsRoot.transform, counts, worldW, worldH);
                    break;
                case RoomCategory.Restaurant:
                    BuildRestaurantProps(propsRoot.transform, worldW, worldH);
                    break;
                case RoomCategory.Elevator:
                    BuildElevatorProps(propsRoot.transform, worldW, worldH);
                    break;
                case RoomCategory.Spa:
                    BuildSpaProps(propsRoot.transform, worldW, worldH);
                    break;
            }
        }

        private static Dictionary<string, int> CountFurniture(IReadOnlyList<string> keys)
        {
            var dict = new Dictionary<string, int>();
            if (keys == null) return dict;
            for (int i = 0; i < keys.Count; i++)
            {
                string k = keys[i];
                if (string.IsNullOrEmpty(k)) continue;
                dict.TryGetValue(k, out int c);
                dict[k] = c + 1;
            }

            return dict;
        }

        private static int GetCount(Dictionary<string, int> counts, string key)
        {
            return counts.TryGetValue(key, out int c) ? c : 0;
        }

        private void BuildReceptionProps(Transform parent, Dictionary<string, int> counts, float worldW, float worldH)
        {
            float cx = worldW * 0.5f;
            // Positioned slightly south of center so the receptionist tile stands cleanly behind the desk.
            float cz = Mathf.Clamp(worldH * 0.36f, 1.04f, 1.18f);
            bool hasMarble = GetCount(counts, "reception_desk_marble") > 0;
            bool hasOak = GetCount(counts, "reception_desk_oak") > 0;
            float deskW = Mathf.Min(hasMarble ? 2.4f : 2.0f, worldW * 0.62f);

            // Welcome mat right in front of the desk
            CreatePropBox(parent, "WelcomeMatBorder", new Vector3(cx, RugBorderCenterY, cz - 0.54f), new Vector3(deskW * 0.72f, RugBorderHeight, 0.44f), RoomPalette.BrassColor);
            CreatePropBox(parent, "WelcomeMat", new Vector3(cx, RugCenterY, cz - 0.54f), new Vector3(deskW * 0.66f, RugHeight, 0.36f), RoomPalette.AwningRedColor);

            // Contact shadow disc under front desk
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(cx, 0.064f, cz), deskW * 0.60f, 0.52f, 0.24f);

            Material lampShadeMat = CreateRegisteredLampShadeMaterial("ReceptionLampShade");

            if (hasMarble)
            {
                // Grand veined marble L-counter with brass inlay, twin monitors & globe lamp
                CreatePropBox(parent, "MarbleDeskBase", new Vector3(cx, 0.29f, cz), new Vector3(deskW, 0.48f, 0.58f), RoomPalette.Hex("#EFEAE2"));
                CreatePropBox(parent, "MarbleReturn", new Vector3(cx - deskW * 0.44f, 0.29f, cz + 0.34f), new Vector3(0.44f, 0.48f, 0.42f), RoomPalette.Hex("#EFEAE2"));
                CreatePropBox(parent, "MarbleReturnTop", new Vector3(cx - deskW * 0.44f, 0.57f, cz + 0.34f), new Vector3(0.50f, 0.075f, 0.48f), RoomPalette.Hex("#FCF8F2"));
                CreatePropBox(parent, "MarbleDeskTop", new Vector3(cx, 0.58f, cz), new Vector3(deskW + 0.14f, 0.08f, 0.70f), RoomPalette.Hex("#FCF8F2"));
                CreatePropBox(parent, "MarbleKickplate", new Vector3(cx, 0.095f, cz - 0.30f), new Vector3(deskW + 0.02f, 0.08f, 0.03f), RoomPalette.BrassColor);
                CreatePropBox(parent, "MarbleBrassStrip", new Vector3(cx, 0.42f, cz - 0.305f), new Vector3(deskW, 0.065f, 0.03f), RoomPalette.BrassColor);
                CreateDeskSlats(parent, cx, cz - 0.295f, deskW - 0.12f, 9, RoomPalette.BrassColor, 0.24f);

                BuildPcMonitor(parent, new Vector3(cx - 0.48f, 0.62f, cz + 0.05f));
                BuildPcMonitor(parent, new Vector3(cx + 0.18f, 0.62f, cz + 0.05f));
                BuildGlobeLamp(parent, new Vector3(cx - deskW * 0.44f, 0.61f, cz + 0.32f), lampShadeMat);
                CreatePropCylinder(parent, "MarbleBell", new Vector3(cx + 0.68f, 0.66f, cz - 0.12f), new Vector3(0.14f, 0.045f, 0.14f), RoomPalette.BrassColor);
            }
            else if (hasOak)
            {
                // Warm oak L-counter with vertical wood slat front, brass kickplate, monitor & desk lamp
                CreatePropBox(parent, "OakDeskBase", new Vector3(cx, 0.29f, cz), new Vector3(deskW, 0.48f, 0.56f), RoomPalette.Hex("#8B5A2B"));
                CreatePropBox(parent, "OakReturn", new Vector3(cx - deskW * 0.42f, 0.29f, cz + 0.32f), new Vector3(0.42f, 0.48f, 0.40f), RoomPalette.Hex("#8B5A2B"));
                CreatePropBox(parent, "OakReturnTop", new Vector3(cx - deskW * 0.42f, 0.57f, cz + 0.32f), new Vector3(0.48f, 0.07f, 0.46f), RoomPalette.Hex("#BC844C"));
                CreatePropBox(parent, "OakDeskTop", new Vector3(cx, 0.57f, cz), new Vector3(deskW + 0.10f, 0.075f, 0.66f), RoomPalette.Hex("#BC844C"));
                CreatePropBox(parent, "OakKickplate", new Vector3(cx, 0.095f, cz - 0.29f), new Vector3(deskW - 0.04f, 0.08f, 0.025f), RoomPalette.BrassColor);
                CreateDeskSlats(parent, cx, cz - 0.285f, deskW - 0.16f, 8, RoomPalette.Hex("#5B3A1E"), 0.34f);

                BuildPcMonitor(parent, new Vector3(cx - 0.32f, 0.61f, cz + 0.05f));
                BuildDeskLamp(parent, new Vector3(cx + 0.56f, 0.61f, cz + 0.06f), lampShadeMat);
                CreatePropCylinder(parent, "OakBell", new Vector3(cx + 0.28f, 0.65f, cz - 0.13f), new Vector3(0.13f, 0.042f, 0.13f), RoomPalette.BrassColor);
            }
            else
            {
                // Starter curved/L reception counter with wood slats, brass kickplate, monitor & desk lamp
                float sw = Mathf.Min(1.75f, worldW * 0.56f);
                CreatePropBox(parent, "StarterDesk", new Vector3(cx, 0.28f, cz), new Vector3(sw, 0.46f, 0.52f), RoomPalette.Hex("#825838"));
                CreatePropBox(parent, "StarterReturn", new Vector3(cx - sw * 0.42f, 0.28f, cz + 0.30f), new Vector3(0.38f, 0.46f, 0.36f), RoomPalette.Hex("#825838"));
                CreatePropBox(parent, "StarterReturnTop", new Vector3(cx - sw * 0.42f, 0.55f, cz + 0.30f), new Vector3(0.44f, 0.065f, 0.42f), RoomPalette.Hex("#EFE6D6"));
                CreatePropBox(parent, "StarterCounter", new Vector3(cx, 0.55f, cz), new Vector3(sw + 0.10f, 0.065f, 0.62f), RoomPalette.Hex("#EFE6D6"));
                CreatePropBox(parent, "StarterKickplate", new Vector3(cx, 0.095f, cz - 0.27f), new Vector3(sw - 0.04f, 0.07f, 0.025f), RoomPalette.BrassColor);
                CreateDeskSlats(parent, cx, cz - 0.265f, sw - 0.16f, 7, RoomPalette.WallTrimColor, 0.30f);

                BuildPcMonitor(parent, new Vector3(cx - 0.26f, 0.58f, cz + 0.04f));
                BuildDeskLamp(parent, new Vector3(cx + 0.52f, 0.58f, cz + 0.06f), lampShadeMat);
                CreatePropCylinder(parent, "StarterBell", new Vector3(cx + 0.24f, 0.62f, cz - 0.12f), new Vector3(0.12f, 0.04f, 0.12f), RoomPalette.BrassColor);
            }

            // Real Greanapple furniture accents around the bespoke reception counter
            VisualPrefabLibrary.TrySpawn("Furniture/OfficeChair", parent, new Vector3(cx, RoomFloorTopY, cz + 0.56f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.92f);
            if (VisualPrefabLibrary.TrySpawn("Furniture/FloorLamp", parent, new Vector3(worldW - 0.46f, RoomFloorTopY, worldH - 0.48f), Quaternion.identity) == null)
            {
                BuildPottedPlant(parent, new Vector3(worldW - 0.48f, RoomFloorTopY, worldH - 0.52f), 1.05f);
            }
            if (worldW >= 3.5f)
            {
                VisualPrefabLibrary.TrySpawn("Furniture/Armchair", parent, new Vector3(0.68f, RoomFloorTopY, worldH - 0.78f), Quaternion.Euler(0f, 145f, 0f), Vector3.one * 0.90f);
                VisualPrefabLibrary.TrySpawn("Furniture/CoffeeTable", parent, new Vector3(1.18f, RoomFloorTopY, worldH - 1.18f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.72f);
                BuildPottedPlant(parent, new Vector3(0.44f, RoomFloorTopY, worldH - 0.46f), 0.85f);
            }

            int rackCount = Mathf.Min(2, GetCount(counts, "reception_luggage_rack"));
            for (int i = 0; i < rackCount; i++)
            {
                float rackX = i == 0 ? worldW - 0.50f : 0.50f;
                float rackZ = 0.58f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(rackX, 0.064f, rackZ), 0.34f, 0.26f, 0.22f);
                CreatePropBox(parent, "LuggageRackBase_" + i, new Vector3(rackX, 0.12f, rackZ), new Vector3(0.56f, 0.06f, 0.42f), RoomPalette.BrassColor);
                CreatePropBox(parent, "LuggageRackLegL_" + i, new Vector3(rackX - 0.24f, 0.08f, rackZ), new Vector3(0.05f, 0.12f, 0.36f), RoomPalette.BrassColor);
                CreatePropBox(parent, "LuggageRackLegR_" + i, new Vector3(rackX + 0.24f, 0.08f, rackZ), new Vector3(0.05f, 0.12f, 0.36f), RoomPalette.BrassColor);
                CreatePropBox(parent, "LuggageRackBack_" + i, new Vector3(rackX, 0.36f, rackZ + 0.18f), new Vector3(0.56f, 0.42f, 0.04f), RoomPalette.BrassColor);
                CreatePropBox(parent, "LuggageSuitcase_" + i, new Vector3(rackX, 0.26f, rackZ), new Vector3(0.38f, 0.24f, 0.26f), i == 0 ? RoomPalette.Hex("#8B3A3A") : RoomPalette.Hex("#2E5A88"));
            }

            if (GetCount(counts, "reception_key_cabinet") > 0)
            {
                float kx = cx;
                float kz = worldH - 0.20f;
                CreatePropBox(parent, "KeyCabinet", new Vector3(kx, 0.48f, kz), new Vector3(0.95f, 0.52f, 0.12f), RoomPalette.WallTrimColor);
                for (int r = 0; r < 2; r++)
                {
                    for (int c = -2; c <= 2; c++)
                    {
                        CreatePropBox(parent, "KeyHook", new Vector3(kx + c * 0.16f, 0.40f + r * 0.16f, kz - 0.07f), new Vector3(0.05f, 0.08f, 0.03f), RoomPalette.BrassColor);
                    }
                }
            }
        }

        private void BuildGuestRoomProps(Transform parent, Dictionary<string, int> counts, string typeCode, float tileSize, float worldW, float worldH)
        {
            Color accent = RoomPalette.GetGuestRoomAccent(typeCode);
            bool hasKing = GetCount(counts, "guest_bed_king") > 0;
            bool hasSingle = GetCount(counts, "guest_bed_single") > 0;
            float cx = worldW * 0.5f;
            Material lampShadeMat = CreateRegisteredLampShadeMaterial("BedLampShade");

            float bedScale = hasKing ? 1.05f : (hasSingle ? 0.95f : 1.0f);
            float bedX = hasSingle ? Mathf.Max(0.76f, worldW * 0.36f) : cx;
            string preferredBedKey = hasKing ? "Furniture/FmpBedKing" : (hasSingle ? "Furniture/FmpBedSingle" : "Furniture/BedDouble");
            Quaternion bedRot = preferredBedKey == "Furniture/BedDouble" ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
            GameObject realBed = VisualPrefabLibrary.TrySpawn(
                preferredBedKey,
                parent,
                new Vector3(bedX, RoomFloorTopY, worldH - 0.96f),
                bedRot,
                Vector3.one * bedScale);
            if (realBed == null && preferredBedKey != "Furniture/BedDouble")
            {
                realBed = VisualPrefabLibrary.TrySpawn(
                    "Furniture/BedDouble",
                    parent,
                    new Vector3(bedX, RoomFloorTopY, worldH - 0.96f),
                    Quaternion.Euler(0f, 180f, 0f),
                    Vector3.one * (hasKing ? 1.12f : 0.82f));
            }
            if (realBed != null)
            {
                VisualPrefabLibrary.TrySpawn("Furniture/Rug", parent, new Vector3(bedX, RoomFloorTopY + 0.004f, worldH - 1.06f), Quaternion.identity, Vector3.one * (hasKing ? 0.98f : 0.84f));
                VisualPrefabLibrary.TrySpawn("Furniture/FmpNightstand", parent, new Vector3(Mathf.Min(worldW - 0.45f, bedX + 0.86f), RoomFloorTopY, worldH - 0.56f), Quaternion.identity);
                if (worldW >= 2.8f)
                {
                    VisualPrefabLibrary.TrySpawn("Furniture/FmpWardrobe", parent, new Vector3(0.42f, RoomFloorTopY, worldH - 0.68f), Quaternion.Euler(0f, 90f, 0f));
                }
                VisualPrefabLibrary.TrySpawn("Furniture/FloorLamp", parent, new Vector3(worldW - 0.48f, RoomFloorTopY, worldH - 0.48f), Quaternion.identity);
                if (worldW >= 3.0f)
                {
                    VisualPrefabLibrary.TrySpawn("Furniture/Armchair", parent, new Vector3(0.62f, RoomFloorTopY, 0.72f), Quaternion.Euler(0f, 35f, 0f), Vector3.one * 0.88f);
                }
            }
            else if (hasKing)
            {
                float bedW = Mathf.Min(1.78f, worldW * 0.56f);
                float bedL = Mathf.Min(1.92f, worldH * 0.54f);
                float cz = worldH - bedL * 0.5f - 0.24f;
                BuildCompositeBed(parent, cx, cz, bedW, bedL, accent, 2, true, lampShadeMat, worldW);
            }
            else if (hasSingle)
            {
                float bedW = Mathf.Min(1.04f, worldW * 0.36f);
                float bedL = Mathf.Min(1.78f, worldH * 0.52f);
                float bx = Mathf.Max(bedW * 0.5f + 0.26f, worldW * 0.36f);
                float cz = worldH - bedL * 0.5f - 0.24f;
                BuildCompositeBed(parent, bx, cz, bedW, bedL, accent, 1, false, lampShadeMat, worldW);
            }
            else
            {
                float bedW = Mathf.Min(1.36f, worldW * 0.46f);
                float bedL = Mathf.Min(1.78f, worldH * 0.52f);
                float cz = worldH - bedL * 0.5f - 0.24f;
                BuildCompositeBed(parent, cx, cz, bedW, bedL, accent, 2, false, lampShadeMat, worldW);
            }

            // guest_tv_55: console + wall mount bracket + slim bezel + glowing screen
            if (GetCount(counts, "guest_tv_55") > 0)
            {
                float tvX = worldW >= 3f * tileSize ? worldW - 0.72f : worldW * 0.28f;
                float tvZ = worldH - 0.19f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(tvX, 0.064f, tvZ - 0.08f), 0.48f, 0.20f, 0.22f);
                CreatePropBox(parent, "TvConsole", new Vector3(tvX, 0.19f, tvZ - 0.08f), new Vector3(0.86f, 0.24f, 0.24f), RoomPalette.WallTrimColor);
                CreatePropBox(parent, "TvConsoleDrawerL", new Vector3(tvX - 0.22f, 0.20f, tvZ - 0.205f), new Vector3(0.32f, 0.10f, 0.02f), RoomPalette.Hex("#5B4A3E"));
                CreatePropBox(parent, "TvConsoleDrawerR", new Vector3(tvX + 0.22f, 0.20f, tvZ - 0.205f), new Vector3(0.32f, 0.10f, 0.02f), RoomPalette.Hex("#5B4A3E"));
                CreatePropBox(parent, "TvHandleL", new Vector3(tvX - 0.22f, 0.20f, tvZ - 0.22f), new Vector3(0.08f, 0.02f, 0.02f), RoomPalette.BrassColor);
                CreatePropBox(parent, "TvHandleR", new Vector3(tvX + 0.22f, 0.20f, tvZ - 0.22f), new Vector3(0.08f, 0.02f, 0.02f), RoomPalette.BrassColor);
                // Wall mount bracket
                CreatePropBox(parent, "TvMount", new Vector3(tvX, 0.52f, tvZ + 0.05f), new Vector3(0.22f, 0.18f, 0.06f), RoomPalette.WallCapColor);
                CreatePropBox(parent, "TvBezel", new Vector3(tvX, 0.53f, tvZ - 0.01f), new Vector3(0.80f, 0.45f, 0.045f), RoomPalette.Hex("#1A1D22"));
                CreateEmissiveBox(parent, "TvScreen", new Vector3(tvX, 0.53f, tvZ - 0.036f), new Vector3(0.72f, 0.37f, 0.02f), RoomPalette.Hex("#58B4E3"), 0.55f);
            }

            // guest_minibar: fridge with brass vertical handle & bottle sill
            if (GetCount(counts, "guest_minibar") > 0)
            {
                float mx = 0.42f;
                float mz = 0.46f;
                if (VisualPrefabLibrary.TrySpawn("Furniture/Fridge", parent, new Vector3(mx, RoomFloorTopY, mz), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.55f) != null)
                {
                    return;
                }
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(mx, 0.064f, mz), 0.30f, 0.28f, 0.24f);
                CreatePropBox(parent, "MinibarBody", new Vector3(mx, 0.30f, mz), new Vector3(0.44f, 0.48f, 0.40f), RoomPalette.WallCapColor);
                CreatePropBox(parent, "MinibarDoor", new Vector3(mx, 0.30f, mz - 0.21f), new Vector3(0.38f, 0.40f, 0.035f), RoomPalette.Hex("#47515F"));
                CreatePropBox(parent, "MinibarHandle", new Vector3(mx + 0.13f, 0.34f, mz - 0.238f), new Vector3(0.026f, 0.18f, 0.03f), RoomPalette.BrassColor);
                CreatePropBox(parent, "MinibarSill", new Vector3(mx, 0.56f, mz), new Vector3(0.40f, 0.04f, 0.34f), RoomPalette.Hex("#DDD6CA"));
                CreatePropCylinder(parent, "MinibarBottleA", new Vector3(mx - 0.10f, 0.66f, mz), new Vector3(0.06f, 0.09f, 0.06f), RoomPalette.Hex("#27AE60"));
                CreatePropCylinder(parent, "MinibarBottleB", new Vector3(mx + 0.01f, 0.64f, mz + 0.04f), new Vector3(0.055f, 0.07f, 0.055f), RoomPalette.AccentGoldColor);
                CreatePropCylinder(parent, "MinibarGlass", new Vector3(mx + 0.11f, 0.61f, mz - 0.02f), new Vector3(0.05f, 0.045f, 0.05f), RoomPalette.GlassDayColor);
            }
        }

        private static void BuildCompositeBed(
            Transform parent,
            float cx,
            float cz,
            float bedW,
            float bedL,
            Color accent,
            int pillowCount,
            bool isKing,
            Material lampShadeMat,
            float worldW)
        {
            // Woven area rug under bed extending past both sides & foot (top = 0.072, thickness = 0.010)
            CreatePropBox(parent, "RugBorder", new Vector3(cx, RugBorderCenterY, cz - 0.14f), new Vector3(bedW + 0.78f, RugBorderHeight, bedL + 0.42f), Color.Lerp(accent, RoomPalette.LobbyMarbleColor, 0.65f));
            CreatePropBox(parent, "AreaRug", new Vector3(cx, RugCenterY, cz - 0.14f), new Vector3(bedW + 0.62f, RugHeight, bedL + 0.26f), Color.Lerp(accent, RoomPalette.ExteriorWallColor, 0.50f));

            // Grounded soft contact shadow
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(cx, 0.075f, cz), bedW * 0.58f, bedL * 0.56f, 0.26f);

            // Framed wooden platform + 4 corner feet
            Color woodDark = RoomPalette.WallTrimColor;
            CreatePropBox(parent, "BedPlatform", new Vector3(cx, 0.16f, cz), new Vector3(bedW, 0.14f, bedL), woodDark);
            float footOffX = bedW * 0.44f;
            float footOffZ = bedL * 0.44f;
            for (int fx = -1; fx <= 1; fx += 2)
            {
                for (int fz = -1; fz <= 1; fz += 2)
                {
                    CreatePropBox(parent, "BedFoot", new Vector3(cx + fx * footOffX, 0.09f, cz + fz * footOffZ), new Vector3(0.10f, 0.10f, 0.10f), RoomPalette.Hex("#312620"));
                }
            }

            // Crisp mattress + folded duvet + foot runner blanket with brass piping
            CreatePropBox(parent, "Mattress", new Vector3(cx, 0.28f, cz - 0.02f), new Vector3(bedW - 0.08f, 0.13f, bedL - 0.12f), RoomPalette.Hex("#FAF7F2"));
            CreatePropBox(parent, "Duvet", new Vector3(cx, 0.32f, cz - 0.17f), new Vector3(bedW - 0.06f, 0.12f, bedL * 0.64f), accent);
            CreatePropBox(parent, "FoldedBlanket", new Vector3(cx, 0.388f, cz - bedL * 0.33f), new Vector3(bedW - 0.03f, 0.04f, 0.28f), Color.Lerp(accent, RoomPalette.WallCapColor, 0.32f));
            CreatePropBox(parent, "BlanketTrim", new Vector3(cx, 0.40f, cz - bedL * 0.33f), new Vector3(bedW - 0.02f, 0.02f, 0.05f), RoomPalette.BrassColor);

            // Tufted headboard (walnut surround + padded tufted cushion cells)
            float hbH = isKing ? 0.60f : 0.48f;
            float hbZ = cz + bedL * 0.5f - 0.04f;
            CreatePropBox(parent, "HeadboardFrame", new Vector3(cx, hbH * 0.5f + 0.14f, hbZ), new Vector3(bedW + (isKing ? 0.14f : 0.08f), hbH, 0.09f), woodDark);
            int tufts = isKing ? 4 : 3;
            float tuftSpan = bedW - 0.12f;
            float tuftW = tuftSpan / tufts - 0.02f;
            Color tuftColor = Color.Lerp(accent, RoomPalette.ExteriorWallColor, 0.38f);
            for (int t = 0; t < tufts; t++)
            {
                float tx = cx - tuftSpan * 0.5f + (t + 0.5f) * (tuftSpan / tufts);
                CreatePropBox(parent, "TuftPanel_" + t, new Vector3(tx, hbH * 0.52f + 0.18f, hbZ - 0.052f), new Vector3(tuftW, hbH * 0.66f, 0.045f), tuftColor);
            }

            // Separate plump tilted pillows
            Material pillowMat = RoomPalette.GetOpaque(RoomPalette.Hex("#FFFFFF"));
            if (pillowCount >= 2)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    p.name = side < 0 ? "PillowL" : "PillowR";
                    p.transform.SetParent(parent, false);
                    p.transform.localPosition = new Vector3(cx + side * (bedW * 0.23f), 0.39f, cz + bedL * 0.28f);
                    p.transform.localRotation = Quaternion.Euler(-16f, side * -5f, 0f);
                    p.transform.localScale = new Vector3(bedW * 0.38f, 0.11f, 0.30f);
                    p.GetComponent<Renderer>().sharedMaterial = pillowMat;
                    RoomPalette.SafeDestroy(p.GetComponent<Collider>());
                }
            }
            else
            {
                var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
                p.name = "Pillow";
                p.transform.SetParent(parent, false);
                p.transform.localPosition = new Vector3(cx, 0.39f, cz + bedL * 0.28f);
                p.transform.localRotation = Quaternion.Euler(-16f, 0f, 0f);
                p.transform.localScale = new Vector3(bedW * 0.68f, 0.11f, 0.30f);
                p.GetComponent<Renderer>().sharedMaterial = pillowMat;
                RoomPalette.SafeDestroy(p.GetComponent<Collider>());
            }

            // Nightstands & warm lamps
            if (isKing)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float nsX = cx + side * (bedW * 0.5f + 0.26f);
                    if (nsX > 0.26f && nsX < worldW - 0.26f)
                    {
                        BuildNightstandLamp(parent, nsX, cz + bedL * 0.28f, lampShadeMat);
                    }
                }
            }
            else
            {
                float nsX = cx + bedW * 0.5f + 0.25f;
                if (nsX < worldW - 0.25f)
                {
                    BuildNightstandLamp(parent, nsX, cz + bedL * 0.28f, lampShadeMat);
                }
            }
        }

        private static void BuildNightstandLamp(Transform parent, float x, float z, Material shadeMat)
        {
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(x, 0.064f, z), 0.22f, 0.22f, 0.22f);
            CreatePropBox(parent, "Nightstand", new Vector3(x, 0.21f, z), new Vector3(0.32f, 0.28f, 0.32f), RoomPalette.Hex("#5B3F2B"));
            CreatePropBox(parent, "NsKnob", new Vector3(x, 0.22f, z - 0.17f), new Vector3(0.06f, 0.025f, 0.025f), RoomPalette.BrassColor);
            CreatePropCylinder(parent, "LampBase", new Vector3(x, 0.37f, z), new Vector3(0.11f, 0.022f, 0.11f), RoomPalette.BrassColor);
            CreatePropCylinder(parent, "LampStem", new Vector3(x, 0.43f, z), new Vector3(0.032f, 0.06f, 0.032f), RoomPalette.BrassColor);
            var shade = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shade.name = "LampShade";
            shade.transform.SetParent(parent, false);
            shade.transform.localPosition = new Vector3(x, 0.52f, z);
            shade.transform.localScale = new Vector3(0.18f, 0.09f, 0.18f);
            shade.GetComponent<Renderer>().sharedMaterial = shadeMat;
            RoomPalette.SafeDestroy(shade.GetComponent<Collider>());
        }

        private static void BuildHousekeepingProps(Transform parent, Dictionary<string, int> counts, float worldW, float worldH)
        {
            int stdCarts = Mathf.Min(2, GetCount(counts, "hk_cart_standard"));
            int dlxCarts = Mathf.Min(2, GetCount(counts, "hk_cart_deluxe"));
            int shelves = Mathf.Min(2, GetCount(counts, "hk_linen_shelf"));
            bool hasIron = GetCount(counts, "hk_ironing_station") > 0;
            bool hasAnyUpgrade = (stdCarts + dlxCarts + shelves) > 0 || hasIron;

            if (!hasAnyUpgrade)
            {
                if (VisualPrefabLibrary.TrySpawn("Furniture/FmpCabinet", parent, new Vector3(worldW * 0.5f, RoomFloorTopY, worldH - 0.40f), Quaternion.identity, Vector3.one * 0.92f) == null &&
                    VisualPrefabLibrary.TrySpawn("Furniture/Bookshelf", parent, new Vector3(worldW * 0.5f, RoomFloorTopY, worldH - 0.34f), Quaternion.identity, Vector3.one * 0.92f) == null)
                {
                    BuildLinenRack(parent, worldW * 0.5f, worldH - 0.34f, Mathf.Min(1.3f, worldW * 0.65f));
                }
                BuildHkTrolley(parent, worldW * 0.5f, worldH * 0.36f, RoomPalette.HousekeeperTealColor, false);
                return;
            }

            for (int i = 0; i < shelves; i++)
            {
                float sx = shelves == 1 ? worldW * 0.36f : (i == 0 ? worldW * 0.28f : worldW * 0.68f);
                if (VisualPrefabLibrary.TrySpawn("Furniture/Bookshelf", parent, new Vector3(sx, RoomFloorTopY, worldH - 0.34f), Quaternion.identity, Vector3.one * 0.88f) == null)
                {
                    BuildLinenRack(parent, sx, worldH - 0.32f, 0.84f);
                }
            }

            if (hasIron)
            {
                float ix = worldW - 0.50f;
                float iz = worldH * 0.54f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(ix, 0.064f, iz), 0.28f, 0.48f, 0.22f);
                CreatePropBox(parent, "IronBoardTop", new Vector3(ix, 0.48f, iz), new Vector3(0.36f, 0.05f, 0.86f), RoomPalette.Hex("#AED6F1"));
                CreatePropBox(parent, "IronBoardTip", new Vector3(ix, 0.48f, iz - 0.44f), new Vector3(0.22f, 0.05f, 0.14f), RoomPalette.Hex("#AED6F1"));
                var legA = GameObject.CreatePrimitive(PrimitiveType.Cube);
                legA.transform.SetParent(parent, false);
                legA.transform.localPosition = new Vector3(ix, 0.26f, iz);
                legA.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
                legA.transform.localScale = new Vector3(0.05f, 0.52f, 0.05f);
                legA.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#CBD5E1"));
                RoomPalette.SafeDestroy(legA.GetComponent<Collider>());
                var legB = GameObject.CreatePrimitive(PrimitiveType.Cube);
                legB.transform.SetParent(parent, false);
                legB.transform.localPosition = new Vector3(ix, 0.26f, iz);
                legB.transform.localRotation = Quaternion.Euler(-28f, 0f, 0f);
                legB.transform.localScale = new Vector3(0.05f, 0.52f, 0.05f);
                legB.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#CBD5E1"));
                RoomPalette.SafeDestroy(legB.GetComponent<Collider>());
                CreatePropBox(parent, "SteamUnit", new Vector3(ix, 0.58f, iz + 0.28f), new Vector3(0.20f, 0.15f, 0.22f), RoomPalette.AwningRedColor);
            }

            int cartSlot = 0;
            for (int i = 0; i < stdCarts; i++, cartSlot++)
            {
                BuildHkTrolley(parent, 0.58f + cartSlot * 0.90f, 0.54f, RoomPalette.Hex("#2980B9"), false);
            }

            for (int i = 0; i < dlxCarts; i++, cartSlot++)
            {
                float cx = Mathf.Min(worldW - 0.58f, 0.58f + cartSlot * 0.92f);
                float cz = cartSlot < 2 ? 0.54f : worldH * 0.52f;
                BuildHkTrolley(parent, cx, cz, RoomPalette.HousekeeperTealColor, true);
            }
        }

        private static void BuildLinenRack(Transform parent, float x, float z, float w)
        {
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(x, 0.064f, z), w * 0.54f, 0.25f, 0.22f);
            Material frame = RoomPalette.GetOpaque(RoomPalette.Hex("#6C7A89"));
            for (int s = -1; s <= 1; s += 2)
            {
                CreateBox(parent, "RackPost", new Vector3(x + s * (w * 0.46f), 0.46f, z), new Vector3(0.05f, 0.80f, 0.34f), frame);
            }

            for (int row = 0; row < 3; row++)
            {
                float ry = 0.20f + row * 0.28f;
                CreateBox(parent, "RackShelf", new Vector3(x, ry, z), new Vector3(w, 0.035f, 0.34f), frame);
                CreatePropBox(parent, "TowelStackA", new Vector3(x - w * 0.22f, ry + 0.08f, z), new Vector3(w * 0.36f, 0.11f, 0.26f), row == 1 ? RoomPalette.Hex("#D6EAF8") : RoomPalette.HousekeeperApronColor);
                CreatePropBox(parent, "TowelStackB", new Vector3(x + w * 0.20f, ry + 0.07f, z), new Vector3(w * 0.32f, 0.09f, 0.26f), RoomPalette.HousekeeperApronColor);
            }
        }

        private static void BuildHkTrolley(Transform parent, float x, float z, Color bodyColor, bool deluxe)
        {
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(x, 0.064f, z), 0.44f, 0.28f, 0.24f);
            Material wheelMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            for (int wx = -1; wx <= 1; wx += 2)
            {
                for (int wz = -1; wz <= 1; wz += 2)
                {
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = "TrolleyWheel";
                    wheel.transform.SetParent(parent, false);
                    wheel.transform.localPosition = new Vector3(x + wx * 0.26f, 0.10f, z + wz * 0.15f);
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    wheel.transform.localScale = new Vector3(0.11f, 0.03f, 0.11f);
                    wheel.GetComponent<Renderer>().sharedMaterial = wheelMat;
                    RoomPalette.SafeDestroy(wheel.GetComponent<Collider>());
                }
            }

            CreatePropBox(parent, "TrolleyLower", new Vector3(x, 0.18f, z), new Vector3(0.66f, 0.06f, 0.40f), bodyColor);
            CreatePropBox(parent, "TrolleyMid", new Vector3(x, 0.36f, z), new Vector3(0.64f, 0.26f, 0.36f), bodyColor);
            CreatePropBox(parent, "TrolleyTop", new Vector3(x, 0.51f, z), new Vector3(0.68f, 0.045f, 0.42f), deluxe ? RoomPalette.BrassColor : RoomPalette.Hex("#DCE2E8"));

            // Vertical side handle bar
            CreatePropCylinder(parent, "HandlePostL", new Vector3(x + 0.35f, 0.42f, z - 0.14f), new Vector3(0.032f, 0.26f, 0.032f), RoomPalette.Hex("#CBD5E1"));
            CreatePropCylinder(parent, "HandlePostR", new Vector3(x + 0.35f, 0.42f, z + 0.14f), new Vector3(0.032f, 0.26f, 0.032f), RoomPalette.Hex("#CBD5E1"));
            CreatePropCylinder(parent, "HandleGrip", new Vector3(x + 0.35f, 0.66f, z), new Vector3(0.038f, 0.16f, 0.038f), RoomPalette.WallCapColor);
            parent.GetChild(parent.childCount - 1).localRotation = Quaternion.Euler(90f, 0f, 0f);

            // Laundry bag on opposite end
            CreatePropBox(parent, "LaundryBag", new Vector3(x - 0.36f, 0.35f, z), new Vector3(0.16f, 0.34f, 0.34f), RoomPalette.WallCapColor);

            // Towel stacks & cleaning spray bottle
            CreatePropBox(parent, "TowelStack1", new Vector3(x - 0.10f, 0.58f, z), new Vector3(0.28f, 0.10f, 0.28f), RoomPalette.HousekeeperApronColor);
            CreatePropBox(parent, "TowelStack2", new Vector3(x - 0.10f, 0.66f, z), new Vector3(0.24f, 0.07f, 0.24f), RoomPalette.Hex("#D6EAF8"));
            CreatePropCylinder(parent, "SprayBottle", new Vector3(x + 0.16f, 0.60f, z + 0.05f), new Vector3(0.06f, 0.08f, 0.06f), RoomPalette.AccentGoldColor);
            CreatePropBox(parent, "SprayNozzle", new Vector3(x + 0.16f, 0.69f, z + 0.05f), new Vector3(0.04f, 0.04f, 0.07f), RoomPalette.AwningRedColor);
        }

        private static void BuildStaffRoomProps(Transform parent, Dictionary<string, int> counts, float worldW, float worldH)
        {
            float sofaX = worldW * 0.42f;
            float sofaZ = worldH * 0.40f;
            float sofaW = Mathf.Min(1.50f, worldW * 0.50f);

            // Real Greanapple lounge furniture (fallback to procedural sofa if prefab missing)
            if (VisualPrefabLibrary.TrySpawn("Furniture/Sofa3Seat", parent, new Vector3(sofaX, RoomFloorTopY, sofaZ), Quaternion.identity, Vector3.one * 0.90f) != null)
            {
                VisualPrefabLibrary.TrySpawn("Furniture/Rug", parent, new Vector3(sofaX, RoomFloorTopY + 0.004f, sofaZ + 0.34f), Quaternion.identity, Vector3.one * 0.85f);
                VisualPrefabLibrary.TrySpawn("Furniture/CoffeeTable", parent, new Vector3(sofaX, RoomFloorTopY, sofaZ + 0.62f), Quaternion.identity, Vector3.one * 0.88f);
                VisualPrefabLibrary.TrySpawn("Furniture/OfficeDesk", parent, new Vector3(worldW - 0.85f, RoomFloorTopY, worldH - 0.56f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.82f);
                VisualPrefabLibrary.TrySpawn("Furniture/OfficeChair", parent, new Vector3(worldW - 0.85f, RoomFloorTopY, worldH - 1.05f), Quaternion.identity, Vector3.one * 0.85f);
                if (VisualPrefabLibrary.TrySpawn("Furniture/FmpFridge", parent, new Vector3(0.46f, RoomFloorTopY, worldH - 0.46f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.92f) == null)
                {
                    VisualPrefabLibrary.TrySpawn("Furniture/Fridge", parent, new Vector3(0.46f, RoomFloorTopY, worldH - 0.46f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.90f);
                }
                if (VisualPrefabLibrary.TrySpawn("Furniture/FmpWardrobe", parent, new Vector3(0.42f, RoomFloorTopY, 0.76f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.92f) == null)
                {
                    VisualPrefabLibrary.TrySpawn("Furniture/Bookshelf", parent, new Vector3(0.40f, RoomFloorTopY, 0.72f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.86f);
                }
                return;
            }

            // Woven lounge rug under sofa & coffee table (top = 0.072, thickness = 0.010)
            CreatePropBox(parent, "LoungeRugBorder", new Vector3(sofaX, RugBorderCenterY, sofaZ + 0.26f), new Vector3(sofaW + 0.50f, RugBorderHeight, 1.46f), RoomPalette.Hex("#3E5B4F"));
            CreatePropBox(parent, "LoungeRug", new Vector3(sofaX, RugCenterY, sofaZ + 0.26f), new Vector3(sofaW + 0.34f, RugHeight, 1.30f), RoomPalette.WarmEquatorColor);

            // Plump multi-cushion sofa with armrests & legs
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(sofaX, 0.075f, sofaZ), sofaW * 0.56f, 0.36f, 0.24f);
            Color sofaColor = RoomPalette.Hex("#3B6A56");
            Color cushionColor = RoomPalette.Hex("#4D826B");
            CreatePropBox(parent, "SofaPlinth", new Vector3(sofaX, 0.14f, sofaZ), new Vector3(sofaW, 0.12f, 0.56f), RoomPalette.WallTrimColor);
            CreatePropBox(parent, "SofaArmL", new Vector3(sofaX - sofaW * 0.48f, 0.30f, sofaZ), new Vector3(0.14f, 0.28f, 0.58f), sofaColor);
            CreatePropBox(parent, "SofaArmR", new Vector3(sofaX + sofaW * 0.48f, 0.30f, sofaZ), new Vector3(0.14f, 0.28f, 0.58f), sofaColor);
            CreatePropBox(parent, "SofaBackShell", new Vector3(sofaX, 0.42f, sofaZ - 0.22f), new Vector3(sofaW, 0.36f, 0.13f), sofaColor);

            float cSpan = sofaW - 0.26f;
            float cw = cSpan / 3f - 0.02f;
            for (int c = 0; c < 3; c++)
            {
                float cx = sofaX - cSpan * 0.5f + (c + 0.5f) * (cSpan / 3f);
                CreatePropBox(parent, "SeatCushion_" + c, new Vector3(cx, 0.25f, sofaZ + 0.03f), new Vector3(cw, 0.11f, 0.44f), cushionColor);
                var back = GameObject.CreatePrimitive(PrimitiveType.Cube);
                back.name = "BackCushion_" + c;
                back.transform.SetParent(parent, false);
                back.transform.localPosition = new Vector3(cx, 0.42f, sofaZ - 0.12f);
                back.transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);
                back.transform.localScale = new Vector3(cw, 0.26f, 0.12f);
                back.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(cushionColor);
                RoomPalette.SafeDestroy(back.GetComponent<Collider>());
            }

            // Coffee table with legs + ceramic mug + small magazine
            float tz = sofaZ + 0.62f;
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(sofaX, 0.075f, tz), 0.48f, 0.28f, 0.20f);
            CreatePropBox(parent, "CoffeeTableTop", new Vector3(sofaX, 0.25f, tz), new Vector3(0.86f, 0.05f, 0.44f), RoomPalette.Hex("#8B6240"));
            for (int lx = -1; lx <= 1; lx += 2)
            {
                for (int lz = -1; lz <= 1; lz += 2)
                {
                    CreatePropBox(parent, "TableLeg", new Vector3(sofaX + lx * 0.35f, 0.14f, tz + lz * 0.16f), new Vector3(0.05f, 0.18f, 0.05f), RoomPalette.WallTrimColor);
                }
            }

            CreatePropCylinder(parent, "CoffeeMug", new Vector3(sofaX - 0.18f, 0.315f, tz + 0.04f), new Vector3(0.075f, 0.045f, 0.075f), RoomPalette.HousekeeperApronColor);
            CreatePropBox(parent, "Magazine", new Vector3(sofaX + 0.16f, 0.285f, tz - 0.02f), new Vector3(0.24f, 0.02f, 0.18f), RoomPalette.AccentGoldColor);

            // Potted plant in lounge corner
            BuildPottedPlant(parent, new Vector3(0.46f, RoomFloorTopY, 0.46f), 0.85f);

            int lockers = Mathf.Min(2, GetCount(counts, "staff_locker_basic"));
            for (int i = 0; i < lockers; i++)
            {
                float lx = 0.48f + i * 0.66f;
                float lz = worldH - 0.32f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(lx, 0.064f, lz), 0.32f, 0.24f, 0.22f);
                CreatePropBox(parent, "Locker_" + i, new Vector3(lx, 0.48f, lz), new Vector3(0.56f, 0.84f, 0.36f), RoomPalette.Hex("#5D6D7E"));
                CreatePropBox(parent, "LockerSeam_" + i, new Vector3(lx, 0.48f, lz - 0.19f), new Vector3(0.03f, 0.72f, 0.02f), RoomPalette.WallCapColor);
                CreatePropBox(parent, "LockerVents_" + i, new Vector3(lx - 0.14f, 0.76f, lz - 0.19f), new Vector3(0.16f, 0.08f, 0.02f), RoomPalette.WallCapColor);
                CreatePropBox(parent, "LockerVentsR_" + i, new Vector3(lx + 0.14f, 0.76f, lz - 0.19f), new Vector3(0.16f, 0.08f, 0.02f), RoomPalette.WallCapColor);
                CreatePropBox(parent, "LockerHandleL_" + i, new Vector3(lx - 0.06f, 0.48f, lz - 0.20f), new Vector3(0.025f, 0.08f, 0.025f), RoomPalette.Hex("#CBD5E1"));
                CreatePropBox(parent, "LockerHandleR_" + i, new Vector3(lx + 0.06f, 0.48f, lz - 0.20f), new Vector3(0.025f, 0.08f, 0.025f), RoomPalette.Hex("#CBD5E1"));
            }

            if (GetCount(counts, "staff_coffee_machine") > 0)
            {
                float cx = worldW * 0.60f;
                float cz = worldH - 0.34f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(cx, 0.064f, cz), 0.38f, 0.26f, 0.22f);
                CreatePropBox(parent, "CoffeeCounter", new Vector3(cx, 0.28f, cz), new Vector3(0.72f, 0.44f, 0.44f), RoomPalette.SidewalkColor);
                CreatePropBox(parent, "CoffeeTop", new Vector3(cx, 0.51f, cz), new Vector3(0.76f, 0.045f, 0.48f), RoomPalette.WallTrimColor);
                CreatePropBox(parent, "EspressoBody", new Vector3(cx - 0.06f, 0.66f, cz + 0.02f), new Vector3(0.42f, 0.28f, 0.30f), RoomPalette.AwningRedColor);
                CreatePropBox(parent, "EspressoChrome", new Vector3(cx - 0.06f, 0.60f, cz - 0.14f), new Vector3(0.32f, 0.14f, 0.04f), RoomPalette.Hex("#DCE2E8"));
                CreatePropBox(parent, "EspressoDripTray", new Vector3(cx - 0.06f, 0.54f, cz - 0.16f), new Vector3(0.34f, 0.025f, 0.10f), RoomPalette.WallCapColor);
                CreateEmissiveBox(parent, "EspressoLed", new Vector3(cx + 0.10f, 0.74f, cz - 0.135f), new Vector3(0.05f, 0.035f, 0.02f), RoomPalette.DoorConnectedColor, 1.3f);
                // Cup tray on top + cup
                CreatePropBox(parent, "CupTray", new Vector3(cx + 0.24f, 0.545f, cz - 0.04f), new Vector3(0.18f, 0.025f, 0.22f), RoomPalette.Hex("#CBD5E1"));
                CreatePropCylinder(parent, "CoffeeCup1", new Vector3(cx + 0.24f, 0.59f, cz - 0.08f), new Vector3(0.07f, 0.045f, 0.07f), RoomPalette.HousekeeperApronColor);
                CreatePropCylinder(parent, "CoffeeCup2", new Vector3(cx - 0.06f, 0.585f, cz - 0.16f), new Vector3(0.06f, 0.035f, 0.06f), RoomPalette.HousekeeperApronColor);
            }

            if (GetCount(counts, "staff_vending_snacks") > 0)
            {
                float vx = worldW - 0.44f;
                float vz = worldH - 0.38f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(vx, 0.064f, vz), 0.34f, 0.30f, 0.24f);
                CreatePropBox(parent, "VendingBody", new Vector3(vx, 0.52f, vz), new Vector3(0.58f, 0.92f, 0.48f), RoomPalette.Hex("#2E86C1"));
                CreateEmissiveBox(parent, "VendingGlass", new Vector3(vx - 0.05f, 0.60f, vz - 0.245f), new Vector3(0.38f, 0.56f, 0.03f), RoomPalette.Hex("#EAF6FF"), 0.55f);
                // Colorful snack rows behind lit display window
                Color[] snacks = { RoomPalette.AwningRedColor, RoomPalette.AccentGoldColor, RoomPalette.DoorConnectedColor };
                for (int r = 0; r < 3; r++)
                {
                    CreatePropBox(parent, "SnackRow_" + r, new Vector3(vx - 0.05f, 0.45f + r * 0.15f, vz - 0.258f), new Vector3(0.30f, 0.06f, 0.02f), snacks[r]);
                }

                CreatePropBox(parent, "VendingPad", new Vector3(vx + 0.20f, 0.58f, vz - 0.245f), new Vector3(0.10f, 0.28f, 0.03f), RoomPalette.WallCapColor);
                CreatePropBox(parent, "VendingSlot", new Vector3(vx, 0.20f, vz - 0.25f), new Vector3(0.42f, 0.13f, 0.04f), RoomPalette.WallCapColor);
            }

            if (GetCount(counts, "staff_tool_cabinet") > 0)
            {
                float tx = worldW - 0.44f;
                float cabZ = 0.52f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(tx, 0.064f, cabZ), 0.34f, 0.26f, 0.24f);
                CreatePropBox(parent, "ToolCabinet", new Vector3(tx, 0.39f, cabZ), new Vector3(0.58f, 0.62f, 0.40f), RoomPalette.AwningRedColor);
                CreatePropBox(parent, "ToolTop", new Vector3(tx, 0.72f, cabZ), new Vector3(0.62f, 0.05f, 0.44f), RoomPalette.WallCapColor);
                for (int d = 0; d < 3; d++)
                {
                    CreatePropBox(parent, "ToolDrawer_" + d, new Vector3(tx, 0.23f + d * 0.17f, cabZ - 0.21f), new Vector3(0.46f, 0.045f, 0.03f), RoomPalette.Hex("#CBD5E1"));
                }
            }
        }

        private void BuildRestaurantProps(Transform parent, float worldW, float worldH)
        {
            int cols = Mathf.Max(1, Mathf.FloorToInt(worldW / 2.2f));
            int rows = Mathf.Max(1, Mathf.FloorToInt(worldH / 2.2f));
            bool usedReal = false;

            if (worldH >= 3.0f)
            {
                if (VisualPrefabLibrary.TrySpawn("Furniture/FmpStove", parent, new Vector3(Mathf.Max(0.85f, worldW * 0.24f), RoomFloorTopY, worldH - 0.52f), Quaternion.Euler(0f, 180f, 0f)) != null)
                {
                    usedReal = true;
                    VisualPrefabLibrary.TrySpawn("Furniture/KitchenCounter", parent, new Vector3(worldW * 0.50f, RoomFloorTopY, worldH - 0.52f), Quaternion.Euler(0f, 180f, 0f));
                    VisualPrefabLibrary.TrySpawn("Furniture/FmpFridge", parent, new Vector3(worldW - 0.52f, RoomFloorTopY, worldH - 0.52f), Quaternion.Euler(0f, 180f, 0f));
                }
                else if (VisualPrefabLibrary.TrySpawn("Furniture/KitchenCounter", parent, new Vector3(worldW * 0.42f, RoomFloorTopY, worldH - 0.52f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.96f) != null)
                {
                    usedReal = true;
                    VisualPrefabLibrary.TrySpawn("Furniture/Fridge", parent, new Vector3(worldW - 0.52f, RoomFloorTopY, worldH - 0.52f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.92f);
                }
            }

            int maxRows = (usedReal && rows > 1) ? rows - 1 : rows;
            for (int r = 0; r < maxRows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    float x = (c + 0.5f) * (worldW / cols);
                    float z = (r + 0.5f) * ((worldH - (usedReal ? 1.15f : 0f)) / maxRows);
                    if (VisualPrefabLibrary.TrySpawn("Furniture/DiningTable", parent, new Vector3(x, RoomFloorTopY, z), Quaternion.identity, Vector3.one * 0.88f) != null)
                    {
                        usedReal = true;
                        VisualPrefabLibrary.TrySpawn("Furniture/DiningChair", parent, new Vector3(x - 0.58f, RoomFloorTopY, z), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.88f);
                        VisualPrefabLibrary.TrySpawn("Furniture/DiningChair", parent, new Vector3(x + 0.58f, RoomFloorTopY, z), Quaternion.Euler(0f, -90f, 0f), Vector3.one * 0.88f);
                        continue;
                    }

                    Color tableColor = RoomPalette.Hex("#8E5A3C");
                    Color clothColor = RoomPalette.LobbyMarbleColor;
                    Color chairColor = RoomPalette.WallTrimColor;
                    RoomPalette.CreateSoftShadowDisc(parent, new Vector3(x, 0.064f, z), 0.62f, 0.52f, 0.22f);
                    CreatePropCylinder(parent, "TablePedestal", new Vector3(x, 0.24f, z), new Vector3(0.14f, 0.20f, 0.14f), tableColor);
                    CreatePropBox(parent, "TableTop", new Vector3(x, 0.45f, z), new Vector3(0.84f, 0.06f, 0.84f), tableColor);
                    CreatePropBox(parent, "Cloth", new Vector3(x, 0.485f, z), new Vector3(0.68f, 0.03f, 0.68f), clothColor);
                    CreateEmissiveBox(parent, "Candle", new Vector3(x, 0.54f, z), new Vector3(0.06f, 0.08f, 0.06f), RoomPalette.GlassWarmNightColor, 0.7f);
                    CreatePropBox(parent, "ChairSeatL", new Vector3(x - 0.60f, 0.23f, z), new Vector3(0.28f, 0.06f, 0.28f), chairColor);
                    CreatePropBox(parent, "ChairBackL", new Vector3(x - 0.72f, 0.38f, z), new Vector3(0.05f, 0.28f, 0.28f), chairColor);
                    CreatePropBox(parent, "ChairSeatR", new Vector3(x + 0.60f, 0.23f, z), new Vector3(0.28f, 0.06f, 0.28f), chairColor);
                    CreatePropBox(parent, "ChairBackR", new Vector3(x + 0.72f, 0.38f, z), new Vector3(0.05f, 0.28f, 0.28f), chairColor);
                }
            }

            // Warm wood service counter & bistro accent lamps along the north wall.
            if (!usedReal && worldW >= 1.6f)
            {
                float cw = Mathf.Min(worldW * 0.62f, 2.4f);
                float cz = worldH - 0.36f;
                RoomPalette.CreateSoftShadowDisc(parent, new Vector3(worldW * 0.5f, 0.064f, cz), cw * 0.52f, 0.26f, 0.22f);
                CreatePropBox(parent, "BistroCounterBase", new Vector3(worldW * 0.5f, 0.34f, cz), new Vector3(cw, 0.56f, 0.38f), RoomPalette.Hex("#6B4226"));
                CreatePropBox(parent, "BistroCounterTop", new Vector3(worldW * 0.5f, 0.64f, cz), new Vector3(cw + 0.08f, 0.06f, 0.46f), RoomPalette.LobbyMarbleColor);
                CreateEmissiveBox(parent, "BistroMenuGlow", new Vector3(worldW * 0.5f, 0.90f, worldH - 0.14f), new Vector3(cw * 0.70f, 0.22f, 0.04f), RoomPalette.Hex("#FFD89B"), 0.85f);
            }

            if (worldW >= 2.0f && worldH >= 2.0f)
            {
                Material lampShadeMat = CreateRegisteredLampShadeMaterial("BistroLampShade");
                BuildGlobeLamp(parent, new Vector3(0.32f, RoomFloorTopY, worldH - 0.32f), lampShadeMat);
                BuildGlobeLamp(parent, new Vector3(worldW - 0.32f, RoomFloorTopY, worldH - 0.32f), lampShadeMat);
            }
        }

        private static void BuildElevatorProps(Transform parent, float worldW, float worldH)
        {
            Color steelDark = RoomPalette.Hex("#4B5563");
            Color steelMid = RoomPalette.Hex("#7B8794");
            Color steelBrushed = RoomPalette.Hex("#B4BDC7");
            Color seamColor = RoomPalette.Hex("#1E242B");
            Color indicatorCyan = RoomPalette.Hex("#38BDF8");

            float shaftW = Mathf.Clamp(worldW - 0.30f, 0.68f, 1.80f);
            float shaftD = Mathf.Clamp(worldH - 0.34f, 0.68f, 1.80f);
            float cx = worldW * 0.5f;
            float backZ = worldH - 0.22f - shaftD * 0.5f;
            float frontZ = backZ - shaftD * 0.5f;
            float h = 1.04f;
            float baseY = RoomFloorTopY;

            // Brushed steel shaft enclosure panels
            CreatePropBox(parent, "ElevatorBack", new Vector3(cx, baseY + h * 0.5f, backZ + shaftD * 0.5f - 0.04f), new Vector3(shaftW, h, 0.08f), steelDark);
            CreatePropBox(parent, "ElevatorSideL", new Vector3(cx - shaftW * 0.5f + 0.04f, baseY + h * 0.5f, backZ), new Vector3(0.08f, h, shaftD), steelMid);
            CreatePropBox(parent, "ElevatorSideR", new Vector3(cx + shaftW * 0.5f - 0.04f, baseY + h * 0.5f, backZ), new Vector3(0.08f, h, shaftD), steelMid);
            CreatePropBox(parent, "ElevatorFrameTop", new Vector3(cx, baseY + h - 0.08f, frontZ), new Vector3(shaftW + 0.06f, 0.16f, 0.11f), steelDark);
            CreatePropBox(parent, "ElevatorThreshold", new Vector3(cx, baseY + 0.015f, frontZ), new Vector3(shaftW + 0.04f, 0.03f, 0.14f), steelBrushed);

            // Twin metallic sliding doors + center seam
            float leafW = shaftW * 0.41f;
            float doorH = h - 0.20f;
            CreatePropBox(parent, "ElevatorDoorL", new Vector3(cx - leafW * 0.52f, baseY + doorH * 0.5f + 0.03f, frontZ), new Vector3(leafW, doorH, 0.05f), steelBrushed);
            CreatePropBox(parent, "ElevatorDoorR", new Vector3(cx + leafW * 0.52f, baseY + doorH * 0.5f + 0.03f, frontZ), new Vector3(leafW, doorH, 0.05f), steelBrushed);
            CreatePropBox(parent, "ElevatorDoorSeam", new Vector3(cx, baseY + doorH * 0.5f + 0.03f, frontZ - 0.01f), new Vector3(0.025f, doorH, 0.06f), seamColor);

            // Floor indicator bar & call button plate
            CreateEmissiveBox(parent, "ElevatorFloorIndicator", new Vector3(cx, baseY + h - 0.08f, frontZ - 0.06f), new Vector3(Mathf.Min(0.46f, shaftW * 0.45f), 0.06f, 0.02f), indicatorCyan, 1.4f);
            if (cx + shaftW * 0.5f + 0.08f < worldW - 0.06f)
            {
                float btnX = cx + shaftW * 0.5f + 0.07f;
                CreatePropBox(parent, "CallPlate", new Vector3(btnX, baseY + 0.52f, frontZ - 0.02f), new Vector3(0.08f, 0.18f, 0.03f), steelDark);
                CreateEmissiveBox(parent, "CallBtnUp", new Vector3(btnX, baseY + 0.55f, frontZ - 0.038f), new Vector3(0.03f, 0.03f, 0.01f), indicatorCyan, 1.2f);
            }
        }

        private static void BuildSpaProps(Transform parent, float worldW, float worldH)
        {
            Color stoneBorder = RoomPalette.Hex("#E3DDD2");
            Color stoneInner = RoomPalette.Hex("#C9C0B0");
            Color waterColor = RoomPalette.Hex("#38B6C4");
            Color waterRim = RoomPalette.Hex("#7BE0EC");
            Color woodColor = RoomPalette.Hex("#9B724E");
            Color towelColor = RoomPalette.Hex("#F8F6F2");

            float baseY = RoomFloorTopY;
            float poolW = Mathf.Clamp(worldW * 0.56f, 1.0f, 3.0f);
            float poolD = Mathf.Clamp(worldH * 0.52f, 0.9f, 2.4f);
            float poolX = worldW * 0.5f;
            float poolZ = worldH * 0.56f;

            // Warm stone raised coping border + serene turquoise plunge pool slab
            RoomPalette.CreateSoftShadowDisc(parent, new Vector3(poolX, baseY + 0.008f, poolZ), poolW * 0.58f, poolD * 0.58f, 0.18f);
            CreatePropBox(parent, "SpaPoolDeck", new Vector3(poolX, baseY + 0.07f, poolZ), new Vector3(poolW + 0.32f, 0.14f, poolD + 0.32f), stoneBorder);
            CreatePropBox(parent, "SpaPoolLip", new Vector3(poolX, baseY + 0.145f, poolZ), new Vector3(poolW + 0.12f, 0.03f, poolD + 0.12f), stoneInner);
            CreateBox(parent, "SpaWater", new Vector3(poolX, baseY + 0.155f, poolZ), new Vector3(poolW, 0.04f, poolD), RoomPalette.GetEmissiveOpaque(waterColor, waterRim, 0.28f));

            // Submerged entry step on south side of pool
            CreatePropBox(parent, "SpaStep", new Vector3(poolX, baseY + 0.06f, poolZ - poolD * 0.5f - 0.24f), new Vector3(Mathf.Min(0.85f, poolW * 0.55f), 0.10f, 0.24f), stoneBorder);

            // Minimalist wooden lounge chairs flanking the pool when space allows
            if (worldW >= 2.8f)
            {
                float[] lx = { 0.48f, worldW - 0.48f };
                for (int i = 0; i < lx.Length; i++)
                {
                    float lz = Mathf.Max(0.55f, worldH * 0.28f);
                    RoomPalette.CreateSoftShadowDisc(parent, new Vector3(lx[i], baseY + 0.008f, lz), 0.30f, 0.56f, 0.18f);
                    CreatePropBox(parent, "LoungerFrame", new Vector3(lx[i], baseY + 0.14f, lz), new Vector3(0.46f, 0.12f, 0.96f), woodColor);
                    CreatePropBox(parent, "LoungerPad", new Vector3(lx[i], baseY + 0.22f, lz), new Vector3(0.40f, 0.05f, 0.90f), towelColor);
                    CreatePropBox(parent, "LoungerHead", new Vector3(lx[i], baseY + 0.29f, lz + 0.34f), new Vector3(0.32f, 0.09f, 0.18f), RoomPalette.Hex("#88D4DC"));
                }
            }

            // Corner bamboo/planter accents
            if (worldW >= 1.8f && worldH >= 1.8f)
            {
                BuildPottedPlant(parent, new Vector3(0.32f, baseY, worldH - 0.32f), 0.95f);
                BuildPottedPlant(parent, new Vector3(worldW - 0.32f, baseY, worldH - 0.32f), 0.95f);
            }
        }

        private static void BuildPcMonitor(Transform parent, Vector3 deskSurfacePos)
        {
            CreatePropBox(parent, "MonBase", deskSurfacePos + new Vector3(0f, 0.015f, 0f), new Vector3(0.16f, 0.025f, 0.14f), RoomPalette.WallCapColor);
            CreatePropBox(parent, "MonNeck", deskSurfacePos + new Vector3(0f, 0.075f, 0.02f), new Vector3(0.05f, 0.11f, 0.04f), RoomPalette.WallCapColor);
            CreatePropBox(parent, "MonBezel", deskSurfacePos + new Vector3(0f, 0.175f, 0.01f), new Vector3(0.36f, 0.22f, 0.035f), RoomPalette.Hex("#1A1D22"));
            CreateEmissiveBox(parent, "MonScreen", deskSurfacePos + new Vector3(0f, 0.175f, -0.012f), new Vector3(0.31f, 0.17f, 0.015f), RoomPalette.Hex("#6BC5F2"), 0.65f);
        }

        private static void BuildDeskLamp(Transform parent, Vector3 deskSurfacePos, Material shadeMat)
        {
            CreatePropCylinder(parent, "DeskLampBase", deskSurfacePos + new Vector3(0f, 0.018f, 0f), new Vector3(0.11f, 0.018f, 0.11f), RoomPalette.BrassColor);
            CreatePropCylinder(parent, "DeskLampStem", deskSurfacePos + new Vector3(0f, 0.10f, 0f), new Vector3(0.028f, 0.08f, 0.028f), RoomPalette.BrassColor);
            var shade = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shade.name = "DeskLampShade";
            shade.transform.SetParent(parent, false);
            shade.transform.localPosition = deskSurfacePos + new Vector3(0f, 0.20f, 0f);
            shade.transform.localScale = new Vector3(0.16f, 0.07f, 0.16f);
            shade.GetComponent<Renderer>().sharedMaterial = shadeMat;
            RoomPalette.SafeDestroy(shade.GetComponent<Collider>());
        }

        private static void BuildGlobeLamp(Transform parent, Vector3 deskSurfacePos, Material globeMat)
        {
            CreatePropCylinder(parent, "GlobeBase", deskSurfacePos + new Vector3(0f, 0.02f, 0f), new Vector3(0.12f, 0.02f, 0.12f), RoomPalette.BrassColor);
            CreatePropCylinder(parent, "GlobeStem", deskSurfacePos + new Vector3(0f, 0.11f, 0f), new Vector3(0.03f, 0.09f, 0.03f), RoomPalette.BrassColor);
            var globe = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            globe.name = "GlobeOrb";
            globe.transform.SetParent(parent, false);
            globe.transform.localPosition = deskSurfacePos + new Vector3(0f, 0.24f, 0f);
            globe.transform.localScale = new Vector3(0.16f, 0.16f, 0.16f);
            globe.GetComponent<Renderer>().sharedMaterial = globeMat;
            RoomPalette.SafeDestroy(globe.GetComponent<Collider>());
        }

        private static void BuildPottedPlant(Transform parent, Vector3 floorPos, float scale)
        {
            RoomPalette.CreateSoftShadowDisc(parent, floorPos + new Vector3(0f, 0.008f, 0f), 0.24f * scale, 0.24f * scale, 0.24f);

            // Terracotta pot + rim + soil
            CreatePropCylinder(parent, "TerracottaPot", floorPos + new Vector3(0f, 0.13f * scale, 0f), new Vector3(0.24f * scale, 0.13f * scale, 0.24f * scale), RoomPalette.Hex("#C26A48"));
            CreatePropCylinder(parent, "PotRim", floorPos + new Vector3(0f, 0.25f * scale, 0f), new Vector3(0.28f * scale, 0.03f * scale, 0.28f * scale), RoomPalette.Hex("#D47B58"));
            CreatePropCylinder(parent, "PotSoil", floorPos + new Vector3(0f, 0.26f * scale, 0f), new Vector3(0.22f * scale, 0.015f * scale, 0.22f * scale), RoomPalette.Hex("#4B3626"));

            // Fanned angled monstera/palm leaf blades
            Material leafA = RoomPalette.GetOpaque(RoomPalette.Hex("#3E9B47"));
            Material leafB = RoomPalette.GetOpaque(RoomPalette.Hex("#5DBE5E"));
            const int leafCount = 6;
            for (int i = 0; i < leafCount; i++)
            {
                float yaw = i * (360f / leafCount) + 18f;
                float tilt = (i % 2 == 0) ? 34f : 50f;
                var stem = new GameObject("LeafPivot_" + i);
                stem.transform.SetParent(parent, false);
                stem.transform.localPosition = floorPos + new Vector3(0f, 0.28f * scale, 0f);
                stem.transform.localRotation = Quaternion.Euler(tilt, yaw, 0f);

                var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.name = "LeafBlade";
                blade.transform.SetParent(stem.transform, false);
                blade.transform.localPosition = new Vector3(0f, 0.18f * scale, 0f);
                blade.transform.localScale = new Vector3(0.11f * scale, 0.30f * scale, 0.025f * scale);
                blade.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? leafA : leafB;
                RoomPalette.SafeDestroy(blade.GetComponent<Collider>());
            }
        }

        private static void CreateDeskSlats(Transform parent, float cx, float frontZ, float width, int count, Color color, float height)
        {
            if (count <= 0) return;
            for (int i = 0; i < count; i++)
            {
                float u = count == 1 ? 0.5f : (float)i / (count - 1);
                float sx = cx - width * 0.5f + u * width;
                CreatePropBox(parent, "DeskSlat_" + i, new Vector3(sx, 0.28f, frontZ), new Vector3(0.032f, height, 0.024f), color);
            }
        }

        private GameObject BuildDirtyDustOverlay(PlacedRoomDto room, float floorThickness, float worldW, float worldH)
        {
            var root = new GameObject("DirtyDust");
            root.transform.SetParent(_structureRoot.transform, false);
            int seed = Mathf.Abs(room.Id.GetHashCode());

            // Soft feathered dust decals instead of hard-edged translucent rectangular quads
            for (int i = 0; i < 6; i++)
            {
                float rx = (((seed + i * 73) % 100) / 100f) * Mathf.Max(0.4f, worldW - 0.8f) + 0.4f;
                float rz = (((seed + i * 131) % 100) / 100f) * Mathf.Max(0.4f, worldH - 0.8f) + 0.4f;
                float r = 0.22f + ((seed + i * 17) % 16) * 0.015f;
                RoomPalette.CreateSoftShadowDisc(root.transform, new Vector3(rx, DirtyOverlayY + i * 0.0008f, rz), r * 1.3f, r, 0.26f);
            }

            return root;
        }

        private GameObject BuildBrokenSparks(float worldW, float worldH, out Transform[] sparkTransforms)
        {
            var root = new GameObject("BrokenSparks");
            root.transform.SetParent(_structureRoot.transform, false);
            Material sparkMat = RoomPalette.GetEmissiveOpaque(
                RoomPalette.Hex("#FF8C00"), RoomPalette.Hex("#FF6F00"), 1.35f);

            sparkTransforms = new Transform[4];
            float cx = worldW * 0.5f;
            float cz = worldH * 0.5f;
            Vector3[] offsets =
            {
                new Vector3(-0.36f, 0.85f, -0.25f),
                new Vector3(0.38f, 0.92f, 0.20f),
                new Vector3(0.10f, 1.05f, -0.35f),
                new Vector3(-0.22f, 0.98f, 0.34f)
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                var sp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                sp.name = "Spark_" + i;
                sp.transform.SetParent(root.transform, false);
                sp.transform.localPosition = new Vector3(cx + offsets[i].x, offsets[i].y, cz + offsets[i].z);
                sp.transform.localRotation = Quaternion.Euler(45f, 45f, 45f);
                sp.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);
                sp.GetComponent<Renderer>().sharedMaterial = sparkMat;
                sp.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                RoomPalette.SafeDestroy(sp.GetComponent<Collider>());
                sparkTransforms[i] = sp.transform;
            }

            return root;
        }

        private void BuildLabel(PlacedRoomDto room, float worldW, float worldH)
        {
            string display = FormatRoomLabel(room);
            var labelGo = new GameObject("RoomLabel");
            labelGo.transform.SetParent(_structureRoot.transform, false);
            // Crisp blueprint-style room tag centered cleanly along the dark slate north wall cap (zero wall/window/door clipping).
            labelGo.transform.localPosition = new Vector3(worldW * 0.5f, RoomFloorTopY + WallHeight + WallCapHeight + 0.032f, worldH - WallOuterInset - WallThickness * 0.5f);
            labelGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            _labelMesh = labelGo.AddComponent<TextMesh>();
            _labelMesh.text = display;
            _labelMesh.font = RoomPalette.GetBuiltinFont();
            _labelMesh.fontSize = 36;
            _labelMesh.characterSize = 0.044f;
            _labelMesh.fontStyle = FontStyle.Bold;
            _labelMesh.alignment = TextAlignment.Center;
            _labelMesh.anchor = TextAnchor.MiddleCenter;
            _labelMesh.color = RoomPalette.LobbyMarbleColor;
        }

        private static string FormatRoomLabel(PlacedRoomDto room)
        {
            if (room == null || room.Category == RoomCategory.Corridor)
            {
                return string.Empty;
            }

            switch (room.Category)
            {
                case RoomCategory.Reception:
                    return "LOBBY";
                case RoomCategory.HousekeepingRoom:
                    return "HK";
                case RoomCategory.StaffRoom:
                    return "STAFF";
                case RoomCategory.Restaurant:
                    return "CAFE";
                case RoomCategory.Elevator:
                    return "ELEV";
                case RoomCategory.Spa:
                    return "SPA";
                default:
                    return room.Label ?? string.Empty;
            }
        }

        private GameObject BuildSelectionFrame(float worldW, float worldH)
        {
            var root = new GameObject("SelectionFrame");
            root.transform.SetParent(_structureRoot.transform, false);
            Material selMat = RoomPalette.GetEmissiveOpaque(RoomPalette.SelectionColor, RoomPalette.SelectionColor, 0.45f);
            float t = 0.11f;
            float y = 0.88f;

            CreateBox(root.transform, "SelS", new Vector3(worldW * 0.5f, y, 0f), new Vector3(worldW + t, 0.07f, t), selMat);
            CreateBox(root.transform, "SelN", new Vector3(worldW * 0.5f, y, worldH), new Vector3(worldW + t, 0.07f, t), selMat);
            CreateBox(root.transform, "SelW", new Vector3(0f, y, worldH * 0.5f), new Vector3(t, 0.07f, worldH + t), selMat);
            CreateBox(root.transform, "SelE", new Vector3(worldW, y, worldH * 0.5f), new Vector3(t, 0.07f, worldH + t), selMat);
            return root;
        }

        private static void CreateBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            RoomPalette.SafeDestroy(go.GetComponent<Collider>());
        }

        private static void CreatePropBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color)
        {
            CreateBox(parent, name, localPos, scale, RoomPalette.GetOpaque(color));
        }

        private static void CreateEmissiveBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color, float intensity)
        {
            CreateBox(parent, name, localPos, scale, RoomPalette.GetEmissiveOpaque(color, color, intensity));
        }

        private static void CreatePropCylinder(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(color);
            RoomPalette.SafeDestroy(go.GetComponent<Collider>());
        }

        private static bool HasDoorOnEdge(PlacedRoomDto room, int worldTileX, int worldTileY, int dx, int dy)
        {
            if (room.Doors == null)
            {
                return false;
            }

            for (int i = 0; i < room.Doors.Count; i++)
            {
                DoorDto d = room.Doors[i];
                if (d.RoomEdgeX == worldTileX &&
                    d.RoomEdgeY == worldTileY &&
                    d.AdjacentX == worldTileX + dx &&
                    d.AdjacentY == worldTileY + dy)
                {
                    return true;
                }
            }

            return false;
        }

        private static string BuildGeometrySignature(PlacedRoomDto room, float tileSize, Func<int, int, bool> hasRoomAt)
        {
            var sb = new StringBuilder(160);
            sb.Append((int)room.Category).Append('|')
              .Append(room.Width).Append('x').Append(room.Height).Append('|')
              .Append(tileSize.ToString("F2")).Append('|')
              .Append(room.RoomTypeCode ?? string.Empty).Append('|');

            if (room.Doors != null)
            {
                for (int i = 0; i < room.Doors.Count; i++)
                {
                    DoorDto d = room.Doors[i];
                    sb.Append(d.RoomEdgeX - room.X).Append(',').Append(d.RoomEdgeY - room.Y)
                      .Append('>').Append(d.AdjacentX - room.X).Append(',').Append(d.AdjacentY - room.Y).Append(';');
                }
            }

            sb.Append('|');
            if (hasRoomAt != null && room.Category != RoomCategory.Corridor)
            {
                for (int lx = 0; lx < room.Width; lx++)
                {
                    sb.Append(hasRoomAt(room.X + lx, room.Y - 1) ? '1' : '0');
                    sb.Append(hasRoomAt(room.X + lx, room.Y + room.Height) ? '1' : '0');
                }

                for (int ly = 0; ly < room.Height; ly++)
                {
                    sb.Append(hasRoomAt(room.X - 1, room.Y + ly) ? '1' : '0');
                    sb.Append(hasRoomAt(room.X + room.Width, room.Y + ly) ? '1' : '0');
                }
            }

            sb.Append('|');
            if (room.InstalledFurnitureKeys != null && room.InstalledFurnitureKeys.Count > 0)
            {
                var sorted = new List<string>(room.InstalledFurnitureKeys);
                sorted.Sort(StringComparer.Ordinal);
                for (int i = 0; i < sorted.Count; i++)
                {
                    sb.Append(sorted[i]).Append(',');
                }
            }

            return sb.ToString();
        }
    }
}

using System.Collections.Generic;
using System.Text;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Pooled Mad Games Tycoon 2 low-poly visual representation of a single <see cref="PlacedRoomDto"/>.
    /// Renders procedural textured floor slab, warm cream cutaway walls with dark top cap strip,
    /// all 16 InstalledFurnitureKeys as crisp low-poly props, dirty dust quads, out-of-order pulsing
    /// spark quads, build pop-in bounce, overlay tint plate, selection highlight, and warning beacon.
    /// </summary>
    public sealed class RoomBlockView : MonoBehaviour
    {
        private const float WallHeight = 0.72f;
        private const float WallThickness = 0.09f;
        private const float WallCapHeight = 0.06f;
        private const float BounceDuration = 0.28f;

        private GameObject _structureRoot;
        private GameObject _overlayPlate;
        private Renderer _overlayRenderer;
        private GameObject _selectionRoot;
        private GameObject _warningBeacon;
        private GameObject _dirtyOverlay;
        private GameObject _brokenSparksRoot;
        private Transform[] _brokenSparks;
        private Renderer _floorRenderer;
        private TextMesh _labelMesh;
        private Light _receptionLight;
        private DayNightController _dayNightController;

        private string _geometrySignature = string.Empty;
        private bool _hasWarning;
        private bool _isOutOfOrder;
        private float _bounceTimer = -1f;
        private float _tileSize = 1f;

        public PlacedRoomId PlacedRoomId { get; private set; }
        public PlacedRoomDto CurrentData { get; private set; }

        public void SetDayNightController(DayNightController controller)
        {
            _dayNightController = controller;
            if (_receptionLight != null && _dayNightController != null)
            {
                _dayNightController.RegisterInteriorLight(_receptionLight, 1.6f);
            }
        }

        public void PlayBuildBounce()
        {
            _bounceTimer = 0f;
            if (_structureRoot != null)
            {
                _structureRoot.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            }
        }

        public void Bind(PlacedRoomDto room, float tileSize, bool isSelected, Color? overlayColor)
        {
            PlacedRoomId = room.Id;
            CurrentData = room;
            _tileSize = tileSize;
            _hasWarning = room.HasWarning;
            _isOutOfOrder = room.Category == RoomCategory.GuestRoom &&
                            room.Maintenance.HasValue &&
                            room.Maintenance.Value == MaintenanceState.OutOfOrder;

            float worldW = room.Width * tileSize;
            float worldH = room.Height * tileSize;
            transform.position = new Vector3(room.X * tileSize, 0f, room.Y * tileSize);

            string signature = BuildGeometrySignature(room, tileSize);
            if (_structureRoot == null || signature != _geometrySignature)
            {
                _geometrySignature = signature;
                RebuildStructure(room, tileSize, worldW, worldH);
            }

            if (_floorRenderer != null)
            {
                Material floorMat = RoomPalette.GetRoomFloorMaterial(room.Category);
                _floorRenderer.sharedMaterial = floorMat;
            }

            if (_labelMesh != null)
            {
                _labelMesh.text = room.Category == RoomCategory.Corridor ? string.Empty : room.Label;
            }

            SetSelected(isSelected);
            ApplyOverlay(overlayColor);

            if (_warningBeacon != null)
            {
                _warningBeacon.SetActive(_hasWarning && !_isOutOfOrder);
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

        public void ApplyOverlay(Color? overlayColor)
        {
            if (_overlayPlate == null)
            {
                return;
            }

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

        public void SetSelected(bool selected)
        {
            if (_selectionRoot != null)
            {
                _selectionRoot.SetActive(selected);
            }
        }

        private void Update()
        {
            if (_bounceTimer >= 0f && _structureRoot != null)
            {
                _bounceTimer += Time.deltaTime;
                float t = Mathf.Clamp01(_bounceTimer / BounceDuration);
                float scale;
                if (t < 0.65f)
                {
                    float u = t / 0.65f;
                    // Smoothly overshoot 0 -> 1.12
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

            if (_hasWarning && !_isOutOfOrder && _warningBeacon != null && _warningBeacon.activeSelf)
            {
                float bob = Mathf.Sin(Time.time * 4.5f) * 0.08f;
                Vector3 pos = _warningBeacon.transform.localPosition;
                pos.y = 1.08f + bob;
                _warningBeacon.transform.localPosition = pos;
                _warningBeacon.transform.Rotate(0f, Time.deltaTime * 65f, 0f, Space.World);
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
            if (_receptionLight != null && _dayNightController != null)
            {
                _dayNightController.UnregisterInteriorLight(_receptionLight);
            }
        }

        private void RebuildStructure(PlacedRoomDto room, float tileSize, float worldW, float worldH)
        {
            if (_receptionLight != null && _dayNightController != null)
            {
                _dayNightController.UnregisterInteriorLight(_receptionLight);
                _receptionLight = null;
            }

            if (_structureRoot != null)
            {
                Destroy(_structureRoot);
            }

            _structureRoot = new GameObject("Structure");
            _structureRoot.transform.SetParent(transform, false);

            bool isCorridor = room.Category == RoomCategory.Corridor;
            float floorThickness = isCorridor ? 0.042f : 0.06f;

            // Floor slab (keeps BoxCollider for BuildToolController room picking).
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "FloorSlab";
            floor.transform.SetParent(_structureRoot.transform, false);
            floor.transform.localPosition = new Vector3(worldW * 0.5f, floorThickness * 0.5f, worldH * 0.5f);
            floor.transform.localScale = new Vector3(worldW - 0.01f, floorThickness, worldH - 0.01f);
            _floorRenderer = floor.GetComponent<Renderer>();
            _floorRenderer.sharedMaterial = RoomPalette.GetRoomFloorMaterial(room.Category);
            _floorRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Scale floor texture tiling neatly per room size via MaterialPropertyBlock? Wait: Built-in Standard uses _MainTex_ST.
            // Using shared material directly keeps draw calls & GC tiny and already looks great!

            if (!isCorridor)
            {
                BuildCutawayWalls(room, tileSize);
                BuildFurnitureProps(room, tileSize, worldW, worldH);
                BuildLabel(room, worldW, worldH);

                if (room.Category == RoomCategory.Reception)
                {
                    var lightGo = new GameObject("ReceptionWarmLight");
                    lightGo.transform.SetParent(_structureRoot.transform, false);
                    lightGo.transform.localPosition = new Vector3(worldW * 0.5f, 1.5f, worldH * 0.5f);
                    _receptionLight = lightGo.AddComponent<Light>();
                    _receptionLight.type = LightType.Point;
                    _receptionLight.color = new Color(1.0f, 0.87f, 0.62f, 1f);
                    _receptionLight.range = Mathf.Max(6.5f, Mathf.Max(worldW, worldH) * 1.8f);
                    _receptionLight.intensity = 0f;
                    _receptionLight.shadows = LightShadows.None;
                    if (_dayNightController != null)
                    {
                        _dayNightController.RegisterInteriorLight(_receptionLight, 1.6f);
                    }
                }
            }

            // Dirty dust quads on floor
            _dirtyOverlay = BuildDirtyDustOverlay(room, floorThickness, worldW, worldH);
            _dirtyOverlay.SetActive(false);

            // Pulsing orange Out-of-Order spark quads
            _brokenSparksRoot = BuildBrokenSparks(worldW, worldH, out _brokenSparks);
            _brokenSparksRoot.SetActive(false);

            // Overlay tint plate sitting just above the floor.
            _overlayPlate = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _overlayPlate.name = "OverlayPlate";
            _overlayPlate.transform.SetParent(_structureRoot.transform, false);
            _overlayPlate.transform.localPosition = new Vector3(worldW * 0.5f, floorThickness + 0.022f, worldH * 0.5f);
            _overlayPlate.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _overlayPlate.transform.localScale = new Vector3(worldW - 0.06f, worldH - 0.06f, 1f);
            _overlayRenderer = _overlayPlate.GetComponent<Renderer>();
            _overlayRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(_overlayPlate.GetComponent<Collider>());
            _overlayPlate.SetActive(false);

            // Selection highlight border frame.
            _selectionRoot = BuildSelectionFrame(worldW, worldH);
            _selectionRoot.SetActive(false);

            // Warning beacon hovering gently
            _warningBeacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _warningBeacon.name = "WarningBeacon";
            _warningBeacon.transform.SetParent(_structureRoot.transform, false);
            _warningBeacon.transform.localPosition = new Vector3(worldW - 0.35f, 1.08f, worldH - 0.35f);
            _warningBeacon.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            _warningBeacon.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
            _warningBeacon.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetEmissiveOpaque(
                RoomPalette.WarningColor, RoomPalette.WarningColor, 0.8f);
            Destroy(_warningBeacon.GetComponent<Collider>());
            _warningBeacon.SetActive(false);
        }

        private void BuildCutawayWalls(PlacedRoomDto room, float tileSize)
        {
            var wallsRoot = new GameObject("Walls");
            wallsRoot.transform.SetParent(_structureRoot.transform, false);
            Material wallMat = RoomPalette.GetOpaque(RoomPalette.ExteriorWallColor);
            Material capMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            float y = 0.06f + WallHeight * 0.5f;
            float capY = 0.06f + WallHeight + WallCapHeight * 0.5f;

            // South edge (local y = 0, outward dy = -1)
            for (int lx = 0; lx < room.Width; lx++)
            {
                if (HasDoorOnEdge(room, room.X + lx, room.Y, 0, -1)) continue;
                CreateWallSegmentWithCap(wallsRoot.transform,
                    new Vector3((lx + 0.5f) * tileSize, y, WallThickness * 0.5f),
                    new Vector3(tileSize, WallHeight, WallThickness),
                    new Vector3((lx + 0.5f) * tileSize, capY, WallThickness * 0.5f),
                    new Vector3(tileSize + 0.01f, WallCapHeight, WallThickness + 0.02f),
                    wallMat, capMat);
            }

            // North edge (local y = Height - 1, outward dy = +1)
            for (int lx = 0; lx < room.Width; lx++)
            {
                if (HasDoorOnEdge(room, room.X + lx, room.Y + room.Height - 1, 0, 1)) continue;
                CreateWallSegmentWithCap(wallsRoot.transform,
                    new Vector3((lx + 0.5f) * tileSize, y, room.Height * tileSize - WallThickness * 0.5f),
                    new Vector3(tileSize, WallHeight, WallThickness),
                    new Vector3((lx + 0.5f) * tileSize, capY, room.Height * tileSize - WallThickness * 0.5f),
                    new Vector3(tileSize + 0.01f, WallCapHeight, WallThickness + 0.02f),
                    wallMat, capMat);
            }

            // West edge (local x = 0, outward dx = -1)
            for (int ly = 0; ly < room.Height; ly++)
            {
                if (HasDoorOnEdge(room, room.X, room.Y + ly, -1, 0)) continue;
                CreateWallSegmentWithCap(wallsRoot.transform,
                    new Vector3(WallThickness * 0.5f, y, (ly + 0.5f) * tileSize),
                    new Vector3(WallThickness, WallHeight, tileSize),
                    new Vector3(WallThickness * 0.5f, capY, (ly + 0.5f) * tileSize),
                    new Vector3(WallThickness + 0.02f, WallCapHeight, tileSize + 0.01f),
                    wallMat, capMat);
            }

            // East edge (local x = Width - 1, outward dx = +1)
            for (int ly = 0; ly < room.Height; ly++)
            {
                if (HasDoorOnEdge(room, room.X + room.Width - 1, room.Y + ly, 1, 0)) continue;
                CreateWallSegmentWithCap(wallsRoot.transform,
                    new Vector3(room.Width * tileSize - WallThickness * 0.5f, y, (ly + 0.5f) * tileSize),
                    new Vector3(WallThickness, WallHeight, tileSize),
                    new Vector3(room.Width * tileSize - WallThickness * 0.5f, capY, (ly + 0.5f) * tileSize),
                    new Vector3(WallThickness + 0.02f, WallCapHeight, tileSize + 0.01f),
                    wallMat, capMat);
            }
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

        private static void BuildReceptionProps(Transform parent, Dictionary<string, int> counts, float worldW, float worldH)
        {
            float cx = worldW * 0.5f;
            float cz = worldH * 0.56f;
            bool hasMarble = GetCount(counts, "reception_desk_marble") > 0;
            bool hasOak = GetCount(counts, "reception_desk_oak") > 0;

            float deskW = Mathf.Min(hasMarble ? 2.3f : 1.9f, worldW * 0.62f);

            if (hasMarble)
            {
                // reception_desk_marble: prestige cream/veined marble curved-look front counter with brass trim
                CreatePropBox(parent, "MarbleDeskBase", new Vector3(cx, 0.30f, cz), new Vector3(deskW, 0.50f, 0.60f), RoomPalette.Hex("#EFECE6"));
                CreatePropBox(parent, "MarbleDeskTop", new Vector3(cx, 0.59f, cz), new Vector3(deskW + 0.12f, 0.08f, 0.70f), RoomPalette.Hex("#FAF6EF"));
                CreatePropBox(parent, "MarbleBrassStrip", new Vector3(cx, 0.42f, cz - 0.31f), new Vector3(deskW, 0.07f, 0.03f), RoomPalette.BrassColor);
                CreatePropBox(parent, "MarbleMonitorL", new Vector3(cx - 0.48f, 0.75f, cz + 0.04f), new Vector3(0.36f, 0.24f, 0.05f), RoomPalette.Hex("#20262E"));
                CreatePropBox(parent, "MarbleMonitorR", new Vector3(cx + 0.20f, 0.75f, cz + 0.04f), new Vector3(0.36f, 0.24f, 0.05f), RoomPalette.Hex("#20262E"));
                CreatePropCylinder(parent, "MarbleBell", new Vector3(cx + 0.66f, 0.67f, cz - 0.12f), new Vector3(0.14f, 0.05f, 0.14f), RoomPalette.BrassColor);
            }
            else if (hasOak)
            {
                // reception_desk_oak: rich warm oak front desk with brass kickplate & monitor
                CreatePropBox(parent, "OakDeskBase", new Vector3(cx, 0.30f, cz), new Vector3(deskW, 0.50f, 0.56f), RoomPalette.Hex("#8B5A2B"));
                CreatePropBox(parent, "OakDeskTop", new Vector3(cx, 0.58f, cz), new Vector3(deskW + 0.08f, 0.07f, 0.64f), RoomPalette.Hex("#B8804A"));
                CreatePropBox(parent, "OakKickplate", new Vector3(cx, 0.10f, cz - 0.29f), new Vector3(deskW - 0.06f, 0.08f, 0.02f), RoomPalette.BrassColor);
                CreatePropBox(parent, "OakMonitor", new Vector3(cx - 0.32f, 0.74f, cz + 0.04f), new Vector3(0.36f, 0.24f, 0.05f), RoomPalette.Hex("#222831"));
                CreatePropCylinder(parent, "OakBell", new Vector3(cx + 0.48f, 0.65f, cz - 0.12f), new Vector3(0.13f, 0.05f, 0.13f), RoomPalette.BrassColor);
            }
            else
            {
                // Starter reception desk before upgrades
                CreatePropBox(parent, "StarterDesk", new Vector3(cx, 0.29f, cz), new Vector3(Mathf.Min(1.7f, worldW * 0.56f), 0.48f, 0.52f), RoomPalette.Hex("#7D5638"));
                CreatePropBox(parent, "StarterCounter", new Vector3(cx, 0.56f, cz), new Vector3(Mathf.Min(1.76f, worldW * 0.58f), 0.06f, 0.60f), RoomPalette.Hex("#EDE6DA"));
                CreatePropBox(parent, "StarterMonitor", new Vector3(cx - 0.28f, 0.71f, cz + 0.04f), new Vector3(0.30f, 0.22f, 0.05f), RoomPalette.Hex("#232931"));
                CreatePropCylinder(parent, "StarterBell", new Vector3(cx + 0.40f, 0.63f, cz - 0.10f), new Vector3(0.12f, 0.045f, 0.12f), RoomPalette.BrassColor);
            }

            // reception_luggage_rack (MaxPerRoom = 2)
            int rackCount = Mathf.Min(2, GetCount(counts, "reception_luggage_rack"));
            for (int i = 0; i < rackCount; i++)
            {
                float rx = worldW - 0.48f;
                float rz = 0.58f + i * 0.78f;
                if (rz > worldH - 0.45f) rz = worldH - 0.45f;
                float rackX = i == 0 ? rx : 0.48f;
                float rackZ = 0.58f;
                CreatePropBox(parent, "LuggageRackBase_" + i, new Vector3(rackX, 0.09f, rackZ), new Vector3(0.56f, 0.08f, 0.42f), RoomPalette.BrassColor);
                CreatePropBox(parent, "LuggageRackBack_" + i, new Vector3(rackX, 0.34f, rackZ + 0.18f), new Vector3(0.56f, 0.42f, 0.04f), RoomPalette.BrassColor);
                CreatePropBox(parent, "LuggageSuitcase_" + i, new Vector3(rackX, 0.25f, rackZ), new Vector3(0.38f, 0.24f, 0.26f), i == 0 ? RoomPalette.Hex("#8B3A3A") : RoomPalette.Hex("#2E5A88"));
            }

            // reception_key_cabinet (MaxPerRoom = 1) mounted on north wall behind desk
            if (GetCount(counts, "reception_key_cabinet") > 0)
            {
                float kx = cx;
                float kz = worldH - 0.20f;
                CreatePropBox(parent, "KeyCabinet", new Vector3(kx, 0.48f, kz), new Vector3(0.95f, 0.52f, 0.12f), RoomPalette.Hex("#5C3D28"));
                // Tiny brass key hook pegs
                for (int r = 0; r < 2; r++)
                {
                    for (int c = -2; c <= 2; c++)
                    {
                        CreatePropBox(parent, "KeyHook", new Vector3(kx + c * 0.16f, 0.40f + r * 0.16f, kz - 0.07f), new Vector3(0.05f, 0.08f, 0.03f), RoomPalette.BrassColor);
                    }
                }
            }
        }

        private static void BuildGuestRoomProps(Transform parent, Dictionary<string, int> counts, string typeCode, float tileSize, float worldW, float worldH)
        {
            Color accent = RoomPalette.GetGuestRoomAccent(typeCode);
            bool hasKing = GetCount(counts, "guest_bed_king") > 0;
            bool hasSingle = GetCount(counts, "guest_bed_single") > 0;

            float cx = worldW * 0.5f;

            if (hasKing)
            {
                // guest_bed_king: plush wide luxury king bed + twin nightstands + runner
                float bedW = Mathf.Min(1.75f, worldW * 0.56f);
                float bedL = Mathf.Min(1.90f, worldH * 0.54f);
                float cz = worldH - bedL * 0.5f - 0.24f;
                CreatePropBox(parent, "KingFrame", new Vector3(cx, 0.16f, cz), new Vector3(bedW, 0.20f, bedL), RoomPalette.Hex("#4A3222"));
                CreatePropBox(parent, "KingMattress", new Vector3(cx, 0.30f, cz - 0.04f), new Vector3(bedW - 0.08f, 0.14f, bedL - 0.14f), RoomPalette.Hex("#FAF7F2"));
                CreatePropBox(parent, "KingDuvet", new Vector3(cx, 0.33f, cz - 0.18f), new Vector3(bedW - 0.06f, 0.13f, bedL * 0.66f), accent);
                CreatePropBox(parent, "KingRunner", new Vector3(cx, 0.40f, cz - bedL * 0.34f), new Vector3(bedW - 0.04f, 0.03f, 0.26f), RoomPalette.BrassColor);
                CreatePropBox(parent, "KingHeadboard", new Vector3(cx, 0.46f, cz + bedL * 0.5f - 0.05f), new Vector3(bedW + 0.08f, 0.52f, 0.10f), RoomPalette.Hex("#3B281B"));
                CreatePropBox(parent, "KingPillowL", new Vector3(cx - bedW * 0.24f, 0.39f, cz + bedL * 0.30f), new Vector3(bedW * 0.38f, 0.11f, 0.30f), Color.white);
                CreatePropBox(parent, "KingPillowR", new Vector3(cx + bedW * 0.24f, 0.39f, cz + bedL * 0.30f), new Vector3(bedW * 0.38f, 0.11f, 0.30f), Color.white);

                for (int side = -1; side <= 1; side += 2)
                {
                    float nsX = cx + side * (bedW * 0.5f + 0.24f);
                    if (nsX > 0.25f && nsX < worldW - 0.25f)
                    {
                        CreatePropBox(parent, "Nightstand", new Vector3(nsX, 0.22f, cz + bedL * 0.28f), new Vector3(0.32f, 0.32f, 0.32f), RoomPalette.Hex("#5B3F2B"));
                        CreateEmissiveBox(parent, "LampShade", new Vector3(nsX, 0.46f, cz + bedL * 0.28f), new Vector3(0.16f, 0.18f, 0.16f), RoomPalette.Hex("#FFF1B8"), 0.5f);
                    }
                }
            }
            else if (hasSingle)
            {
                // guest_bed_single: neat cozy single bed tucked left of center
                float bedW = Mathf.Min(1.00f, worldW * 0.36f);
                float bedL = Mathf.Min(1.75f, worldH * 0.52f);
                float bx = Mathf.Max(bedW * 0.5f + 0.26f, worldW * 0.36f);
                float cz = worldH - bedL * 0.5f - 0.24f;
                CreatePropBox(parent, "SingleFrame", new Vector3(bx, 0.15f, cz), new Vector3(bedW, 0.18f, bedL), RoomPalette.Hex("#7A5233"));
                CreatePropBox(parent, "SingleDuvet", new Vector3(bx, 0.28f, cz - 0.10f), new Vector3(bedW - 0.06f, 0.14f, bedL - 0.26f), accent);
                CreatePropBox(parent, "SingleHeadboard", new Vector3(bx, 0.38f, cz + bedL * 0.5f - 0.04f), new Vector3(bedW, 0.38f, 0.08f), RoomPalette.Hex("#5A3B24"));
                CreatePropBox(parent, "SinglePillow", new Vector3(bx, 0.34f, cz + bedL * 0.30f), new Vector3(bedW * 0.72f, 0.10f, 0.30f), Color.white);
                float nsX = bx + bedW * 0.5f + 0.24f;
                if (nsX < worldW - 0.24f)
                {
                    CreatePropBox(parent, "SingleNightstand", new Vector3(nsX, 0.20f, cz + bedL * 0.26f), new Vector3(0.30f, 0.28f, 0.30f), RoomPalette.Hex("#8A6242"));
                    CreateEmissiveBox(parent, "SingleLamp", new Vector3(nsX, 0.42f, cz + bedL * 0.26f), new Vector3(0.14f, 0.16f, 0.14f), RoomPalette.Hex("#FFF2B8"), 0.45f);
                }
            }
            else
            {
                // Default starter bed silhouette
                float bedW = Mathf.Min(1.30f, worldW * 0.44f);
                float bedL = Mathf.Min(1.75f, worldH * 0.52f);
                float cz = worldH - bedL * 0.5f - 0.24f;
                CreatePropBox(parent, "BedFrame", new Vector3(cx, 0.15f, cz), new Vector3(bedW, 0.18f, bedL), RoomPalette.Hex("#6B4E37"));
                CreatePropBox(parent, "BedDuvet", new Vector3(cx, 0.28f, cz - 0.08f), new Vector3(bedW - 0.08f, 0.14f, bedL - 0.24f), accent);
                CreatePropBox(parent, "Headboard", new Vector3(cx, 0.40f, cz + bedL * 0.5f - 0.05f), new Vector3(bedW, 0.42f, 0.08f), RoomPalette.Hex("#4E3726"));
                CreatePropBox(parent, "Pillow", new Vector3(cx, 0.34f, cz + bedL * 0.30f), new Vector3(bedW * 0.72f, 0.10f, 0.30f), Color.white);
                if (worldW >= 2.5f * tileSize)
                {
                    float nsX = cx + bedW * 0.5f + 0.26f;
                    if (nsX < worldW - 0.24f)
                    {
                        CreatePropBox(parent, "Nightstand", new Vector3(nsX, 0.21f, cz + bedL * 0.28f), new Vector3(0.30f, 0.30f, 0.30f), RoomPalette.Hex("#7D5B3E"));
                        CreateEmissiveBox(parent, "Lamp", new Vector3(nsX, 0.43f, cz + bedL * 0.28f), new Vector3(0.14f, 0.16f, 0.14f), RoomPalette.Hex("#FFF0B2"), 0.4f);
                    }
                }
            }

            // guest_tv_55: flat-screen 55" Smart TV mounted on the north wall beside/above console
            if (GetCount(counts, "guest_tv_55") > 0)
            {
                float tvX = worldW >= 3f * tileSize ? worldW - 0.72f : worldW * 0.28f;
                float tvZ = worldH - 0.17f;
                CreatePropBox(parent, "TvConsole", new Vector3(tvX, 0.20f, tvZ - 0.06f), new Vector3(0.84f, 0.26f, 0.22f), RoomPalette.Hex("#3E3630"));
                CreatePropBox(parent, "TvBezel", new Vector3(tvX, 0.52f, tvZ), new Vector3(0.78f, 0.44f, 0.05f), RoomPalette.Hex("#1A1D22"));
                CreateEmissiveBox(parent, "TvScreen", new Vector3(tvX, 0.52f, tvZ - 0.03f), new Vector3(0.70f, 0.36f, 0.02f), RoomPalette.Hex("#58B4E3"), 0.35f);
            }

            // guest_minibar: sleek dark fridge cabinet in front-west corner
            if (GetCount(counts, "guest_minibar") > 0)
            {
                float mx = 0.40f;
                float mz = 0.44f;
                CreatePropBox(parent, "MinibarBody", new Vector3(mx, 0.30f, mz), new Vector3(0.42f, 0.48f, 0.38f), RoomPalette.Hex("#2F3640"));
                CreatePropBox(parent, "MinibarDoor", new Vector3(mx, 0.30f, mz - 0.20f), new Vector3(0.36f, 0.40f, 0.04f), RoomPalette.Hex("#4A5568"));
                CreatePropBox(parent, "MinibarTopTray", new Vector3(mx, 0.56f, mz), new Vector3(0.36f, 0.04f, 0.30f), RoomPalette.Hex("#D5D8DC"));
                CreatePropCylinder(parent, "MinibarBottle", new Vector3(mx - 0.08f, 0.65f, mz), new Vector3(0.06f, 0.09f, 0.06f), RoomPalette.Hex("#27AE60"));
                CreatePropCylinder(parent, "MinibarGlass", new Vector3(mx + 0.08f, 0.61f, mz), new Vector3(0.05f, 0.05f, 0.05f), RoomPalette.Hex("#E8F6FF"));
            }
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
                CreatePropBox(parent, "StarterShelf", new Vector3(worldW * 0.5f, 0.42f, worldH - 0.34f), new Vector3(Mathf.Min(1.3f, worldW * 0.65f), 0.72f, 0.36f), RoomPalette.Hex("#707B84"));
                CreatePropBox(parent, "StarterTowels", new Vector3(worldW * 0.35f, 0.84f, worldH - 0.34f), new Vector3(0.42f, 0.16f, 0.28f), Color.white);
                CreatePropBox(parent, "StarterCart", new Vector3(worldW * 0.5f, 0.26f, worldH * 0.36f), new Vector3(0.70f, 0.40f, 0.42f), RoomPalette.Hex("#1ABC9C"));
                CreatePropBox(parent, "StarterBucket", new Vector3(worldW * 0.72f, 0.20f, worldH * 0.36f), new Vector3(0.22f, 0.28f, 0.22f), RoomPalette.Hex("#F1C40F"));
                return;
            }

            // hk_linen_shelf (up to 2 along north wall)
            for (int i = 0; i < shelves; i++)
            {
                float sx = shelves == 1 ? worldW * 0.36f : (i == 0 ? worldW * 0.28f : worldW * 0.68f);
                float sz = worldH - 0.32f;
                CreatePropBox(parent, "LinenRack_" + i, new Vector3(sx, 0.44f, sz), new Vector3(0.82f, 0.76f, 0.34f), RoomPalette.Hex("#6C7A89"));
                CreatePropBox(parent, "TowelRow1_" + i, new Vector3(sx - 0.18f, 0.52f, sz), new Vector3(0.32f, 0.12f, 0.26f), Color.white);
                CreatePropBox(parent, "TowelRow2_" + i, new Vector3(sx + 0.18f, 0.72f, sz), new Vector3(0.32f, 0.12f, 0.26f), RoomPalette.Hex("#D6EAF8"));
            }

            // hk_ironing_station (east side)
            if (hasIron)
            {
                float ix = worldW - 0.50f;
                float iz = worldH * 0.54f;
                CreatePropBox(parent, "IronBoardTop", new Vector3(ix, 0.48f, iz), new Vector3(0.34f, 0.05f, 0.86f), RoomPalette.Hex("#AED6F1"));
                CreatePropBox(parent, "IronBoardLeg", new Vector3(ix, 0.26f, iz), new Vector3(0.18f, 0.42f, 0.48f), RoomPalette.Hex("#BDC3C7"));
                CreatePropBox(parent, "SteamUnit", new Vector3(ix, 0.58f, iz + 0.28f), new Vector3(0.20f, 0.16f, 0.22f), RoomPalette.Hex("#E74C3C"));
            }

            // hk_cart_standard & hk_cart_deluxe along south/center lane
            int cartSlot = 0;
            for (int i = 0; i < stdCarts; i++, cartSlot++)
            {
                float cx = 0.56f + cartSlot * 0.86f;
                float cz = 0.54f;
                CreatePropBox(parent, "StdCartBody_" + i, new Vector3(cx, 0.28f, cz), new Vector3(0.64f, 0.42f, 0.38f), RoomPalette.Hex("#2980B9"));
                CreatePropBox(parent, "StdCartTowels_" + i, new Vector3(cx - 0.10f, 0.54f, cz), new Vector3(0.26f, 0.14f, 0.28f), Color.white);
                CreatePropBox(parent, "StdCartBucket_" + i, new Vector3(cx + 0.20f, 0.54f, cz), new Vector3(0.18f, 0.16f, 0.20f), RoomPalette.Hex("#F1C40F"));
            }

            for (int i = 0; i < dlxCarts; i++, cartSlot++)
            {
                float cx = Mathf.Min(worldW - 0.56f, 0.56f + cartSlot * 0.88f);
                float cz = cartSlot < 2 ? 0.54f : worldH * 0.52f;
                CreatePropBox(parent, "DlxCartBody_" + i, new Vector3(cx, 0.32f, cz), new Vector3(0.72f, 0.50f, 0.42f), RoomPalette.Hex("#1ABC9C"));
                CreatePropBox(parent, "DlxCartTrim_" + i, new Vector3(cx, 0.58f, cz), new Vector3(0.76f, 0.05f, 0.46f), RoomPalette.BrassColor);
                CreatePropBox(parent, "DlxCartBag_" + i, new Vector3(cx - 0.32f, 0.34f, cz), new Vector3(0.16f, 0.36f, 0.34f), RoomPalette.Hex("#2C3E50"));
                CreatePropBox(parent, "DlxCartLinens_" + i, new Vector3(cx + 0.06f, 0.66f, cz), new Vector3(0.40f, 0.14f, 0.30f), Color.white);
            }
        }

        private static void BuildStaffRoomProps(Transform parent, Dictionary<string, int> counts, float worldW, float worldH)
        {
            // Cozy starter break sofa + coffee table centered in lounge area
            float sofaX = worldW * 0.42f;
            float sofaZ = worldH * 0.42f;
            CreatePropBox(parent, "SofaBase", new Vector3(sofaX, 0.20f, sofaZ), new Vector3(Mathf.Min(1.35f, worldW * 0.46f), 0.24f, 0.56f), RoomPalette.Hex("#3F6B56"));
            CreatePropBox(parent, "SofaBack", new Vector3(sofaX, 0.39f, sofaZ - 0.20f), new Vector3(Mathf.Min(1.35f, worldW * 0.46f), 0.32f, 0.15f), RoomPalette.Hex("#315744"));
            CreatePropBox(parent, "CoffeeTable", new Vector3(sofaX, 0.16f, sofaZ + 0.58f), new Vector3(0.84f, 0.18f, 0.42f), RoomPalette.Hex("#8B6240"));

            // staff_locker_basic (up to 2 along west-north wall)
            int lockers = Mathf.Min(2, GetCount(counts, "staff_locker_basic"));
            for (int i = 0; i < lockers; i++)
            {
                float lx = 0.46f + i * 0.64f;
                float lz = worldH - 0.32f;
                CreatePropBox(parent, "Locker_" + i, new Vector3(lx, 0.48f, lz), new Vector3(0.56f, 0.84f, 0.36f), RoomPalette.Hex("#5D6D7E"));
                CreatePropBox(parent, "LockerSeam_" + i, new Vector3(lx, 0.48f, lz - 0.19f), new Vector3(0.03f, 0.72f, 0.02f), RoomPalette.Hex("#2C3E50"));
            }

            // staff_coffee_machine (counter + espresso unit)
            if (GetCount(counts, "staff_coffee_machine") > 0)
            {
                float cx = worldW * 0.60f;
                float cz = worldH - 0.34f;
                CreatePropBox(parent, "CoffeeCounter", new Vector3(cx, 0.28f, cz), new Vector3(0.68f, 0.44f, 0.42f), RoomPalette.Hex("#D5CCB8"));
                CreatePropBox(parent, "EspressoBody", new Vector3(cx, 0.62f, cz), new Vector3(0.42f, 0.30f, 0.30f), RoomPalette.Hex("#C0392B"));
                CreatePropBox(parent, "EspressoChrome", new Vector3(cx, 0.58f, cz - 0.16f), new Vector3(0.30f, 0.18f, 0.04f), RoomPalette.Hex("#BDC3C7"));
                CreatePropCylinder(parent, "CoffeeCup", new Vector3(cx + 0.22f, 0.55f, cz - 0.08f), new Vector3(0.08f, 0.06f, 0.08f), Color.white);
            }

            // staff_vending_snacks (tall vending machine with lit display front)
            if (GetCount(counts, "staff_vending_snacks") > 0)
            {
                float vx = worldW - 0.42f;
                float vz = worldH - 0.38f;
                CreatePropBox(parent, "VendingBody", new Vector3(vx, 0.52f, vz), new Vector3(0.56f, 0.92f, 0.48f), RoomPalette.Hex("#2E86C1"));
                CreateEmissiveBox(parent, "VendingGlass", new Vector3(vx, 0.58f, vz - 0.25f), new Vector3(0.42f, 0.58f, 0.03f), RoomPalette.Hex("#EAF2F8"), 0.28f);
                CreatePropBox(parent, "VendingSlot", new Vector3(vx, 0.20f, vz - 0.25f), new Vector3(0.38f, 0.12f, 0.04f), RoomPalette.Hex("#1B2631"));
            }

            // staff_tool_cabinet (bright red rolling workshop cabinet)
            if (GetCount(counts, "staff_tool_cabinet") > 0)
            {
                float tx = worldW - 0.42f;
                float tz = 0.52f;
                CreatePropBox(parent, "ToolCabinet", new Vector3(tx, 0.38f, tz), new Vector3(0.58f, 0.64f, 0.40f), RoomPalette.Hex("#C0392B"));
                CreatePropBox(parent, "ToolTop", new Vector3(tx, 0.72f, tz), new Vector3(0.62f, 0.05f, 0.44f), RoomPalette.Hex("#2C3E50"));
                for (int d = 0; d < 3; d++)
                {
                    CreatePropBox(parent, "ToolDrawer_" + d, new Vector3(tx, 0.22f + d * 0.17f, tz - 0.21f), new Vector3(0.46f, 0.04f, 0.03f), RoomPalette.Hex("#BDC3C7"));
                }
            }
        }

        private static void BuildRestaurantProps(Transform parent, float worldW, float worldH)
        {
            int cols = Mathf.Max(1, Mathf.FloorToInt(worldW / 2.2f));
            int rows = Mathf.Max(1, Mathf.FloorToInt(worldH / 2.2f));
            Color tableColor = RoomPalette.Hex("#8E5A3C");
            Color clothColor = RoomPalette.Hex("#FAF3E0");
            Color chairColor = RoomPalette.Hex("#4A3B31");

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    float x = (c + 0.5f) * (worldW / cols);
                    float z = (r + 0.5f) * (worldH / rows);
                    CreatePropBox(parent, "Table_" + r + "_" + c, new Vector3(x, 0.28f, z), new Vector3(0.84f, 0.42f, 0.84f), tableColor);
                    CreatePropBox(parent, "Cloth_" + r + "_" + c, new Vector3(x, 0.50f, z), new Vector3(0.68f, 0.03f, 0.68f), clothColor);
                    CreatePropBox(parent, "ChairL_" + r + "_" + c, new Vector3(x - 0.60f, 0.20f, z), new Vector3(0.28f, 0.28f, 0.28f), chairColor);
                    CreatePropBox(parent, "ChairR_" + r + "_" + c, new Vector3(x + 0.60f, 0.20f, z), new Vector3(0.28f, 0.28f, 0.28f), chairColor);
                }
            }
        }

        private GameObject BuildDirtyDustOverlay(PlacedRoomDto room, float floorThickness, float worldW, float worldH)
        {
            var root = new GameObject("DirtyDust");
            root.transform.SetParent(_structureRoot.transform, false);
            Material dustMat = RoomPalette.GetTransparent(new Color(0.46f, 0.44f, 0.42f, 0.62f));
            int seed = Mathf.Abs(room.Id.GetHashCode());

            for (int i = 0; i < 6; i++)
            {
                float rx = (((seed + i * 73) % 100) / 100f) * Mathf.Max(0.4f, worldW - 0.7f) + 0.35f;
                float rz = (((seed + i * 131) % 100) / 100f) * Mathf.Max(0.4f, worldH - 0.7f) + 0.35f;
                float sz = 0.22f + ((seed + i * 17) % 18) * 0.014f;

                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "DustPatch_" + i;
                q.transform.SetParent(root.transform, false);
                q.transform.localPosition = new Vector3(rx, floorThickness + 0.014f + i * 0.0005f, rz);
                q.transform.localRotation = Quaternion.Euler(90f, (seed + i * 47) % 360, 0f);
                q.transform.localScale = new Vector3(sz * 1.4f, sz, 1f);
                q.GetComponent<Renderer>().sharedMaterial = dustMat;
                q.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                Destroy(q.GetComponent<Collider>());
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
                Destroy(sp.GetComponent<Collider>());
                sparkTransforms[i] = sp.transform;
            }

            return root;
        }

        private void BuildLabel(PlacedRoomDto room, float worldW, float worldH)
        {
            var labelGo = new GameObject("RoomLabel");
            labelGo.transform.SetParent(_structureRoot.transform, false);
            labelGo.transform.localPosition = new Vector3(worldW * 0.5f, 0.12f, 0.42f);
            labelGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            _labelMesh = labelGo.AddComponent<TextMesh>();
            _labelMesh.text = room.Label;
            _labelMesh.font = RoomPalette.GetBuiltinFont();
            _labelMesh.fontSize = 32;
            _labelMesh.characterSize = 0.08f;
            _labelMesh.alignment = TextAlignment.Center;
            _labelMesh.anchor = TextAnchor.MiddleCenter;
            _labelMesh.color = new Color(0.18f, 0.15f, 0.12f, 0.90f);
        }

        private GameObject BuildSelectionFrame(float worldW, float worldH)
        {
            var root = new GameObject("SelectionFrame");
            root.transform.SetParent(_structureRoot.transform, false);
            Material selMat = RoomPalette.GetEmissiveOpaque(RoomPalette.SelectionColor, RoomPalette.SelectionColor, 0.45f);
            float t = 0.11f;
            float y = 0.84f;

            CreateBox(root.transform, "SelS", new Vector3(worldW * 0.5f, y, 0f), new Vector3(worldW + t, 0.07f, t), selMat);
            CreateBox(root.transform, "SelN", new Vector3(worldW * 0.5f, y, worldH), new Vector3(worldW + t, 0.07f, t), selMat);
            CreateBox(root.transform, "SelW", new Vector3(0f, y, worldH * 0.5f), new Vector3(t, 0.07f, worldH + t), selMat);
            CreateBox(root.transform, "SelE", new Vector3(worldW, y, worldH * 0.5f), new Vector3(t, 0.07f, worldH + t), selMat);
            return root;
        }

        private static void CreateWallSegmentWithCap(
            Transform parent,
            Vector3 bodyPos, Vector3 bodyScale,
            Vector3 capPos, Vector3 capScale,
            Material wallMat, Material capMat)
        {
            CreateBox(parent, "Wall", bodyPos, bodyScale, wallMat);
            CreateBox(parent, "WallCap", capPos, capScale, capMat);
        }

        private static void CreateBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(go.GetComponent<Collider>());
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
            Destroy(go.GetComponent<Collider>());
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

        private static string BuildGeometrySignature(PlacedRoomDto room, float tileSize)
        {
            var sb = new StringBuilder(128);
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
            if (room.InstalledFurnitureKeys != null && room.InstalledFurnitureKeys.Count > 0)
            {
                var sorted = new List<string>(room.InstalledFurnitureKeys);
                sorted.Sort(System.StringComparer.Ordinal);
                for (int i = 0; i < sorted.Count; i++)
                {
                    sb.Append(sorted[i]).Append(',');
                }
            }

            return sb.ToString();
        }
    }
}

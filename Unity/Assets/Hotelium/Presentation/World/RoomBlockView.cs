using System.Text;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Pooled low-poly visual representation of a single <see cref="PlacedRoomDto"/>.
    /// Renders a floor slab, cutaway half-height walls with carved doorways, primitive furniture props,
    /// room label, overlay tint plate, selection highlight, and warning beacon.
    /// </summary>
    public sealed class RoomBlockView : MonoBehaviour
    {
        private const float WallHeight = 0.72f;
        private const float WallThickness = 0.08f;

        private GameObject _structureRoot;
        private GameObject _overlayPlate;
        private Renderer _overlayRenderer;
        private GameObject _selectionRoot;
        private GameObject _warningBeacon;
        private Renderer _floorRenderer;
        private TextMesh _labelMesh;

        private string _geometrySignature = string.Empty;
        private bool _hasWarning;
        private float _tileSize = 1f;

        public PlacedRoomId PlacedRoomId { get; private set; }
        public PlacedRoomDto CurrentData { get; private set; }

        public void Bind(PlacedRoomDto room, float tileSize, bool isSelected, Color? overlayColor)
        {
            PlacedRoomId = room.Id;
            CurrentData = room;
            _tileSize = tileSize;
            _hasWarning = room.HasWarning;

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
                _floorRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.GetRoomFloorColor(room.Category));
            }

            if (_labelMesh != null)
            {
                _labelMesh.text = room.Category == RoomCategory.Corridor ? string.Empty : room.Label;
            }

            SetSelected(isSelected);
            ApplyOverlay(overlayColor);

            if (_warningBeacon != null)
            {
                _warningBeacon.SetActive(_hasWarning);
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
            if (_hasWarning && _warningBeacon != null && _warningBeacon.activeSelf)
            {
                float bob = Mathf.Sin(Time.time * 4.5f) * 0.08f;
                Vector3 pos = _warningBeacon.transform.localPosition;
                pos.y = 1.05f + bob;
                _warningBeacon.transform.localPosition = pos;
            }
        }

        private void RebuildStructure(PlacedRoomDto room, float tileSize, float worldW, float worldH)
        {
            if (_structureRoot != null)
            {
                Destroy(_structureRoot);
            }

            _structureRoot = new GameObject("Structure");
            _structureRoot.transform.SetParent(transform, false);

            bool isCorridor = room.Category == RoomCategory.Corridor;
            float floorThickness = isCorridor ? 0.04f : 0.06f;

            // Floor slab (keeps BoxCollider for BuildToolController room picking if needed).
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "FloorSlab";
            floor.transform.SetParent(_structureRoot.transform, false);
            floor.transform.localPosition = new Vector3(worldW * 0.5f, floorThickness * 0.5f, worldH * 0.5f);
            floor.transform.localScale = new Vector3(worldW - 0.01f, floorThickness, worldH - 0.01f);
            _floorRenderer = floor.GetComponent<Renderer>();
            _floorRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.GetRoomFloorColor(room.Category));
            _floorRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Cutaway half-height walls (omitted on Corridors so hallways stay open).
            if (!isCorridor)
            {
                BuildCutawayWalls(room, tileSize);
                BuildFurnitureProps(room, tileSize, worldW, worldH);
                BuildLabel(room, worldW, worldH);
            }

            // Overlay tint plate sitting just above the floor.
            _overlayPlate = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _overlayPlate.name = "OverlayPlate";
            _overlayPlate.transform.SetParent(_structureRoot.transform, false);
            _overlayPlate.transform.localPosition = new Vector3(worldW * 0.5f, floorThickness + 0.018f, worldH * 0.5f);
            _overlayPlate.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _overlayPlate.transform.localScale = new Vector3(worldW - 0.06f, worldH - 0.06f, 1f);
            _overlayRenderer = _overlayPlate.GetComponent<Renderer>();
            _overlayRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(_overlayPlate.GetComponent<Collider>());
            _overlayPlate.SetActive(false);

            // Selection highlight border frame.
            _selectionRoot = BuildSelectionFrame(worldW, worldH);
            _selectionRoot.SetActive(false);

            // Warning beacon (red diamond-like rotated cube hovering gently).
            _warningBeacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _warningBeacon.name = "WarningBeacon";
            _warningBeacon.transform.SetParent(_structureRoot.transform, false);
            _warningBeacon.transform.localPosition = new Vector3(worldW - 0.35f, 1.05f, worldH - 0.35f);
            _warningBeacon.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            _warningBeacon.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
            _warningBeacon.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.WarningColor);
            Destroy(_warningBeacon.GetComponent<Collider>());
            _warningBeacon.SetActive(false);
        }

        private void BuildCutawayWalls(PlacedRoomDto room, float tileSize)
        {
            var wallsRoot = new GameObject("Walls");
            wallsRoot.transform.SetParent(_structureRoot.transform, false);
            Material wallMat = RoomPalette.GetOpaque(RoomPalette.WallColor);
            float y = 0.06f + WallHeight * 0.5f;

            // South edge (local y = 0, outward dy = -1)
            for (int lx = 0; lx < room.Width; lx++)
            {
                if (HasDoorOnEdge(room, room.X + lx, room.Y, 0, -1)) continue;
                CreateWallSegment(wallsRoot.transform, new Vector3((lx + 0.5f) * tileSize, y, WallThickness * 0.5f), new Vector3(tileSize, WallHeight, WallThickness), wallMat);
            }

            // North edge (local y = Height - 1, outward dy = +1)
            for (int lx = 0; lx < room.Width; lx++)
            {
                if (HasDoorOnEdge(room, room.X + lx, room.Y + room.Height - 1, 0, 1)) continue;
                CreateWallSegment(wallsRoot.transform, new Vector3((lx + 0.5f) * tileSize, y, room.Height * tileSize - WallThickness * 0.5f), new Vector3(tileSize, WallHeight, WallThickness), wallMat);
            }

            // West edge (local x = 0, outward dx = -1)
            for (int ly = 0; ly < room.Height; ly++)
            {
                if (HasDoorOnEdge(room, room.X, room.Y + ly, -1, 0)) continue;
                CreateWallSegment(wallsRoot.transform, new Vector3(WallThickness * 0.5f, y, (ly + 0.5f) * tileSize), new Vector3(WallThickness, WallHeight, tileSize), wallMat);
            }

            // East edge (local x = Width - 1, outward dx = +1)
            for (int ly = 0; ly < room.Height; ly++)
            {
                if (HasDoorOnEdge(room, room.X + room.Width - 1, room.Y + ly, 1, 0)) continue;
                CreateWallSegment(wallsRoot.transform, new Vector3(room.Width * tileSize - WallThickness * 0.5f, y, (ly + 0.5f) * tileSize), new Vector3(WallThickness, WallHeight, tileSize), wallMat);
            }
        }

        private void BuildFurnitureProps(PlacedRoomDto room, float tileSize, float worldW, float worldH)
        {
            var propsRoot = new GameObject("Props");
            propsRoot.transform.SetParent(_structureRoot.transform, false);

            switch (room.Category)
            {
                case RoomCategory.GuestRoom:
                    BuildGuestRoomProps(propsRoot.transform, room.RoomTypeCode, tileSize, worldW, worldH);
                    break;
                case RoomCategory.Reception:
                    BuildReceptionProps(propsRoot.transform, worldW, worldH);
                    break;
                case RoomCategory.HousekeepingRoom:
                    BuildHousekeepingProps(propsRoot.transform, worldW, worldH);
                    break;
                case RoomCategory.StaffRoom:
                    BuildStaffRoomProps(propsRoot.transform, worldW, worldH);
                    break;
                case RoomCategory.Restaurant:
                    BuildRestaurantProps(propsRoot.transform, worldW, worldH);
                    break;
            }
        }

        private static void BuildGuestRoomProps(Transform parent, string typeCode, float tileSize, float worldW, float worldH)
        {
            Color blanketColor = RoomPalette.GetGuestRoomAccent(typeCode);
            float bedW = Mathf.Min(1.35f, worldW * 0.45f);
            float bedL = Mathf.Min(1.85f, worldH * 0.56f);
            float cx = worldW * 0.5f;
            float cz = worldH - bedL * 0.5f - 0.25f;

            // Bed frame
            CreatePropBox(parent, "BedFrame", new Vector3(cx, 0.16f, cz), new Vector3(bedW, 0.20f, bedL), new Color(0.45f, 0.34f, 0.24f, 1f));
            // Mattress / duvet
            CreatePropBox(parent, "BedDuvet", new Vector3(cx, 0.30f, cz - 0.08f), new Vector3(bedW - 0.08f, 0.14f, bedL - 0.24f), blanketColor);
            // Headboard
            CreatePropBox(parent, "Headboard", new Vector3(cx, 0.42f, cz + bedL * 0.5f - 0.05f), new Vector3(bedW, 0.44f, 0.09f), new Color(0.36f, 0.26f, 0.18f, 1f));
            // Pillows
            CreatePropBox(parent, "Pillow", new Vector3(cx, 0.34f, cz + bedL * 0.30f), new Vector3(bedW * 0.72f, 0.10f, 0.32f), new Color(0.96f, 0.96f, 0.94f, 1f));

            // Nightstand
            if (worldW >= 2.5f * tileSize)
            {
                float nsX = cx + bedW * 0.5f + 0.28f;
                CreatePropBox(parent, "Nightstand", new Vector3(nsX, 0.22f, cz + bedL * 0.28f), new Vector3(0.34f, 0.32f, 0.34f), new Color(0.50f, 0.38f, 0.26f, 1f));
                CreatePropBox(parent, "Lamp", new Vector3(nsX, 0.46f, cz + bedL * 0.28f), new Vector3(0.16f, 0.18f, 0.16f), new Color(0.98f, 0.90f, 0.58f, 1f));
            }
        }

        private static void BuildReceptionProps(Transform parent, float worldW, float worldH)
        {
            float cx = worldW * 0.5f;
            float cz = worldH * 0.55f;

            // Main desk + L return
            CreatePropBox(parent, "FrontDesk", new Vector3(cx, 0.32f, cz), new Vector3(Mathf.Min(1.9f, worldW * 0.65f), 0.52f, 0.56f), new Color(0.46f, 0.30f, 0.18f, 1f));
            CreatePropBox(parent, "DeskCounterTop", new Vector3(cx, 0.60f, cz), new Vector3(Mathf.Min(1.96f, worldW * 0.67f), 0.06f, 0.64f), new Color(0.88f, 0.85f, 0.78f, 1f));
            CreatePropBox(parent, "Monitor", new Vector3(cx - 0.35f, 0.76f, cz + 0.05f), new Vector3(0.36f, 0.26f, 0.06f), new Color(0.18f, 0.22f, 0.26f, 1f));
            CreatePropBox(parent, "Bell", new Vector3(cx + 0.48f, 0.66f, cz - 0.10f), new Vector3(0.14f, 0.08f, 0.14f), new Color(0.92f, 0.76f, 0.24f, 1f));
        }

        private static void BuildHousekeepingProps(Transform parent, float worldW, float worldH)
        {
            // Linen shelving rack against far wall
            CreatePropBox(parent, "LinenShelf", new Vector3(worldW * 0.5f, 0.45f, worldH - 0.36f), new Vector3(Mathf.Min(1.4f, worldW * 0.7f), 0.78f, 0.40f), new Color(0.48f, 0.52f, 0.56f, 1f));
            CreatePropBox(parent, "TowelStack", new Vector3(worldW * 0.35f, 0.90f, worldH - 0.36f), new Vector3(0.45f, 0.18f, 0.30f), new Color(0.95f, 0.96f, 0.98f, 1f));
            // Cleaning cart
            CreatePropBox(parent, "CleaningCart", new Vector3(worldW * 0.5f, 0.28f, worldH * 0.35f), new Vector3(0.75f, 0.42f, 0.46f), new Color(0.22f, 0.58f, 0.66f, 1f));
            CreatePropBox(parent, "MopBucket", new Vector3(worldW * 0.72f, 0.22f, worldH * 0.35f), new Vector3(0.24f, 0.30f, 0.24f), new Color(0.95f, 0.80f, 0.22f, 1f));
        }

        private static void BuildStaffRoomProps(Transform parent, float worldW, float worldH)
        {
            float cx = worldW * 0.5f;
            float cz = worldH * 0.60f;

            // Sofa
            CreatePropBox(parent, "SofaBase", new Vector3(cx, 0.22f, cz), new Vector3(Mathf.Min(1.6f, worldW * 0.58f), 0.28f, 0.68f), new Color(0.28f, 0.48f, 0.36f, 1f));
            CreatePropBox(parent, "SofaBack", new Vector3(cx, 0.44f, cz + 0.24f), new Vector3(Mathf.Min(1.6f, worldW * 0.58f), 0.36f, 0.18f), new Color(0.24f, 0.42f, 0.32f, 1f));
            // Coffee table
            CreatePropBox(parent, "CoffeeTable", new Vector3(cx, 0.18f, cz - 0.72f), new Vector3(0.95f, 0.22f, 0.48f), new Color(0.58f, 0.42f, 0.26f, 1f));
            // Fridge / vending block
            CreatePropBox(parent, "Fridge", new Vector3(worldW - 0.45f, 0.52f, worldH - 0.45f), new Vector3(0.48f, 0.92f, 0.48f), new Color(0.84f, 0.88f, 0.90f, 1f));
        }

        private static void BuildRestaurantProps(Transform parent, float worldW, float worldH)
        {
            int cols = Mathf.Max(1, Mathf.FloorToInt(worldW / 2.2f));
            int rows = Mathf.Max(1, Mathf.FloorToInt(worldH / 2.2f));
            Color tableColor = new Color(0.62f, 0.40f, 0.26f, 1f);
            Color chairColor = new Color(0.36f, 0.28f, 0.22f, 1f);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    float x = (c + 0.5f) * (worldW / cols);
                    float z = (r + 0.5f) * (worldH / rows);
                    CreatePropBox(parent, "Table_" + r + "_" + c, new Vector3(x, 0.30f, z), new Vector3(0.85f, 0.46f, 0.85f), tableColor);
                    CreatePropBox(parent, "ChairL_" + r + "_" + c, new Vector3(x - 0.62f, 0.20f, z), new Vector3(0.28f, 0.28f, 0.28f), chairColor);
                    CreatePropBox(parent, "ChairR_" + r + "_" + c, new Vector3(x + 0.62f, 0.20f, z), new Vector3(0.28f, 0.28f, 0.28f), chairColor);
                }
            }
        }

        private void BuildLabel(PlacedRoomDto room, float worldW, float worldH)
        {
            var labelGo = new GameObject("RoomLabel");
            labelGo.transform.SetParent(_structureRoot.transform, false);
            labelGo.transform.localPosition = new Vector3(worldW * 0.5f, 0.12f, 0.45f);
            labelGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            _labelMesh = labelGo.AddComponent<TextMesh>();
            _labelMesh.text = room.Label;
            _labelMesh.font = RoomPalette.GetBuiltinFont();
            _labelMesh.fontSize = 32;
            _labelMesh.characterSize = 0.08f;
            _labelMesh.alignment = TextAlignment.Center;
            _labelMesh.anchor = TextAnchor.MiddleCenter;
            _labelMesh.color = new Color(0.16f, 0.19f, 0.22f, 0.90f);
        }

        private GameObject BuildSelectionFrame(float worldW, float worldH)
        {
            var root = new GameObject("SelectionFrame");
            root.transform.SetParent(_structureRoot.transform, false);
            Material selMat = RoomPalette.GetOpaque(RoomPalette.SelectionColor);
            float t = 0.10f;
            float y = 0.76f;

            CreateWallSegment(root.transform, new Vector3(worldW * 0.5f, y, 0f), new Vector3(worldW + t, 0.08f, t), selMat);
            CreateWallSegment(root.transform, new Vector3(worldW * 0.5f, y, worldH), new Vector3(worldW + t, 0.08f, t), selMat);
            CreateWallSegment(root.transform, new Vector3(0f, y, worldH * 0.5f), new Vector3(t, 0.08f, worldH + t), selMat);
            CreateWallSegment(root.transform, new Vector3(worldW, y, worldH * 0.5f), new Vector3(t, 0.08f, worldH + t), selMat);
            return root;
        }

        private static void CreateWallSegment(Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall";
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = localPos;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(wall.GetComponent<Collider>());
        }

        private static void CreatePropBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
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
            var sb = new StringBuilder(64);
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

            return sb.ToString();
        }
    }
}

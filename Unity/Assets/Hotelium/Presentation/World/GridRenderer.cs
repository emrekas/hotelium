using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Procedural low-poly floor grid plane with alternating warm courtyard tiles,
    /// subtle border trim, and hotel entrance threshold marker harmonized with the exterior environment.
    /// </summary>
    public sealed class GridRenderer : MonoBehaviour
    {
        private GameObject _gridRoot;
        private Texture2D _checkerTexture;
        private Material _checkerMaterial;
        private int _builtWidth = -1;
        private int _builtHeight = -1;
        private int _builtEntranceX = -1;
        private int _builtEntranceY = -1;
        private float _builtTileSize = -1f;

        public void RenderGrid(int width, int height, int entranceX, int entranceY, float tileSize)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            if (_builtWidth == width &&
                _builtHeight == height &&
                _builtEntranceX == entranceX &&
                _builtEntranceY == entranceY &&
                Mathf.Approximately(_builtTileSize, tileSize) &&
                _gridRoot != null)
            {
                return;
            }

            _builtWidth = width;
            _builtHeight = height;
            _builtEntranceX = entranceX;
            _builtEntranceY = entranceY;
            _builtTileSize = tileSize;

            ClearGridObjects();

            _gridRoot = new GameObject("HotelGrid");
            _gridRoot.transform.SetParent(transform, false);

            float worldW = width * tileSize;
            float worldH = height * tileSize;

            BuildFloorSlab(worldW, worldH, width, height);
            BuildBorderFrame(worldW, worldH, tileSize);
            BuildEntranceMarker(entranceX, entranceY, width, height, tileSize);
        }

        private void BuildFloorSlab(float worldW, float worldH, int width, int height)
        {
            EnsureCheckerMaterial(width, height);

            var floorGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            floorGo.name = "FloorTiles";
            floorGo.transform.SetParent(_gridRoot.transform, false);
            floorGo.transform.localPosition = new Vector3(worldW * 0.5f, 0f, worldH * 0.5f);
            floorGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            floorGo.transform.localScale = new Vector3(worldW, worldH, 1f);

            var renderer = floorGo.GetComponent<Renderer>();
            renderer.sharedMaterial = _checkerMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = true;

            var collider = floorGo.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            // Low architectural foundation slab grounding the building into the lawn.
            var plinth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plinth.name = "FoundationPlinth";
            plinth.transform.SetParent(_gridRoot.transform, false);
            plinth.transform.localPosition = new Vector3(worldW * 0.5f, -0.055f, worldH * 0.5f);
            plinth.transform.localScale = new Vector3(worldW + 0.36f, 0.095f, worldH + 0.36f);
            plinth.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.GridBorderColor);
            Destroy(plinth.GetComponent<Collider>());
        }

        private void BuildBorderFrame(float worldW, float worldH, float tileSize)
        {
            float thickness = Mathf.Max(0.12f, tileSize * 0.12f);
            float height = 0.10f;
            float y = 0.025f;
            Material mat = RoomPalette.GetOpaque(RoomPalette.GridBorderColor);

            CreateBar("Border_South", new Vector3(worldW * 0.5f, y, -thickness * 0.5f), new Vector3(worldW + thickness * 2f, height, thickness), mat);
            CreateBar("Border_North", new Vector3(worldW * 0.5f, y, worldH + thickness * 0.5f), new Vector3(worldW + thickness * 2f, height, thickness), mat);
            CreateBar("Border_West", new Vector3(-thickness * 0.5f, y, worldH * 0.5f), new Vector3(thickness, height, worldH), mat);
            CreateBar("Border_East", new Vector3(worldW + thickness * 0.5f, y, worldH * 0.5f), new Vector3(thickness, height, worldH), mat);
        }

        private void BuildEntranceMarker(int ex, int ey, int width, int height, float tileSize)
        {
            var markerRoot = new GameObject("EntranceMarker");
            markerRoot.transform.SetParent(_gridRoot.transform, false);

            Vector3 tileCenter = new Vector3((ex + 0.5f) * tileSize, 0.025f, (ey + 0.5f) * tileSize);

            Vector3 outward = Vector3.back;
            if (ey == 0) outward = Vector3.back;
            else if (ey == height - 1) outward = Vector3.forward;
            else if (ex == 0) outward = Vector3.left;
            else if (ex == width - 1) outward = Vector3.right;

            // Crisp golden-bordered welcome mat right on entrance threshold
            var tileStrip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tileStrip.name = "EntranceThreshold";
            tileStrip.transform.SetParent(markerRoot.transform, false);
            tileStrip.transform.localPosition = tileCenter + outward * (tileSize * 0.42f);
            tileStrip.transform.localScale = outward.z != 0f
                ? new Vector3(tileSize * 0.92f, 0.055f, tileSize * 0.24f)
                : new Vector3(tileSize * 0.24f, 0.055f, tileSize * 0.92f);
            tileStrip.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.EntranceColor);
            Destroy(tileStrip.GetComponent<Collider>());

            // Clean world-space "HOTEL" sign resting neatly above the walkway edge.
            var labelGo = new GameObject("EntranceLabel");
            labelGo.transform.SetParent(markerRoot.transform, false);
            labelGo.transform.localPosition = tileCenter + outward * (tileSize * 1.98f) + new Vector3(0f, 0.05f, 0f);
            labelGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var textMesh = labelGo.AddComponent<TextMesh>();
            textMesh.text = "ENTRANCE";
            textMesh.font = RoomPalette.GetBuiltinFont();
            textMesh.fontSize = 36;
            textMesh.characterSize = 0.062f;
            textMesh.fontStyle = FontStyle.Bold;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.color = RoomPalette.Hex("#3A3532");
        }

        private void CreateBar(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = name;
            bar.transform.SetParent(_gridRoot.transform, false);
            bar.transform.localPosition = pos;
            bar.transform.localScale = scale;
            bar.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(bar.GetComponent<Collider>());
        }

        private void EnsureCheckerMaterial(int width, int height)
        {
            if (_checkerTexture == null)
            {
                _checkerTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Repeat,
                    name = "Hotelium_GridChecker"
                };
                _checkerTexture.SetPixel(0, 0, RoomPalette.GridTileLight);
                _checkerTexture.SetPixel(1, 0, RoomPalette.GridTileDark);
                _checkerTexture.SetPixel(0, 1, RoomPalette.GridTileDark);
                _checkerTexture.SetPixel(1, 1, RoomPalette.GridTileLight);
                _checkerTexture.Apply(false, true);
            }

            if (_checkerMaterial == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null)
                {
                    shader = Shader.Find("Legacy Shaders/Diffuse");
                }

                _checkerMaterial = new Material(shader)
                {
                    mainTexture = _checkerTexture,
                    name = "Hotelium_GridMat"
                };
                if (_checkerMaterial.HasProperty("_Glossiness"))
                {
                    _checkerMaterial.SetFloat("_Glossiness", 0.08f);
                }
            }

            _checkerMaterial.mainTextureScale = new Vector2(width * 0.5f, height * 0.5f);
        }

        private void ClearGridObjects()
        {
            if (_gridRoot != null)
            {
                Destroy(_gridRoot);
                _gridRoot = null;
            }
        }

        private void OnDestroy()
        {
            if (_checkerMaterial != null)
            {
                Destroy(_checkerMaterial);
            }

            if (_checkerTexture != null)
            {
                Destroy(_checkerTexture);
            }
        }
    }
}

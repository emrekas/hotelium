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
        private GameObject _foundationPlinthGo;
        private GameObject _entranceMarkerGo;
        private Renderer _floorSlabRenderer;
        private Texture2D _checkerTexture;
        private Material _checkerMaterial;
        private Texture2D _upperGridTexture;
        private Material _upperGridMaterial;
        private float _currentElevation;
        private bool _isUpperFloor;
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
                ApplyFloorElevation();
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
            ApplyFloorElevation();
        }

        public void SetFloorElevation(float yOffset, bool isUpperFloor)
        {
            _currentElevation = yOffset;
            _isUpperFloor = isUpperFloor;
            ApplyFloorElevation();
        }

        private void ApplyFloorElevation()
        {
            if (_gridRoot == null)
            {
                return;
            }

            _gridRoot.transform.localPosition = new Vector3(0f, _currentElevation, 0f);
            if (_foundationPlinthGo != null)
            {
                _foundationPlinthGo.SetActive(!_isUpperFloor);
            }

            if (_entranceMarkerGo != null)
            {
                _entranceMarkerGo.SetActive(!_isUpperFloor);
            }

            if (_floorSlabRenderer != null)
            {
                if (_isUpperFloor)
                {
                    EnsureUpperGridMaterial(_builtWidth, _builtHeight);
                    _floorSlabRenderer.sharedMaterial = _upperGridMaterial != null ? _upperGridMaterial : _checkerMaterial;
                    _floorSlabRenderer.receiveShadows = false;
                }
                else
                {
                    _floorSlabRenderer.sharedMaterial = _checkerMaterial;
                    _floorSlabRenderer.receiveShadows = true;
                }
            }
        }

        private void EnsureUpperGridMaterial(int width, int height)
        {
            if (_upperGridTexture == null)
            {
                const int size = 64;
                _upperGridTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Repeat,
                    name = "Hotelium_UpperFloorGrid"
                };

                Color fill = new Color(0.84f, 0.90f, 0.96f, 0.14f);
                Color line = new Color(0.72f, 0.86f, 0.98f, 0.58f);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        bool isBorder = x < 2 || y < 2;
                        _upperGridTexture.SetPixel(x, y, isBorder ? line : fill);
                    }
                }

                _upperGridTexture.Apply(false, true);
            }

            if (_upperGridMaterial == null)
            {
                _upperGridMaterial = RoomPalette.CreateUnlitTransparentMaterial("Hotelium_UpperGridMat");
                RoomPalette.ApplyBaseColor(_upperGridMaterial, Color.white);
            }

            int tileW = Mathf.Max(1, width);
            int tileH = Mathf.Max(1, height);
            RoomPalette.ApplyMainTexture(_upperGridMaterial, _upperGridTexture, new Vector2(tileW, tileH));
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
            _floorSlabRenderer = renderer;

            var collider = floorGo.GetComponent<Collider>();
            if (collider != null)
            {
                RoomPalette.SafeDestroy(collider);
            }

            // Low architectural foundation slab grounding the building into the lawn (top = -0.012, strictly below -0.010).
            var plinth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plinth.name = "FoundationPlinth";
            plinth.transform.SetParent(_gridRoot.transform, false);
            plinth.transform.localPosition = new Vector3(worldW * 0.5f, -0.062f, worldH * 0.5f);
            plinth.transform.localScale = new Vector3(worldW + 0.36f, 0.100f, worldH + 0.36f);
            plinth.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.GridBorderColor);
            RoomPalette.SafeDestroy(plinth.GetComponent<Collider>());
            _foundationPlinthGo = plinth;
        }

        private void BuildBorderFrame(float worldW, float worldH, float tileSize)
        {
            float thickness = Mathf.Max(0.18f, tileSize * 0.18f);
            float height = 0.12f;
            float y = 0.050f;
            Material curbMat = RoomPalette.GetOpaque(RoomPalette.GridBorderColor);
            Material capMat = RoomPalette.GetOpaque(RoomPalette.Hex("#B8B0A2"));

            CreateBar("Border_South", new Vector3(worldW * 0.5f, y, -thickness * 0.5f), new Vector3(worldW + thickness * 2f, height, thickness), curbMat);
            CreateBar("Border_North", new Vector3(worldW * 0.5f, y, worldH + thickness * 0.5f), new Vector3(worldW + thickness * 2f, height, thickness), curbMat);
            CreateBar("Border_West", new Vector3(-thickness * 0.5f, y, worldH * 0.5f), new Vector3(thickness, height, worldH), curbMat);
            CreateBar("Border_East", new Vector3(worldW + thickness * 0.5f, y, worldH * 0.5f), new Vector3(thickness, height, worldH), curbMat);

            // Soft stone perimeter coping cap + corner capstones framing the buildable hotel plot (strictly stacked, zero coplanar sides).
            float capY = y + height * 0.5f + 0.0175f;
            CreateBar("Cap_North", new Vector3(worldW * 0.5f, capY, worldH + thickness * 0.5f), new Vector3(worldW + thickness * 2.15f, 0.035f, thickness + 0.06f), capMat);
            CreateBar("Cap_West", new Vector3(-thickness * 0.5f, capY, worldH * 0.5f), new Vector3(thickness + 0.06f, 0.035f, worldH - 0.02f), capMat);
            CreateBar("Cap_East", new Vector3(worldW + thickness * 0.5f, capY, worldH * 0.5f), new Vector3(thickness + 0.06f, 0.035f, worldH - 0.02f), capMat);

            float[] cx = { -thickness * 0.5f, worldW + thickness * 0.5f };
            float[] cz = { -thickness * 0.5f, worldH + thickness * 0.5f };
            for (int ix = 0; ix < cx.Length; ix++)
            {
                for (int iz = 0; iz < cz.Length; iz++)
                {
                    CreateBar("CornerCap", new Vector3(cx[ix], y + height * 0.5f + 0.03f, cz[iz]), new Vector3(thickness + 0.14f, 0.06f, thickness + 0.14f), capMat);
                }
            }
        }

        private void BuildEntranceMarker(int ex, int ey, int width, int height, float tileSize)
        {
            var markerRoot = new GameObject("EntranceMarker");
            markerRoot.transform.SetParent(_gridRoot.transform, false);
            _entranceMarkerGo = markerRoot;

            Vector3 tileCenter = new Vector3((ex + 0.5f) * tileSize, 0f, (ey + 0.5f) * tileSize);

            Vector3 outward = Vector3.back;
            if (ey == 0) outward = Vector3.back;
            else if (ey == height - 1) outward = Vector3.forward;
            else if (ex == 0) outward = Vector3.left;
            else if (ex == width - 1) outward = Vector3.right;

            // Crisp golden welcome threshold sitting cleanly above corridor (0.036) and patio (0.000), below door threshold (0.062).
            var tileStrip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tileStrip.name = "EntranceThreshold";
            tileStrip.transform.SetParent(markerRoot.transform, false);
            tileStrip.transform.localPosition = tileCenter + outward * (tileSize * 0.42f) + Vector3.up * 0.050f;
            tileStrip.transform.localScale = outward.z != 0f
                ? new Vector3(tileSize * 0.90f, 0.016f, tileSize * 0.22f)
                : new Vector3(tileSize * 0.22f, 0.016f, tileSize * 0.90f);
            tileStrip.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.EntranceColor);
            RoomPalette.SafeDestroy(tileStrip.GetComponent<Collider>());

            // Place ENTRANCE label out on the red carpet apron south of the awning overhang so TextMesh never clips/bleeds through the striped awning.
            var labelGo = new GameObject("EntranceLabel");
            labelGo.transform.SetParent(markerRoot.transform, false);
            labelGo.transform.localPosition = new Vector3(
                tileCenter.x + outward.x * (tileSize * 2.18f),
                0.032f,
                tileCenter.z + outward.z * (tileSize * 2.18f));
            labelGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var textMesh = labelGo.AddComponent<TextMesh>();
            textMesh.text = "ENTRANCE";
            textMesh.font = RoomPalette.GetBuiltinFont();
            textMesh.fontSize = 36;
            textMesh.characterSize = 0.036f;
            textMesh.fontStyle = FontStyle.Bold;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.color = RoomPalette.Hex("#FFF2C2");
        }

        private void CreateBar(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = name;
            bar.transform.SetParent(_gridRoot.transform, false);
            bar.transform.localPosition = pos;
            bar.transform.localScale = scale;
            bar.GetComponent<Renderer>().sharedMaterial = mat;
            RoomPalette.SafeDestroy(bar.GetComponent<Collider>());
        }

        private void EnsureCheckerMaterial(int width, int height)
        {
            Material pbr = RoomPalette.GetLotConcreteMaterial(width, height);
            if (pbr != null)
            {
                _checkerMaterial = pbr;
                return;
            }

            if (_checkerTexture == null)
            {
                const int size = 64;
                _checkerTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Repeat,
                    name = "Hotelium_CourtyardStone"
                };

                Color seam = RoomPalette.Hex("#ABA498");
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        bool alt = ((x / 32) + (y / 32)) % 2 == 0;
                        Color c = alt ? RoomPalette.GridTileLight : RoomPalette.GridTileDark;
                        int h = ((x * 73856093) ^ (y * 19349663)) & 255;
                        float fleck = ((h / 255f) - 0.5f) * 0.022f;
                        c = new Color(
                            Mathf.Clamp01(c.r + fleck),
                            Mathf.Clamp01(c.g + fleck),
                            Mathf.Clamp01(c.b + fleck),
                            1f);

                        if (x % 32 == 0 || y % 32 == 0)
                        {
                            c = Color.Lerp(c, seam, 0.55f);
                        }

                        _checkerTexture.SetPixel(x, y, c);
                    }
                }

                _checkerTexture.Apply(false, true);
            }

            if (_checkerMaterial == null)
            {
                _checkerMaterial = new Material(RoomPalette.FindLitShader())
                {
                    name = "Hotelium_GridMat"
                };
                RoomPalette.ApplyBaseColor(_checkerMaterial, Color.white);
                RoomPalette.ApplySmoothness(_checkerMaterial, 0.06f);
            }

            RoomPalette.ApplyMainTexture(_checkerMaterial, _checkerTexture, new Vector2(width * 0.5f, height * 0.5f));
        }

        private void ClearGridObjects()
        {
            if (_gridRoot != null)
            {
                RoomPalette.SafeDestroy(_gridRoot);
                _gridRoot = null;
            }
        }

        private void OnDestroy()
        {
            if (_checkerMaterial != null)
            {
                RoomPalette.SafeDestroy(_checkerMaterial);
            }

            if (_checkerTexture != null)
            {
                RoomPalette.SafeDestroy(_checkerTexture);
            }

            if (_upperGridMaterial != null)
            {
                RoomPalette.SafeDestroy(_upperGridMaterial);
            }

            if (_upperGridTexture != null)
            {
                RoomPalette.SafeDestroy(_upperGridTexture);
            }
        }
    }
}

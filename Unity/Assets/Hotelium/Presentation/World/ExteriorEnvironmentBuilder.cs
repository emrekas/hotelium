using System.Collections.Generic;
using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Builds the bright stylized diorama exterior surroundings: grass lawn, beveled sidewalk curb,
    /// asphalt street with dashed markings & parking stalls, red velvet carpet runner with gold trim,
    /// striped hotel awning with brass struts & glowing "HOTEL" sign board, flowerbeds,
    /// layered stylized trees with soft contact shadow discs, and warm globe streetlamps.
    /// </summary>
    public sealed class ExteriorEnvironmentBuilder : MonoBehaviour
    {
        private const float GrassTopY = -0.140f;
        private const float AsphaltTopY = -0.060f;
        private const float RoadMarkingTopY = -0.046f;
        private const float SidewalkTopY = -0.015f;

        [SerializeField] private HotelWorldView _worldView;
        [SerializeField] private DayNightController _dayNightController;

        private GameObject _root;
        private readonly List<Light> _registeredLights = new List<Light>();
        private readonly List<Material> _ownedGlowMaterials = new List<Material>();
        private int _builtWidth = -1;
        private int _builtHeight = -1;
        private int _builtEntranceX = -1;
        private int _builtEntranceY = -1;
        private float _builtTileSize = -1f;

        private void Awake()
        {
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();
            if (_dayNightController == null) _dayNightController = FindAnyObjectByType<DayNightController>();
        }

        private void OnEnable()
        {
            if (_worldView != null)
            {
                _worldView.OnGridSynced += HandleGridSynced;
            }
        }

        private void OnDisable()
        {
            if (_worldView != null)
            {
                _worldView.OnGridSynced -= HandleGridSynced;
            }
        }

        private void Start()
        {
            if (_worldView != null && _worldView.CurrentGrid != null)
            {
                HandleGridSynced(_worldView.CurrentGrid);
            }
            else
            {
                BuildExterior(20, 16, 10, 0, 1f);
            }
        }

        private void HandleGridSynced(FloorGridReadModel grid)
        {
            if (grid == null)
            {
                return;
            }

            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            BuildExterior(grid.Width, grid.Height, grid.EntranceX, grid.EntranceY, tileSize);
        }

        public void BuildExterior(int width, int height, int entranceX, int entranceY, float tileSize)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            if (_root != null &&
                _builtWidth == width &&
                _builtHeight == height &&
                _builtEntranceX == entranceX &&
                _builtEntranceY == entranceY &&
                Mathf.Approximately(_builtTileSize, tileSize))
            {
                return;
            }

            _builtWidth = width;
            _builtHeight = height;
            _builtEntranceX = entranceX;
            _builtEntranceY = entranceY;
            _builtTileSize = tileSize;

            ClearEnvironment();

            _root = new GameObject("ExteriorEnvironment");
            _root.transform.SetParent(transform, false);

            float worldW = width * tileSize;
            float worldH = height * tileSize;
            float entranceCenterX = (entranceX + 0.5f) * tileSize;

            BuildGrassLawn(worldW, worldH, tileSize);
            BuildStreetAndSidewalk(worldW, entranceCenterX, tileSize);
            BuildUrbanCityBackdrop(worldW, worldH, entranceCenterX, tileSize);
            BuildEntranceAwning(entranceX, entranceY, width, height, tileSize);
            BuildTreesHedgesAndFlowerbeds(worldW, worldH, entranceCenterX, tileSize);
            BuildStreetlamps(worldW, entranceCenterX, tileSize);
            BuildStreetPropsAndParkedCars(worldW, entranceCenterX, tileSize);
        }

        private void BuildUrbanCityBackdrop(float worldW, float worldH, float entranceCenterX, float tileSize)
        {
            var cityRoot = new GameObject("UrbanBackdrop");
            cityRoot.transform.SetParent(_root.transform, false);

            Material brickWarm = RoomPalette.LoadPbrMaterial("PBR_ExteriorBrick", new Vector2(2.6f, 2.2f), RoomPalette.Hex("#D4C2B5")) ?? RoomPalette.GetOpaque(RoomPalette.Hex("#A48473"));
            Material brickCool = RoomPalette.LoadPbrMaterial("PBR_ExteriorBrick", new Vector2(2.6f, 2.2f), RoomPalette.Hex("#9F9691")) ?? RoomPalette.GetOpaque(RoomPalette.Hex("#7E7672"));
            Material concreteLight = RoomPalette.GetExteriorConcreteMaterial(new Vector2(2.4f, 2.4f), RoomPalette.Hex("#CFCBC4"));
            Material concreteDark = RoomPalette.GetExteriorConcreteMaterial(new Vector2(2.4f, 2.4f), RoomPalette.Hex("#9A9EA4"));
            Material parapetMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            Material hvacMat = RoomPalette.GetOpaque(RoomPalette.Hex("#626870"));
            Material windowFrameMat = RoomPalette.GetOpaque(RoomPalette.Hex("#2B3038"));
            Material windowDarkMat = RoomPalette.GetOpaque(RoomPalette.Hex("#36414C"));
            Material windowGlowMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#4B5E72"),
                new Color(1.0f, 0.82f, 0.50f, 1f),
                0.60f,
                "CityBackdropWindow");
            _ownedGlowMaterials.Add(windowGlowMat);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    windowGlowMat,
                    new Color(0.95f, 0.72f, 0.36f, 1f),
                    RoomPalette.Hex("#46586B"),
                    RoomPalette.Hex("#FFD282"));
            }

            // Surrounding sidewalk aprons framing the hotel lot on west, east, and north edges.
            Material walkMat = RoomPalette.GetSidewalkMaterial();
            CreateFlatBox("NorthWalkApron", new Vector3(worldW * 0.5f, SidewalkTopY - 0.045f, worldH + 1.2f * tileSize), new Vector3(worldW + 18f * tileSize, 0.09f, 2.4f * tileSize), walkMat);
            CreateFlatBox("WestWalkApron", new Vector3(-1.3f * tileSize, SidewalkTopY - 0.045f, worldH * 0.5f), new Vector3(2.6f * tileSize, 0.09f, worldH + 4.8f * tileSize), walkMat);
            CreateFlatBox("EastWalkApron", new Vector3(worldW + 1.3f * tileSize, SidewalkTopY - 0.045f, worldH * 0.5f), new Vector3(2.6f * tileSize, 0.09f, worldH + 4.8f * tileSize), walkMat);

            // Try real Greanapple Downtown City Kit NYC buildings first.
            var realSpecs = new (string key, float x, float z, float yaw, float scale)[]
            {
                // North row facing south toward the hotel lot (clear of north sidewalk apron)
                ("City/BldgShopBrick3st", worldW * 0.04f, worldH + 7.2f * tileSize, 180f, 1.0f),
                ("City/BldgApartments5st", worldW * 0.40f, worldH + 7.6f * tileSize, 180f, 1.0f),
                ("City/BldgBank3st", worldW * 0.74f, worldH + 7.2f * tileSize, 180f, 1.0f),
                ("City/BldgShopBrick6st", worldW * 1.06f, worldH + 7.5f * tileSize, 180f, 1.0f),

                // West flank facing east
                ("City/BldgShopBrick2st", -7.2f * tileSize, worldH * 0.22f, 90f, 1.0f),
                ("City/BldgShopStone4st", -7.4f * tileSize, worldH * 0.72f, 90f, 1.0f),

                // East flank facing west
                ("City/BldgShopBrick3st", worldW + 7.2f * tileSize, worldH * 0.22f, -90f, 1.0f),
                ("City/BldgCorner4st", worldW + 7.4f * tileSize, worldH * 0.72f, -90f, 1.0f),
            };
            int realBuilt = 0;
            for (int i = 0; i < realSpecs.Length; i++)
            {
                var rs = realSpecs[i];
                GameObject bldg = VisualPrefabLibrary.TrySpawn(rs.key, cityRoot.transform, new Vector3(rs.x, SidewalkTopY, rs.z), Quaternion.Euler(0f, rs.yaw, 0f), Vector3.one * (rs.scale * tileSize));
                if (bldg != null)
                {
                    realBuilt++;
                    // Swap building window glass material to DayNight-registered glow so city lights up at evening
                    foreach (Renderer rr in bldg.GetComponentsInChildren<Renderer>(true))
                    {
                        Material[] rMats = rr.sharedMaterials;
                        bool changed = false;
                        for (int mi = 0; mi < rMats.Length; mi++)
                        {
                            if (rMats[mi] != null && rMats[mi].name.ToLowerInvariant().Contains("glass"))
                            {
                                rMats[mi] = windowGlowMat;
                                changed = true;
                            }
                        }
                        if (changed) rr.sharedMaterials = rMats;
                    }
                }
            }
            if (realBuilt > 0)
            {
                return;
            }

            // Procedural fallback if city kit prefabs are not yet built.
            // Helper tuple: (centerX, centerZ, sizeX, height, sizeZ, matIndex)
            var shells = new (float cx, float cz, float sx, float h, float sz, int m)[]
            {
                // North row behind hotel block (low-rise NYC brownstones / office mid-rises)
                (worldW * 0.04f, worldH + 5.8f * tileSize, 6.2f * tileSize, 6.8f * tileSize, 5.0f * tileSize, 0),
                (worldW * 0.36f, worldH + 6.2f * tileSize, 7.0f * tileSize, 8.8f * tileSize, 5.4f * tileSize, 2),
                (worldW * 0.70f, worldH + 5.7f * tileSize, 6.6f * tileSize, 6.2f * tileSize, 4.9f * tileSize, 1),
                (worldW * 1.04f, worldH + 6.4f * tileSize, 6.4f * tileSize, 9.4f * tileSize, 5.4f * tileSize, 3),

                // West flank across alley
                (-6.8f * tileSize, worldH * 0.18f, 5.2f * tileSize, 6.4f * tileSize, 6.2f * tileSize, 2),
                (-7.0f * tileSize, worldH * 0.62f, 5.5f * tileSize, 8.0f * tileSize, 6.4f * tileSize, 0),
                (-6.9f * tileSize, worldH * 1.04f, 5.4f * tileSize, 7.0f * tileSize, 5.6f * tileSize, 3),

                // East flank across alley
                (worldW + 6.8f * tileSize, worldH * 0.18f, 5.2f * tileSize, 7.2f * tileSize, 6.2f * tileSize, 1),
                (worldW + 7.1f * tileSize, worldH * 0.64f, 5.6f * tileSize, 6.0f * tileSize, 6.4f * tileSize, 2),
                (worldW + 6.9f * tileSize, worldH * 1.04f, 5.4f * tileSize, 8.4f * tileSize, 5.8f * tileSize, 0),
            };

            Material[] mats = { brickWarm, brickCool, concreteLight, concreteDark };
            for (int i = 0; i < shells.Length; i++)
            {
                var s = shells[i];
                var bGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bGo.name = "CityBuilding_" + i;
                bGo.transform.SetParent(cityRoot.transform, false);
                bGo.transform.localPosition = new Vector3(s.cx, GrassTopY + s.h * 0.5f, s.cz);
                bGo.transform.localScale = new Vector3(s.sx, s.h, s.sz);
                bGo.GetComponent<Renderer>().sharedMaterial = mats[s.m % mats.Length];
                RoomPalette.SafeDestroy(bGo.GetComponent<Collider>());

                // Roof parapet cap
                var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                roof.name = "Parapet_" + i;
                roof.transform.SetParent(cityRoot.transform, false);
                roof.transform.localPosition = new Vector3(s.cx, GrassTopY + s.h + 0.14f, s.cz);
                roof.transform.localScale = new Vector3(s.sx + 0.24f, 0.28f, s.sz + 0.24f);
                roof.GetComponent<Renderer>().sharedMaterial = parapetMat;
                RoomPalette.SafeDestroy(roof.GetComponent<Collider>());

                // Rooftop HVAC unit
                var hvac = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hvac.name = "RooftopHvac_" + i;
                hvac.transform.SetParent(cityRoot.transform, false);
                hvac.transform.localPosition = new Vector3(s.cx + (i % 2 == 0 ? 0.9f : -0.9f), GrassTopY + s.h + 0.62f, s.cz + 0.4f);
                hvac.transform.localScale = new Vector3(1.25f * tileSize, 0.72f * tileSize, 1.0f * tileSize);
                hvac.GetComponent<Renderer>().sharedMaterial = hvacMat;
                RoomPalette.SafeDestroy(hvac.GetComponent<Collider>());

                // Individual architectural windows with frames/sills and varied lit/unlit apartments.
                int floors = Mathf.Clamp(Mathf.FloorToInt(s.h / (1.85f * tileSize)), 2, 4);
                bool northRow = s.cz > worldH;
                bool westRow = s.cx < 0f;
                float faceSpan = northRow ? s.sx : s.sz;
                int cols = Mathf.Clamp(Mathf.FloorToInt(faceSpan / (1.65f * tileSize)), 2, 4);
                float winW = 0.78f * tileSize;
                float winH = 0.96f * tileSize;

                for (int f = 1; f <= floors; f++)
                {
                    float wy = GrassTopY + f * (s.h / (floors + 1));
                    for (int c = 0; c < cols; c++)
                    {
                        float tOffset = ((c + 0.5f) / cols - 0.5f) * (faceSpan * 0.82f);
                        bool lit = ((i * 13 + f * 7 + c * 5) % 5) < 2;
                        Vector3 winPos;
                        Vector3 frameScale;
                        Vector3 glassScale;
                        Vector3 sillScale;
                        Vector3 mullionOffset;

                        if (northRow)
                        {
                            float fz = s.cz - s.sz * 0.5f - 0.03f;
                            winPos = new Vector3(s.cx + tOffset, wy, fz);
                            frameScale = new Vector3(winW + 0.10f, winH + 0.10f, 0.08f);
                            glassScale = new Vector3(winW, winH, 0.10f);
                            sillScale = new Vector3(winW + 0.22f, 0.09f, 0.18f);
                            mullionOffset = new Vector3(0f, -winH * 0.5f - 0.05f, -0.04f);
                        }
                        else
                        {
                            float fx = westRow ? (s.cx + s.sx * 0.5f + 0.03f) : (s.cx - s.sx * 0.5f - 0.03f);
                            winPos = new Vector3(fx, wy, s.cz + tOffset);
                            frameScale = new Vector3(0.08f, winH + 0.10f, winW + 0.10f);
                            glassScale = new Vector3(0.10f, winH, winW);
                            sillScale = new Vector3(0.18f, 0.09f, winW + 0.22f);
                            mullionOffset = new Vector3(westRow ? 0.04f : -0.04f, -winH * 0.5f - 0.05f, 0f);
                        }

                        var frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        frame.name = $"WinFrame_{i}_{f}_{c}";
                        frame.transform.SetParent(cityRoot.transform, false);
                        frame.transform.localPosition = winPos;
                        frame.transform.localScale = frameScale;
                        frame.GetComponent<Renderer>().sharedMaterial = windowFrameMat;
                        RoomPalette.SafeDestroy(frame.GetComponent<Collider>());

                        var glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        glass.name = $"WinGlass_{i}_{f}_{c}";
                        glass.transform.SetParent(cityRoot.transform, false);
                        glass.transform.localPosition = winPos;
                        glass.transform.localScale = glassScale;
                        glass.GetComponent<Renderer>().sharedMaterial = lit ? windowGlowMat : windowDarkMat;
                        RoomPalette.SafeDestroy(glass.GetComponent<Collider>());

                        var sill = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        sill.name = $"WinSill_{i}_{f}_{c}";
                        sill.transform.SetParent(cityRoot.transform, false);
                        sill.transform.localPosition = winPos + mullionOffset;
                        sill.transform.localScale = sillScale;
                        sill.GetComponent<Renderer>().sharedMaterial = parapetMat;
                        RoomPalette.SafeDestroy(sill.GetComponent<Collider>());
                    }
                }
            }
        }

        private void BuildGrassLawn(float worldW, float worldH, float tileSize)
        {
            float padX = 40f * tileSize;
            float padZ = 32f * tileSize;

            var lawn = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lawn.name = "GrassLawn";
            lawn.transform.SetParent(_root.transform, false);
            // Top surface strictly at -0.140 so asphalt (-0.060), markings (-0.046), sidewalk (-0.015) & grid (0.000) never coplane.
            lawn.transform.localPosition = new Vector3(worldW * 0.5f, GrassTopY - 0.08f, worldH * 0.5f);
            lawn.transform.localScale = new Vector3(worldW + padX * 2f, 0.16f, worldH + padZ * 2f);
            var mr = lawn.GetComponent<Renderer>();
            mr.sharedMaterial = RoomPalette.GetGrassMaterial();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(lawn.GetComponent<Collider>());
        }

        private void BuildStreetAndSidewalk(float worldW, float entranceCenterX, float tileSize)
        {
            float spanW = worldW + 80f * tileSize;
            float centerX = worldW * 0.5f;

            // South sidewalk (top surface = -0.015, strictly below courtyard patio 0.000)
            var sidewalk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sidewalk.name = "SouthSidewalk";
            sidewalk.transform.SetParent(_root.transform, false);
            sidewalk.transform.localPosition = new Vector3(centerX, SidewalkTopY - 0.045f, -1.0f * tileSize);
            sidewalk.transform.localScale = new Vector3(spanW, 0.09f, 2.0f * tileSize);
            sidewalk.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetSidewalkMaterial();
            sidewalk.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(sidewalk.GetComponent<Collider>());

            // Beveled two-step curb edge separating sidewalk from street (top = +0.010)
            var curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curb.name = "SidewalkCurb";
            curb.transform.SetParent(_root.transform, false);
            curb.transform.localPosition = new Vector3(centerX, -0.045f, -2.02f * tileSize);
            curb.transform.localScale = new Vector3(spanW, 0.11f, 0.16f * tileSize);
            curb.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#C5BEB3"));
            RoomPalette.SafeDestroy(curb.GetComponent<Collider>());

            var curbBevel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curbBevel.name = "CurbBevel";
            curbBevel.transform.SetParent(_root.transform, false);
            curbBevel.transform.localPosition = new Vector3(centerX, -0.036f, -2.09f * tileSize);
            curbBevel.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            curbBevel.transform.localScale = new Vector3(spanW, 0.07f, 0.09f * tileSize);
            curbBevel.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#A8A196"));
            RoomPalette.SafeDestroy(curbBevel.GetComponent<Collider>());

            // Asphalt street (top = -0.060, bottom = -0.136, strictly above grass -0.140 and below sidewalk -0.015)
            var street = GameObject.CreatePrimitive(PrimitiveType.Cube);
            street.name = "AsphaltStreet";
            street.transform.SetParent(_root.transform, false);
            street.transform.localPosition = new Vector3(centerX, AsphaltTopY - 0.038f, -3.5f * tileSize);
            street.transform.localScale = new Vector3(spanW, 0.076f, 3.0f * tileSize);
            street.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetAsphaltMaterial();
            street.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(street.GetComponent<Collider>());

            // Opposite far sidewalk + curb bevel (top = -0.015 / +0.010)
            var farWalk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            farWalk.name = "FarSidewalk";
            farWalk.transform.SetParent(_root.transform, false);
            farWalk.transform.localPosition = new Vector3(centerX, SidewalkTopY - 0.045f, -5.55f * tileSize);
            farWalk.transform.localScale = new Vector3(spanW, 0.09f, 1.1f * tileSize);
            farWalk.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetSidewalkMaterial();
            farWalk.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(farWalk.GetComponent<Collider>());

            var farCurb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            farCurb.name = "FarCurb";
            farCurb.transform.SetParent(_root.transform, false);
            farCurb.transform.localPosition = new Vector3(centerX, -0.045f, -5.02f * tileSize);
            farCurb.transform.localScale = new Vector3(spanW, 0.11f, 0.14f * tileSize);
            farCurb.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#C5BEB3"));
            RoomPalette.SafeDestroy(farCurb.GetComponent<Collider>());

            // Dashed white center lane markings (top = -0.046)
            Material dashMat = RoomPalette.GetOpaque(RoomPalette.Hex("#F3F0E8"));
            float startX = -34f * tileSize;
            float endX = worldW + 34f * tileSize;
            for (float x = startX; x < endX; x += 2.6f * tileSize)
            {
                CreateFlatBox("LaneDash", new Vector3(x, RoadMarkingTopY - 0.005f, -3.5f * tileSize), new Vector3(1.3f * tileSize, 0.010f, 0.13f * tileSize), dashMat);
            }

            // Painted parking stall markings west & east of drop-off bay (top = -0.046)
            float[] stallOffsets = { -6.6f, -4.4f, 4.4f, 6.6f };
            for (int i = 0; i < stallOffsets.Length; i++)
            {
                float sx = entranceCenterX + stallOffsets[i] * tileSize;
                CreateFlatBox("ParkingLine", new Vector3(sx, RoadMarkingTopY - 0.005f, -2.55f * tileSize), new Vector3(0.11f * tileSize, 0.010f, 1.05f * tileSize), dashMat);
            }

            // Pedestrian zebra crosswalk west of hotel drop-off bay
            float cwX = entranceCenterX - 3.6f * tileSize;
            for (int s = 0; s < 5; s++)
            {
                float sz = (-2.38f - s * 0.56f) * tileSize;
                CreateFlatBox("CrosswalkStripe_" + s, new Vector3(cwX, RoadMarkingTopY - 0.005f, sz), new Vector3(1.15f * tileSize, 0.010f, 0.30f * tileSize), dashMat);
            }

            // Taxi drop-off bay painted gold apron (top = -0.046, disjoint XZ from dashes/parking lines)
            var dropBay = CreateFlatBox("DropOffBay", new Vector3(entranceCenterX, RoadMarkingTopY - 0.005f, -2.28f * tileSize), new Vector3(3.9f * tileSize, 0.010f, 0.56f * tileSize), RoomPalette.GetOpaque(RoomPalette.AccentGoldColor));
            dropBay.name = "DropOffBay";

            // Red velvet carpet runner strictly between south curb (-1.94) and grid border (-0.18), resting on sidewalk (-0.015).
            Material velvetMat = RoomPalette.GetOpaque(RoomPalette.AwningRedColor);
            Material goldMat = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            CreateFlatBox("RedVelvetRunner", new Vector3(entranceCenterX, -0.002f, -1.06f * tileSize), new Vector3(1.48f * tileSize, 0.024f, 1.72f * tileSize), velvetMat);
            CreateFlatBox("RunnerGoldTrim_L", new Vector3(entranceCenterX - 0.78f * tileSize, 0.000f, -1.06f * tileSize), new Vector3(0.08f * tileSize, 0.026f, 1.72f * tileSize), goldMat);
            CreateFlatBox("RunnerGoldTrim_R", new Vector3(entranceCenterX + 0.78f * tileSize, 0.000f, -1.06f * tileSize), new Vector3(0.08f * tileSize, 0.026f, 1.72f * tileSize), goldMat);

            // Brass stanchion bollards flanking curb end of velvet runner (resting flush on sidewalk -0.015)
            for (int side = -1; side <= 1; side += 2)
            {
                float bx = entranceCenterX + side * 1.04f * tileSize;
                float bz = -1.86f * tileSize;
                var bollard = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bollard.name = "CurbBollard";
                bollard.transform.SetParent(_root.transform, false);
                bollard.transform.localPosition = new Vector3(bx, SidewalkTopY + 0.24f * tileSize, bz);
                bollard.transform.localScale = new Vector3(0.10f * tileSize, 0.24f * tileSize, 0.10f * tileSize);
                bollard.GetComponent<Renderer>().sharedMaterial = goldMat;
                RoomPalette.SafeDestroy(bollard.GetComponent<Collider>());
                RoomPalette.CreateSoftShadowDisc(_root.transform, new Vector3(bx, SidewalkTopY + 0.008f, bz), 0.18f * tileSize, 0.18f * tileSize, 0.22f);
            }
        }

        private void BuildEntranceAwning(int entranceX, int entranceY, int width, int height, float tileSize)
        {
            var awningRoot = new GameObject("EntranceAwning");
            awningRoot.transform.SetParent(_root.transform, false);

            Vector3 tileCenter = new Vector3((entranceX + 0.5f) * tileSize, 0f, (entranceY + 0.5f) * tileSize);
            Vector3 outward = Vector3.back;
            if (entranceY == 0) outward = Vector3.back;
            else if (entranceY == height - 1) outward = Vector3.forward;
            else if (entranceX == 0) outward = Vector3.left;
            else if (entranceX == width - 1) outward = Vector3.right;

            Vector3 canopyCenter = tileCenter + outward * (tileSize * 1.15f);
            awningRoot.transform.localPosition = canopyCenter;
            awningRoot.transform.localRotation = Quaternion.LookRotation(outward, Vector3.up);

            Material steelMat = RoomPalette.GetModernMarqueeMaterial();
            Material brassMat = RoomPalette.GetOpaque(RoomPalette.Hex("#B89652"));
            Material signFaceMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#FFF7E8"),
                new Color(1.0f, 0.90f, 0.68f, 1f),
                0.30f,
                "HotelSignFace");
            _ownedGlowMaterials.Add(signFaceMat);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    signFaceMat,
                    new Color(1.25f, 1.05f, 0.70f, 1f),
                    RoomPalette.Hex("#F5F1E8"),
                    RoomPalette.Hex("#FFF1CC"));
            }

            // Flat modern matte-charcoal architectural steel canopy at 1.32m (fits 1.18m walls)
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.name = "MarqueeCanopy";
            canopy.transform.SetParent(awningRoot.transform, false);
            canopy.transform.localPosition = new Vector3(0f, 1.32f, 0.04f * tileSize);
            canopy.transform.localScale = new Vector3(2.50f * tileSize, 0.14f, 1.62f * tileSize);
            canopy.GetComponent<Renderer>().sharedMaterial = steelMat;
            RoomPalette.SafeDestroy(canopy.GetComponent<Collider>());

            // Thin warm brass fascia trim band around front and edges
            var fascia = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fascia.name = "MarqueeBrassTrim";
            fascia.transform.SetParent(awningRoot.transform, false);
            fascia.transform.localPosition = new Vector3(0f, 1.24f, 0.04f * tileSize);
            fascia.transform.localScale = new Vector3(2.54f * tileSize, 0.036f, 1.66f * tileSize);
            fascia.GetComponent<Renderer>().sharedMaterial = brassMat;
            RoomPalette.SafeDestroy(fascia.GetComponent<Collider>());

            // Clean backlit hotel marquee sign mounted flush on top edge
            var signBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            signBox.name = "HotelSignHousing";
            signBox.transform.SetParent(awningRoot.transform, false);
            signBox.transform.localPosition = new Vector3(0f, 1.60f, 0.62f * tileSize);
            signBox.transform.localScale = new Vector3(1.86f * tileSize, 0.36f, 0.16f);
            signBox.GetComponent<Renderer>().sharedMaterial = steelMat;
            RoomPalette.SafeDestroy(signBox.GetComponent<Collider>());

            var signBorder = GameObject.CreatePrimitive(PrimitiveType.Cube);
            signBorder.name = "HotelSignBrassBorder";
            signBorder.transform.SetParent(awningRoot.transform, false);
            signBorder.transform.localPosition = new Vector3(0f, 1.60f, 0.635f * tileSize);
            signBorder.transform.localScale = new Vector3(1.90f * tileSize, 0.40f, 0.12f);
            signBorder.GetComponent<Renderer>().sharedMaterial = brassMat;
            RoomPalette.SafeDestroy(signBorder.GetComponent<Collider>());

            var signTextGo = new GameObject("HotelSignText");
            signTextGo.transform.SetParent(awningRoot.transform, false);
            signTextGo.transform.localPosition = new Vector3(0f, 1.60f, 0.72f * tileSize);
            signTextGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var textMesh = signTextGo.AddComponent<TextMesh>();
            textMesh.text = "HOTEL";
            textMesh.font = RoomPalette.GetBuiltinFont();
            textMesh.fontSize = 48;
            textMesh.characterSize = 0.052f;
            textMesh.fontStyle = FontStyle.Bold;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.color = RoomPalette.Hex("#FAF5EA");

            // Recessed glowing strip beneath canopy
            var downlight = GameObject.CreatePrimitive(PrimitiveType.Cube);
            downlight.name = "MarqueeUnderGlow";
            downlight.transform.SetParent(awningRoot.transform, false);
            downlight.transform.localPosition = new Vector3(0f, 1.242f, 0.16f * tileSize);
            downlight.transform.localScale = new Vector3(1.65f * tileSize, 0.015f, 0.18f * tileSize);
            downlight.GetComponent<Renderer>().sharedMaterial = signFaceMat;
            RoomPalette.SafeDestroy(downlight.GetComponent<Collider>());

            // Sleek dark steel columns with subtle brass base collars
            for (int side = -1; side <= 1; side += 2)
            {
                float px = side * 1.06f * tileSize;
                float pz = 0.68f * tileSize;

                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = side < 0 ? "MarqueePost_L" : "MarqueePost_R";
                post.transform.SetParent(awningRoot.transform, false);
                post.transform.localPosition = new Vector3(px, 0.61f, pz);
                post.transform.localScale = new Vector3(0.085f, 1.24f, 0.085f);
                post.GetComponent<Renderer>().sharedMaterial = steelMat;
                RoomPalette.SafeDestroy(post.GetComponent<Collider>());

                var baseRing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                baseRing.name = side < 0 ? "MarqueePostBase_L" : "MarqueePostBase_R";
                baseRing.transform.SetParent(awningRoot.transform, false);
                baseRing.transform.localPosition = new Vector3(px, 0.055f, pz);
                baseRing.transform.localScale = new Vector3(0.145f, 0.11f, 0.145f);
                baseRing.GetComponent<Renderer>().sharedMaterial = brassMat;
                RoomPalette.SafeDestroy(baseRing.GetComponent<Collider>());

                RoomPalette.CreateSoftShadowDisc(awningRoot.transform, new Vector3(px, SidewalkTopY + 0.008f, pz), 0.24f, 0.24f, 0.26f);
            }

            // Warm entrance downlight
            var sconceGo = new GameObject("AwningLight");
            sconceGo.transform.SetParent(awningRoot.transform, false);
            sconceGo.transform.localPosition = new Vector3(0f, 1.18f, 0.22f);
            var sconce = sconceGo.AddComponent<Light>();
            sconce.type = LightType.Point;
            sconce.color = new Color(1.0f, 0.87f, 0.64f, 1f);
            sconce.range = 7.5f * tileSize;
            sconce.intensity = 1.4f;
            sconce.shadows = LightShadows.None;
            RegisterLight(sconce, 2.4f);
        }

        private void BuildTreesHedgesAndFlowerbeds(float worldW, float worldH, float entranceCenterX, float tileSize)
        {
            var greeneryRoot = new GameObject("Greenery");
            greeneryRoot.transform.SetParent(_root.transform, false);

            // Urban street trees placed in concrete sidewalk tree-pits along the boulevard (no floating blob lawn)
            float[] boulevardX =
            {
                entranceCenterX - 9.2f * tileSize,
                entranceCenterX - 5.2f * tileSize,
                entranceCenterX + 5.2f * tileSize,
                entranceCenterX + 9.2f * tileSize,
                -1.3f * tileSize,
                worldW + 1.3f * tileSize,
            };
            float[] boulevardZ =
            {
                -5.6f * tileSize,
                -5.6f * tileSize,
                -5.6f * tileSize,
                -5.6f * tileSize,
                worldH * 0.45f,
                worldH * 0.45f,
            };

            Material pitMat = RoomPalette.GetOpaque(RoomPalette.Hex("#3C3A36"));
            Material curbMat = RoomPalette.GetOpaque(RoomPalette.Hex("#9B968D"));
            for (int i = 0; i < boulevardX.Length; i++)
            {
                Vector3 pos = new Vector3(boulevardX[i], SidewalkTopY, boulevardZ[i]);
                CreateFlatBox("TreePitRim_" + i, pos + new Vector3(0f, 0.015f, 0f), new Vector3(1.1f * tileSize, 0.04f, 1.1f * tileSize), curbMat);
                CreateFlatBox("TreePitSoil_" + i, pos + new Vector3(0f, 0.022f, 0f), new Vector3(0.92f * tileSize, 0.032f, 0.92f * tileSize), pitMat);
                float scale = 0.85f + ((i * 23) % 4) * 0.09f;
                if (VisualPrefabLibrary.TrySpawn("City/StreetTree", greeneryRoot.transform, pos + new Vector3(0f, 0.02f, 0f), Quaternion.Euler(0f, i * 67f, 0f), Vector3.one * (scale * tileSize)) == null)
                {
                    CreateStylizedTree(greeneryRoot.transform, "StreetTree_" + i, pos, scale * tileSize, false, i);
                }
            }

            // Clean architectural planters flanking hotel facade & entrance (muted charcoal box + olive shrubbery)
            float gapMin = entranceCenterX - 2.1f * tileSize;
            float gapMax = entranceCenterX + 2.1f * tileSize;
            int idx = 0;
            for (float x = 1.2f * tileSize; x <= worldW - 1.2f * tileSize; x += 2.6f * tileSize)
            {
                if (x >= gapMin && x <= gapMax)
                {
                    continue;
                }

                CreatePlanterBox(greeneryRoot.transform, new Vector3(x, SidewalkTopY, -0.56f * tileSize), tileSize);
                idx++;
            }

            CreatePlanterBox(greeneryRoot.transform, new Vector3(entranceCenterX - 1.72f * tileSize, SidewalkTopY, -0.70f * tileSize), tileSize);
            CreatePlanterBox(greeneryRoot.transform, new Vector3(entranceCenterX + 1.72f * tileSize, SidewalkTopY, -0.70f * tileSize), tileSize);
        }

        private static void CreateRoundedHedge(Transform parent, string name, Vector3 pos, float tileSize, int seed)
        {
            var hedge = new GameObject(name);
            hedge.transform.SetParent(parent, false);
            hedge.transform.localPosition = pos;

            // Low manicured stone curb matching adjacent flowerbeds
            var curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curb.name = "HedgeCurb";
            curb.transform.SetParent(hedge.transform, false);
            curb.transform.localPosition = new Vector3(0f, 0.065f * tileSize, 0f);
            curb.transform.localScale = new Vector3(1.44f * tileSize, 0.13f * tileSize, 0.56f * tileSize);
            curb.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#B8A894"));
            RoomPalette.SafeDestroy(curb.GetComponent<Collider>());

            Material greenA = RoomPalette.GetOpaque(RoomPalette.Hex("#4FA340"));
            Material greenB = RoomPalette.GetOpaque(RoomPalette.Hex("#5EBC4C"));
            Material greenC = RoomPalette.GetOpaque(RoomPalette.Hex("#3F8B35"));
            Material[] mats = { greenC, greenA, greenB, greenA };

            // 4 overlapping rounded foliage puffs for a soft charming diorama hedge silhouette
            float[] ox = { -0.44f, -0.15f, 0.16f, 0.44f };
            float[] oy = { 0.25f, 0.30f, 0.31f, 0.26f };
            float[] sz = { 0.44f, 0.50f, 0.48f, 0.44f };
            for (int i = 0; i < ox.Length; i++)
            {
                var puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                puff.name = "HedgePuff_" + i;
                puff.transform.SetParent(hedge.transform, false);
                float oz = (((seed + i * 3) % 3) - 1) * 0.035f * tileSize;
                puff.transform.localPosition = new Vector3(ox[i] * tileSize, oy[i] * tileSize, oz);
                puff.transform.localScale = new Vector3(sz[i] * 1.12f * tileSize, sz[i] * 0.90f * tileSize, sz[i] * 0.98f * tileSize);
                puff.GetComponent<Renderer>().sharedMaterial = mats[(i + seed) % mats.Length];
                RoomPalette.SafeDestroy(puff.GetComponent<Collider>());
            }

            RoomPalette.CreateSoftShadowDisc(hedge.transform, new Vector3(0f, 0.008f, 0f), 0.84f * tileSize, 0.38f * tileSize, 0.22f);
        }

        private static void CreateFlowerbed(Transform parent, string name, Vector3 pos, float tileSize, int seed)
        {
            var bed = new GameObject(name);
            bed.transform.SetParent(parent, false);
            bed.transform.localPosition = pos;

            var border = GameObject.CreatePrimitive(PrimitiveType.Cube);
            border.name = "Border";
            border.transform.SetParent(bed.transform, false);
            border.transform.localPosition = new Vector3(0f, 0.08f * tileSize, 0f);
            border.transform.localScale = new Vector3(1.42f * tileSize, 0.16f * tileSize, 0.56f * tileSize);
            border.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#B8A894"));
            RoomPalette.SafeDestroy(border.GetComponent<Collider>());

            var soil = GameObject.CreatePrimitive(PrimitiveType.Cube);
            soil.name = "Soil";
            soil.transform.SetParent(bed.transform, false);
            soil.transform.localPosition = new Vector3(0f, 0.14f * tileSize, 0f);
            soil.transform.localScale = new Vector3(1.26f * tileSize, 0.08f * tileSize, 0.42f * tileSize);
            soil.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#5B4332"));
            RoomPalette.SafeDestroy(soil.GetComponent<Collider>());

            Material stemMat = RoomPalette.GetOpaque(RoomPalette.Hex("#439941"));
            Color[] petals =
            {
                RoomPalette.Hex("#F472B6"), // pink
                RoomPalette.AccentGoldColor, // gold
                RoomPalette.Hex("#A78BFA")  // lavender
            };

            for (int i = 0; i < 6; i++)
            {
                float fx = (-0.48f + i * 0.19f) * tileSize;
                float fz = (((seed + i * 7) % 3) - 1) * 0.10f * tileSize;
                var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bush.transform.SetParent(bed.transform, false);
                bush.transform.localPosition = new Vector3(fx, 0.21f * tileSize, fz);
                bush.transform.localScale = new Vector3(0.18f * tileSize, 0.13f * tileSize, 0.18f * tileSize);
                bush.GetComponent<Renderer>().sharedMaterial = stemMat;
                RoomPalette.SafeDestroy(bush.GetComponent<Collider>());

                var blossom = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                blossom.transform.SetParent(bed.transform, false);
                blossom.transform.localPosition = new Vector3(fx, 0.28f * tileSize, fz);
                blossom.transform.localScale = new Vector3(0.095f * tileSize, 0.085f * tileSize, 0.095f * tileSize);
                blossom.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(petals[(seed + i) % petals.Length]);
                RoomPalette.SafeDestroy(blossom.GetComponent<Collider>());
            }

            RoomPalette.CreateSoftShadowDisc(bed.transform, new Vector3(0f, 0.008f, 0f), 0.80f * tileSize, 0.36f * tileSize, 0.18f);
        }

        private static void CreateStylizedTree(Transform parent, string name, Vector3 pos, float scale, bool spherical, int seed)
        {
            var tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.localPosition = pos;

            // Grounded soft contact shadow disc beneath tree canopy
            RoomPalette.CreateSoftShadowDisc(tree.transform, new Vector3(0f, 0.008f, 0f), 0.88f * scale, 0.88f * scale, 0.26f);

            // Tapered trunk (wider base + slightly tilted slimmer upper trunk)
            Material bark = RoomPalette.GetOpaque(RoomPalette.Hex("#4B3F35"));
            var trunkBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunkBase.name = "TrunkBase";
            trunkBase.transform.SetParent(tree.transform, false);
            trunkBase.transform.localPosition = new Vector3(0f, 0.34f * scale, 0f);
            trunkBase.transform.localScale = new Vector3(0.28f * scale, 0.34f * scale, 0.28f * scale);
            trunkBase.GetComponent<Renderer>().sharedMaterial = bark;
            RoomPalette.SafeDestroy(trunkBase.GetComponent<Collider>());

            float tiltZ = ((seed % 3) - 1) * 4f;
            var trunkTop = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunkTop.name = "TrunkTop";
            trunkTop.transform.SetParent(tree.transform, false);
            trunkTop.transform.localPosition = new Vector3(0f, 0.82f * scale, 0f);
            trunkTop.transform.localRotation = Quaternion.Euler(0f, seed * 25f, tiltZ);
            trunkTop.transform.localScale = new Vector3(0.19f * scale, 0.30f * scale, 0.19f * scale);
            trunkTop.GetComponent<Renderer>().sharedMaterial = bark;
            RoomPalette.SafeDestroy(trunkTop.GetComponent<Collider>());

            Material leafA = RoomPalette.GetOpaque(RoomPalette.Hex("#46583D"));
            Material leafB = RoomPalette.GetOpaque(RoomPalette.Hex("#546848"));
            Material leafC = RoomPalette.GetOpaque(RoomPalette.Hex("#374630"));

            if (spherical)
            {
                // 3 offset varied-green foliage puffs
                CreateFoliageBlob(tree.transform, new Vector3(0f, 1.42f * scale, 0f), 1.08f * scale, leafA);
                CreateFoliageBlob(tree.transform, new Vector3(0.36f * scale, 1.18f * scale, 0.22f * scale), 0.78f * scale, leafB);
                CreateFoliageBlob(tree.transform, new Vector3(-0.32f * scale, 1.24f * scale, -0.20f * scale), 0.74f * scale, leafC);
            }
            else
            {
                // Layered evergreen puffs tapering upwards
                CreateTierDisk(tree.transform, new Vector3(0f, 0.98f * scale, 0f), new Vector3(1.24f * scale, 0.34f * scale, 1.24f * scale), leafC);
                CreateTierDisk(tree.transform, new Vector3(0.06f * scale, 1.38f * scale, -0.04f * scale), new Vector3(0.94f * scale, 0.32f * scale, 0.94f * scale), leafA);
                CreateTierDisk(tree.transform, new Vector3(-0.04f * scale, 1.76f * scale, 0.04f * scale), new Vector3(0.64f * scale, 0.28f * scale, 0.64f * scale), leafB);
                CreateTierDisk(tree.transform, new Vector3(0f, 2.04f * scale, 0f), new Vector3(0.36f * scale, 0.24f * scale, 0.36f * scale), leafB);
            }
        }

        private static void CreateFoliageBlob(Transform parent, Vector3 pos, float diameter, Material mat)
        {
            var blob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            blob.transform.SetParent(parent, false);
            blob.transform.localPosition = pos;
            blob.transform.localScale = new Vector3(diameter, diameter * 0.88f, diameter);
            blob.GetComponent<Renderer>().sharedMaterial = mat;
            RoomPalette.SafeDestroy(blob.GetComponent<Collider>());
        }

        private static void CreateTierDisk(Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var tier = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tier.transform.SetParent(parent, false);
            tier.transform.localPosition = pos;
            tier.transform.localScale = scale;
            tier.GetComponent<Renderer>().sharedMaterial = mat;
            RoomPalette.SafeDestroy(tier.GetComponent<Collider>());
        }

        private static void CreatePlanterBox(Transform parent, Vector3 pos, float tileSize)
        {
            RoomPalette.CreateSoftShadowDisc(parent, pos + new Vector3(0f, 0.008f, 0f), 0.38f * tileSize, 0.38f * tileSize, 0.28f);

            var planter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            planter.name = "Planter";
            planter.transform.SetParent(parent, false);
            planter.transform.localPosition = pos + new Vector3(0f, 0.16f * tileSize, 0f);
            planter.transform.localScale = new Vector3(0.50f * tileSize, 0.32f * tileSize, 0.50f * tileSize);
            planter.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#2E343B"));
            RoomPalette.SafeDestroy(planter.GetComponent<Collider>());

            var rim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rim.name = "PlanterRim";
            rim.transform.SetParent(parent, false);
            rim.transform.localPosition = pos + new Vector3(0f, 0.32f * tileSize, 0f);
            rim.transform.localScale = new Vector3(0.56f * tileSize, 0.055f * tileSize, 0.56f * tileSize);
            rim.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#494F56"));
            RoomPalette.SafeDestroy(rim.GetComponent<Collider>());

            var soil = GameObject.CreatePrimitive(PrimitiveType.Cube);
            soil.name = "PlanterSoil";
            soil.transform.SetParent(parent, false);
            soil.transform.localPosition = pos + new Vector3(0f, 0.335f * tileSize, 0f);
            soil.transform.localScale = new Vector3(0.44f * tileSize, 0.03f * tileSize, 0.44f * tileSize);
            soil.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#3A312A"));
            RoomPalette.SafeDestroy(soil.GetComponent<Collider>());

            // Organic alpha-clipped foliage cards using real Greanapple leaf texture (zero smooth green spheres)
            Material leafMat = Resources.Load<Material>("Visuals/City/Materials/StreetTree_Leaf_1")
                ?? Resources.Load<Material>("Visuals/City/Materials/mat_leaves")
                ?? RoomPalette.GetOpaque(RoomPalette.Hex("#3F5239"));

            var shrub = new GameObject("ShrubCluster");
            shrub.transform.SetParent(parent, false);
            shrub.transform.localPosition = pos + new Vector3(0f, 0.50f * tileSize, 0f);

            var cardAngles = new Vector3[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(0f, 60f, 0f),
                new Vector3(0f, 120f, 0f),
                new Vector3(28f, 30f, 0f),
                new Vector3(-28f, 90f, 0f),
                new Vector3(24f, 150f, 0f),
            };
            for (int i = 0; i < cardAngles.Length; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "FoliageCard_" + i;
                q.transform.SetParent(shrub.transform, false);
                float offX = ((i % 3) - 1) * 0.06f * tileSize;
                float offY = (i >= 3 ? 0.07f : 0f) * tileSize;
                q.transform.localPosition = new Vector3(offX, offY, 0f);
                q.transform.localRotation = Quaternion.Euler(cardAngles[i]);
                float sz = (i >= 3 ? 0.46f : 0.56f) * tileSize;
                q.transform.localScale = new Vector3(sz, sz * 0.88f, 1f);
                q.GetComponent<Renderer>().sharedMaterial = leafMat;
                RoomPalette.SafeDestroy(q.GetComponent<Collider>());
            }
        }

        private void BuildStreetlamps(float worldW, float entranceCenterX, float tileSize)
        {
            var lampsRoot = new GameObject("Streetlamps");
            lampsRoot.transform.SetParent(_root.transform, false);

            float[] xCoords =
            {
                Mathf.Max(-2.5f * tileSize, entranceCenterX - 9.0f * tileSize),
                entranceCenterX - 3.6f * tileSize,
                entranceCenterX + 3.6f * tileSize,
                Mathf.Min(worldW + 2.5f * tileSize, entranceCenterX + 9.0f * tileSize)
            };

            Material poleMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            for (int i = 0; i < xCoords.Length; i++)
            {
                bool attachLight = (i == 1 || i == 2);
                Vector3 pos = new Vector3(xCoords[i], SidewalkTopY, -1.78f * tileSize);
                if (VisualPrefabLibrary.TrySpawn("City/Streetlight", lampsRoot.transform, pos, Quaternion.Euler(0f, 180f, 0f), Vector3.one * tileSize) != null)
                {
                    RoomPalette.CreateSoftShadowDisc(lampsRoot.transform, pos + new Vector3(0f, 0.008f, 0f), 0.24f * tileSize, 0.24f * tileSize, 0.24f);
                    if (attachLight)
                    {
                        var lGo = new GameObject("StreetlampLight_" + i);
                        lGo.transform.SetParent(lampsRoot.transform, false);
                        lGo.transform.localPosition = pos + new Vector3(0f, 2.35f * tileSize, -0.35f * tileSize);
                        var lt = lGo.AddComponent<Light>();
                        lt.type = LightType.Point;
                        lt.color = new Color(1.0f, 0.86f, 0.58f, 1f);
                        lt.range = 8.5f * tileSize;
                        lt.intensity = 1.6f;
                        lt.shadows = LightShadows.None;
                        RegisterLight(lt, 2.6f);
                    }
                    continue;
                }

                CreateStreetlamp(lampsRoot.transform, "Streetlamp_" + i, pos, tileSize, poleMat, attachLight);
            }
        }

        private void BuildStreetPropsAndParkedCars(float worldW, float entranceCenterX, float tileSize)
        {
            var propsRoot = new GameObject("StreetPropsAndCars");
            propsRoot.transform.SetParent(_root.transform, false);

            // Real Greanapple sidewalk props
            VisualPrefabLibrary.TrySpawn("City/Bench", propsRoot.transform, new Vector3(entranceCenterX - 3.6f * tileSize, SidewalkTopY, -1.25f * tileSize), Quaternion.Euler(0f, 180f, 0f), Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/Bench", propsRoot.transform, new Vector3(entranceCenterX + 3.6f * tileSize, SidewalkTopY, -1.25f * tileSize), Quaternion.Euler(0f, 180f, 0f), Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/TrashCan", propsRoot.transform, new Vector3(entranceCenterX - 2.3f * tileSize, SidewalkTopY, -1.62f * tileSize), Quaternion.identity, Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/TrashCan", propsRoot.transform, new Vector3(entranceCenterX + 2.3f * tileSize, SidewalkTopY, -1.62f * tileSize), Quaternion.identity, Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/FireHydrant", propsRoot.transform, new Vector3(entranceCenterX - 7.4f * tileSize, SidewalkTopY, -1.78f * tileSize), Quaternion.identity, Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/StreetSign", propsRoot.transform, new Vector3(entranceCenterX + 7.6f * tileSize, SidewalkTopY, -1.78f * tileSize), Quaternion.identity, Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/ParkingMeter", propsRoot.transform, new Vector3(entranceCenterX - 5.5f * tileSize, SidewalkTopY, -1.82f * tileSize), Quaternion.identity, Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/ParkingMeter", propsRoot.transform, new Vector3(entranceCenterX + 5.5f * tileSize, SidewalkTopY, -1.82f * tileSize), Quaternion.identity, Vector3.one * tileSize);
            VisualPrefabLibrary.TrySpawn("City/BusStop", propsRoot.transform, new Vector3(entranceCenterX - 3.0f * tileSize, SidewalkTopY, -5.60f * tileSize), Quaternion.identity, Vector3.one * tileSize);

            // Real CC0 Grab3D parked cars in street stalls (west & east of drop-off bay, facing east/west along curb)
            var parked = new (string key, float dx, float dz, float yaw)[]
            {
                ("Vehicles/CarSedan", -5.5f, -2.55f, 0f),
                ("Vehicles/CarSuv", 5.5f, -2.55f, 180f),
                ("Vehicles/CarCompact", -8.0f, -4.20f, 180f),
                ("Vehicles/CarHatchback", 8.2f, -4.20f, 0f),
            };
            for (int i = 0; i < parked.Length; i++)
            {
                var p = parked[i];
                Vector3 carPos = new Vector3(entranceCenterX + p.dx * tileSize, AsphaltTopY, p.dz * tileSize);
                if (VisualPrefabLibrary.TrySpawn(p.key, propsRoot.transform, carPos, Quaternion.Euler(0f, p.yaw, 0f), Vector3.one * tileSize) != null)
                {
                    RoomPalette.CreateSoftShadowDisc(propsRoot.transform, carPos + new Vector3(0f, 0.018f, 0f), 1.42f * tileSize, 0.74f * tileSize, 0.36f);
                }
            }
        }

        private void CreateStreetlamp(Transform parent, string name, Vector3 pos, float tileSize, Material poleMat, bool attachLight)
        {
            var lamp = new GameObject(name);
            lamp.transform.SetParent(parent, false);
            lamp.transform.localPosition = pos;

            RoomPalette.CreateSoftShadowDisc(lamp.transform, new Vector3(0f, 0.008f, 0f), 0.30f * tileSize, 0.30f * tileSize, 0.25f);

            // Stepped plinth base
            var plinth = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            plinth.transform.SetParent(lamp.transform, false);
            plinth.transform.localPosition = new Vector3(0f, 0.14f * tileSize, 0f);
            plinth.transform.localScale = new Vector3(0.20f * tileSize, 0.14f * tileSize, 0.20f * tileSize);
            plinth.GetComponent<Renderer>().sharedMaterial = poleMat;
            RoomPalette.SafeDestroy(plinth.GetComponent<Collider>());

            // Tapered pole
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(lamp.transform, false);
            pole.transform.localPosition = new Vector3(0f, 1.16f * tileSize, 0f);
            pole.transform.localScale = new Vector3(0.085f * tileSize, 1.06f * tileSize, 0.085f * tileSize);
            pole.GetComponent<Renderer>().sharedMaterial = poleMat;
            RoomPalette.SafeDestroy(pole.GetComponent<Collider>());

            var arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.transform.SetParent(lamp.transform, false);
            arm.transform.localPosition = new Vector3(0f, 2.26f * tileSize, -0.18f * tileSize);
            arm.transform.localScale = new Vector3(0.10f * tileSize, 0.08f * tileSize, 0.42f * tileSize);
            arm.GetComponent<Renderer>().sharedMaterial = poleMat;
            RoomPalette.SafeDestroy(arm.GetComponent<Collider>());

            var cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cap.transform.SetParent(lamp.transform, false);
            cap.transform.localPosition = new Vector3(0f, 2.27f * tileSize, -0.32f * tileSize);
            cap.transform.localScale = new Vector3(0.28f * tileSize, 0.04f * tileSize, 0.28f * tileSize);
            cap.GetComponent<Renderer>().sharedMaterial = poleMat;
            RoomPalette.SafeDestroy(cap.GetComponent<Collider>());

            Material bulbMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#FFF3D0"),
                new Color(1.0f, 0.84f, 0.42f, 1f),
                0.08f,
                "StreetlampBulb_" + name);
            _ownedGlowMaterials.Add(bulbMat);

            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.transform.SetParent(lamp.transform, false);
            bulb.transform.localPosition = new Vector3(0f, 2.13f * tileSize, -0.32f * tileSize);
            bulb.transform.localScale = new Vector3(0.24f * tileSize, 0.24f * tileSize, 0.24f * tileSize);
            bulb.GetComponent<Renderer>().sharedMaterial = bulbMat;
            bulb.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(bulb.GetComponent<Collider>());

            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    bulbMat,
                    new Color(1.85f, 1.32f, 0.52f, 1f),
                    RoomPalette.Hex("#F5F0E0"),
                    RoomPalette.Hex("#FFE699"));
            }

            if (attachLight)
            {
                var lightGo = new GameObject("LampLight");
                lightGo.transform.SetParent(lamp.transform, false);
                lightGo.transform.localPosition = new Vector3(0f, 1.98f * tileSize, -0.32f * tileSize);
                var pt = lightGo.AddComponent<Light>();
                pt.type = LightType.Point;
                pt.color = new Color(1.0f, 0.84f, 0.48f, 1f);
                pt.range = 7.0f * tileSize;
                pt.intensity = 0f;
                pt.shadows = LightShadows.None;
                RegisterLight(pt, 2.2f);
            }
        }

        private GameObject CreateFlatBox(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            RoomPalette.SafeDestroy(go.GetComponent<Collider>());
            return go;
        }

        private void RegisterLight(Light light, float maxIntensity)
        {
            _registeredLights.Add(light);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterInteriorLight(light, maxIntensity);
            }
        }

        private void ClearEnvironment()
        {
            if (_dayNightController != null)
            {
                for (int i = 0; i < _registeredLights.Count; i++)
                {
                    if (_registeredLights[i] != null)
                    {
                        _dayNightController.UnregisterInteriorLight(_registeredLights[i]);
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

            _registeredLights.Clear();

            for (int i = 0; i < _ownedGlowMaterials.Count; i++)
            {
                if (_ownedGlowMaterials[i] != null)
                {
                    RoomPalette.SafeDestroy(_ownedGlowMaterials[i]);
                }
            }

            _ownedGlowMaterials.Clear();

            if (_root != null)
            {
                RoomPalette.SafeDestroy(_root);
                _root = null;
            }
        }

        private void OnDestroy()
        {
            ClearEnvironment();
        }
    }
}

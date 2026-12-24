using System.Collections.Generic;
using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Builds the bright Mad Games Tycoon 2 exterior surroundings: grass lawn, south sidewalk,
    /// asphalt street with dashed white lane markings, drop-off bay curb, red-and-white striped
    /// entrance awning with twin brass/white posts, stylized low-poly trees, hedges, and glowing streetlamps.
    /// </summary>
    public sealed class ExteriorEnvironmentBuilder : MonoBehaviour
    {
        [SerializeField] private HotelWorldView _worldView;
        [SerializeField] private DayNightController _dayNightController;

        private GameObject _root;
        private readonly List<Light> _registeredLights = new List<Light>();
        private readonly List<Material> _ownedBulbMaterials = new List<Material>();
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
            BuildEntranceAwning(entranceX, entranceY, width, height, tileSize);
            BuildTreesAndHedges(width, height, worldW, worldH, entranceCenterX, tileSize);
            BuildStreetlamps(worldW, entranceCenterX, tileSize);
        }

        private void BuildGrassLawn(float worldW, float worldH, float tileSize)
        {
            float padX = 36f * tileSize;
            float padZ = 28f * tileSize;

            var lawn = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lawn.name = "GrassLawn";
            lawn.transform.SetParent(_root.transform, false);
            lawn.transform.localPosition = new Vector3(worldW * 0.5f, -0.14f, worldH * 0.5f);
            lawn.transform.localScale = new Vector3(worldW + padX * 2f, 0.16f, worldH + padZ * 2f);
            var mr = lawn.GetComponent<Renderer>();
            mr.sharedMaterial = RoomPalette.GetGrassMaterial();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(lawn.GetComponent<Collider>());
        }

        private void BuildStreetAndSidewalk(float worldW, float entranceCenterX, float tileSize)
        {
            float spanW = worldW + 72f * tileSize;
            float centerX = worldW * 0.5f;

            // South sidewalk: y = -2 .. 0 (2 tiles deep)
            var sidewalk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sidewalk.name = "SouthSidewalk";
            sidewalk.transform.SetParent(_root.transform, false);
            sidewalk.transform.localPosition = new Vector3(centerX, -0.055f, -1.0f * tileSize);
            sidewalk.transform.localScale = new Vector3(spanW, 0.09f, 2.0f * tileSize);
            sidewalk.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetSidewalkMaterial();
            sidewalk.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(sidewalk.GetComponent<Collider>());

            // Raised curb edge separating sidewalk from street
            var curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curb.name = "SidewalkCurb";
            curb.transform.SetParent(_root.transform, false);
            curb.transform.localPosition = new Vector3(centerX, -0.03f, -2.02f * tileSize);
            curb.transform.localScale = new Vector3(spanW, 0.11f, 0.16f * tileSize);
            curb.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#B8B2AA"));
            Destroy(curb.GetComponent<Collider>());

            // Asphalt street: y = -5 .. -2 (3 tiles deep)
            var street = GameObject.CreatePrimitive(PrimitiveType.Cube);
            street.name = "AsphaltStreet";
            street.transform.SetParent(_root.transform, false);
            street.transform.localPosition = new Vector3(centerX, -0.095f, -3.5f * tileSize);
            street.transform.localScale = new Vector3(spanW, 0.07f, 3.0f * tileSize);
            street.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetAsphaltMaterial();
            street.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(street.GetComponent<Collider>());

            // Opposite far sidewalk strip for cozy framing
            var farWalk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            farWalk.name = "FarSidewalk";
            farWalk.transform.SetParent(_root.transform, false);
            farWalk.transform.localPosition = new Vector3(centerX, -0.055f, -5.55f * tileSize);
            farWalk.transform.localScale = new Vector3(spanW, 0.09f, 1.1f * tileSize);
            farWalk.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetSidewalkMaterial();
            farWalk.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(farWalk.GetComponent<Collider>());

            // Dashed white center lane markings
            Material dashMat = RoomPalette.GetOpaque(new Color(0.95f, 0.95f, 0.92f, 1f));
            float startX = -32f * tileSize;
            float endX = worldW + 32f * tileSize;
            for (float x = startX; x < endX; x += 2.6f * tileSize)
            {
                var dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dash.name = "LaneDash";
                dash.transform.SetParent(_root.transform, false);
                dash.transform.localPosition = new Vector3(x, -0.056f, -3.5f * tileSize);
                dash.transform.localScale = new Vector3(1.3f * tileSize, 0.01f, 0.14f * tileSize);
                dash.GetComponent<Renderer>().sharedMaterial = dashMat;
                dash.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                Destroy(dash.GetComponent<Collider>());
            }

            // Drop-off bay painted apron & brass bollards at Entrance X
            var dropBay = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dropBay.name = "DropOffBay";
            dropBay.transform.SetParent(_root.transform, false);
            dropBay.transform.localPosition = new Vector3(entranceCenterX, -0.053f, -2.28f * tileSize);
            dropBay.transform.localScale = new Vector3(3.8f * tileSize, 0.012f, 0.52f * tileSize);
            dropBay.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#E6C86E"));
            Destroy(dropBay.GetComponent<Collider>());

            // Carpeted walkway from sidewalk to entrance
            var walkway = GameObject.CreatePrimitive(PrimitiveType.Cube);
            walkway.name = "EntranceWalkway";
            walkway.transform.SetParent(_root.transform, false);
            walkway.transform.localPosition = new Vector3(entranceCenterX, -0.004f, -0.95f * tileSize);
            walkway.transform.localScale = new Vector3(1.5f * tileSize, 0.02f, 1.9f * tileSize);
            walkway.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.AwningRedColor);
            walkway.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(walkway.GetComponent<Collider>());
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

            // Sloped red-and-white striped awning roof
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.name = "AwningRoof";
            canopy.transform.SetParent(awningRoot.transform, false);
            canopy.transform.localPosition = new Vector3(0f, 1.12f, 0f);
            canopy.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
            canopy.transform.localScale = new Vector3(2.2f * tileSize, 0.12f, 1.5f * tileSize);
            canopy.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetAwningMaterial();
            Destroy(canopy.GetComponent<Collider>());

            // Crisp red front valance skirt
            var valance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            valance.name = "AwningValance";
            valance.transform.SetParent(awningRoot.transform, false);
            valance.transform.localPosition = new Vector3(0f, 0.88f, 0.72f * tileSize);
            valance.transform.localScale = new Vector3(2.22f * tileSize, 0.18f, 0.08f);
            valance.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.AwningRedColor);
            Destroy(valance.GetComponent<Collider>());

            // Twin brass/white posts
            Material whitePost = RoomPalette.GetOpaque(new Color(0.96f, 0.95f, 0.92f, 1f));
            Material brassCap = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            for (int side = -1; side <= 1; side += 2)
            {
                float px = side * 0.95f * tileSize;
                float pz = 0.62f * tileSize;

                var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                post.name = side < 0 ? "AwningPost_L" : "AwningPost_R";
                post.transform.SetParent(awningRoot.transform, false);
                post.transform.localPosition = new Vector3(px, 0.48f, pz);
                post.transform.localScale = new Vector3(0.09f, 0.48f, 0.09f);
                post.GetComponent<Renderer>().sharedMaterial = whitePost;
                Destroy(post.GetComponent<Collider>());

                var baseRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                baseRing.name = side < 0 ? "AwningPostBase_L" : "AwningPostBase_R";
                baseRing.transform.SetParent(awningRoot.transform, false);
                baseRing.transform.localPosition = new Vector3(px, 0.08f, pz);
                baseRing.transform.localScale = new Vector3(0.16f, 0.08f, 0.16f);
                baseRing.GetComponent<Renderer>().sharedMaterial = brassCap;
                Destroy(baseRing.GetComponent<Collider>());

                var collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                collar.name = side < 0 ? "AwningPostCap_L" : "AwningPostCap_R";
                collar.transform.SetParent(awningRoot.transform, false);
                collar.transform.localPosition = new Vector3(px, 0.90f, pz);
                collar.transform.localScale = new Vector3(0.14f, 0.06f, 0.14f);
                collar.GetComponent<Renderer>().sharedMaterial = brassCap;
                Destroy(collar.GetComponent<Collider>());
            }

            // Warm entrance sconce light under canopy
            var sconceGo = new GameObject("AwningLight");
            sconceGo.transform.SetParent(awningRoot.transform, false);
            sconceGo.transform.localPosition = new Vector3(0f, 0.92f, 0.15f);
            var sconce = sconceGo.AddComponent<Light>();
            sconce.type = LightType.Point;
            sconce.color = new Color(1.0f, 0.85f, 0.56f, 1f);
            sconce.range = 6.5f * tileSize;
            sconce.intensity = 1.1f;
            sconce.shadows = LightShadows.None;
            RegisterLight(sconce, 1.8f);
        }

        private void BuildTreesAndHedges(int gridW, int gridH, float worldW, float worldH, float entranceCenterX, float tileSize)
        {
            var greeneryRoot = new GameObject("Greenery");
            greeneryRoot.transform.SetParent(_root.transform, false);

            // Stylized low-poly trees framing North, West, East, and far South park edges (world units).
            var treeSpots = new List<Vector3>
            {
                new Vector3(-2.4f * tileSize, 0f, 2.2f * tileSize),
                new Vector3(-3.0f * tileSize, 0f, 6.8f * tileSize),
                new Vector3(-2.5f * tileSize, 0f, 12.2f * tileSize),
                new Vector3(-2.8f * tileSize, 0f, worldH + 1.8f * tileSize),
                new Vector3(worldW + 2.4f * tileSize, 0f, 2.5f * tileSize),
                new Vector3(worldW + 3.0f * tileSize, 0f, 7.6f * tileSize),
                new Vector3(worldW + 2.6f * tileSize, 0f, 12.8f * tileSize),
                new Vector3(worldW + 2.8f * tileSize, 0f, worldH + 1.9f * tileSize),
                new Vector3(worldW * 0.22f, 0f, worldH + 2.6f * tileSize),
                new Vector3(worldW * 0.52f, 0f, worldH + 3.1f * tileSize),
                new Vector3(worldW * 0.80f, 0f, worldH + 2.5f * tileSize),
                new Vector3(entranceCenterX - 6.8f * tileSize, 0f, -6.9f * tileSize),
                new Vector3(entranceCenterX - 1.2f * tileSize, 0f, -7.2f * tileSize),
                new Vector3(entranceCenterX + 4.8f * tileSize, 0f, -6.9f * tileSize),
                new Vector3(entranceCenterX + 9.4f * tileSize, 0f, -7.1f * tileSize)
            };

            for (int i = 0; i < treeSpots.Count; i++)
            {
                Vector3 pos = treeSpots[i];
                float scale = 0.85f + ((i * 29) % 5) * 0.1f;
                CreateStylizedTree(greeneryRoot.transform, "Tree_" + i, pos, scale * tileSize, (i % 2) == 0);
            }

            // Neat green hedges along the South building edge, skipping the entrance gap.
            Material hedgeMat = RoomPalette.GetOpaque(RoomPalette.Hex("#4FA340"));
            float gapMin = entranceCenterX - 1.8f * tileSize;
            float gapMax = entranceCenterX + 1.8f * tileSize;
            for (float x = 0.8f * tileSize; x <= worldW - 0.8f * tileSize; x += 1.6f * tileSize)
            {
                if (x >= gapMin && x <= gapMax)
                {
                    continue;
                }

                var hedge = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hedge.name = "Hedge";
                hedge.transform.SetParent(greeneryRoot.transform, false);
                hedge.transform.localPosition = new Vector3(x, 0.24f * tileSize, -0.45f * tileSize);
                hedge.transform.localScale = new Vector3(1.3f * tileSize, 0.42f * tileSize, 0.48f * tileSize);
                hedge.GetComponent<Renderer>().sharedMaterial = hedgeMat;
                Destroy(hedge.GetComponent<Collider>());
            }

            // Planter bushes flanking the entrance awning
            CreatePlanterBox(greeneryRoot.transform, new Vector3(entranceCenterX - 1.55f * tileSize, 0f, -0.65f * tileSize), tileSize);
            CreatePlanterBox(greeneryRoot.transform, new Vector3(entranceCenterX + 1.55f * tileSize, 0f, -0.65f * tileSize), tileSize);
        }

        private static void CreateStylizedTree(Transform parent, string name, Vector3 pos, float scale, bool spherical)
        {
            var tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.localPosition = pos;

            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 0.55f * scale, 0f);
            trunk.transform.localScale = new Vector3(0.24f * scale, 0.55f * scale, 0.24f * scale);
            trunk.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#7B5334"));
            Destroy(trunk.GetComponent<Collider>());

            Material leafA = RoomPalette.GetOpaque(RoomPalette.Hex("#4CAF50"));
            Material leafB = RoomPalette.GetOpaque(RoomPalette.Hex("#66BB6A"));
            Material leafC = RoomPalette.GetOpaque(RoomPalette.Hex("#3F9142"));

            if (spherical)
            {
                CreateFoliageBlob(tree.transform, new Vector3(0f, 1.35f * scale, 0f), 1.05f * scale, leafA);
                CreateFoliageBlob(tree.transform, new Vector3(0.32f * scale, 1.15f * scale, 0.20f * scale), 0.72f * scale, leafB);
                CreateFoliageBlob(tree.transform, new Vector3(-0.28f * scale, 1.18f * scale, -0.18f * scale), 0.68f * scale, leafC);
            }
            else
            {
                // Layered stylized evergreen tiers (flattened cylinders / scaled spheres for Built-in RP safety)
                CreateTierDisk(tree.transform, new Vector3(0f, 1.02f * scale, 0f), new Vector3(1.18f * scale, 0.34f * scale, 1.18f * scale), leafC);
                CreateTierDisk(tree.transform, new Vector3(0f, 1.44f * scale, 0f), new Vector3(0.88f * scale, 0.32f * scale, 0.88f * scale), leafA);
                CreateTierDisk(tree.transform, new Vector3(0f, 1.82f * scale, 0f), new Vector3(0.56f * scale, 0.28f * scale, 0.56f * scale), leafB);
            }
        }

        private static void CreateFoliageBlob(Transform parent, Vector3 pos, float diameter, Material mat)
        {
            var blob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            blob.transform.SetParent(parent, false);
            blob.transform.localPosition = pos;
            blob.transform.localScale = new Vector3(diameter, diameter * 0.88f, diameter);
            blob.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(blob.GetComponent<Collider>());
        }

        private static void CreateTierDisk(Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var tier = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tier.transform.SetParent(parent, false);
            tier.transform.localPosition = pos;
            tier.transform.localScale = scale;
            tier.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(tier.GetComponent<Collider>());
        }

        private static void CreatePlanterBox(Transform parent, Vector3 pos, float tileSize)
        {
            var planter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            planter.name = "Planter";
            planter.transform.SetParent(parent, false);
            planter.transform.localPosition = pos + new Vector3(0f, 0.16f * tileSize, 0f);
            planter.transform.localScale = new Vector3(0.46f * tileSize, 0.32f * tileSize, 0.46f * tileSize);
            planter.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#B36A47"));
            Destroy(planter.GetComponent<Collider>());

            var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name = "Bush";
            bush.transform.SetParent(parent, false);
            bush.transform.localPosition = pos + new Vector3(0f, 0.46f * tileSize, 0f);
            bush.transform.localScale = new Vector3(0.44f * tileSize, 0.42f * tileSize, 0.44f * tileSize);
            bush.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#43A047"));
            Destroy(bush.GetComponent<Collider>());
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

            Material poleMat = RoomPalette.GetOpaque(RoomPalette.Hex("#2F3640"));
            for (int i = 0; i < xCoords.Length; i++)
            {
                bool attachLight = (i == 1 || i == 2); // Keep active point-light count friendly for Forward RP.
                CreateStreetlamp(lampsRoot.transform, "Streetlamp_" + i, new Vector3(xCoords[i], 0f, -1.78f * tileSize), tileSize, poleMat, attachLight);
            }
        }

        private void CreateStreetlamp(Transform parent, string name, Vector3 pos, float tileSize, Material poleMat, bool attachLight)
        {
            var lamp = new GameObject(name);
            lamp.transform.SetParent(parent, false);
            lamp.transform.localPosition = pos;

            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(lamp.transform, false);
            pole.transform.localPosition = new Vector3(0f, 1.15f * tileSize, 0f);
            pole.transform.localScale = new Vector3(0.08f * tileSize, 1.15f * tileSize, 0.08f * tileSize);
            pole.GetComponent<Renderer>().sharedMaterial = poleMat;
            Destroy(pole.GetComponent<Collider>());

            var arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.transform.SetParent(lamp.transform, false);
            arm.transform.localPosition = new Vector3(0f, 2.26f * tileSize, -0.18f * tileSize);
            arm.transform.localScale = new Vector3(0.10f * tileSize, 0.08f * tileSize, 0.42f * tileSize);
            arm.GetComponent<Renderer>().sharedMaterial = poleMat;
            Destroy(arm.GetComponent<Collider>());

            Material bulbMat = RoomPalette.CreateDynamicEmissiveMaterial(
                new Color(1.0f, 0.94f, 0.72f, 1f),
                new Color(1.0f, 0.84f, 0.42f, 1f),
                0f,
                "StreetlampBulb_" + name);
            _ownedBulbMaterials.Add(bulbMat);

            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.transform.SetParent(lamp.transform, false);
            bulb.transform.localPosition = new Vector3(0f, 2.15f * tileSize, -0.32f * tileSize);
            bulb.transform.localScale = new Vector3(0.22f * tileSize, 0.22f * tileSize, 0.22f * tileSize);
            bulb.GetComponent<Renderer>().sharedMaterial = bulbMat;
            bulb.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(bulb.GetComponent<Collider>());

            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(bulbMat, new Color(1.4f, 1.05f, 0.45f, 1f));
            }

            if (attachLight)
            {
                var lightGo = new GameObject("LampLight");
                lightGo.transform.SetParent(lamp.transform, false);
                lightGo.transform.localPosition = new Vector3(0f, 2.0f * tileSize, -0.32f * tileSize);
                var pt = lightGo.AddComponent<Light>();
                pt.type = LightType.Point;
                pt.color = new Color(1.0f, 0.84f, 0.48f, 1f);
                pt.range = 6.0f * tileSize;
                pt.intensity = 0f;
                pt.shadows = LightShadows.None;
                RegisterLight(pt, 1.4f);
            }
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
            }

            _registeredLights.Clear();

            for (int i = 0; i < _ownedBulbMaterials.Count; i++)
            {
                if (_ownedBulbMaterials[i] != null)
                {
                    Destroy(_ownedBulbMaterials[i]);
                }
            }

            _ownedBulbMaterials.Clear();

            if (_root != null)
            {
                Destroy(_root);
                _root = null;
            }
        }

        private void OnDestroy()
        {
            ClearEnvironment();
        }
    }
}

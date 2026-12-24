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
            BuildEntranceAwning(entranceX, entranceY, width, height, tileSize);
            BuildTreesHedgesAndFlowerbeds(worldW, worldH, entranceCenterX, tileSize);
            BuildStreetlamps(worldW, entranceCenterX, tileSize);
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

            // Sloped red-and-white striped awning roof
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.name = "AwningRoof";
            canopy.transform.SetParent(awningRoot.transform, false);
            canopy.transform.localPosition = new Vector3(0f, 1.14f, 0f);
            canopy.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
            canopy.transform.localScale = new Vector3(2.36f * tileSize, 0.12f, 1.56f * tileSize);
            canopy.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetAwningMaterial();
            RoomPalette.SafeDestroy(canopy.GetComponent<Collider>());

            // Crisp red valance skirt + brass edge trim
            var valance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            valance.name = "AwningValance";
            valance.transform.SetParent(awningRoot.transform, false);
            valance.transform.localPosition = new Vector3(0f, 0.89f, 0.74f * tileSize);
            valance.transform.localScale = new Vector3(2.38f * tileSize, 0.18f, 0.08f);
            valance.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.AwningRedColor);
            RoomPalette.SafeDestroy(valance.GetComponent<Collider>());

            var goldEdge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            goldEdge.name = "AwningGoldEdge";
            goldEdge.transform.SetParent(awningRoot.transform, false);
            goldEdge.transform.localPosition = new Vector3(0f, 0.79f, 0.75f * tileSize);
            goldEdge.transform.localScale = new Vector3(2.40f * tileSize, 0.04f, 0.09f);
            goldEdge.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            RoomPalette.SafeDestroy(goldEdge.GetComponent<Collider>());

            // Glowing "HOTEL" sign board mounted proudly above the awning front
            Material signFrameMat = RoomPalette.GetOpaque(RoomPalette.WallTrimColor);
            Material brassMat = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            Material signFaceMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#FFF6E0"),
                new Color(1.0f, 0.86f, 0.50f, 1f),
                0.28f,
                "HotelSignFace");
            _ownedGlowMaterials.Add(signFaceMat);
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    signFaceMat,
                    new Color(1.2f, 0.96f, 0.52f, 1f),
                    RoomPalette.Hex("#FFF6E2"),
                    RoomPalette.Hex("#FFE6A8"));
            }

            var signFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            signFrame.name = "HotelSignFrame";
            signFrame.transform.SetParent(awningRoot.transform, false);
            signFrame.transform.localPosition = new Vector3(0f, 1.44f, 0.50f * tileSize);
            signFrame.transform.localScale = new Vector3(1.88f * tileSize, 0.42f, 0.14f);
            signFrame.GetComponent<Renderer>().sharedMaterial = signFrameMat;
            RoomPalette.SafeDestroy(signFrame.GetComponent<Collider>());

            var signTrim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            signTrim.name = "HotelSignTrim";
            signTrim.transform.SetParent(awningRoot.transform, false);
            signTrim.transform.localPosition = new Vector3(0f, 1.44f, 0.52f * tileSize);
            signTrim.transform.localScale = new Vector3(1.94f * tileSize, 0.46f, 0.11f);
            signTrim.GetComponent<Renderer>().sharedMaterial = brassMat;
            RoomPalette.SafeDestroy(signTrim.GetComponent<Collider>());

            var signFace = GameObject.CreatePrimitive(PrimitiveType.Cube);
            signFace.name = "HotelSignFace";
            signFace.transform.SetParent(awningRoot.transform, false);
            signFace.transform.localPosition = new Vector3(0f, 1.44f, 0.575f * tileSize);
            signFace.transform.localScale = new Vector3(1.72f * tileSize, 0.30f, 0.03f);
            signFace.GetComponent<Renderer>().sharedMaterial = signFaceMat;
            RoomPalette.SafeDestroy(signFace.GetComponent<Collider>());

            var signTextGo = new GameObject("HotelSignText");
            signTextGo.transform.SetParent(awningRoot.transform, false);
            signTextGo.transform.localPosition = new Vector3(0f, 1.44f, 0.60f * tileSize);
            signTextGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var textMesh = signTextGo.AddComponent<TextMesh>();
            textMesh.text = "HOTEL";
            textMesh.font = RoomPalette.GetBuiltinFont();
            textMesh.fontSize = 48;
            textMesh.characterSize = 0.056f;
            textMesh.fontStyle = FontStyle.Bold;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.color = RoomPalette.AwningRedColor;

            // Twin brass/white posts + diagonal brass support struts
            Material whitePost = RoomPalette.GetOpaque(RoomPalette.Hex("#FAF7F2"));
            for (int side = -1; side <= 1; side += 2)
            {
                float px = side * 1.02f * tileSize;
                float pz = 0.62f * tileSize;

                var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                post.name = side < 0 ? "AwningPost_L" : "AwningPost_R";
                post.transform.SetParent(awningRoot.transform, false);
                post.transform.localPosition = new Vector3(px, 0.465f, pz);
                post.transform.localScale = new Vector3(0.09f, 0.48f, 0.09f);
                post.GetComponent<Renderer>().sharedMaterial = whitePost;
                RoomPalette.SafeDestroy(post.GetComponent<Collider>());

                var baseRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                baseRing.name = side < 0 ? "AwningPostBase_L" : "AwningPostBase_R";
                baseRing.transform.SetParent(awningRoot.transform, false);
                baseRing.transform.localPosition = new Vector3(px, 0.065f, pz);
                baseRing.transform.localScale = new Vector3(0.17f, 0.08f, 0.17f);
                baseRing.GetComponent<Renderer>().sharedMaterial = brassMat;
                RoomPalette.SafeDestroy(baseRing.GetComponent<Collider>());

                var collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                collar.name = side < 0 ? "AwningPostCap_L" : "AwningPostCap_R";
                collar.transform.SetParent(awningRoot.transform, false);
                collar.transform.localPosition = new Vector3(px, 0.90f, pz);
                collar.transform.localScale = new Vector3(0.15f, 0.06f, 0.15f);
                collar.GetComponent<Renderer>().sharedMaterial = brassMat;
                RoomPalette.SafeDestroy(collar.GetComponent<Collider>());

                var strut = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                strut.name = side < 0 ? "AwningStrut_L" : "AwningStrut_R";
                strut.transform.SetParent(awningRoot.transform, false);
                strut.transform.localPosition = new Vector3(px, 0.90f, 0.22f * tileSize);
                strut.transform.localRotation = Quaternion.Euler(52f, 0f, 0f);
                strut.transform.localScale = new Vector3(0.04f, 0.50f, 0.04f);
                strut.GetComponent<Renderer>().sharedMaterial = brassMat;
                RoomPalette.SafeDestroy(strut.GetComponent<Collider>());

                RoomPalette.CreateSoftShadowDisc(awningRoot.transform, new Vector3(px, SidewalkTopY + 0.008f, pz), 0.24f, 0.24f, 0.24f);
            }

            // Warm entrance sconce light under canopy
            var sconceGo = new GameObject("AwningLight");
            sconceGo.transform.SetParent(awningRoot.transform, false);
            sconceGo.transform.localPosition = new Vector3(0f, 0.92f, 0.18f);
            var sconce = sconceGo.AddComponent<Light>();
            sconce.type = LightType.Point;
            sconce.color = new Color(1.0f, 0.85f, 0.56f, 1f);
            sconce.range = 7.0f * tileSize;
            sconce.intensity = 1.2f;
            sconce.shadows = LightShadows.None;
            RegisterLight(sconce, 2.2f);
        }

        private void BuildTreesHedgesAndFlowerbeds(float worldW, float worldH, float entranceCenterX, float tileSize)
        {
            var greeneryRoot = new GameObject("Greenery");
            greeneryRoot.transform.SetParent(_root.transform, false);

            var treeSpots = new List<Vector3>
            {
                new Vector3(-2.4f * tileSize, GrassTopY, 2.2f * tileSize),
                new Vector3(-3.0f * tileSize, GrassTopY, 6.8f * tileSize),
                new Vector3(-2.5f * tileSize, GrassTopY, 12.2f * tileSize),
                new Vector3(-2.8f * tileSize, GrassTopY, worldH + 1.8f * tileSize),
                new Vector3(worldW + 2.4f * tileSize, GrassTopY, 2.5f * tileSize),
                new Vector3(worldW + 3.0f * tileSize, GrassTopY, 7.6f * tileSize),
                new Vector3(worldW + 2.6f * tileSize, GrassTopY, 12.8f * tileSize),
                new Vector3(worldW + 2.8f * tileSize, GrassTopY, worldH + 1.9f * tileSize),
                new Vector3(worldW * 0.22f, GrassTopY, worldH + 2.6f * tileSize),
                new Vector3(worldW * 0.52f, GrassTopY, worldH + 3.1f * tileSize),
                new Vector3(worldW * 0.80f, GrassTopY, worldH + 2.5f * tileSize),
                new Vector3(entranceCenterX - 6.8f * tileSize, GrassTopY, -6.9f * tileSize),
                new Vector3(entranceCenterX - 1.2f * tileSize, GrassTopY, -7.2f * tileSize),
                new Vector3(entranceCenterX + 4.8f * tileSize, GrassTopY, -6.9f * tileSize),
                new Vector3(entranceCenterX + 9.4f * tileSize, GrassTopY, -7.1f * tileSize)
            };

            for (int i = 0; i < treeSpots.Count; i++)
            {
                float scale = 0.88f + ((i * 29) % 5) * 0.11f;
                CreateStylizedTree(greeneryRoot.transform, "Tree_" + i, treeSpots[i], scale * tileSize, (i % 2) == 0, i);
            }

            // Neat rounded hedges & charming flowerbeds along the south building facade (flush on sidewalk -0.015)
            float gapMin = entranceCenterX - 2.0f * tileSize;
            float gapMax = entranceCenterX + 2.0f * tileSize;
            int idx = 0;
            for (float x = 0.9f * tileSize; x <= worldW - 0.9f * tileSize; x += 1.85f * tileSize)
            {
                if (x >= gapMin && x <= gapMax)
                {
                    continue;
                }

                if ((idx % 2) == 0)
                {
                    CreateRoundedHedge(greeneryRoot.transform, "Hedge_" + idx, new Vector3(x, SidewalkTopY, -0.50f * tileSize), tileSize, idx);
                }
                else
                {
                    CreateFlowerbed(greeneryRoot.transform, "Flowerbed_" + idx, new Vector3(x, SidewalkTopY, -0.52f * tileSize), tileSize, idx);
                }

                idx++;
            }

            // Planter bushes flanking the entrance awning (flush on sidewalk -0.015)
            CreatePlanterBox(greeneryRoot.transform, new Vector3(entranceCenterX - 1.68f * tileSize, SidewalkTopY, -0.68f * tileSize), tileSize);
            CreatePlanterBox(greeneryRoot.transform, new Vector3(entranceCenterX + 1.68f * tileSize, SidewalkTopY, -0.68f * tileSize), tileSize);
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
            Material bark = RoomPalette.GetOpaque(RoomPalette.Hex("#785032"));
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

            Material leafA = RoomPalette.GetOpaque(RoomPalette.Hex("#4CAF50"));
            Material leafB = RoomPalette.GetOpaque(RoomPalette.Hex("#6BC76E"));
            Material leafC = RoomPalette.GetOpaque(RoomPalette.Hex("#3B8D40"));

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
            RoomPalette.CreateSoftShadowDisc(parent, pos + new Vector3(0f, 0.008f, 0f), 0.34f * tileSize, 0.34f * tileSize, 0.24f);

            var planter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            planter.name = "Planter";
            planter.transform.SetParent(parent, false);
            planter.transform.localPosition = pos + new Vector3(0f, 0.16f * tileSize, 0f);
            planter.transform.localScale = new Vector3(0.46f * tileSize, 0.32f * tileSize, 0.46f * tileSize);
            planter.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#B36A47"));
            RoomPalette.SafeDestroy(planter.GetComponent<Collider>());

            var rim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rim.name = "PlanterRim";
            rim.transform.SetParent(parent, false);
            rim.transform.localPosition = pos + new Vector3(0f, 0.32f * tileSize, 0f);
            rim.transform.localScale = new Vector3(0.52f * tileSize, 0.06f * tileSize, 0.52f * tileSize);
            rim.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#C57A54"));
            RoomPalette.SafeDestroy(rim.GetComponent<Collider>());

            var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name = "Bush";
            bush.transform.SetParent(parent, false);
            bush.transform.localPosition = pos + new Vector3(0f, 0.50f * tileSize, 0f);
            bush.transform.localScale = new Vector3(0.46f * tileSize, 0.42f * tileSize, 0.46f * tileSize);
            bush.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#43A047"));
            RoomPalette.SafeDestroy(bush.GetComponent<Collider>());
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
                CreateStreetlamp(lampsRoot.transform, "Streetlamp_" + i, new Vector3(xCoords[i], SidewalkTopY, -1.78f * tileSize), tileSize, poleMat, attachLight);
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

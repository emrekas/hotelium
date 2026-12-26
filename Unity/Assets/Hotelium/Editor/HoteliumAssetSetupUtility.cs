using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace Hotelium.Editor
{
    public static class HoteliumAssetSetupUtility
    {
        private const string PbrTexturesRoot = "Assets/ThirdParty/Textures";
        private const string PbrMaterialsDir = "Assets/Resources/Materials/PBR";
        private const string CharacterMaterialsRoot = "Assets/Resources/Materials/Characters";
        private const string CharacterPrefabsDir = "Assets/Resources/Visuals/Characters";
        private const string VehiclePrefabsDir = "Assets/Resources/Visuals/Vehicles";
        private const string TaxiGlbPath = "Assets/ThirdParty/Grab3D/1990s-taxi.glb";
        private const string TaxiPrefabPath = VehiclePrefabsDir + "/TaxiPrefab.prefab";
        private const string RocketboxAvatarsRoot = "Assets/ThirdParty/Characters/MicrosoftRocketbox/Avatars";
        private const string RocketboxAnimsRoot = "Assets/ThirdParty/Characters/MicrosoftRocketbox/Animations";
        private const string AnimatorControllerPath = CharacterPrefabsDir + "/HoteliumCharacterAnimator.controller";

        private struct PbrSpec
        {
            public string MatName;
            public string Folder;
            public string TintHex;
            public float Smoothness;
            public float BumpScale;
            public float OcclusionStrength;
            public Vector2 Tiling;
        }

        private static readonly PbrSpec[] PbrSpecs =
        {
            new PbrSpec { MatName = "PBR_WoodFloor", Folder = "WoodFloor051", TintHex = "#E6D8C8", Smoothness = 0.34f, BumpScale = 0.65f, OcclusionStrength = 0.65f, Tiling = new Vector2(1.4f, 1.4f) },
            new PbrSpec { MatName = "PBR_LobbyMarble", Folder = "Marble012", TintHex = "#F0EBE2", Smoothness = 0.55f, BumpScale = 0.45f, OcclusionStrength = 0.65f, Tiling = new Vector2(1.2f, 1.2f) },
            new PbrSpec { MatName = "PBR_CorridorCarpet", Folder = "Carpet016", TintHex = "#8C9BB0", Smoothness = 0.10f, BumpScale = 0.65f, OcclusionStrength = 0.55f, Tiling = new Vector2(2.0f, 2.0f) },
            new PbrSpec { MatName = "PBR_StaffCarpet", Folder = "Carpet016", TintHex = "#7E8E85", Smoothness = 0.10f, BumpScale = 0.65f, OcclusionStrength = 0.55f, Tiling = new Vector2(1.8f, 1.8f) },
            new PbrSpec { MatName = "PBR_InteriorPlaster", Folder = "PaintedPlaster017", TintHex = "#F0EAE0", Smoothness = 0.16f, BumpScale = 0.40f, OcclusionStrength = 0.50f, Tiling = new Vector2(1.2f, 1.2f) },
            new PbrSpec { MatName = "PBR_ExteriorBrick", Folder = "RedBrick03", TintHex = "#DACCC0", Smoothness = 0.16f, BumpScale = 0.75f, OcclusionStrength = 0.55f, Tiling = new Vector2(1.5f, 1.5f) },
            new PbrSpec { MatName = "PBR_ExteriorConcrete", Folder = "ConcreteWall008", TintHex = "#DEDAD2", Smoothness = 0.18f, BumpScale = 0.55f, OcclusionStrength = 0.55f, Tiling = new Vector2(1.5f, 1.5f) },
            new PbrSpec { MatName = "PBR_Asphalt", Folder = "Asphalt012", TintHex = "#B8BDC4", Smoothness = 0.18f, BumpScale = 0.65f, OcclusionStrength = 0.50f, Tiling = new Vector2(18f, 2.5f) },
            new PbrSpec { MatName = "PBR_Sidewalk", Folder = "Concrete034", TintHex = "#CBC7BF", Smoothness = 0.16f, BumpScale = 0.55f, OcclusionStrength = 0.65f, Tiling = new Vector2(16f, 1.4f) },
            new PbrSpec { MatName = "PBR_LotConcrete", Folder = "Concrete034", TintHex = "#BEB9B0", Smoothness = 0.12f, BumpScale = 0.45f, OcclusionStrength = 0.65f, Tiling = new Vector2(10f, 8f) },
        };

        private static readonly string[] AvatarNames =
        {
            "Business_Female_01",
            "Business_Female_02",
            "Business_Male_01",
            "Business_Male_02",
            "Chef_Female_01",
            "Security_Male_01",
            "Female_Adult_01",
            "Female_Adult_04",
            "Male_Adult_01",
            "Male_Adult_05",
        };

        [MenuItem("Hotelium/Build PBR Materials & Visual Prefabs")]
        public static void BuildAllVisualAssets()
        {
            EnsureFolder(PbrMaterialsDir);
            EnsureFolder(CharacterMaterialsRoot);
            EnsureFolder(CharacterPrefabsDir);
            EnsureFolder(VehiclePrefabsDir);

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
            {
                Debug.LogError("[Hotelium] Could not find 'Universal Render Pipeline/Lit' shader.");
                return;
            }

            ConfigurePbrTextures();
            BuildPbrMaterials(litShader);
            BuildTaxiPrefab(litShader);
            BuildParkedVehiclePrefabs(litShader);
            BuildInteriorFurniturePrefabs(litShader);
            BuildFurnitureMegaPackPrefabs(litShader);
            BuildCityPrefabs(litShader);
            BuildCharacterAssets(litShader);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Hotelium] HoteliumAssetSetupUtility completed successfully.");
        }

        [MenuItem("Hotelium/Rebuild Visuals And Capture")]
        public static void RebuildVisualsAndCapture()
        {
            UrpSetupUtility.ConfigureUrpAndPostProcessing();
            BuildAllVisualAssets();
            ScreenshotCaptureUtility.CaptureGameplayFrames();
            CaptureCharacterLineup();
            CaptureFullHotelShowcase();
        }

        [MenuItem("Hotelium/Capture Character Lineup")]
        public static void CaptureCharacterLineup()
        {
            string outputDir = Path.Combine(UnityEngine.Application.dataPath, "Captures");
            if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);

            string scenePath = "Assets/Hotelium/Scenes/Main.unity";
            if (File.Exists(scenePath))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            }

            GameObject stage = new GameObject("CharacterLineupTemp");
            try
            {
                // Studio floor
                GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.transform.SetParent(stage.transform, false);
                floor.transform.localPosition = new Vector3(0f, -0.05f, 0f);
                floor.transform.localScale = new Vector3(8f, 0.1f, 5f);
                Material floorMat = AssetDatabase.LoadAssetAtPath<Material>(PbrMaterialsDir + "/PBR_LobbyMarble.mat");
                if (floorMat != null) floor.GetComponent<Renderer>().sharedMaterial = floorMat;

                string[] names = { "Business_Female_01", "Business_Male_01", "Chef_Female_01", "Security_Male_01", "Male_Adult_01", "Female_Adult_04" };
                for (int i = 0; i < names.Length; i++)
                {
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{CharacterPrefabsDir}/{names[i]}.prefab");
                    if (prefab == null) continue;
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                    inst.transform.SetParent(stage.transform, false);
                    float x = (i - (names.Length - 1) * 0.5f) * 0.72f;
                    inst.transform.localPosition = new Vector3(x, 0f, 0f);
                    inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                    Animator anim = inst.GetComponentInChildren<Animator>();
                    if (anim != null) anim.Update(0.05f);
                }

                // Temporary camera at front-isometric angle
                GameObject camGo = new GameObject("LineupCamTemp");
                camGo.transform.SetParent(stage.transform, false);
                camGo.transform.position = new Vector3(0f, 1.08f, -4.4f);
                camGo.transform.LookAt(new Vector3(0f, 0.48f, 0f));
                Camera cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 30f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.80f, 0.82f, 0.85f, 1f);

                // Ensure directional key light
                if (UnityEngine.Object.FindAnyObjectByType<Light>() == null)
                {
                    var lightGo = new GameObject("LineupLight");
                    lightGo.transform.SetParent(stage.transform, false);
                    lightGo.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
                    var lt = lightGo.AddComponent<Light>();
                    lt.type = LightType.Directional;
                    lt.intensity = 1.2f;
                }

                int w = 1280, h = 720;
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                cam.targetTexture = null;
                File.WriteAllBytes(Path.Combine(outputDir, "05_characters_check.png"), tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                UnityEngine.Object.DestroyImmediate(rt);
                Debug.Log("[Hotelium] Captured 05_characters_check.png");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
            }
        }

        private static void ConfigurePbrTextures()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { PbrTexturesRoot });
            int updated = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;

                string lower = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                bool isNormal = lower.Contains("_normalgl") || lower.Contains("_nor_gl");
                bool isLinear = isNormal || lower.Contains("rough") || lower.Contains("ambientocclusion") || lower.EndsWith("_ao");

                bool dirty = false;
                TextureImporterType targetType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                if (imp.textureType != targetType) { imp.textureType = targetType; dirty = true; }
                if (imp.wrapMode != TextureWrapMode.Repeat) { imp.wrapMode = TextureWrapMode.Repeat; dirty = true; }
                if (imp.filterMode != FilterMode.Trilinear) { imp.filterMode = FilterMode.Trilinear; dirty = true; }
                if (imp.anisoLevel != 8) { imp.anisoLevel = 8; dirty = true; }
                if (imp.maxTextureSize != 1024) { imp.maxTextureSize = 1024; dirty = true; }
                if (!isNormal && isLinear && imp.sRGBTexture) { imp.sRGBTexture = false; dirty = true; }
                if (!isNormal && !isLinear && !imp.sRGBTexture) { imp.sRGBTexture = true; dirty = true; }

                if (dirty)
                {
                    imp.SaveAndReimport();
                    updated++;
                }
            }

            Debug.Log($"[Hotelium] Configured PBR textures (updated {updated}/{guids.Length}).");
        }

        private static void BuildPbrMaterials(Shader litShader)
        {
            int count = 0;
            foreach (PbrSpec spec in PbrSpecs)
            {
                string dir = PbrTexturesRoot + "/" + spec.Folder;
                Texture2D albedo = FindTextureByKeywords(dir, "_color", "_diff");
                Texture2D normal = FindTextureByKeywords(dir, "_normalgl", "_nor_gl");
                Texture2D ao = FindTextureByKeywords(dir, "_ambientocclusion", "_ao_");

                string matPath = PbrMaterialsDir + "/" + spec.MatName + ".mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(litShader) { name = spec.MatName };
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else
                {
                    mat.shader = litShader;
                }

                Color tint = Color.white;
                ColorUtility.TryParseHtmlString(spec.TintHex, out tint);

                mat.SetColor("_BaseColor", tint);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Smoothness", spec.Smoothness);

                if (albedo != null)
                {
                    mat.SetTexture("_BaseMap", albedo);
                    mat.SetTextureScale("_BaseMap", spec.Tiling);
                }

                if (normal != null)
                {
                    mat.SetTexture("_BumpMap", normal);
                    mat.SetFloat("_BumpScale", spec.BumpScale);
                    mat.EnableKeyword("_NORMALMAP");
                }
                else
                {
                    mat.SetTexture("_BumpMap", null);
                    mat.DisableKeyword("_NORMALMAP");
                }

                if (ao != null)
                {
                    mat.SetTexture("_OcclusionMap", ao);
                    mat.SetFloat("_OcclusionStrength", spec.OcclusionStrength);
                    mat.EnableKeyword("_OCCLUSIONMAP");
                }
                else
                {
                    mat.SetTexture("_OcclusionMap", null);
                    mat.DisableKeyword("_OCCLUSIONMAP");
                }

                EditorUtility.SetDirty(mat);
                count++;
            }

            Debug.Log($"[Hotelium] Built {count} PBR materials in {PbrMaterialsDir}.");
        }

        private static void BuildTaxiPrefab(Shader litShader)
        {
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), TaxiGlbPath)))
            {
                Debug.LogWarning("[Hotelium] Taxi GLB not found at " + TaxiGlbPath);
                return;
            }

            AssetDatabase.ImportAsset(TaxiGlbPath, ImportAssetOptions.ForceUpdate);
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(TaxiGlbPath);
            if (src == null)
            {
                Debug.LogWarning("[Hotelium] Could not load GameObject from " + TaxiGlbPath + " (is glTFast imported?).");
                return;
            }

            GameObject root = new GameObject("TaxiPrefab");
            try
            {
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(src);
                model.transform.SetParent(root.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;

                foreach (Collider col in root.GetComponentsInChildren<Collider>(true))
                {
                    UnityEngine.Object.DestroyImmediate(col);
                }

                EnsureUrpMaterials(root, litShader, VehiclePrefabsDir + "/Materials");

                Bounds b = CalculateCombinedBounds(root);
                if (b.size.z > b.size.x)
                {
                    model.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    b = CalculateCombinedBounds(root);
                }

                float maxLen = Mathf.Max(0.01f, b.size.x);
                float targetLen = 2.45f;
                float scale = targetLen / maxLen;
                model.transform.localScale = Vector3.one * scale;

                b = CalculateCombinedBounds(root);
                model.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z);

                PrefabUtility.SaveAsPrefabAsset(root, TaxiPrefabPath);
                Debug.Log($"[Hotelium] Built TaxiPrefab at {TaxiPrefabPath} (bounds={CalculateCombinedBounds(root).size}).");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private const string GreanappleInteriorModels = "Assets/ThirdParty/GreanappleInterior/interior_kit_v1/models";
        private const string GreanappleCityModels = "Assets/ThirdParty/GreanappleCity/downtown_city_kit/models";
        private const string FurniturePrefabsDir = "Assets/Resources/Visuals/Furniture";
        private const string CityPrefabsDir = "Assets/Resources/Visuals/City";

        private static void BuildParkedVehiclePrefabs(Shader litShader)
        {
            EnsureFolder(VehiclePrefabsDir);
            var specs = new (string file, string prefab, float lenX)[]
            {
                ("Assets/ThirdParty/Grab3D/1990s-sedan.glb", "CarSedan", 2.40f),
                ("Assets/ThirdParty/Grab3D/1990s-suv.glb", "CarSuv", 2.55f),
                ("Assets/ThirdParty/Grab3D/1990s-compact-car.glb", "CarCompact", 2.15f),
                ("Assets/ThirdParty/Grab3D/1990s-hatchback.glb", "CarHatchback", 2.25f),
            };
            int built = 0;
            foreach (var s in specs)
            {
                if (BuildNormalizedPrefab(s.file, $"{VehiclePrefabsDir}/{s.prefab}.prefab", null, s.lenX, null, true, false, litShader, VehiclePrefabsDir + "/Materials"))
                {
                    built++;
                }
            }
            Debug.Log($"[Hotelium] Built {built}/{specs.Length} parked vehicle prefabs.");
        }

        private static void BuildInteriorFurniturePrefabs(Shader litShader)
        {
            EnsureFolder(FurniturePrefabsDir);
            var specs = new (string file, string prefab, float scale, float? maxH)[]
            {
                ("bed_double.glb", "BedDouble", 0.62f, null),
                ("sofa_3seat.glb", "Sofa3Seat", 0.58f, null),
                ("armchair.glb", "Armchair", 0.58f, null),
                ("coffee_table.glb", "CoffeeTable", 0.58f, null),
                ("bookshelf.glb", "Bookshelf", 0.54f, 1.06f),
                ("floor_lamp.glb", "FloorLamp", 0.56f, 1.06f),
                ("rug_2x3.glb", "Rug", 0.58f, null),
                ("dining_table.glb", "DiningTable", 0.58f, null),
                ("dining_chair.glb", "DiningChair", 0.58f, null),
                ("office_desk.glb", "OfficeDesk", 0.60f, null),
                ("office_chair.glb", "OfficeChair", 0.58f, null),
                ("fridge.glb", "Fridge", 0.54f, 1.06f),
                ("kitchen_counter_sink.glb", "KitchenCounter", 0.58f, null),
                ("door_interior.glb", "DoorInterior", 0.48f, 1.00f),
                ("window_1200x1400.glb", "WindowFramed", 0.44f, 0.52f),
            };
            int built = 0;
            foreach (var s in specs)
            {
                string src = $"{GreanappleInteriorModels}/{s.file}";
                string dst = $"{FurniturePrefabsDir}/{s.prefab}.prefab";
                if (BuildNormalizedPrefab(src, dst, s.scale, null, s.maxH, false, false, litShader, FurniturePrefabsDir + "/Materials"))
                {
                    built++;
                }
            }
            Debug.Log($"[Hotelium] Built {built}/{specs.Length} interior furniture prefabs.");
        }

        private const string FmpPrefabsRoot = "Assets/Furniture Mega Pack/Prefabs";

        private static void BuildFurnitureMegaPackPrefabs(Shader litShader)
        {
            EnsureFolder(FurniturePrefabsDir);
            var specs = new (string rel, string prefab, float scale, float? maxH)[]
            {
                ("Beds/Bed01.prefab", "FmpBedSingle", 0.56f, 0.72f),
                ("Beds/Bed12.prefab", "FmpBedKing", 0.62f, 0.78f),
                ("Drawers/Drawer01.prefab", "FmpNightstand", 0.54f, 0.44f),
                ("Closets/Closet01.prefab", "FmpWardrobe", 0.54f, 1.06f),
                ("Closets/Closet02.prefab", "FmpCabinet", 0.54f, 1.06f),
                ("Kitchen/GasStove01.prefab", "FmpStove", 0.58f, 0.92f),
                ("Kitchen/Refrigerator01.prefab", "FmpFridge", 0.54f, 1.06f),
                ("Kitchen/CabinetA_Sink.prefab", "FmpKitchenSink", 0.58f, 0.92f),
                ("Kitchen/MicrowaveOven01.prefab", "FmpMicrowave", 0.55f, 0.35f),
            };
            int built = 0;
            foreach (var s in specs)
            {
                string src = $"{FmpPrefabsRoot}/{s.rel}";
                string dst = $"{FurniturePrefabsDir}/{s.prefab}.prefab";
                if (BuildNormalizedPrefab(src, dst, s.scale, null, s.maxH, false, false, litShader, FurniturePrefabsDir + "/Materials"))
                {
                    built++;
                }
            }
            Debug.Log($"[Hotelium] Built {built}/{specs.Length} Furniture Mega Pack prefabs.");
        }

        private static void BuildCityPrefabs(Shader litShader)
        {
            EnsureFolder(CityPrefabsDir);
            var specs = new (string rel, string prefab, float scale, float? maxH, bool foliage)[]
            {
                ("buildings/bldg_apartments_5st.gltf", "BldgApartments5st", 0.56f, null, false),
                ("buildings/bldg_bank_3st.gltf", "BldgBank3st", 0.56f, null, false),
                ("buildings/bldg_corner_4st.gltf", "BldgCorner4st", 0.56f, null, false),
                ("buildings/bldg_shop_brick_2st.gltf", "BldgShopBrick2st", 0.56f, null, false),
                ("buildings/bldg_shop_brick_3st.gltf", "BldgShopBrick3st", 0.56f, null, false),
                ("buildings/bldg_shop_brick_6st.gltf", "BldgShopBrick6st", 0.56f, null, false),
                ("buildings/bldg_shop_stone_4st.gltf", "BldgShopStone4st", 0.56f, null, false),
                ("props/prop_tree.gltf", "StreetTree", 0.56f, null, true),
                ("props/prop_streetlight.gltf", "Streetlight", 0.52f, 2.65f, false),
                ("props/prop_bench.gltf", "Bench", 0.56f, null, false),
                ("props/prop_trash_can.gltf", "TrashCan", 0.56f, null, false),
                ("props/prop_fire_hydrant.gltf", "FireHydrant", 0.56f, null, false),
                ("props/prop_bus_stop.gltf", "BusStop", 0.56f, null, false),
                ("props/prop_parking_meter.gltf", "ParkingMeter", 0.56f, null, false),
                ("props/prop_sign_street_name.gltf", "StreetSign", 0.56f, null, false),
            };
            int built = 0;
            foreach (var s in specs)
            {
                string src = $"{GreanappleCityModels}/{s.rel}";
                string dst = $"{CityPrefabsDir}/{s.prefab}.prefab";
                if (BuildNormalizedPrefab(src, dst, s.scale, null, s.maxH, false, s.foliage, litShader, CityPrefabsDir + "/Materials"))
                {
                    built++;
                }
            }
            Debug.Log($"[Hotelium] Built {built}/{specs.Length} city & street prop prefabs.");
        }

        private static bool BuildNormalizedPrefab(
            string srcAssetPath,
            string destPrefabPath,
            float? uniformScale,
            float? targetLengthX,
            float? maxHeight,
            bool alignLongestToX,
            bool fixFoliageAlpha,
            Shader litShader,
            string matOutDir)
        {
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), srcAssetPath)))
            {
                Debug.LogWarning("[Hotelium] Missing source model: " + srcAssetPath);
                return false;
            }

            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(srcAssetPath);
            if (src == null)
            {
                AssetDatabase.ImportAsset(srcAssetPath, ImportAssetOptions.ForceUpdate);
                src = AssetDatabase.LoadAssetAtPath<GameObject>(srcAssetPath);
            }
            if (src == null)
            {
                Debug.LogWarning("[Hotelium] Failed to load GameObject from " + srcAssetPath);
                return false;
            }

            GameObject root = new GameObject(Path.GetFileNameWithoutExtension(destPrefabPath));
            try
            {
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(src);
                model.name = "Mesh";
                model.transform.SetParent(root.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;

                foreach (Collider col in root.GetComponentsInChildren<Collider>(true))
                {
                    UnityEngine.Object.DestroyImmediate(col);
                }

                // Strip Godot/Blender collision helper meshes (*-colonly, *_col, UCX_*, COL_*) before bounds/material pass
                var colObjects = new List<GameObject>();
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (t == root.transform || t == model.transform) continue;
                    string tn = t.gameObject.name.ToLowerInvariant();
                    if (tn.Contains("-colonly") || tn.EndsWith("_col") || tn.EndsWith("-col") || tn.StartsWith("ucx_") || tn.StartsWith("col_"))
                    {
                        colObjects.Add(t.gameObject);
                    }
                }
                for (int i = 0; i < colObjects.Count; i++)
                {
                    if (colObjects[i] != null) UnityEngine.Object.DestroyImmediate(colObjects[i]);
                }

                EnsureUrpMaterials(root, litShader, matOutDir);

                if (fixFoliageAlpha)
                {
                    foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
                    {
                        Material[] mats = r.sharedMaterials;
                        for (int i = 0; i < mats.Length; i++)
                        {
                            Material m = mats[i];
                            if (m == null) continue;
                            string n = (m.name + " " + (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null ? m.GetTexture("_BaseMap").name : "")).ToLowerInvariant();
                            if (n.Contains("leaf") || n.Contains("leaves") || n.Contains("foliage"))
                            {
                                Material clone = new Material(m) { name = m.name + "_Alpha" };
                                if (clone.HasProperty("_AlphaClip")) clone.SetFloat("_AlphaClip", 1f);
                                if (clone.HasProperty("_Cutoff")) clone.SetFloat("_Cutoff", 0.35f);
                                if (clone.HasProperty("_Cull")) clone.SetFloat("_Cull", (float)CullMode.Off);
                                clone.renderQueue = (int)RenderQueue.AlphaTest;
                                clone.EnableKeyword("_ALPHATEST_ON");
                                EnsureFolder(matOutDir);
                                string mp = $"{matOutDir}/{Path.GetFileNameWithoutExtension(destPrefabPath)}_Leaf_{i}.mat";
                                Material existing = AssetDatabase.LoadAssetAtPath<Material>(mp);
                                if (existing == null)
                                {
                                    AssetDatabase.CreateAsset(clone, mp);
                                    mats[i] = clone;
                                }
                                else
                                {
                                    EditorUtility.CopySerialized(clone, existing);
                                    UnityEngine.Object.DestroyImmediate(clone);
                                    mats[i] = existing;
                                }
                            }
                        }
                        r.sharedMaterials = mats;
                    }
                }

                Bounds b = CalculateCombinedBounds(root);
                if (alignLongestToX && b.size.z > b.size.x)
                {
                    model.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    b = CalculateCombinedBounds(root);
                }

                float scale = 1f;
                if (targetLengthX.HasValue)
                {
                    scale = targetLengthX.Value / Mathf.Max(0.01f, b.size.x);
                }
                else if (uniformScale.HasValue)
                {
                    scale = uniformScale.Value;
                }

                model.transform.localScale = Vector3.one * scale;
                b = CalculateCombinedBounds(root);
                if (maxHeight.HasValue && b.size.y > maxHeight.Value)
                {
                    float clampRatio = maxHeight.Value / Mathf.Max(0.01f, b.size.y);
                    model.transform.localScale = Vector3.one * (scale * clampRatio);
                    b = CalculateCombinedBounds(root);
                }

                model.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z);
                PrefabUtility.SaveAsPrefabAsset(root, destPrefabPath);
                return true;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [MenuItem("Hotelium/Capture Full Hotel Showcase")]
        public static void CaptureFullHotelShowcase()
        {
            string outputDir = Path.Combine(UnityEngine.Application.dataPath, "Captures");
            if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);

            string scenePath = "Assets/Hotelium/Scenes/Main.unity";
            if (File.Exists(scenePath))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            }

            GameObject stage = new GameObject("HotelShowcaseTemp");
            try
            {
                // Build real ExteriorEnvironmentBuilder around a 14x10 demo block
                var extGo = new GameObject("ShowcaseExterior");
                extGo.transform.SetParent(stage.transform, false);
                var ext = extGo.AddComponent<Hotelium.Presentation.World.ExteriorEnvironmentBuilder>();
                ext.BuildExterior(14, 10, 6, 0, 1f);

                // Grounded concrete lot slab
                var lot = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lot.transform.SetParent(stage.transform, false);
                lot.transform.localPosition = new Vector3(7f, -0.02f, 5f);
                lot.transform.localScale = new Vector3(14f, 0.04f, 10f);
                lot.GetComponent<Renderer>().sharedMaterial = Hotelium.Presentation.World.RoomPalette.GetLotConcreteMaterial(14, 10);

                // Helper to create showcase rooms with real PBR floors + plaster walls + real furniture
                void MakeRoom(string label, float x, float z, float w, float h, Material floorMat)
                {
                    var rGo = new GameObject("Room_" + label);
                    rGo.transform.SetParent(stage.transform, false);
                    rGo.transform.localPosition = new Vector3(x, 0f, z);

                    var f = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    f.transform.SetParent(rGo.transform, false);
                    f.transform.localPosition = new Vector3(w * 0.5f, 0.028f, h * 0.5f);
                    f.transform.localScale = new Vector3(w - 0.02f, 0.056f, h - 0.02f);
                    f.GetComponent<Renderer>().sharedMaterial = floorMat;

                    Material wallMat = Hotelium.Presentation.World.RoomPalette.GetInteriorWallMaterial();
                    Material capMat = Hotelium.Presentation.World.RoomPalette.GetOpaque(Hotelium.Presentation.World.RoomPalette.WallCapColor);
                    // North & West/East full cutaway walls (1.18m), low south edge (0.24m)
                    void Wall(Vector3 pos, Vector3 scl)
                    {
                        var wl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        wl.transform.SetParent(rGo.transform, false);
                        wl.transform.localPosition = pos;
                        wl.transform.localScale = scl;
                        wl.GetComponent<Renderer>().sharedMaterial = wallMat;
                        var cp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        cp.transform.SetParent(rGo.transform, false);
                        cp.transform.localPosition = new Vector3(pos.x, pos.y + scl.y * 0.5f + 0.025f, pos.z);
                        cp.transform.localScale = new Vector3(scl.x, 0.05f, scl.z);
                        cp.GetComponent<Renderer>().sharedMaterial = capMat;
                    }
                    Wall(new Vector3(w * 0.5f, 0.64f, h - 0.07f), new Vector3(w, 1.18f, 0.14f));
                    Wall(new Vector3(0.07f, 0.64f, h * 0.5f), new Vector3(0.14f, 1.18f, h));
                    Wall(new Vector3(w - 0.07f, 0.64f, h * 0.5f), new Vector3(0.14f, 1.18f, h));
                    Wall(new Vector3(w * 0.5f, 0.16f, 0.07f), new Vector3(w, 0.24f, 0.14f));

                    // Showcase furniture per room type
                    var lib = typeof(Hotelium.Presentation.World.VisualPrefabLibrary);
                    void Prop(string key, float px, float pz, float yaw, float sc = 1f)
                    {
                        Hotelium.Presentation.World.VisualPrefabLibrary.TrySpawn(
                            key, rGo.transform, new Vector3(px, 0.056f, pz), Quaternion.Euler(0f, yaw, 0f), Vector3.one * sc);
                    }

                    if (label == "Lobby")
                    {
                        Prop("Furniture/Sofa3Seat", 1.15f, 2.85f, 0f, 0.90f);
                        Prop("Furniture/CoffeeTable", 1.15f, 2.05f, 0f, 0.88f);
                        Prop("Furniture/Rug", 1.15f, 2.35f, 0f, 0.78f);
                        Prop("Furniture/Armchair", 3.05f, 2.35f, -90f, 0.90f);
                        Prop("Furniture/FloorLamp", 3.45f, 3.30f, 0f, 1.0f);
                        Prop("Furniture/OfficeDesk", 2.35f, 0.95f, 180f, 0.95f);
                        Prop("Furniture/OfficeChair", 2.35f, 1.48f, 180f, 0.92f);
                        Prop("Characters/Business_Female_01", 2.35f, 1.72f, 180f, 1f);
                        Prop("Characters/Male_Adult_01", 1.15f, 1.20f, 20f, 1f);
                    }
                    else if (label.StartsWith("Guest"))
                    {
                        string bedKey = label == "Guest1" ? "Furniture/FmpBedKing" : "Furniture/BedDouble";
                        Quaternion bRot = bedKey == "Furniture/BedDouble" ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
                        if (Hotelium.Presentation.World.VisualPrefabLibrary.TrySpawn(bedKey, rGo.transform, new Vector3(w * 0.5f, 0.056f, h - 1.0f), bRot, Vector3.one * 1.05f) == null)
                        {
                            Prop("Furniture/BedDouble", w * 0.5f, h - 1.0f, 180f, 1.05f);
                        }
                        Prop("Furniture/FmpNightstand", w * 0.5f + 0.92f, h - 0.55f, 0f, 1f);
                        Prop("Furniture/FmpWardrobe", 0.44f, h - 0.72f, 90f, 1f);
                        Prop("Furniture/Rug", w * 0.5f, h - 1.15f, 0f, 0.85f);
                        Prop("Furniture/FloorLamp", w - 0.52f, h - 0.52f, 0f, 1f);
                        Prop("Furniture/Armchair", 0.65f, 0.85f, 40f, 0.92f);
                        Prop("Characters/Female_Adult_04", 1.05f, 1.45f, 145f, 1f);
                    }
                    else if (label == "Restaurant")
                    {
                        if (Hotelium.Presentation.World.VisualPrefabLibrary.TrySpawn("Furniture/FmpStove", rGo.transform, new Vector3(1.1f, 0.056f, h - 0.52f), Quaternion.Euler(0f, 180f, 0f)) == null)
                        {
                            Prop("Furniture/KitchenCounter", 1.8f, h - 0.5f, 180f, 1f);
                        }
                        Prop("Furniture/KitchenCounter", 2.15f, h - 0.52f, 180f, 1f);
                        if (Hotelium.Presentation.World.VisualPrefabLibrary.TrySpawn("Furniture/FmpFridge", rGo.transform, new Vector3(3.4f, 0.056f, h - 0.55f), Quaternion.Euler(0f, 180f, 0f)) == null)
                        {
                            Prop("Furniture/Fridge", 3.4f, h - 0.55f, 180f, 1f);
                        }
                        Prop("Furniture/DiningTable", 1.2f, 1.4f, 0f, 0.95f);
                        Prop("Furniture/DiningChair", 0.6f, 1.4f, 90f, 0.95f);
                        Prop("Furniture/DiningChair", 1.8f, 1.4f, -90f, 0.95f);
                        Prop("Furniture/DiningTable", 3.1f, 1.4f, 0f, 0.95f);
                        Prop("Furniture/DiningChair", 2.5f, 1.4f, 90f, 0.95f);
                        Prop("Furniture/DiningChair", 3.7f, 1.4f, -90f, 0.95f);
                        Prop("Characters/Chef_Female_01", 1.8f, h - 1.1f, 180f, 1f);
                    }
                    else if (label == "Staff")
                    {
                        Prop("Furniture/Sofa3Seat", 1.6f, h - 0.75f, 0f, 0.92f);
                        Prop("Furniture/CoffeeTable", 1.6f, h - 1.55f, 0f, 0.92f);
                        Prop("Furniture/Bookshelf", 0.45f, 1.2f, 90f, 0.9f);
                        Prop("Furniture/Fridge", 3.1f, h - 0.55f, 180f, 0.95f);
                        Prop("Characters/Security_Male_01", 1.7f, 1.1f, 15f, 1f);
                    }
                }

                MakeRoom("Lobby", 4.5f, 0.5f, 4.0f, 3.8f, Hotelium.Presentation.World.RoomPalette.LoadPbrMaterial("PBR_LobbyMarble", new Vector2(1.8f, 1.8f)));
                MakeRoom("Guest1", 0.5f, 5.2f, 3.6f, 3.8f, Hotelium.Presentation.World.RoomPalette.LoadPbrMaterial("PBR_WoodFloor", new Vector2(1.6f, 1.6f)));
                MakeRoom("Guest2", 4.3f, 5.2f, 3.6f, 3.8f, Hotelium.Presentation.World.RoomPalette.LoadPbrMaterial("PBR_WoodFloor", new Vector2(1.6f, 1.6f)));
                MakeRoom("Restaurant", 8.9f, 0.5f, 4.6f, 3.8f, Hotelium.Presentation.World.RoomPalette.LoadPbrMaterial("PBR_WoodFloor", new Vector2(1.8f, 1.8f), new Color(0.75f, 0.60f, 0.48f)));
                MakeRoom("Staff", 8.9f, 5.2f, 4.0f, 3.8f, Hotelium.Presentation.World.RoomPalette.LoadPbrMaterial("PBR_StaffCarpet", new Vector2(1.8f, 1.8f)));

                // Corridor strip
                var corr = GameObject.CreatePrimitive(PrimitiveType.Cube);
                corr.transform.SetParent(stage.transform, false);
                corr.transform.localPosition = new Vector3(7.0f, 0.018f, 4.75f);
                corr.transform.localScale = new Vector3(13.0f, 0.036f, 0.9f);
                corr.GetComponent<Renderer>().sharedMaterial = Hotelium.Presentation.World.RoomPalette.LoadPbrMaterial("PBR_CorridorCarpet", new Vector2(6f, 0.8f));

                // Tick all Rocketbox animators so showcase renders natural idle poses (no T-pose)
                foreach (Animator anim in stage.GetComponentsInChildren<Animator>(true))
                {
                    anim.Update(0.08f);
                }

                // Showcase taxi parked in drop-off bay
                Hotelium.Presentation.World.VisualPrefabLibrary.TrySpawn("Vehicles/TaxiPrefab", stage.transform, new Vector3(6.5f, -0.06f, -2.85f), Quaternion.identity);

                var cam = UnityEngine.Camera.main;
                if (cam == null) return;
                cam.allowHDR = true;
                var prevPos = cam.transform.position;
                var prevRot = cam.transform.rotation;
                var prevFov = cam.fieldOfView;
                var prevRt = cam.targetTexture;
                bool prevAsync = ShaderUtil.allowAsyncCompilation;
                ShaderUtil.allowAsyncCompilation = false;

                void RenderShot(Vector3 focus, float yaw, float pitch, float dist, float fov, string file)
                {
                    Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
                    cam.transform.rotation = rot;
                    cam.transform.position = focus - rot * Vector3.forward * dist;
                    cam.fieldOfView = fov;
                    var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
                    cam.targetTexture = rt;
                    cam.Render();
                    cam.Render();
                    RenderTexture prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                    tex.Apply();
                    RenderTexture.active = prev;
                    cam.targetTexture = null;
                    File.WriteAllBytes(Path.Combine(outputDir, file), tex.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(tex);
                    UnityEngine.Object.DestroyImmediate(rt);
                }

                try
                {
                    // Warm interior point lights so evening showcase glows like Big Ambitions
                    var lightPositions = new[]
                    {
                        new Vector3(6.5f, 1.65f, 2.4f),
                        new Vector3(2.3f, 1.65f, 7.1f),
                        new Vector3(6.1f, 1.65f, 7.1f),
                        new Vector3(11.2f, 1.65f, 2.4f),
                        new Vector3(10.9f, 1.65f, 7.1f),
                    };
                    var showLights = new List<Light>();
                    for (int li = 0; li < lightPositions.Length; li++)
                    {
                        var lGo = new GameObject("ShowcaseRoomLight_" + li);
                        lGo.transform.SetParent(stage.transform, false);
                        lGo.transform.localPosition = lightPositions[li];
                        var pt = lGo.AddComponent<Light>();
                        pt.type = LightType.Point;
                        pt.color = new Color(1.0f, 0.85f, 0.60f, 1f);
                        pt.range = 6.2f;
                        pt.intensity = 0f;
                        pt.shadows = LightShadows.None;
                        showLights.Add(pt);
                    }

                    var dn = UnityEngine.Object.FindAnyObjectByType<Hotelium.Presentation.World.DayNightController>();
                    if (dn != null) dn.ForceApplyHour(14.5f);
                    RenderShot(new Vector3(6.8f, 0.2f, 2.8f), 28f, 38f, 22.0f, 30f, "06_showcase_day.png");
                    RenderShot(new Vector3(6.4f, 0.4f, 2.2f), 26f, 30f, 10.5f, 32f, "07_showcase_closeup.png");

                    for (int li = 0; li < showLights.Count; li++) showLights[li].intensity = 2.4f;
                    if (dn != null) dn.ForceApplyHour(19.75f);
                    RenderShot(new Vector3(6.8f, 0.2f, 2.8f), 28f, 38f, 22.0f, 30f, "08_showcase_evening.png");
                }
                finally
                {
                    ShaderUtil.allowAsyncCompilation = prevAsync;
                    cam.targetTexture = prevRt;
                    cam.transform.position = prevPos;
                    cam.transform.rotation = prevRot;
                    cam.fieldOfView = prevFov;
                }

                Debug.Log("[Hotelium] Captured 06_showcase_day.png, 07_showcase_closeup.png, and 08_showcase_evening.png");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(stage);
            }
        }

        private static void EnsureUrpMaterials(GameObject root, Shader litShader, string matOutDir)
        {
            EnsureFolder(matOutDir);
            var cache = new Dictionary<Material, Material>();
            int idx = 0;

            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material srcMat = mats[i];
                    if (srcMat == null) continue;
                    string sName = srcMat.shader != null ? srcMat.shader.name : string.Empty;
                    if (sName == "Universal Render Pipeline/Lit")
                    {
                        continue;
                    }

                    if (!cache.TryGetValue(srcMat, out Material replacement))
                    {
                        string rawName = string.IsNullOrEmpty(srcMat.name) ? ("Mat_" + idx++) : srcMat.name;
                        string safeName = rawName.Replace("/", "_").Replace(":", "_").Replace(" ", "_");
                        string outPath = matOutDir + "/" + safeName + ".mat";
                        replacement = AssetDatabase.LoadAssetAtPath<Material>(outPath);
                        if (replacement == null)
                        {
                            replacement = new Material(litShader) { name = safeName };
                            AssetDatabase.CreateAsset(replacement, outPath);
                        }
                        else
                        {
                            replacement.shader = litShader;
                        }

                        // Map both standard Unity and glTFast shader property names to URP Lit
                        Texture baseTex = GetFirstTexture(srcMat, "_BaseMap", "baseColorTexture", "_MainTex");
                        Color baseCol = GetFirstColor(srcMat, Color.white, "_BaseColor", "baseColorFactor", "_Color");
                        Texture normTex = GetFirstTexture(srcMat, "_BumpMap", "normalTexture");
                        float metallic = GetFirstFloat(srcMat, 0f, "_Metallic", "metallicFactor");
                        float smoothness = srcMat.HasProperty("roughnessFactor")
                            ? Mathf.Clamp01(1f - srcMat.GetFloat("roughnessFactor")) * 0.65f
                            : GetFirstFloat(srcMat, 0.25f, "_Smoothness", "_Glossiness");

                        // If glTFast uses metallicRoughnessTexture without explicit roughnessFactor, keep matte/satin default
                        if (srcMat.HasProperty("metallicRoughnessTexture") && srcMat.GetTexture("metallicRoughnessTexture") != null && !srcMat.HasProperty("_Smoothness"))
                        {
                            smoothness = 0.25f;
                        }

                        replacement.SetColor("_BaseColor", baseCol);
                        replacement.SetTexture("_BaseMap", baseTex);
                        replacement.SetFloat("_Metallic", Mathf.Clamp01(metallic));
                        replacement.SetFloat("_Smoothness", Mathf.Clamp01(smoothness));

                        if (normTex != null)
                        {
                            replacement.SetTexture("_BumpMap", normTex);
                            replacement.SetFloat("_BumpScale", 0.7f);
                            replacement.EnableKeyword("_NORMALMAP");
                        }
                        else
                        {
                            replacement.SetTexture("_BumpMap", null);
                            replacement.DisableKeyword("_NORMALMAP");
                        }

                        // Handle foliage / cutout transparency
                        string lower = (rawName + " " + (baseTex != null ? baseTex.name : "")).ToLowerInvariant();
                        bool isAlphaMask = lower.Contains("leaf") || lower.Contains("leaves") || lower.Contains("foliage") ||
                            (srcMat.HasProperty("_AlphaClip") && srcMat.GetFloat("_AlphaClip") > 0.5f) ||
                            (srcMat.HasProperty("_Cutoff") && srcMat.IsKeywordEnabled("_ALPHATEST_ON"));
                        if (isAlphaMask)
                        {
                            replacement.SetFloat("_AlphaClip", 1f);
                            replacement.SetFloat("_Cutoff", 0.35f);
                            replacement.SetFloat("_Cull", (float)CullMode.Off);
                            replacement.renderQueue = (int)RenderQueue.AlphaTest;
                            replacement.EnableKeyword("_ALPHATEST_ON");
                        }
                        else
                        {
                            replacement.SetFloat("_AlphaClip", 0f);
                            replacement.SetFloat("_Cull", (float)CullMode.Back);
                            replacement.renderQueue = (int)RenderQueue.Geometry;
                            replacement.DisableKeyword("_ALPHATEST_ON");
                        }

                        // Keep subtle glass translucency if material is clearly glass
                        if (lower.Contains("glass") && !lower.Contains("hour"))
                        {
                            replacement.SetColor("_BaseColor", new Color(0.55f, 0.68f, 0.78f, 1f));
                            replacement.SetFloat("_Smoothness", 0.85f);
                            replacement.SetFloat("_Metallic", 0.1f);
                        }

                        EditorUtility.SetDirty(replacement);
                        cache[srcMat] = replacement;
                        Debug.Log($"[Hotelium] Converted mat '{rawName}' (shader='{sName}') -> URP Lit (tex={(baseTex != null ? baseTex.name : "none")})");
                    }

                    mats[i] = replacement;
                    changed = true;
                }

                if (changed)
                {
                    r.sharedMaterials = mats;
                }
            }
        }

        private static Texture GetFirstTexture(Material mat, params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                if (mat.HasProperty(names[i]))
                {
                    Texture t = mat.GetTexture(names[i]);
                    if (t != null) return t;
                }
            }
            return null;
        }

        private static Color GetFirstColor(Material mat, Color fallback, params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                if (mat.HasProperty(names[i]))
                {
                    return mat.GetColor(names[i]);
                }
            }
            return fallback;
        }

        private static float GetFirstFloat(Material mat, float fallback, params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                if (mat.HasProperty(names[i]))
                {
                    return mat.GetFloat(names[i]);
                }
            }
            return fallback;
        }

        private static void BuildCharacterAssets(Shader litShader)
        {
            // 1. Configure normal maps under Rocketbox avatars
            string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { RocketboxAvatarsRoot });
            foreach (string guid in texGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                string lower = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                bool isNormal = lower.Contains("_normal");
                bool dirty = false;
                if (isNormal && imp.textureType != TextureImporterType.NormalMap) { imp.textureType = TextureImporterType.NormalMap; dirty = true; }
                if (imp.maxTextureSize != 1024) { imp.maxTextureSize = 1024; dirty = true; }
                if (dirty) imp.SaveAndReimport();
            }

            // 2. Configure avatar FBXs as Humanoid
            var avatarMap = new Dictionary<string, Avatar>();
            foreach (string avatarName in AvatarNames)
            {
                string fbxPath = $"{RocketboxAvatarsRoot}/{avatarName}/{avatarName}.fbx";
                var imp = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (imp == null)
                {
                    Debug.LogWarning("[Hotelium] Missing avatar FBX: " + fbxPath);
                    continue;
                }

                bool dirty = false;
                if (imp.animationType != ModelImporterAnimationType.Human) { imp.animationType = ModelImporterAnimationType.Human; dirty = true; }
                if (imp.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel) { imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; dirty = true; }
                if (imp.importBlendShapes) { imp.importBlendShapes = false; dirty = true; }
                if (imp.importCameras) { imp.importCameras = false; dirty = true; }
                if (imp.importLights) { imp.importLights = false; dirty = true; }
                if (imp.materialImportMode != ModelImporterMaterialImportMode.ImportStandard) { imp.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; dirty = true; }
                if (dirty) imp.SaveAndReimport();

                foreach (UnityEngine.Object obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
                {
                    if (obj is Avatar av)
                    {
                        avatarMap[avatarName] = av;
                        break;
                    }
                }
            }

            avatarMap.TryGetValue("Business_Female_01", out Avatar femaleAvatar);
            avatarMap.TryGetValue("Business_Male_01", out Avatar maleAvatar);

            // 3. Configure animation FBXs copying source avatars + looping + baked root
            ConfigureAnimationFbxs(femaleAvatar, maleAvatar);

            // 4. Build shared AnimatorController
            AnimatorController controller = BuildCharacterAnimatorController();

            // 5. Build normalized URP character prefabs
            int builtCount = 0;
            foreach (string avatarName in AvatarNames)
            {
                string fbxPath = $"{RocketboxAvatarsRoot}/{avatarName}/{avatarName}.fbx";
                GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
                if (src == null) continue;

                string texDir = $"{RocketboxAvatarsRoot}/{avatarName}/Textures";
                string matDir = $"{CharacterMaterialsRoot}/{avatarName}";
                EnsureFolder(matDir);

                Dictionary<string, Material> roleMats = BuildAvatarMaterials(avatarName, texDir, matDir, litShader);

                GameObject root = new GameObject(avatarName);
                try
                {
                    GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(src);
                    model.name = "Model";
                    model.transform.SetParent(root.transform, false);
                    model.transform.localPosition = Vector3.zero;
                    model.transform.localRotation = Quaternion.identity;
                    model.transform.localScale = Vector3.one;

                    foreach (Collider col in root.GetComponentsInChildren<Collider>(true))
                    {
                        UnityEngine.Object.DestroyImmediate(col);
                    }

                    AssignAvatarMaterials(model, roleMats);

                    Bounds b = CalculateCombinedBounds(model);
                    float h = Mathf.Max(0.1f, b.size.y);
                    float scale = 0.96f / h;
                    model.transform.localScale = Vector3.one * scale;
                    b = CalculateCombinedBounds(model);
                    model.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z);

                    Animator anim = model.GetComponent<Animator>();
                    if (anim == null) anim = model.AddComponent<Animator>();
                    if (avatarMap.TryGetValue(avatarName, out Avatar av))
                    {
                        anim.avatar = av;
                    }
                    anim.runtimeAnimatorController = controller;
                    anim.applyRootMotion = false;
                    anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

                    string prefabPath = $"{CharacterPrefabsDir}/{avatarName}.prefab";
                    PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                    builtCount++;
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }
            }

            Debug.Log($"[Hotelium] Built {builtCount} Rocketbox character prefabs + animator controller.");
        }

        private static Dictionary<string, Material> BuildAvatarMaterials(string avatarName, string texDir, string matDir, Shader litShader)
        {
            var result = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);

            Texture2D bodyCol = FindTextureByKeywords(texDir, "_body_color");
            Texture2D bodyNorm = FindTextureByKeywords(texDir, "_body_normal");
            if (bodyCol != null) result["body"] = UpsertCharacterMat($"{matDir}/{avatarName}_Body.mat", litShader, bodyCol, bodyNorm, false, 0.22f);

            Texture2D headCol = FindTextureByKeywords(texDir, "_head_color");
            Texture2D headNorm = FindTextureByKeywords(texDir, "_head_normal");
            if (headCol != null) result["head"] = UpsertCharacterMat($"{matDir}/{avatarName}_Head.mat", litShader, headCol, headNorm, false, 0.24f);

            Texture2D opCol = FindTextureByKeywords(texDir, "_opacity_color");
            if (opCol != null) result["opacity"] = UpsertCharacterMat($"{matDir}/{avatarName}_Opacity.mat", litShader, opCol, null, true, 0.16f);

            Texture2D equipCol = FindTextureByKeywords(texDir, "_equipment_color");
            Texture2D equipNorm = FindTextureByKeywords(texDir, "_equipment_normal");
            if (equipCol != null) result["equipment"] = UpsertCharacterMat($"{matDir}/{avatarName}_Equipment.mat", litShader, equipCol, equipNorm, false, 0.28f);

            Texture2D glassCol = FindTextureByKeywords(texDir, "_glasses_opacity_color");
            Texture2D glassNorm = FindTextureByKeywords(texDir, "_glasses_normal");
            if (glassCol != null) result["glasses"] = UpsertCharacterMat($"{matDir}/{avatarName}_Glasses.mat", litShader, glassCol, glassNorm, true, 0.65f);

            return result;
        }

        private static Material UpsertCharacterMat(string matPath, Shader litShader, Texture2D albedo, Texture2D normal, bool alphaClip, float smoothness)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(litShader) { name = Path.GetFileNameWithoutExtension(matPath) };
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = litShader;
            }

            mat.SetColor("_BaseColor", Color.white);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", smoothness);

            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", 0.7f);
                mat.EnableKeyword("_NORMALMAP");
            }
            else
            {
                mat.SetTexture("_BumpMap", null);
                mat.DisableKeyword("_NORMALMAP");
            }

            if (alphaClip)
            {
                mat.SetFloat("_AlphaClip", 1f);
                mat.SetFloat("_Cutoff", 0.45f);
                mat.SetFloat("_Cull", (float)CullMode.Off);
                mat.SetFloat("_Surface", 0f);
                mat.renderQueue = (int)RenderQueue.AlphaTest;
                mat.EnableKeyword("_ALPHATEST_ON");
            }
            else
            {
                mat.SetFloat("_AlphaClip", 0f);
                mat.SetFloat("_Cull", (float)CullMode.Back);
                mat.SetFloat("_Surface", 0f);
                mat.renderQueue = (int)RenderQueue.Geometry;
                mat.DisableKeyword("_ALPHATEST_ON");
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void AssignAvatarMaterials(GameObject model, Dictionary<string, Material> roleMats)
        {
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    string mName = (mats[i] != null ? mats[i].name : r.name).ToLowerInvariant();
                    Material chosen = null;

                    if (mName.Contains("glass") && roleMats.TryGetValue("glasses", out Material gMat)) chosen = gMat;
                    else if ((mName.Contains("hair") || mName.Contains("opacity") || mName.Contains("eyelash") || mName.Contains("brow")) && roleMats.TryGetValue("opacity", out Material oMat)) chosen = oMat;
                    else if ((mName.Contains("equip") || mName.Contains("hat") || mName.Contains("belt") || mName.Contains("cap")) && roleMats.TryGetValue("equipment", out Material eMat)) chosen = eMat;
                    else if ((mName.Contains("head") || mName.Contains("face") || mName.Contains("eye") || mName.Contains("teeth") || mName.Contains("tongue")) && roleMats.TryGetValue("head", out Material hMat)) chosen = hMat;
                    else if (roleMats.TryGetValue("body", out Material bMat)) chosen = bMat;

                    if (chosen != null)
                    {
                        mats[i] = chosen;
                        changed = true;
                    }
                }

                if (changed)
                {
                    r.sharedMaterials = mats;
                }
            }
        }

        private static void ConfigureAnimationFbxs(Avatar femaleAvatar, Avatar maleAvatar)
        {
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { RocketboxAnimsRoot });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) continue;
                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                if (imp == null) continue;

                string fname = Path.GetFileName(path).ToLowerInvariant();
                Avatar srcAv = fname.StartsWith("f_") ? femaleAvatar : maleAvatar;

                imp.animationType = ModelImporterAnimationType.Human;
                imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                imp.sourceAvatar = null;

                imp.importBlendShapes = false;
                imp.importCameras = false;
                imp.importLights = false;

                ModelImporterClipAnimation[] clips = imp.defaultClipAnimations;
                if (clips != null && clips.Length > 0)
                {
                    for (int i = 0; i < clips.Length; i++)
                    {
                        clips[i].loopTime = true;
                        clips[i].lockRootRotation = true;
                        clips[i].lockRootHeightY = true;
                        clips[i].lockRootPositionXZ = true;
                        clips[i].keepOriginalOrientation = true;
                        clips[i].keepOriginalPositionY = true;
                        clips[i].keepOriginalPositionXZ = true;
                    }
                    imp.clipAnimations = clips;
                }

                imp.SaveAndReimport();
            }
        }

        private static AnimatorController BuildCharacterAnimatorController()
        {
            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), AnimatorControllerPath)))
            {
                AssetDatabase.DeleteAsset(AnimatorControllerPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsWorking", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsSitting", AnimatorControllerParameterType.Bool);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState idle = sm.AddState("Idle");
            AnimatorState walk = sm.AddState("Walk");
            AnimatorState sit = sm.AddState("Sit");
            AnimatorState work = sm.AddState("Work");

            idle.motion = LoadAnimClip("m_idle_neutral_01.max.fbx");
            walk.motion = LoadAnimClip("m_walk_neutral_01.max.fbx");
            sit.motion = LoadAnimClip("m_sit_chair_idle_neutral_01.max.fbx");
            work.motion = LoadAnimClip("m_work_table.max.fbx");
            sm.defaultState = idle;

            // Idle <-> Walk
            var i2w = idle.AddTransition(walk);
            i2w.hasExitTime = false; i2w.duration = 0.15f;
            i2w.AddCondition(AnimatorConditionMode.Greater, 0.15f, "Speed");

            var w2i = walk.AddTransition(idle);
            w2i.hasExitTime = false; w2i.duration = 0.15f;
            w2i.AddCondition(AnimatorConditionMode.Less, 0.15f, "Speed");

            // Idle <-> Sit
            var i2s = idle.AddTransition(sit);
            i2s.hasExitTime = false; i2s.duration = 0.15f;
            i2s.AddCondition(AnimatorConditionMode.If, 0f, "IsSitting");

            var s2i = sit.AddTransition(idle);
            s2i.hasExitTime = false; s2i.duration = 0.15f;
            s2i.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsSitting");

            // Idle <-> Work
            var i2wk = idle.AddTransition(work);
            i2wk.hasExitTime = false; i2wk.duration = 0.15f;
            i2wk.AddCondition(AnimatorConditionMode.If, 0f, "IsWorking");

            var wk2i = work.AddTransition(idle);
            wk2i.hasExitTime = false; wk2i.duration = 0.15f;
            wk2i.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsWorking");

            // Walk <-> Sit / Work safety transitions
            var wk2w = work.AddTransition(walk);
            wk2w.hasExitTime = false; wk2w.duration = 0.15f;
            wk2w.AddCondition(AnimatorConditionMode.Greater, 0.15f, "Speed");

            var s2w = sit.AddTransition(walk);
            s2w.hasExitTime = false; s2w.duration = 0.15f;
            s2w.AddCondition(AnimatorConditionMode.Greater, 0.15f, "Speed");

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimationClip LoadAnimClip(string fbxFileName)
        {
            string path = $"{RocketboxAnimsRoot}/{fbxFileName}";
            foreach (UnityEngine.Object obj in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                {
                    return clip;
                }
            }

            Debug.LogWarning("[Hotelium] Missing AnimationClip inside " + path);
            return null;
        }

        private static Texture2D FindTextureByKeywords(string folderAssetPath, params string[] keywords)
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folderAssetPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string lower = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                for (int i = 0; i < keywords.Length; i++)
                {
                    if (lower.Contains(keywords[i]))
                    {
                        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    }
                }
            }

            return null;
        }

        private static Bounds CalculateCombinedBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            Bounds bounds = new Bounds(root.transform.position, Vector3.zero);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                if (!hasBounds)
                {
                    bounds = renderers[i].bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return bounds;
        }

        private static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            string[] parts = assetPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}

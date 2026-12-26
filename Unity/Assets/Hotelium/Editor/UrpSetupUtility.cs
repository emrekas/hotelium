using System.IO;
using Hotelium.Presentation.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Hotelium.Editor
{
    /// <summary>
    /// Creates and binds Hotelium's URP 17.7 renderer/pipeline assets, Volume post-processing profile,
    /// gradient skybox material, trilight ambient lighting, and Main Camera FXAA/post-proc flags.
    /// </summary>
    public static class UrpSetupUtility
    {
        private const string RenderingFolder = "Assets/Hotelium/Rendering";
        private const string ResourcesFolder = "Assets/Resources";
        private const string ResourcesMaterialsFolder = ResourcesFolder + "/Materials";
        private const string RendererAssetPath = RenderingFolder + "/HoteliumUrpRenderer.asset";
        private const string PipelineAssetPath = RenderingFolder + "/HoteliumUrpAsset.asset";
        private const string VolumeProfilePath = RenderingFolder + "/HoteliumVolumeProfile.asset";
        private const string SkyboxMaterialPath = RenderingFolder + "/HoteliumSkybox.mat";
        private const string ScenePath = "Assets/Hotelium/Scenes/Main.unity";
        private const string DefaultPostProcessDataPath =
            "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset";

        private static readonly string[] RequiredIncludedShaders =
        {
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Unlit",
            "Universal Render Pipeline/Particles/Unlit",
            "Skybox/Procedural",
            "UI/Default"
        };

        [MenuItem("Hotelium/Configure URP & Post-Processing")]
        public static void ConfigureUrpAndPostProcessing()
        {
            EnsureFolder("Assets/Hotelium", "Rendering");

            UniversalRendererData rendererData = EnsureRendererData();
            UniversalRenderPipelineAsset urpAsset = EnsurePipelineAsset(rendererData);
            AssignPipelineToGraphicsAndQuality(urpAsset);

            EnsureResourceMaterialTemplates();
            EnsureAlwaysIncludedShaders();

            VolumeProfile profile = EnsureVolumeProfile();
            Material skyboxMat = EnsureSkyboxMaterial();

            ApplyToScene(profile, skyboxMat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Hotelium] URP 17.7, template Materials, Always Included Shaders, Volume, and skybox configured.");
        }

        private static void EnsureResourceMaterialTemplates()
        {
            EnsureFolder("Assets", "Resources");
            EnsureFolder(ResourcesFolder, "Materials");

            UpsertTemplateMaterial(
                ResourcesMaterialsFolder + "/HoteliumLitOpaque.mat",
                "Universal Render Pipeline/Lit",
                "HoteliumLitOpaque",
                mat =>
                {
                    ConfigureOpaqueTemplate(mat);
                    mat.enableInstancing = true;
                    mat.DisableKeyword("_EMISSION");
                });

            UpsertTemplateMaterial(
                ResourcesMaterialsFolder + "/HoteliumLitEmissive.mat",
                "Universal Render Pipeline/Lit",
                "HoteliumLitEmissive",
                mat =>
                {
                    ConfigureOpaqueTemplate(mat);
                    mat.enableInstancing = true;
                    mat.EnableKeyword("_EMISSION");
                    if (mat.HasProperty("_EmissionColor"))
                    {
                        mat.SetColor("_EmissionColor", Color.black);
                    }
                });

            UpsertTemplateMaterial(
                ResourcesMaterialsFolder + "/HoteliumLitTransparent.mat",
                "Universal Render Pipeline/Lit",
                "HoteliumLitTransparent",
                mat =>
                {
                    ConfigureTransparentTemplate(mat);
                    mat.enableInstancing = true;
                });

            UpsertTemplateMaterial(
                ResourcesMaterialsFolder + "/HoteliumUnlitTransparent.mat",
                "Universal Render Pipeline/Unlit",
                "HoteliumUnlitTransparent",
                mat =>
                {
                    ConfigureTransparentTemplate(mat);
                    mat.enableInstancing = true;
                });
        }

        private static void UpsertTemplateMaterial(
            string assetPath,
            string shaderName,
            string matName,
            System.Action<Material> configure)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError("[Hotelium] UrpSetupUtility: Shader not found: " + shaderName);
                return;
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null)
            {
                mat = new Material(shader) { name = matName };
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            configure(mat);
            EditorUtility.SetDirty(mat);
        }

        private static void ConfigureOpaqueTemplate(Material mat)
        {
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
            if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 0f);
            if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 1);
            if (mat.HasProperty("_Cull")) mat.SetInt("_Cull", 2);
            if (mat.HasProperty("_ReceiveShadows")) mat.SetFloat("_ReceiveShadows", 1f);
            if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)BlendMode.One);
            if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)BlendMode.Zero);
            mat.SetOverrideTag("RenderType", "Opaque");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Geometry;
        }

        private static void ConfigureTransparentTemplate(Material mat)
        {
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
            if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 0f);
            if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 0);
            if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }

        private static void EnsureAlwaysIncludedShaders()
        {
            Object[] graphicsAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (graphicsAssets == null || graphicsAssets.Length == 0 || graphicsAssets[0] == null)
            {
                Debug.LogError("[Hotelium] UrpSetupUtility: Could not load ProjectSettings/GraphicsSettings.asset.");
                return;
            }

            var so = new SerializedObject(graphicsAssets[0]);
            SerializedProperty list = so.FindProperty("m_AlwaysIncludedShaders");
            if (list == null || !list.isArray)
            {
                Debug.LogError("[Hotelium] UrpSetupUtility: m_AlwaysIncludedShaders property not found.");
                return;
            }

            var existing = new System.Collections.Generic.HashSet<Object>();
            for (int i = 0; i < list.arraySize; i++)
            {
                Object obj = list.GetArrayElementAtIndex(i).objectReferenceValue;
                if (obj != null)
                {
                    existing.Add(obj);
                }
            }

            for (int i = 0; i < RequiredIncludedShaders.Length; i++)
            {
                Shader sh = Shader.Find(RequiredIncludedShaders[i]);
                if (sh == null || existing.Contains(sh))
                {
                    continue;
                }

                int nextIdx = list.arraySize;
                list.InsertArrayElementAtIndex(nextIdx);
                list.GetArrayElementAtIndex(nextIdx).objectReferenceValue = sh;
                existing.Add(sh);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(graphicsAssets[0]);
        }

        private static void EnsureFolder(string parent, string childName)
        {
            string full = parent + "/" + childName;
            if (!AssetDatabase.IsValidFolder(full))
            {
                AssetDatabase.CreateFolder(parent, childName);
            }
        }

        private static UniversalRendererData EnsureRendererData()
        {
            UniversalRendererData data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererAssetPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(data, RendererAssetPath);
            }

            if (data.postProcessData == null)
            {
                data.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(DefaultPostProcessDataPath);
            }

            // Switch to Forward+ (clustered light loop) so >8 point lights never pop or flicker while panning.
            var rendererSo = new SerializedObject(data);
            SetInt(rendererSo, "m_RenderingMode", (int)RenderingMode.ForwardPlus);
            SetInt(rendererSo, "m_DepthPrimingMode", (int)DepthPrimingMode.Disabled);
            rendererSo.ApplyModifiedPropertiesWithoutUndo();

            EnsureSsaoFeature(data);

            ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath);
            data.SetDirty();
            EditorUtility.SetDirty(data);
            return data;
        }

        private static void EnsureSsaoFeature(UniversalRendererData data)
        {
            System.Type ssaoType = typeof(UniversalRendererData).Assembly.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion");
            if (ssaoType == null)
            {
                Debug.LogWarning("[Hotelium] URP ScreenSpaceAmbientOcclusion type not found; skipping SSAO setup.");
                return;
            }

            ScriptableRendererFeature existing = null;
            if (data.rendererFeatures != null)
            {
                for (int i = 0; i < data.rendererFeatures.Count; i++)
                {
                    if (data.rendererFeatures[i] != null && data.rendererFeatures[i].GetType() == ssaoType)
                    {
                        existing = data.rendererFeatures[i];
                        break;
                    }
                }
            }

            if (existing == null)
            {
                existing = ScriptableObject.CreateInstance(ssaoType) as ScriptableRendererFeature;
                if (existing == null)
                {
                    return;
                }

                existing.name = "ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(existing, data);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(existing, out _, out long localId);

                var dataSo = new SerializedObject(data);
                SerializedProperty featuresProp = dataSo.FindProperty("m_RendererFeatures");
                SerializedProperty mapProp = dataSo.FindProperty("m_RendererFeatureMap");
                if (featuresProp != null && featuresProp.isArray)
                {
                    int idx = featuresProp.arraySize;
                    featuresProp.InsertArrayElementAtIndex(idx);
                    featuresProp.GetArrayElementAtIndex(idx).objectReferenceValue = existing;
                    if (mapProp != null && mapProp.isArray)
                    {
                        mapProp.InsertArrayElementAtIndex(idx);
                        mapProp.GetArrayElementAtIndex(idx).longValue = localId;
                    }
                }

                dataSo.ApplyModifiedPropertiesWithoutUndo();
            }

            existing.SetActive(true);
            var ssaoSo = new SerializedObject(existing);
            SerializedProperty settings = ssaoSo.FindProperty("m_Settings");
            if (settings != null)
            {
                SetFloat(settings, "Intensity", 0.48f);
                SetFloat(settings, "Radius", 0.36f);
                SetFloat(settings, "DirectLightingStrength", 0.25f);
                SetBool(settings, "Downsample", false);
                SetBool(settings, "AfterOpaque", false);
                SetInt(settings, "Source", 0); // DepthNormals
                SetInt(settings, "NormalSamples", 1); // Medium
                SetInt(settings, "Samples", 1); // Medium
            }

            ssaoSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(existing);
        }

        private static void SetFloat(SerializedProperty parent, string name, float value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.floatValue = value;
        }

        private static void SetBool(SerializedProperty parent, string name, bool value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.boolValue = value;
        }

        private static void SetInt(SerializedProperty parent, string name, int value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.intValue = value;
        }

        private static UniversalRenderPipelineAsset EnsurePipelineAsset(UniversalRendererData rendererData)
        {
            UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            if (asset == null)
            {
                asset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(asset, PipelineAssetPath);
            }

            asset.supportsHDR = true;
            asset.mainLightShadowmapResolution = 2048;
            asset.shadowDistance = 56f;
            asset.shadowCascadeCount = 4;
            asset.shadowDepthBias = 0.55f;
            asset.shadowNormalBias = 0.55f;
            asset.msaaSampleCount = 4;

            // supportsMainLightShadows, supportsSoftShadows, softShadowQuality & additional light settings have internal setters in URP 17.7.
            var so = new SerializedObject(asset);
            SetBool(so, "m_SupportsHDR", true);
            SetBool(so, "m_MainLightShadowsSupported", true);
            SetBool(so, "m_AnyShadowsSupported", true);
            SetBool(so, "m_SoftShadowsSupported", true);
            SetInt(so, "m_SoftShadowQuality", (int)SoftShadowQuality.High);
            SetInt(so, "m_MSAA", 4);
            SetFloat(so, "m_ShadowDistance", 56f);
            SetInt(so, "m_ShadowCascadeCount", 4);
            SetFloat(so, "m_ShadowDepthBias", 0.55f);
            SetFloat(so, "m_ShadowNormalBias", 0.55f);
            SetInt(so, "m_MainLightShadowmapResolution", 2048);
            SetInt(so, "m_AdditionalLightsRenderingMode", (int)LightRenderingMode.PerPixel);
            SetInt(so, "m_AdditionalLightsPerObjectLimit", 8);

            SerializedProperty rendererList = so.FindProperty("m_RendererDataList");
            if (rendererList != null && rendererList.isArray && rendererList.arraySize > 0)
            {
                rendererList.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void AssignPipelineToGraphicsAndQuality(UniversalRenderPipelineAsset urpAsset)
        {
            GraphicsSettings.defaultRenderPipeline = urpAsset;

            string[] names = QualitySettings.names;
            int originalLevel = QualitySettings.GetQualityLevel();
            for (int i = 0; i < names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }

            if (originalLevel >= 0 && originalLevel < names.Length)
            {
                QualitySettings.SetQualityLevel(originalLevel, false);
            }
        }

        private static VolumeProfile EnsureVolumeProfile()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
            }

            Tonemapping tonemapping = GetOrAddComponent<Tonemapping>(profile);
            tonemapping.active = true;
            tonemapping.mode.Override(TonemappingMode.ACES);
            EditorUtility.SetDirty(tonemapping);

            Bloom bloom = GetOrAddComponent<Bloom>(profile);
            bloom.active = true;
            bloom.intensity.Override(0.18f);
            bloom.threshold.Override(1.15f);
            EditorUtility.SetDirty(bloom);

            Vignette vignette = GetOrAddComponent<Vignette>(profile);
            vignette.active = true;
            vignette.intensity.Override(0.14f);
            vignette.smoothness.Override(0.45f);
            EditorUtility.SetDirty(vignette);

            ColorAdjustments colorAdj = GetOrAddComponent<ColorAdjustments>(profile);
            colorAdj.active = true;
            colorAdj.saturation.Override(-8f);
            colorAdj.contrast.Override(6f);
            colorAdj.postExposure.Override(0.06f);
            EditorUtility.SetDirty(colorAdj);

            WhiteBalance whiteBalance = GetOrAddComponent<WhiteBalance>(profile);
            whiteBalance.active = true;
            whiteBalance.temperature.Override(2f);
            EditorUtility.SetDirty(whiteBalance);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static T GetOrAddComponent<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T existing) && existing != null)
            {
                return existing;
            }

            T added = profile.Add<T>(true);
            if (!AssetDatabase.Contains(added))
            {
                AssetDatabase.AddObjectToAsset(added, profile);
            }

            return added;
        }

        private static Material EnsureSkyboxMaterial()
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(SkyboxMaterialPath);
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader == null)
            {
                skyShader = RoomPalette.FindUnlitShader();
            }

            if (mat == null)
            {
                mat = new Material(skyShader)
                {
                    name = "HoteliumSkybox"
                };
                AssetDatabase.CreateAsset(mat, SkyboxMaterialPath);
            }
            else if (mat.shader != skyShader)
            {
                mat.shader = skyShader;
            }

            if (mat.HasProperty("_SkyTint"))
            {
                mat.SetColor("_SkyTint", RoomPalette.SkyZenithColor); // #5FA8DC
            }

            if (mat.HasProperty("_HorizonColor"))
            {
                mat.SetColor("_HorizonColor", RoomPalette.SkyHorizonColor); // #D8ECF8
            }

            if (mat.HasProperty("_GroundColor"))
            {
                mat.SetColor("_GroundColor", RoomPalette.GrassColor); // #79C253
            }

            if (mat.HasProperty("_AtmosphereThickness"))
            {
                mat.SetFloat("_AtmosphereThickness", 0.85f);
            }

            if (mat.HasProperty("_Exposure"))
            {
                mat.SetFloat("_Exposure", 1.18f);
            }

            if (mat.HasProperty("_SunDisk"))
            {
                mat.SetFloat("_SunDisk", 1f);
            }

            if (mat.HasProperty("_SunSize"))
            {
                mat.SetFloat("_SunSize", 0.03f);
            }

            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", RoomPalette.SkyHorizonColor);
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void ApplyToScene(VolumeProfile profile, Material skyboxMat)
        {
            Scene activeScene = SceneManager.GetActiveScene();
            bool shouldOpenMain = File.Exists(ScenePath) && activeScene.path != ScenePath;
            Scene targetScene = shouldOpenMain
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : activeScene;

            if (!targetScene.IsValid())
            {
                Debug.LogWarning("[Hotelium] No valid scene open; skipping Volume/Camera scene wiring.");
                return;
            }

            Volume globalVol = null;
            Volume[] existingVolumes = Object.FindObjectsByType<Volume>();
            for (int i = 0; i < existingVolumes.Length; i++)
            {
                if (existingVolumes[i].isGlobal)
                {
                    globalVol = existingVolumes[i];
                    break;
                }
            }

            if (globalVol == null)
            {
                var volGo = new GameObject("Global Volume");
                globalVol = volGo.AddComponent<Volume>();
            }

            globalVol.isGlobal = true;
            globalVol.priority = 0f;
            globalVol.weight = 1f;
            globalVol.sharedProfile = profile;
            EditorUtility.SetDirty(globalVol);

            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam != null)
            {
                mainCam.allowHDR = true;
                mainCam.clearFlags = CameraClearFlags.Skybox;
                mainCam.backgroundColor = RoomPalette.SkyDayColor;
                mainCam.nearClipPlane = mainCam.orthographic ? -60f : 1.2f;
                mainCam.farClipPlane = mainCam.orthographic ? 200f : 180f;

                UniversalAdditionalCameraData camData = mainCam.GetComponent<UniversalAdditionalCameraData>();
                if (camData == null)
                {
                    camData = mainCam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                }

                camData.renderPostProcessing = true;
                camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                EditorUtility.SetDirty(camData);
                EditorUtility.SetDirty(mainCam);
            }

            RenderSettings.skybox = skyboxMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = RoomPalette.CoolAmbientSkyColor;
            RenderSettings.ambientEquatorColor = RoomPalette.WarmEquatorColor;
            RenderSettings.ambientGroundColor = RoomPalette.GroundBounceColor;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 42f;
            RenderSettings.fogEndDistance = 128f;
            RenderSettings.fogColor = RoomPalette.SkyHorizonColor;

            Light[] lights = Object.FindObjectsByType<Light>();
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    lights[i].color = RoomPalette.SunDayColor;
                    lights[i].intensity = 1.2f;
                    lights[i].shadows = LightShadows.Soft;
                    lights[i].transform.rotation = Quaternion.Euler(38f, -35f, 0f);
                    EditorUtility.SetDirty(lights[i]);
                    break;
                }
            }

            EditorSceneManager.MarkSceneDirty(targetScene);
            if (!string.IsNullOrEmpty(targetScene.path))
            {
                EditorSceneManager.SaveScene(targetScene);
            }
        }

        private static void SetBool(SerializedObject so, string name, bool value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.boolValue = value;
        }

        private static void SetInt(SerializedObject so, string name, int value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.intValue = value;
        }

        private static void SetFloat(SerializedObject so, string name, float value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.floatValue = value;
        }
    }
}

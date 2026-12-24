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
        private const string RendererAssetPath = RenderingFolder + "/HoteliumUrpRenderer.asset";
        private const string PipelineAssetPath = RenderingFolder + "/HoteliumUrpAsset.asset";
        private const string VolumeProfilePath = RenderingFolder + "/HoteliumVolumeProfile.asset";
        private const string SkyboxMaterialPath = RenderingFolder + "/HoteliumSkybox.mat";
        private const string ScenePath = "Assets/Hotelium/Scenes/Main.unity";
        private const string DefaultPostProcessDataPath =
            "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset";

        [MenuItem("Hotelium/Configure URP & Post-Processing")]
        public static void ConfigureUrpAndPostProcessing()
        {
            EnsureFolder("Assets/Hotelium", "Rendering");

            UniversalRendererData rendererData = EnsureRendererData();
            UniversalRenderPipelineAsset urpAsset = EnsurePipelineAsset(rendererData);
            AssignPipelineToGraphicsAndQuality(urpAsset);

            VolumeProfile profile = EnsureVolumeProfile();
            Material skyboxMat = EnsureSkyboxMaterial();

            ApplyToScene(profile, skyboxMat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Hotelium] URP 17.7, Volume post-processing, and skybox configured under " + RenderingFolder);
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

            ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath);
            EditorUtility.SetDirty(data);
            return data;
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
            asset.shadowDistance = 48f;
            asset.shadowCascadeCount = 2;
            asset.shadowDepthBias = 1.5f;
            asset.shadowNormalBias = 1.5f;
            asset.msaaSampleCount = 4;

            // supportsMainLightShadows, supportsSoftShadows, softShadowQuality & additional light settings have internal setters in URP 17.7.
            var so = new SerializedObject(asset);
            SetBool(so, "m_SupportsHDR", true);
            SetBool(so, "m_MainLightShadowsSupported", true);
            SetBool(so, "m_AnyShadowsSupported", true);
            SetBool(so, "m_SoftShadowsSupported", true);
            SetInt(so, "m_SoftShadowQuality", (int)SoftShadowQuality.Medium);
            SetInt(so, "m_MSAA", 4);
            SetFloat(so, "m_ShadowDistance", 48f);
            SetInt(so, "m_ShadowCascadeCount", 2);
            SetFloat(so, "m_ShadowDepthBias", 1.5f);
            SetFloat(so, "m_ShadowNormalBias", 1.5f);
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
            bloom.intensity.Override(0.30f);
            bloom.threshold.Override(1.1f);
            EditorUtility.SetDirty(bloom);

            Vignette vignette = GetOrAddComponent<Vignette>(profile);
            vignette.active = true;
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.45f);
            EditorUtility.SetDirty(vignette);

            ColorAdjustments colorAdj = GetOrAddComponent<ColorAdjustments>(profile);
            colorAdj.active = true;
            colorAdj.saturation.Override(10f);
            colorAdj.contrast.Override(7f);
            EditorUtility.SetDirty(colorAdj);

            WhiteBalance whiteBalance = GetOrAddComponent<WhiteBalance>(profile);
            whiteBalance.active = true;
            whiteBalance.temperature.Override(6f);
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

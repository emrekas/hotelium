using System.Collections.Generic;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace Hotelium.Presentation.World
{
    /*
     * ============================================================================
     * HOTELIUM ART BIBLE
     * ============================================================================
     * Style:
     *   Bright charming stylized diorama (Mad Games Tycoon 2 / Two Point Hospital):
     *   crisp cutaway plaster walls, warm honeyed wood/marble interiors, tapered
     *   chunky low-poly characters & composite furniture, warm golden afternoon
     *   key light with cool sky-blue shadow bounce.
     *
     * Palette:
     *   sky              #87CEEB
     *   sun              #FFF2DC
     *   cool-ambient-sky #8EC5E8
     *   warm-equator     #E8D9BE
     *   ground-bounce    #4A433D
     *   grass            #79C253
     *   street           #5C6066
     *   sidewalk         #DBD5CA
     *   exteriorWalls    #F5E6CA
     *   trim             #463930
     *   cap              #2F353D
     *   awning           #C0392B
     *   lobbyMarble      #FAF0E6
     *   corridorCarpet   #8C4E67
     *   guestWood        #C8956E
     *   hkTile           #E4ECEC
     *   staffCarpet      #557A6D
     *   accentGold       #F2B134
     * ============================================================================
     */

    /// <summary>
    /// Single source of truth for Hotelium colors, URP/Built-in safe shader & material caching,
    /// procedural tiling textures, soft feathered contact shadow discs, and deterministic character variation.
    /// </summary>
    public static class RoomPalette
    {
        private static readonly Dictionary<Color32, Material> OpaqueCache = new Dictionary<Color32, Material>();
        private static readonly Dictionary<Color32, Material> TransparentCache = new Dictionary<Color32, Material>();
        private static readonly Dictionary<int, Material> EmissiveCache = new Dictionary<int, Material>();
        private static readonly Dictionary<RoomCategory, Material> FloorMaterialCache = new Dictionary<RoomCategory, Material>();
        private static readonly Dictionary<int, Material> SoftShadowCache = new Dictionary<int, Material>();
        private static readonly List<Texture2D> GeneratedTextures = new List<Texture2D>();

        private static Material _awningMaterial;
        private static Material _grassMaterial;
        private static Material _sidewalkMaterial;
        private static Material _asphaltMaterial;
        private static Texture2D _softShadowTexture;
        private static Material _litOpaqueTemplate;
        private static Material _litEmissiveTemplate;
        private static Material _litTransparentTemplate;
        private static Material _unlitTransparentTemplate;
        private static bool _templatesLoaded;
        private static bool _diagnosticsLogged;
        private static bool _loggedLitFallbackError;
        private static Shader _litShader;
        private static Shader _unlitShader;
        private static Font _builtinFont;

        // Art Bible core palette
        public static readonly Color SkyDayColor = Hex("#87CEEB");
        public static readonly Color SkyZenithColor = Hex("#5FA8DC");
        public static readonly Color SkyHorizonColor = Hex("#D8ECF8");
        public static readonly Color SunDayColor = Hex("#FFF2DC");
        public static readonly Color CoolAmbientSkyColor = Hex("#8EC5E8");
        public static readonly Color WarmEquatorColor = Hex("#E8D9BE");
        public static readonly Color GroundBounceColor = Hex("#4A433D");
        public static readonly Color AmbientDayColor = WarmEquatorColor;
        public static readonly Color GrassColor = Hex("#536947");
        public static readonly Color StreetColor = Hex("#4A4F57");
        public static readonly Color SidewalkColor = Hex("#CBC7BF");
        public static readonly Color AwningRedColor = Hex("#9E342A");
        public static readonly Color ExteriorWallColor = Hex("#CFC6B8");
        public static readonly Color LobbyMarbleColor = Hex("#FAF0E6");
        public static readonly Color CorridorCarpetColor = Hex("#4A5566");
        public static readonly Color GuestWoodColor = Hex("#9B7B5E");
        public static readonly Color HkTileColor = Hex("#E4ECEC");
        public static readonly Color StaffCarpetColor = Hex("#557A6D");
        public static readonly Color AccentGoldColor = Hex("#F2B134");

        // Architectural accents & compatibility fields
        public static readonly Color WallColor = ExteriorWallColor;
        public static readonly Color WallCapColor = Hex("#242830");
        public static readonly Color WallTrimColor = Hex("#2F2925");
        public static readonly Color SelectionColor = new Color(0.20f, 0.76f, 1.0f, 1f);
        public static readonly Color DoorConnectedColor = Hex("#27AE60");
        public static readonly Color DoorDisconnectedColor = Hex("#E74C3C");
        public static readonly Color DoorFrameColor = Hex("#5A3E2A");
        public static readonly Color DoorLeafColor = Hex("#9A6B43");
        public static readonly Color EntranceColor = AccentGoldColor;
        public static readonly Color WarningColor = Hex("#E74C3C");
        public static readonly Color BrassColor = Hex("#D4AF37");
        public static readonly Color GlassDayColor = Hex("#9AD0EE");
        public static readonly Color GlassWarmNightColor = Hex("#FFD07A");

        // Staff uniform colors
        public static readonly Color ReceptionistBlazerColor = Hex("#2C3E6B");
        public static readonly Color ReceptionistCapColor = Hex("#1A2744");
        public static readonly Color HousekeeperTealColor = Hex("#1ABC9C");
        public static readonly Color HousekeeperApronColor = Hex("#F8F6F2");
        public static readonly Color MaintenanceOrangeColor = Hex("#E67E22");
        public static readonly Color MaintenanceHardhatColor = Hex("#F2B134");
        public static readonly Color SafetyStripeColor = Hex("#F4F76B");

        // Courtyard stone patio tiles (cozy low-contrast warm stone, never blinding white or purple at dusk)
        public static readonly Color GridTileLight = Hex("#D9D3C7");
        public static readonly Color GridTileDark = Hex("#CEC7B9");
        public static readonly Color GridBorderColor = Hex("#7C7267");

        public static readonly Color GhostValidColor = new Color(0.22f, 0.85f, 0.40f, 0.48f);
        public static readonly Color GhostInvalidColor = new Color(0.92f, 0.22f, 0.22f, 0.50f);
        public static readonly Color GhostDemolishColor = new Color(0.96f, 0.32f, 0.14f, 0.55f);

        private static readonly Color[] SkinTones =
        {
            Hex("#F7D8BE"),
            Hex("#F0C5A2"),
            Hex("#E2AE84"),
            Hex("#C98F63"),
            Hex("#A46D46"),
            Hex("#7E5035")
        };

        private static readonly Color[] HairColors =
        {
            Hex("#2C221E"),
            Hex("#4A3525"),
            Hex("#6D4A2E"),
            Hex("#9B6B38"),
            Hex("#C89B54"),
            Hex("#8D3F2A"),
            Hex("#524F56")
        };

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                return c;
            }

            return Color.magenta;
        }

        private static void EnsureTemplatesLoaded()
        {
            if (_templatesLoaded)
            {
                return;
            }

            _templatesLoaded = true;
            _litOpaqueTemplate = Resources.Load<Material>("Materials/HoteliumLitOpaque");
            _litEmissiveTemplate = Resources.Load<Material>("Materials/HoteliumLitEmissive");
            _litTransparentTemplate = Resources.Load<Material>("Materials/HoteliumLitTransparent");
            _unlitTransparentTemplate = Resources.Load<Material>("Materials/HoteliumUnlitTransparent");
        }

        public static void LogRuntimeRenderingDiagnostics()
        {
            if (_diagnosticsLogged)
            {
                return;
            }

            _diagnosticsLogged = true;
            EnsureTemplatesLoaded();
            Shader lit = FindLitShader();
            Shader unlit = FindUnlitShader();
            Material litTpl = _litOpaqueTemplate;
            Debug.Log(
                "[Hotelium] RenderDiag: LitShader=" + (lit != null ? lit.name : "NULL") +
                ", UnlitShader=" + (unlit != null ? unlit.name : "NULL") +
                ", LitTemplate=" + (litTpl != null ? "OK" : "MISSING") +
                ", Pipeline=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "NULL"));
        }

        public static Shader FindLitShader()
        {
            if (_litShader != null)
            {
                return _litShader;
            }

            EnsureTemplatesLoaded();
            if (_litOpaqueTemplate != null && _litOpaqueTemplate.shader != null)
            {
                _litShader = _litOpaqueTemplate.shader;
                return _litShader;
            }

            _litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (_litShader == null)
            {
                _litShader = Shader.Find("Standard");
            }

            if (_litShader == null)
            {
                if (!_loggedLitFallbackError)
                {
                    _loggedLitFallbackError = true;
                    Debug.LogError("[Hotelium] RoomPalette: Universal Render Pipeline/Lit shader not found! Falling back to Sprites/Default (broken depth sorting/lighting). Run UrpSetupUtility.ConfigureUrpAndPostProcessing().");
                }

                _litShader = Shader.Find("Sprites/Default");
            }

            return _litShader;
        }

        public static Shader FindUnlitShader()
        {
            if (_unlitShader != null)
            {
                return _unlitShader;
            }

            EnsureTemplatesLoaded();
            if (_unlitTransparentTemplate != null && _unlitTransparentTemplate.shader != null)
            {
                _unlitShader = _unlitTransparentTemplate.shader;
                return _unlitShader;
            }

            _unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (_unlitShader == null)
            {
                _unlitShader = Shader.Find("Unlit/Color");
            }

            if (_unlitShader == null)
            {
                _unlitShader = Shader.Find("Sprites/Default");
            }

            return _unlitShader;
        }

        public static Material CreateUnlitTransparentMaterial(string name)
        {
            EnsureTemplatesLoaded();
            Material mat = _unlitTransparentTemplate != null
                ? new Material(_unlitTransparentTemplate) { name = name }
                : new Material(FindUnlitShader()) { name = name };
            ConfigureTransparentMaterial(mat);
            return mat;
        }

        private static Material InstantiateLitOpaque(string name)
        {
            EnsureTemplatesLoaded();
            Material mat = _litOpaqueTemplate != null
                ? new Material(_litOpaqueTemplate) { name = name }
                : new Material(FindLitShader()) { name = name };
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
            if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 1);
            if (mat.HasProperty("_Cull")) mat.SetInt("_Cull", 2);
            if (mat.HasProperty("_ReceiveShadows")) mat.SetFloat("_ReceiveShadows", 1f);
            mat.renderQueue = (int)RenderQueue.Geometry;
            return mat;
        }

        private static Material InstantiateLitEmissive(string name)
        {
            EnsureTemplatesLoaded();
            Material mat = _litEmissiveTemplate != null
                ? new Material(_litEmissiveTemplate) { name = name }
                : InstantiateLitOpaque(name);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
            if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 1);
            if (mat.HasProperty("_Cull")) mat.SetInt("_Cull", 2);
            if (mat.HasProperty("_ReceiveShadows")) mat.SetFloat("_ReceiveShadows", 1f);
            mat.renderQueue = (int)RenderQueue.Geometry;
            return mat;
        }

        private static Material InstantiateLitTransparent(string name)
        {
            EnsureTemplatesLoaded();
            Material mat = _litTransparentTemplate != null
                ? new Material(_litTransparentTemplate) { name = name }
                : new Material(FindLitShader()) { name = name };
            ConfigureTransparentMaterial(mat);
            return mat;
        }

        public static void ApplyBaseColor(Material mat, Color color)
        {
            if (mat == null) return;
            mat.color = color;
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
        }

        public static void ApplySmoothness(Material mat, float smoothness)
        {
            if (mat == null) return;
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", smoothness);
            }

            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", smoothness);
            }
        }

        public static void ApplyMainTexture(Material mat, Texture texture, Vector2 scale)
        {
            if (mat == null) return;
            mat.mainTexture = texture;
            mat.mainTextureScale = scale;
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", texture);
                mat.SetTextureScale("_BaseMap", scale);
            }
        }

        public static void ApplyEmission(Material mat, Color emissionColor)
        {
            if (mat == null) return;
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", emissionColor);
            }
        }

        public static void SetDynamicColor(Material mat, Color color)
        {
            ApplyBaseColor(mat, color);
        }

        public static Color GetSkinToneForHash(int hash)
        {
            int idx = Mathf.Abs(hash) % SkinTones.Length;
            return SkinTones[idx];
        }

        public static Color GetHairColorForHash(int hash)
        {
            int idx = Mathf.Abs(hash * 31 + 17) % HairColors.Length;
            return HairColors[idx];
        }

        /// <summary>
        /// Creates a soft feathered contact shadow disc (flat horizontal quad) beneath props, furniture,
        /// trees, lamps, taxi, and characters for instant grounded diorama contact.
        /// </summary>
        public static GameObject CreateSoftShadowDisc(
            Transform parent,
            Vector3 localPos,
            float radiusX,
            float radiusZ,
            float alpha = 0.24f)
        {
            var disc = GameObject.CreatePrimitive(PrimitiveType.Quad);
            disc.name = "ContactShadow";
            disc.transform.SetParent(parent, false);
            disc.transform.localPosition = localPos;
            disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            disc.transform.localScale = new Vector3(radiusX * 2f, radiusZ * 2f, 1f);

            var rend = disc.GetComponent<Renderer>();
            rend.sharedMaterial = GetSoftShadowMaterial(alpha);
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;

            Collider col = disc.GetComponent<Collider>();
            if (col != null)
            {
                SafeDestroy(col);
            }

            return disc;
        }

        public static void SafeDestroy(Object obj)
        {
            if (obj == null)
            {
                return;
            }

            if (UnityEngine.Application.isPlaying)
            {
                Object.Destroy(obj);
            }
            else
            {
                Object.DestroyImmediate(obj);
            }
        }

        public static Material GetSoftShadowMaterial(float alpha = 0.24f)
        {
            int key = Mathf.RoundToInt(Mathf.Clamp01(alpha) * 100f);
            if (SoftShadowCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            EnsureSoftShadowTexture();
            Material mat = CreateUnlitTransparentMaterial("Hotelium_SoftShadow_" + key);

            Color c = new Color(0.10f, 0.08f, 0.07f, key / 100f);
            ApplyBaseColor(mat, c);
            ApplyMainTexture(mat, _softShadowTexture, Vector2.one);
            mat.renderQueue = 2990;

            SoftShadowCache[key] = mat;
            return mat;
        }

        public static Color GetRoomFloorColor(RoomCategory category)
        {
            switch (category)
            {
                case RoomCategory.Reception:
                    return LobbyMarbleColor;
                case RoomCategory.Corridor:
                    return CorridorCarpetColor;
                case RoomCategory.GuestRoom:
                    return GuestWoodColor;
                case RoomCategory.HousekeepingRoom:
                    return HkTileColor;
                case RoomCategory.StaffRoom:
                    return StaffCarpetColor;
                case RoomCategory.Restaurant:
                    return Hex("#D48A6A");
                case RoomCategory.Elevator:
                    return Hex("#8C96A0");
                case RoomCategory.Spa:
                    return Hex("#7CC7CC");
                default:
                    return new Color(0.82f, 0.80f, 0.76f, 1f);
            }
        }

        public static Color GetGuestRoomAccent(string roomTypeCode)
        {
            if (string.IsNullOrEmpty(roomTypeCode))
            {
                return Hex("#3B6E9C");
            }

            string code = roomTypeCode.ToUpperInvariant();
            if (code.Contains("STE")) return Hex("#7D4E9F");
            if (code.Contains("DLX")) return Hex("#2E86AB");
            if (code.Contains("FAM")) return Hex("#2F9E66");
            if (code.Contains("DBL")) return Hex("#436FA8");
            if (code.Contains("SGL")) return Hex("#5D8AA8");
            return Hex("#4A77A3");
        }

        public static Color GetAgentRoleColor(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist:
                    return ReceptionistBlazerColor;
                case EmployeeRole.Housekeeper:
                    return HousekeeperTealColor;
                case EmployeeRole.MaintenanceTechnician:
                    return MaintenanceOrangeColor;
                case EmployeeRole.HotelManager:
                    return Hex("#6C3483");
                case EmployeeRole.RestaurantStaff:
                    return Hex("#C0392B");
                case EmployeeRole.Security:
                    return Hex("#1F2F46");
                case EmployeeRole.Accountant:
                    return Hex("#B7950B");
                default:
                    return Hex("#7F8C8D");
            }
        }

        public static Color GetGuestSegmentColor(GuestSegment segment)
        {
            switch (segment)
            {
                case GuestSegment.Budget:
                    return Hex("#7F8C8D");
                case GuestSegment.Tourist:
                    return Hex("#E74C3C");
                case GuestSegment.Business:
                    return Hex("#2C3E50");
                case GuestSegment.EventVisitor:
                    return Hex("#C06090");
                case GuestSegment.Family:
                    return Hex("#27AE60");
                case GuestSegment.Luxury:
                    return Hex("#8E44AD");
                case GuestSegment.LongStay:
                    return Hex("#D4A017");
                default:
                    return Hex("#7F8C8D");
            }
        }

        public static Material GetRoomFloorMaterial(RoomCategory category)
        {
            if (FloorMaterialCache.TryGetValue(category, out Material cached) && cached != null)
            {
                return cached;
            }

            Material pbr = null;
            switch (category)
            {
                case RoomCategory.Reception:
                    pbr = LoadPbrMaterial("PBR_LobbyMarble", new Vector2(1.4f, 1.4f));
                    break;
                case RoomCategory.GuestRoom:
                    pbr = LoadPbrMaterial("PBR_WoodFloor", new Vector2(1.6f, 1.6f));
                    break;
                case RoomCategory.Corridor:
                    pbr = LoadPbrMaterial("PBR_CorridorCarpet", new Vector2(2.0f, 2.0f));
                    break;
                case RoomCategory.HousekeepingRoom:
                    pbr = LoadPbrMaterial("PBR_Sidewalk", new Vector2(2.4f, 2.4f), Hex("#D5DADC"));
                    break;
                case RoomCategory.StaffRoom:
                    pbr = LoadPbrMaterial("PBR_StaffCarpet", new Vector2(1.8f, 1.8f));
                    break;
                case RoomCategory.Restaurant:
                    pbr = LoadPbrMaterial("PBR_WoodFloor", new Vector2(1.8f, 1.8f), Hex("#A6846A"));
                    break;
                case RoomCategory.Elevator:
                    pbr = LoadPbrMaterial("PBR_ExteriorConcrete", new Vector2(1.4f, 1.4f), Hex("#9AA4AE"));
                    break;
                case RoomCategory.Spa:
                    pbr = LoadPbrMaterial("PBR_Sidewalk", new Vector2(1.8f, 1.8f), Hex("#CBE4E6"));
                    break;
            }

            if (pbr != null)
            {
                FloorMaterialCache[category] = pbr;
                return pbr;
            }

            Texture2D tex;
            float gloss;
            switch (category)
            {
                case RoomCategory.Reception:
                    tex = CreateCheckerMarbleTexture(LobbyMarbleColor, Hex("#E5D8C5"));
                    gloss = 0.44f;
                    break;
                case RoomCategory.GuestRoom:
                    tex = CreateWoodPlanksTexture(GuestWoodColor, Hex("#8C694D"));
                    gloss = 0.24f;
                    break;
                case RoomCategory.Corridor:
                    tex = CreateCarpetRunnerTexture(CorridorCarpetColor, Hex("#3A4352"), Hex("#C7B49B"));
                    gloss = 0.07f;
                    break;
                case RoomCategory.HousekeepingRoom:
                    tex = CreateTileGridTexture(HkTileColor, Hex("#C3CFCF"));
                    gloss = 0.30f;
                    break;
                case RoomCategory.StaffRoom:
                    tex = CreateWovenCarpetTexture(StaffCarpetColor, Hex("#47554E"));
                    gloss = 0.09f;
                    break;
                case RoomCategory.Restaurant:
                    tex = CreateTileGridTexture(Hex("#9E6C54"), Hex("#7F523D"));
                    gloss = 0.22f;
                    break;
                case RoomCategory.Elevator:
                    tex = CreateTileGridTexture(Hex("#8C96A0"), Hex("#6F7882"));
                    gloss = 0.55f;
                    break;
                case RoomCategory.Spa:
                    tex = CreateTileGridTexture(Hex("#AED9DC"), Hex("#8EC6CA"));
                    gloss = 0.48f;
                    break;
                default:
                    return GetOpaque(GetRoomFloorColor(category));
            }

            GeneratedTextures.Add(tex);
            Material mat = CreateTexturedMaterial("Hotelium_Floor_" + category, tex, gloss, Vector2.one);
            FloorMaterialCache[category] = mat;
            return mat;
        }

        private static readonly Dictionary<string, Material> PbrMaterialCache = new Dictionary<string, Material>();

        public static Material LoadPbrMaterial(string resourceName, Vector2 tiling, Color? tintOverride = null)
        {
            string tintKey = tintOverride.HasValue ? ColorUtility.ToHtmlStringRGBA(tintOverride.Value) : "default";
            string key = resourceName + "|" + tiling.x.ToString("F2") + "x" + tiling.y.ToString("F2") + "|" + tintKey;
            if (PbrMaterialCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            Material template = Resources.Load<Material>("Materials/PBR/" + resourceName);
            if (template == null)
            {
                return null;
            }

            var mat = new Material(template) { name = "Hotelium_" + resourceName };
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTextureScale("_BaseMap", tiling);
            }
            if (tintOverride.HasValue)
            {
                ApplyBaseColor(mat, tintOverride.Value);
            }

            PbrMaterialCache[key] = mat;
            return mat;
        }

        public static Material GetInteriorWallMaterial()
        {
            return LoadPbrMaterial("PBR_InteriorPlaster", new Vector2(1.0f, 1.0f)) ?? GetOpaque(ExteriorWallColor);
        }

        public static Material GetExteriorWallMaterial()
        {
            return LoadPbrMaterial("PBR_ExteriorBrick", new Vector2(1.0f, 1.0f)) ?? GetOpaque(ExteriorWallColor);
        }

        public static Material GetExteriorConcreteMaterial(Vector2? tiling = null, Color? tint = null)
        {
            return LoadPbrMaterial("PBR_ExteriorConcrete", tiling ?? Vector2.one, tint) ?? GetOpaque(SidewalkColor);
        }

        public static Material GetLotConcreteMaterial(int width, int height)
        {
            var tiling = new Vector2(Mathf.Max(2f, width * 0.4f), Mathf.Max(2f, height * 0.4f));
            return LoadPbrMaterial("PBR_LotConcrete", tiling) ?? GetOpaque(Hex("#BEB9B0"));
        }

        public static Material GetModernMarqueeMaterial()
        {
            return GetOpaque(Hex("#242A32"));
        }

        public static Material GetAwningMaterial()
        {
            if (_awningMaterial != null)
            {
                return _awningMaterial;
            }

            var tex = CreateStripedTexture(AwningRedColor, Hex("#FAF7F2"), 64, 8, 8);
            GeneratedTextures.Add(tex);
            _awningMaterial = CreateTexturedMaterial("Hotelium_Awning", tex, 0.14f, Vector2.one);
            return _awningMaterial;
        }

        public static Material GetGrassMaterial()
        {
            if (_grassMaterial != null)
            {
                return _grassMaterial;
            }

            Material pbr = LoadPbrMaterial("PBR_ExteriorConcrete", new Vector2(22f, 22f), Hex("#4C5158"));
            if (pbr != null)
            {
                _grassMaterial = pbr;
                return _grassMaterial;
            }

            var tex = CreateGrassTexture(GrassColor, Hex("#46593C"), Hex("#5D7351"));
            GeneratedTextures.Add(tex);
            _grassMaterial = CreateTexturedMaterial("Hotelium_Grass", tex, 0.05f, new Vector2(18f, 18f));
            return _grassMaterial;
        }

        public static Material GetSidewalkMaterial()
        {
            if (_sidewalkMaterial != null)
            {
                return _sidewalkMaterial;
            }

            Material pbr = LoadPbrMaterial("PBR_Sidewalk", new Vector2(20f, 1.5f));
            if (pbr != null)
            {
                _sidewalkMaterial = pbr;
                return _sidewalkMaterial;
            }

            var tex = CreateTileGridTexture(SidewalkColor, Hex("#B2ABA0"));
            GeneratedTextures.Add(tex);
            _sidewalkMaterial = CreateTexturedMaterial("Hotelium_Sidewalk", tex, 0.08f, new Vector2(20f, 1.5f));
            return _sidewalkMaterial;
        }

        public static Material GetAsphaltMaterial()
        {
            if (_asphaltMaterial != null)
            {
                return _asphaltMaterial;
            }

            Material pbr = LoadPbrMaterial("PBR_Asphalt", new Vector2(24f, 3f));
            if (pbr != null)
            {
                _asphaltMaterial = pbr;
                return _asphaltMaterial;
            }

            var tex = CreateNoiseTexture(StreetColor, 0.045f, 64, 713);
            GeneratedTextures.Add(tex);
            _asphaltMaterial = CreateTexturedMaterial("Hotelium_Asphalt", tex, 0.11f, new Vector2(24f, 3f));
            return _asphaltMaterial;
        }

        public static Material GetOpaque(Color color)
        {
            Color32 key = color;
            if (OpaqueCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            Material mat = InstantiateLitOpaque("Hotelium_Opaque_" + ColorUtility.ToHtmlStringRGB(color));

            ApplyBaseColor(mat, color);
            ApplySmoothness(mat, 0.16f);
            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", 0.0f);
            }

            OpaqueCache[key] = mat;
            return mat;
        }

        public static Material GetEmissiveOpaque(Color baseColor, Color emissionColor, float intensity)
        {
            int quantized = Mathf.RoundToInt(Mathf.Clamp(intensity, 0f, 5f) * 20f);
            Color32 b32 = baseColor;
            int hash = (b32.r << 16) ^ (b32.g << 8) ^ b32.b ^ (quantized << 24);
            if (EmissiveCache.TryGetValue(hash, out Material cached) && cached != null)
            {
                return cached;
            }

            Material mat = InstantiateLitEmissive("Hotelium_Emissive_" + ColorUtility.ToHtmlStringRGB(baseColor));

            ApplyBaseColor(mat, baseColor);
            ApplyEmission(mat, emissionColor * intensity);
            ApplySmoothness(mat, 0.28f);

            EmissiveCache[hash] = mat;
            return mat;
        }

        public static Material CreateDynamicEmissiveMaterial(Color baseColor, Color emissionColor, float intensity, string name)
        {
            Material mat = InstantiateLitEmissive(name);

            ApplyBaseColor(mat, baseColor);
            ApplyEmission(mat, emissionColor * intensity);
            ApplySmoothness(mat, 0.35f);
            return mat;
        }

        public static Material GetTransparent(Color color)
        {
            Color32 key = color;
            if (TransparentCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            Material mat = InstantiateLitTransparent("Hotelium_Trans_" + ColorUtility.ToHtmlStringRGBA(color));

            ApplyBaseColor(mat, color);
            ApplySmoothness(mat, 0.08f);

            TransparentCache[key] = mat;
            return mat;
        }

        public static Font GetBuiltinFont()
        {
            if (_builtinFont != null)
            {
                return _builtinFont;
            }

            _builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_builtinFont == null)
            {
                _builtinFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return _builtinFont;
        }

        private static void ConfigureTransparentMaterial(Material mat)
        {
            // URP Lit / URP Unlit transparent setup
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
            }

            if (mat.HasProperty("_Blend"))
            {
                mat.SetFloat("_Blend", 0f);
            }

            if (mat.HasProperty("_AlphaClip"))
            {
                mat.SetFloat("_AlphaClip", 0f);
            }

            // Built-in Standard transparent setup
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3f);
            }

            if (mat.HasProperty("_SrcBlend"))
            {
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            }

            if (mat.HasProperty("_DstBlend"))
            {
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            }

            if (mat.HasProperty("_ZWrite"))
            {
                mat.SetInt("_ZWrite", 0);
            }

            mat.SetOverrideTag("RenderType", "Transparent");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
        }

        private static Material CreateTexturedMaterial(string name, Texture2D tex, float gloss, Vector2 scale)
        {
            Material mat = InstantiateLitOpaque(name);

            ApplyBaseColor(mat, Color.white);
            ApplyMainTexture(mat, tex, scale);
            ApplySmoothness(mat, gloss);
            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", 0f);
            }

            return mat;
        }

        private static void EnsureSoftShadowTexture()
        {
            if (_softShadowTexture != null)
            {
                return;
            }

            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "Tex_SoftShadowDisc"
            };

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - half) / half;
                    float ny = (y - half) / half;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = 1f - Mathf.SmoothStep(0.18f, 0.98f, r);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply(false, true);
            _softShadowTexture = tex;
            GeneratedTextures.Add(tex);
        }

        private static Texture2D CreateCheckerMarbleTexture(Color lightColor, Color darkColor)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_LobbyMarble"
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool alt = ((x / 32) + (y / 32)) % 2 == 0;
                    Color c = alt ? lightColor : darkColor;
                    float vein = Mathf.Sin((x * 0.17f) + (y * 0.11f) + Mathf.Sin(y * 0.08f) * 2.1f);
                    if (vein > 0.88f)
                    {
                        c = Color.Lerp(c, new Color(0.76f, 0.72f, 0.67f, 1f), 0.32f);
                    }

                    if (x % 32 == 0 || y % 32 == 0)
                    {
                        c = Color.Lerp(c, new Color(0.68f, 0.64f, 0.58f, 1f), 0.45f);
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateWoodPlanksTexture(Color baseColor, Color seamColor)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_GuestWood"
            };

            for (int y = 0; y < size; y++)
            {
                int plank = y / 16;
                float plankTone = ((plank * 37) % 11 - 5) * 0.012f;
                int xOffset = (plank % 2) * 32;

                for (int x = 0; x < size; x++)
                {
                    float grain = Mathf.Sin(y * 0.9f + Mathf.Sin((x + plank * 13) * 0.09f) * 1.6f) * 0.025f;
                    Color c = new Color(
                        Mathf.Clamp01(baseColor.r + plankTone + grain),
                        Mathf.Clamp01(baseColor.g + plankTone + grain * 0.85f),
                        Mathf.Clamp01(baseColor.b + plankTone + grain * 0.70f),
                        1f);

                    if (y % 16 == 0 || (x + xOffset) % 64 == 0)
                    {
                        c = seamColor;
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateCarpetRunnerTexture(Color primary, Color motif, Color trim)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_CorridorCarpet"
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = primary;
                    int dx = Mathf.Abs((x % 32) - 16);
                    int dy = Mathf.Abs((y % 32) - 16);
                    if (dx + dy == 8 || dx + dy == 9)
                    {
                        c = Color.Lerp(primary, trim, 0.32f);
                    }
                    else if ((x + y) % 4 == 0)
                    {
                        c = Color.Lerp(primary, motif, 0.25f);
                    }

                    if (x < 4 || x >= size - 4 || y < 4 || y >= size - 4)
                    {
                        c = Color.Lerp(primary, trim, 0.45f);
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateTileGridTexture(Color tileColor, Color groutColor)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_CeramicTile"
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int cellX = x / 16;
                    int cellY = y / 16;
                    float variance = (((cellX * 19 + cellY * 31) % 7) - 3) * 0.008f;
                    Color c = new Color(
                        Mathf.Clamp01(tileColor.r + variance),
                        Mathf.Clamp01(tileColor.g + variance),
                        Mathf.Clamp01(tileColor.b + variance),
                        1f);

                    if (x % 16 == 0 || y % 16 == 0)
                    {
                        c = groutColor;
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateWovenCarpetTexture(Color a, Color b)
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_WovenCarpet"
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool dot = ((x + y) % 2 == 0) && ((x - y + 64) % 4 == 0);
                    Color c = dot ? b : a;
                    float n = Mathf.Sin(x * 1.7f) * Mathf.Cos(y * 1.3f) * 0.015f;
                    c = new Color(Mathf.Clamp01(c.r + n), Mathf.Clamp01(c.g + n), Mathf.Clamp01(c.b + n), 1f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateStripedTexture(Color colorA, Color colorB, int size, int stripeWidth, int height)
        {
            var tex = new Texture2D(size, height > 0 ? height : 8, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_AwningStripe"
            };

            for (int y = 0; y < tex.height; y++)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    bool first = ((x / stripeWidth) % 2) == 0;
                    tex.SetPixel(x, y, first ? colorA : colorB);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateGrassTexture(Color baseC, Color shadeC, Color tipC)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_Grass"
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int h = (x * 73856093 ^ y * 19349663) & 255;
                    Color c = baseC;
                    if (h < 50) c = Color.Lerp(baseC, shadeC, 0.55f);
                    else if (h > 215) c = Color.Lerp(baseC, tipC, 0.48f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D CreateNoiseTexture(Color baseC, float amplitude, int size, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "Tex_Asphalt"
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int h = ((x + seed) * 374761393 + (y + seed * 3) * 668265263) & 255;
                    float delta = ((h / 255f) - 0.5f) * 2f * amplitude;
                    tex.SetPixel(x, y, new Color(
                        Mathf.Clamp01(baseC.r + delta),
                        Mathf.Clamp01(baseC.g + delta),
                        Mathf.Clamp01(baseC.b + delta),
                        1f));
                }
            }

            tex.Apply(false, true);
            return tex;
        }
    }
}

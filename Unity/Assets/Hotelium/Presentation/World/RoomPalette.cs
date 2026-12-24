using System.Collections.Generic;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Shared Mad Games Tycoon 2 low-poly palette, cached Built-in RP materials,
    /// and procedural tiling textures (marble, wood planks, carpet runner, tiles, awning stripes, grass).
    /// Avoids duplicate allocations across pooled room, door, furniture, and character views.
    /// </summary>
    public static class RoomPalette
    {
        private static readonly Dictionary<Color32, Material> OpaqueCache = new Dictionary<Color32, Material>();
        private static readonly Dictionary<Color32, Material> TransparentCache = new Dictionary<Color32, Material>();
        private static readonly Dictionary<int, Material> EmissiveCache = new Dictionary<int, Material>();
        private static readonly Dictionary<RoomCategory, Material> FloorMaterialCache = new Dictionary<RoomCategory, Material>();
        private static readonly List<Texture2D> GeneratedTextures = new List<Texture2D>();

        private static Material _awningMaterial;
        private static Material _grassMaterial;
        private static Material _sidewalkMaterial;
        private static Material _asphaltMaterial;
        private static Shader _opaqueShader;
        private static Shader _transparentShader;
        private static Font _builtinFont;

        // Approved MGT2 core palette
        public static readonly Color SkyDayColor = Hex("#87CEEB");
        public static readonly Color SunDayColor = Hex("#FFF5D4");
        public static readonly Color AmbientDayColor = Hex("#F0E6D3");
        public static readonly Color GrassColor = Hex("#7EC850");
        public static readonly Color StreetColor = Hex("#6B6B6B");
        public static readonly Color SidewalkColor = Hex("#D4CFC8");
        public static readonly Color AwningRedColor = Hex("#C0392B");
        public static readonly Color ExteriorWallColor = Hex("#F5E6CA");
        public static readonly Color LobbyMarbleColor = Hex("#FAF0E6");
        public static readonly Color CorridorCarpetColor = Hex("#8B4F6F");
        public static readonly Color GuestWoodColor = Hex("#C8956E");
        public static readonly Color HkTileColor = Hex("#E8E8E8");
        public static readonly Color StaffCarpetColor = Hex("#5B7B6F");

        // Architectural accents & compatibility fields
        public static readonly Color WallColor = ExteriorWallColor;
        public static readonly Color WallCapColor = Hex("#3A3532");
        public static readonly Color WallTrimColor = Hex("#5A5550");
        public static readonly Color SelectionColor = new Color(0.20f, 0.76f, 1.0f, 1f);
        public static readonly Color DoorConnectedColor = Hex("#27AE60");
        public static readonly Color DoorDisconnectedColor = Hex("#E74C3C");
        public static readonly Color DoorFrameColor = Hex("#6B4A30");
        public static readonly Color DoorLeafColor = Hex("#9A6B43");
        public static readonly Color EntranceColor = Hex("#F1C40F");
        public static readonly Color WarningColor = Hex("#E74C3C");
        public static readonly Color BrassColor = Hex("#D4AF37");

        // Staff uniform colors
        public static readonly Color ReceptionistBlazerColor = Hex("#2C3E6B");
        public static readonly Color ReceptionistCapColor = Hex("#1A2744");
        public static readonly Color HousekeeperTealColor = Hex("#1ABC9C");
        public static readonly Color HousekeeperApronColor = Hex("#FFFFFF");
        public static readonly Color MaintenanceOrangeColor = Hex("#E67E22");
        public static readonly Color MaintenanceHardhatColor = Hex("#F1C40F");

        // Courtyard grid tiles (harmonized with bright grass & cream walls)
        public static readonly Color GridTileLight = Hex("#E8E2D5");
        public static readonly Color GridTileDark = Hex("#DDD6C7");
        public static readonly Color GridBorderColor = Hex("#7A736A");

        public static readonly Color GhostValidColor = new Color(0.22f, 0.85f, 0.40f, 0.48f);
        public static readonly Color GhostInvalidColor = new Color(0.92f, 0.22f, 0.22f, 0.50f);
        public static readonly Color GhostDemolishColor = new Color(0.96f, 0.32f, 0.14f, 0.55f);

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                return c;
            }

            return Color.magenta;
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

            Texture2D tex;
            float gloss;
            switch (category)
            {
                case RoomCategory.Reception:
                    tex = CreateCheckerMarbleTexture(LobbyMarbleColor, Hex("#E3D6C3"));
                    gloss = 0.42f;
                    break;
                case RoomCategory.GuestRoom:
                    tex = CreateWoodPlanksTexture(GuestWoodColor, Hex("#A8744E"));
                    gloss = 0.24f;
                    break;
                case RoomCategory.Corridor:
                    tex = CreateCarpetRunnerTexture(CorridorCarpetColor, Hex("#733D5A"), Hex("#D8B894"));
                    gloss = 0.06f;
                    break;
                case RoomCategory.HousekeepingRoom:
                    tex = CreateTileGridTexture(HkTileColor, Hex("#C8C8C8"));
                    gloss = 0.30f;
                    break;
                case RoomCategory.StaffRoom:
                    tex = CreateWovenCarpetTexture(StaffCarpetColor, Hex("#4C6A5F"));
                    gloss = 0.08f;
                    break;
                case RoomCategory.Restaurant:
                    tex = CreateTileGridTexture(Hex("#D68F6F"), Hex("#B86E50"));
                    gloss = 0.22f;
                    break;
                default:
                    return GetOpaque(GetRoomFloorColor(category));
            }

            GeneratedTextures.Add(tex);
            Material mat = CreateTexturedMaterial("Hotelium_Floor_" + category, tex, gloss);
            FloorMaterialCache[category] = mat;
            return mat;
        }

        public static Material GetAwningMaterial()
        {
            if (_awningMaterial != null)
            {
                return _awningMaterial;
            }

            var tex = CreateStripedTexture(AwningRedColor, Color.white, 64, 8, 8);
            GeneratedTextures.Add(tex);
            _awningMaterial = CreateTexturedMaterial("Hotelium_Awning", tex, 0.12f);
            return _awningMaterial;
        }

        public static Material GetGrassMaterial()
        {
            if (_grassMaterial != null)
            {
                return _grassMaterial;
            }

            var tex = CreateGrassTexture(GrassColor, Hex("#72BC46"), Hex("#8AD05B"));
            GeneratedTextures.Add(tex);
            _grassMaterial = CreateTexturedMaterial("Hotelium_Grass", tex, 0.05f);
            _grassMaterial.mainTextureScale = new Vector2(18f, 18f);
            return _grassMaterial;
        }

        public static Material GetSidewalkMaterial()
        {
            if (_sidewalkMaterial != null)
            {
                return _sidewalkMaterial;
            }

            var tex = CreateTileGridTexture(SidewalkColor, Hex("#BCB6AE"));
            GeneratedTextures.Add(tex);
            _sidewalkMaterial = CreateTexturedMaterial("Hotelium_Sidewalk", tex, 0.08f);
            _sidewalkMaterial.mainTextureScale = new Vector2(20f, 1.5f);
            return _sidewalkMaterial;
        }

        public static Material GetAsphaltMaterial()
        {
            if (_asphaltMaterial != null)
            {
                return _asphaltMaterial;
            }

            var tex = CreateNoiseTexture(StreetColor, 0.045f, 64, 713);
            GeneratedTextures.Add(tex);
            _asphaltMaterial = CreateTexturedMaterial("Hotelium_Asphalt", tex, 0.10f);
            _asphaltMaterial.mainTextureScale = new Vector2(24f, 3f);
            return _asphaltMaterial;
        }

        public static Material GetOpaque(Color color)
        {
            Color32 key = color;
            if (OpaqueCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            EnsureShaders();
            var mat = new Material(_opaqueShader)
            {
                color = color,
                name = "Hotelium_Opaque_" + ColorUtility.ToHtmlStringRGB(color)
            };

            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", 0.14f);
            }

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

            EnsureShaders();
            var mat = new Material(_opaqueShader)
            {
                color = baseColor,
                name = "Hotelium_Emissive_" + ColorUtility.ToHtmlStringRGB(baseColor)
            };
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", emissionColor * intensity);
            }

            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", 0.25f);
            }

            EmissiveCache[hash] = mat;
            return mat;
        }

        public static Material CreateDynamicEmissiveMaterial(Color baseColor, Color emissionColor, float intensity, string name)
        {
            EnsureShaders();
            var mat = new Material(_opaqueShader)
            {
                color = baseColor,
                name = name
            };
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", emissionColor * intensity);
            }

            return mat;
        }

        public static Material GetTransparent(Color color)
        {
            Color32 key = color;
            if (TransparentCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            EnsureShaders();
            var mat = new Material(_transparentShader)
            {
                color = color,
                name = "Hotelium_Trans_" + ColorUtility.ToHtmlStringRGBA(color)
            };

            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }

            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", 0.08f);
            }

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

        private static void EnsureShaders()
        {
            if (_opaqueShader == null)
            {
                _opaqueShader = Shader.Find("Standard");
                if (_opaqueShader == null)
                {
                    _opaqueShader = Shader.Find("Legacy Shaders/Diffuse");
                }
            }

            if (_transparentShader == null)
            {
                _transparentShader = Shader.Find("Standard");
                if (_transparentShader == null)
                {
                    _transparentShader = Shader.Find("Sprites/Default");
                }
            }
        }

        private static Material CreateTexturedMaterial(string name, Texture2D tex, float gloss)
        {
            EnsureShaders();
            var mat = new Material(_opaqueShader)
            {
                mainTexture = tex,
                color = Color.white,
                name = name
            };

            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", gloss);
            }

            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", 0f);
            }

            return mat;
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
                    // Subtle diagonal marble vein
                    float vein = Mathf.Sin((x * 0.17f) + (y * 0.11f) + Mathf.Sin(y * 0.08f) * 2.1f);
                    if (vein > 0.88f)
                    {
                        c = Color.Lerp(c, new Color(0.76f, 0.72f, 0.67f, 1f), 0.32f);
                    }

                    // Thin tile grout line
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

        private static Texture2D CreateStripedTexture(Color colorA, Color colorB, int size, int stripeWidth, int dummy)
        {
            var tex = new Texture2D(size, dummy > 0 ? dummy : 8, TextureFormat.RGBA32, false)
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

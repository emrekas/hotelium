using System.Collections.Generic;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Shared low-poly flat-color palette and cached Built-in RP materials.
    /// Avoids duplicate material allocations across pooled room, door, and agent views.
    /// </summary>
    public static class RoomPalette
    {
        private static readonly Dictionary<Color32, Material> OpaqueCache = new Dictionary<Color32, Material>();
        private static readonly Dictionary<Color32, Material> TransparentCache = new Dictionary<Color32, Material>();
        private static Shader _opaqueShader;
        private static Shader _transparentShader;
        private static Font _builtinFont;

        public static readonly Color WallColor = new Color(0.92f, 0.90f, 0.86f, 1f);
        public static readonly Color WallTrimColor = new Color(0.36f, 0.39f, 0.43f, 1f);
        public static readonly Color SelectionColor = new Color(0.24f, 0.72f, 1.0f, 1f);
        public static readonly Color DoorConnectedColor = new Color(0.20f, 0.78f, 0.38f, 1f);
        public static readonly Color DoorDisconnectedColor = new Color(0.88f, 0.24f, 0.22f, 1f);
        public static readonly Color DoorFrameColor = new Color(0.42f, 0.31f, 0.22f, 1f);
        public static readonly Color EntranceColor = new Color(0.98f, 0.74f, 0.20f, 1f);
        public static readonly Color WarningColor = new Color(0.95f, 0.28f, 0.20f, 1f);

        public static readonly Color GridTileLight = new Color(0.79f, 0.83f, 0.78f, 1f);
        public static readonly Color GridTileDark = new Color(0.73f, 0.78f, 0.72f, 1f);
        public static readonly Color GridBorderColor = new Color(0.29f, 0.33f, 0.36f, 1f);

        public static readonly Color GhostValidColor = new Color(0.22f, 0.85f, 0.40f, 0.48f);
        public static readonly Color GhostInvalidColor = new Color(0.92f, 0.22f, 0.22f, 0.50f);
        public static readonly Color GhostDemolishColor = new Color(0.96f, 0.32f, 0.14f, 0.55f);

        public static Color GetRoomFloorColor(RoomCategory category)
        {
            switch (category)
            {
                case RoomCategory.Reception:
                    return new Color(0.84f, 0.67f, 0.40f, 1f);
                case RoomCategory.Corridor:
                    return new Color(0.68f, 0.70f, 0.72f, 1f);
                case RoomCategory.GuestRoom:
                    return new Color(0.76f, 0.82f, 0.88f, 1f);
                case RoomCategory.HousekeepingRoom:
                    return new Color(0.56f, 0.79f, 0.77f, 1f);
                case RoomCategory.StaffRoom:
                    return new Color(0.64f, 0.80f, 0.62f, 1f);
                case RoomCategory.Restaurant:
                    return new Color(0.83f, 0.56f, 0.46f, 1f);
                default:
                    return new Color(0.75f, 0.75f, 0.75f, 1f);
            }
        }

        public static Color GetGuestRoomAccent(string roomTypeCode)
        {
            if (string.IsNullOrEmpty(roomTypeCode))
            {
                return new Color(0.32f, 0.53f, 0.76f, 1f);
            }

            string code = roomTypeCode.ToUpperInvariant();
            if (code.Contains("STE")) return new Color(0.58f, 0.40f, 0.76f, 1f);
            if (code.Contains("DLX")) return new Color(0.24f, 0.56f, 0.74f, 1f);
            if (code.Contains("FAM")) return new Color(0.32f, 0.67f, 0.52f, 1f);
            if (code.Contains("DBL")) return new Color(0.36f, 0.53f, 0.78f, 1f);
            if (code.Contains("SGL")) return new Color(0.52f, 0.64f, 0.74f, 1f);
            return new Color(0.40f, 0.55f, 0.72f, 1f);
        }

        public static Color GetAgentRoleColor(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist:
                    return new Color(0.20f, 0.45f, 0.90f, 1f);
                case EmployeeRole.Housekeeper:
                    return new Color(0.14f, 0.72f, 0.58f, 1f);
                case EmployeeRole.MaintenanceTechnician:
                    return new Color(0.92f, 0.52f, 0.16f, 1f);
                case EmployeeRole.HotelManager:
                    return new Color(0.56f, 0.28f, 0.78f, 1f);
                case EmployeeRole.RestaurantStaff:
                    return new Color(0.84f, 0.24f, 0.30f, 1f);
                case EmployeeRole.Security:
                    return new Color(0.18f, 0.26f, 0.40f, 1f);
                case EmployeeRole.Accountant:
                    return new Color(0.72f, 0.66f, 0.24f, 1f);
                default:
                    return new Color(0.60f, 0.60f, 0.60f, 1f);
            }
        }

        public static Material GetOpaque(Color color)
        {
            Color32 key = color;
            if (OpaqueCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            if (_opaqueShader == null)
            {
                _opaqueShader = Shader.Find("Standard");
                if (_opaqueShader == null)
                {
                    _opaqueShader = Shader.Find("Legacy Shaders/Diffuse");
                }
            }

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

        public static Material GetTransparent(Color color)
        {
            Color32 key = color;
            if (TransparentCache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            if (_transparentShader == null)
            {
                _transparentShader = Shader.Find("Standard");
                if (_transparentShader == null)
                {
                    _transparentShader = Shader.Find("Sprites/Default");
                }
            }

            var mat = new Material(_transparentShader)
            {
                color = color,
                name = "Hotelium_Trans_" + ColorUtility.ToHtmlStringRGBA(color)
            };

            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3f); // Standard shader Transparent mode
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
    }
}

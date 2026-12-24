using System;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Shared dark-slate Big Ambitions-inspired visual theme, typography, and formatting helpers.
    /// Zero business logic — presentation styling only.
    /// </summary>
    public static class UiTheme
    {
        private static Font _cachedFont;
        private static Sprite _whiteSprite;

        // Core dark-slate surfaces
        public static readonly Color BgPanelDark = new Color(0.06f, 0.09f, 0.16f, 0.94f);
        public static readonly Color BgPanelSolid = new Color(0.07f, 0.10f, 0.18f, 0.98f);
        public static readonly Color BgPanelHeader = new Color(0.11f, 0.16f, 0.24f, 1.0f);
        public static readonly Color BgCard = new Color(0.10f, 0.14f, 0.22f, 0.98f);
        public static readonly Color BgCardAlt = new Color(0.08f, 0.12f, 0.19f, 0.98f);
        public static readonly Color BgInput = new Color(0.04f, 0.07f, 0.12f, 1.0f);
        public static readonly Color BgTrack = new Color(0.15f, 0.20f, 0.29f, 1.0f);
        public static readonly Color BgModalBackdrop = new Color(0.01f, 0.02f, 0.06f, 0.76f);
        public static readonly Color BgOverlayStrip = new Color(0.05f, 0.08f, 0.14f, 0.88f);

        // Borders
        public static readonly Color BorderSubtle = new Color(0.20f, 0.26f, 0.36f, 1.0f);
        public static readonly Color BorderStrong = new Color(0.32f, 0.40f, 0.52f, 1.0f);
        public static readonly Color BorderAccent = new Color(0.22f, 0.74f, 0.97f, 1.0f);

        // Accents & interactive states
        public static readonly Color AccentPrimary = new Color(0.05f, 0.65f, 0.91f, 1.0f);
        public static readonly Color AccentActive = new Color(0.01f, 0.52f, 0.78f, 1.0f);
        public static readonly Color AccentSoft = new Color(0.10f, 0.30f, 0.46f, 1.0f);
        public static readonly Color BtnNeutral = new Color(0.16f, 0.22f, 0.31f, 1.0f);
        public static readonly Color BtnHover = new Color(0.23f, 0.31f, 0.42f, 1.0f);
        public static readonly Color BtnDisabled = new Color(0.11f, 0.14f, 0.20f, 0.85f);

        // Status colors
        public static readonly Color Success = new Color(0.13f, 0.77f, 0.37f, 1.0f);
        public static readonly Color SuccessBtn = new Color(0.08f, 0.50f, 0.24f, 1.0f);
        public static readonly Color SuccessBg = new Color(0.03f, 0.22f, 0.11f, 0.96f);

        public static readonly Color Warning = new Color(0.96f, 0.62f, 0.04f, 1.0f);
        public static readonly Color WarningBtn = new Color(0.71f, 0.33f, 0.04f, 1.0f);
        public static readonly Color WarningBg = new Color(0.28f, 0.12f, 0.02f, 0.96f);

        public static readonly Color Danger = new Color(0.94f, 0.27f, 0.27f, 1.0f);
        public static readonly Color DangerBtn = new Color(0.68f, 0.13f, 0.13f, 1.0f);
        public static readonly Color DangerBg = new Color(0.27f, 0.04f, 0.04f, 0.96f);

        public static readonly Color Info = new Color(0.22f, 0.74f, 0.97f, 1.0f);
        public static readonly Color InfoBg = new Color(0.05f, 0.18f, 0.28f, 0.96f);

        // Typography colors
        public static readonly Color TextPrimary = new Color(0.95f, 0.96f, 0.98f, 1.0f);
        public static readonly Color TextSecondary = new Color(0.80f, 0.84f, 0.88f, 1.0f);
        public static readonly Color TextMuted = new Color(0.58f, 0.64f, 0.72f, 1.0f);
        public static readonly Color TextDisabled = new Color(0.40f, 0.46f, 0.55f, 1.0f);

        // Font sizes
        public const int FontTitle = 18;
        public const int FontSubtitle = 14;
        public const int FontBody = 13;
        public const int FontSmall = 12;
        public const int FontCaption = 11;
        public const int FontKpiLabel = 10;
        public const int FontKpiValue = 16;

        // Shared layout dimensions (1920x1080 reference canvas)
        public const float TopBarMainHeight = 52f;
        public const float TopBarSubHeight = 34f;
        public const float TopBarTotalHeight = TopBarMainHeight + TopBarSubHeight;
        public const float OverdraftBannerHeight = 26f;
        public const float BottomHintHeight = 24f;
        public const float BottomBarHeight = 70f;
        public const float BottomTotalHeight = BottomHintHeight + BottomBarHeight;
        public const float DrawerWidth = 560f;
        public const float InspectorWidth = 310f;

        public static Font GetFont()
        {
            if (_cachedFont != null)
            {
                return _cachedFont;
            }

            _cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_cachedFont == null)
            {
                _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return _cachedFont;
        }

        public static Sprite GetWhiteSprite()
        {
            if (_whiteSprite != null)
            {
                return _whiteSprite;
            }

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                name = "Hotelium_UiWhite",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new[] { Color.white, Color.white, Color.white, Color.white };
            tex.SetPixels(px);
            tex.Apply(false, true);
            _whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 2f, 2f), new Vector2(0.5f, 0.5f), 100f);
            return _whiteSprite;
        }

        public static string GetCurrencySymbol(string currencyCode)
        {
            if (string.IsNullOrEmpty(currencyCode))
            {
                return "\u20AC";
            }

            string code = currencyCode.ToUpperInvariant();
            if (code == "EUR") return "\u20AC";
            if (code == "GBP") return "\u00A3";
            if (code == "USD") return "$";
            if (code == "CHF") return "CHF ";
            return code + " ";
        }

        public static string FormatMoney(decimal amount, string symbolOrCode, bool includePlus = false, bool decimals = false)
        {
            string symbol = (symbolOrCode != null && symbolOrCode.Length == 3 && char.IsLetter(symbolOrCode[0]) && char.IsLetter(symbolOrCode[1]))
                ? GetCurrencySymbol(symbolOrCode)
                : (symbolOrCode ?? "\u20AC");

            string fmt = decimals ? "N2" : "N0";
            if (amount < 0m)
            {
                return "-" + symbol + Math.Abs(amount).ToString(fmt);
            }

            if (includePlus && amount > 0m)
            {
                return "+" + symbol + amount.ToString(fmt);
            }

            return symbol + amount.ToString(fmt);
        }

        public static string FormatMinutes(int minuteOfDay)
        {
            int wrapped = ((minuteOfDay % 1440) + 1440) % 1440;
            int h = wrapped / 60;
            int m = wrapped % 60;
            return h.ToString("00") + ":" + m.ToString("00");
        }

        public static string FormatShiftRange(int startMinute, int durationMinutes)
        {
            return FormatMinutes(startMinute) + "\u2013" + FormatMinutes(startMinute + durationMinutes);
        }

        public static string FormatTierShort(ProgressionTier tier)
        {
            switch (tier)
            {
                case ProgressionTier.Tier1Startup: return "T1";
                case ProgressionTier.Tier2Boutique: return "T2";
                case ProgressionTier.Tier3CityHotel: return "T3";
                case ProgressionTier.Tier4Upscale: return "T4";
                case ProgressionTier.Tier5Flagship: return "T5";
                default: return "T?";
            }
        }

        public static string FormatTierName(ProgressionTier tier)
        {
            switch (tier)
            {
                case ProgressionTier.Tier1Startup: return "Tier 1 \u2014 Startup";
                case ProgressionTier.Tier2Boutique: return "Tier 2 \u2014 Boutique";
                case ProgressionTier.Tier3CityHotel: return "Tier 3 \u2014 City Hotel";
                case ProgressionTier.Tier4Upscale: return "Tier 4 \u2014 Upscale (Post-MVP)";
                case ProgressionTier.Tier5Flagship: return "Tier 5 \u2014 Flagship (Post-MVP)";
                default: return tier.ToString();
            }
        }

        public static string FormatRole(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist: return "Receptionist";
                case EmployeeRole.Housekeeper: return "Housekeeper";
                case EmployeeRole.MaintenanceTechnician: return "Maintenance Tech";
                case EmployeeRole.HotelManager: return "Hotel Manager";
                case EmployeeRole.RestaurantStaff: return "Restaurant Staff";
                case EmployeeRole.Security: return "Security";
                case EmployeeRole.Accountant: return "Accountant";
                default: return role.ToString();
            }
        }

        public static string FormatSegment(GuestSegment segment)
        {
            switch (segment)
            {
                case GuestSegment.Business: return "Business";
                case GuestSegment.Tourist: return "Tourist";
                case GuestSegment.Family: return "Family";
                case GuestSegment.EventVisitor: return "Event Visitor";
                case GuestSegment.Luxury: return "Luxury";
                case GuestSegment.Budget: return "Budget";
                case GuestSegment.LongStay: return "Long-Stay";
                default: return segment.ToString();
            }
        }

        public static string FormatLoanTier(LoanTier tier)
        {
            switch (tier)
            {
                case LoanTier.Starter: return "Starter Credit";
                case LoanTier.Growth: return "Growth Loan";
                case LoanTier.Expansion: return "Expansion Loan";
                default: return tier.ToString();
            }
        }

        public static string FormatMarketingTier(MarketingTier tier)
        {
            switch (tier)
            {
                case MarketingTier.None: return "None (Organic)";
                case MarketingTier.LocalListings: return "Local Listings";
                case MarketingTier.CityAds: return "City Ads";
                case MarketingTier.TravelCampaigns: return "Travel Campaigns";
                default: return tier.ToString();
            }
        }

        public static string FormatRoomCategory(RoomCategory category)
        {
            switch (category)
            {
                case RoomCategory.Reception: return "Reception";
                case RoomCategory.Corridor: return "Corridor";
                case RoomCategory.GuestRoom: return "Guest Room";
                case RoomCategory.HousekeepingRoom: return "Housekeeping";
                case RoomCategory.StaffRoom: return "Staff Room";
                case RoomCategory.Restaurant: return "Restaurant";
                default: return category.ToString();
            }
        }

        public static string FormatStars(float starRating)
        {
            return "\u2605 " + starRating.ToString("0.0");
        }
    }
}

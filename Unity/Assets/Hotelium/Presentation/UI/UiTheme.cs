using System;
using System.Collections.Generic;
using System.Text;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Obsidian-glass modern tycoon theme (Big Ambitions x Mad Games Tycoon 2 palette),
    /// Inter typography (with safe built-in fallback), and formatting helpers.
    /// Zero business logic — presentation styling only.
    /// </summary>
    public static class UiTheme
    {
        private static Font _cachedRegularFont;
        private static Font _cachedBoldFont;
        private static bool _regularFontLoaded;
        private static bool _boldFontLoaded;
        private static Sprite _whiteSprite;

        // Obsidian-glass surfaces (#0F1623 base, #172233 cards)
        public static readonly Color BgPanelDark = new Color(0.106f, 0.098f, 0.090f, 0.95f);      // #1B1917 Espresso
        public static readonly Color BgPanelSolid = new Color(0.133f, 0.118f, 0.106f, 0.98f);     // #221E1B Walnut
        public static readonly Color BgPanelHeader = new Color(0.086f, 0.118f, 0.169f, 0.99f);    // #161E2B Royal Navy
        public static readonly Color BgCard = new Color(0.165f, 0.145f, 0.129f, 0.97f);           // #2A2521 Warm Card
        public static readonly Color BgCardAlt = new Color(0.137f, 0.122f, 0.106f, 0.97f);        // #231F1B Dark Card
        public static readonly Color BgInput = new Color(0.078f, 0.071f, 0.063f, 1.0f);           // #141210 Deep Well
        public static readonly Color BgTrack = new Color(0.212f, 0.184f, 0.157f, 1.0f);           // #362F28 Bar Track
        public static readonly Color BgModalBackdrop = new Color(0.051f, 0.043f, 0.035f, 0.78f);  // #0D0B09 Dim
        public static readonly Color BgOverlayStrip = new Color(0.106f, 0.098f, 0.090f, 0.94f);   // #1B1917 Strip
        public static readonly Color BgLedgerCream = new Color(0.957f, 0.925f, 0.863f, 1.0f);     // #F4ECDC Parchment

        // Borders (Grand Boutique Brass & Walnut)
        public static readonly Color BorderSubtle = new Color(0.290f, 0.247f, 0.200f, 1.0f);      // #4A3F33
        public static readonly Color BorderCard = new Color(0.369f, 0.306f, 0.239f, 1.0f);        // #5E4E3D
        public static readonly Color BorderStrong = new Color(0.784f, 0.635f, 0.322f, 1.0f);      // #C8A252 Brass
        public static readonly Color BorderBrass = new Color(0.784f, 0.635f, 0.322f, 1.0f);       // #C8A252
        public static readonly Color BorderBrassDim = new Color(0.478f, 0.384f, 0.204f, 1.0f);    // #7A6234
        public static readonly Color BorderAccent = new Color(0.910f, 0.757f, 0.353f, 1.0f);      // #E8C15A Gold
        public static readonly Color InnerHighlight = new Color(0.969f, 0.945f, 0.890f, 0.06f);

        // Accents & Buttons (Burnished Gold & Espresso)
        public static readonly Color AccentPrimary = new Color(0.831f, 0.659f, 0.294f, 1.0f);     // #D4A84B
        public static readonly Color AccentActive = new Color(0.722f, 0.537f, 0.176f, 1.0f);      // #B8892D
        public static readonly Color AccentSoft = new Color(0.239f, 0.192f, 0.106f, 1.0f);        // #3D311B
        public static readonly Color AccentGold = new Color(0.910f, 0.757f, 0.353f, 1.0f);        // #E8C15A
        public static readonly Color BtnNeutral = new Color(0.196f, 0.173f, 0.149f, 1.0f);        // #322C26
        public static readonly Color BtnHover = new Color(0.271f, 0.235f, 0.200f, 1.0f);          // #453C33

        // Category accents (Warm jewel tones on #2A2521)
        public static readonly Color CatBuild = new Color(0.831f, 0.659f, 0.294f, 1.0f);          // #D4A84B
        public static readonly Color CatBuildBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);        // #2A2521
        public static readonly Color CatFinance = new Color(0.282f, 0.690f, 0.471f, 1.0f);        // #48B078
        public static readonly Color CatFinanceBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatMarket = new Color(0.353f, 0.624f, 0.831f, 1.0f);         // #5A9FD4
        public static readonly Color CatMarketBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatLoans = new Color(0.851f, 0.627f, 0.271f, 1.0f);          // #D9A045
        public static readonly Color CatLoansBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatStaff = new Color(0.322f, 0.722f, 0.784f, 1.0f);          // #52B8C8
        public static readonly Color CatStaffBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatReviews = new Color(0.710f, 0.545f, 0.902f, 1.0f);        // #B58BE6
        public static readonly Color CatReviewsBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatGoals = new Color(0.878f, 0.439f, 0.471f, 1.0f);          // #E07078
        public static readonly Color CatGoalsBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatResearch = new Color(0.357f, 0.643f, 0.851f, 1.0f);       // #5BA4D9
        public static readonly Color CatResearchBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color CatWorld = new Color(0.282f, 0.722f, 0.557f, 1.0f);          // #48B88E
        public static readonly Color CatWorldBg = new Color(0.165f, 0.145f, 0.129f, 1.0f);
        public static readonly Color BtnDisabled = new Color(0.141f, 0.125f, 0.110f, 0.85f);      // #24201C

        // Semantics (warm-tinted on espresso grounds)
        public static readonly Color Success = new Color(0.220f, 0.631f, 0.412f, 1.0f);           // #38A169
        public static readonly Color SuccessBtn = new Color(0.169f, 0.498f, 0.322f, 1.0f);        // #2B7F52
        public static readonly Color SuccessBg = new Color(0.114f, 0.180f, 0.137f, 0.96f);        // #1D2E23

        public static readonly Color Warning = new Color(0.851f, 0.510f, 0.169f, 1.0f);           // #D9822B
        public static readonly Color WarningBtn = new Color(0.659f, 0.380f, 0.114f, 1.0f);        // #A8611D
        public static readonly Color WarningBg = new Color(0.200f, 0.145f, 0.090f, 0.96f);        // #332517

        public static readonly Color Danger = new Color(0.773f, 0.231f, 0.231f, 1.0f);            // #C53B3B
        public static readonly Color DangerBtn = new Color(0.604f, 0.169f, 0.169f, 1.0f);         // #9A2B2B
        public static readonly Color DangerBg = new Color(0.200f, 0.106f, 0.106f, 0.96f);         // #331B1B

        public static readonly Color Info = new Color(0.290f, 0.565f, 0.722f, 1.0f);              // #4A90B8
        public static readonly Color InfoBg = new Color(0.106f, 0.157f, 0.200f, 0.96f);           // #1B2833

        public static readonly Color Purple = new Color(0.710f, 0.545f, 0.902f, 1.0f);            // #B58BE6
        public static readonly Color PurpleBg = new Color(0.157f, 0.125f, 0.196f, 0.96f);         // #282032
        public static readonly Color Gold = AccentGold;
        public static readonly Color GapRed = new Color(0.478f, 0.169f, 0.157f, 0.92f);
        public static readonly Color StaffedGreen = new Color(0.220f, 0.631f, 0.412f, 0.95f);

        // Text (Warm Ivory & Espresso Ink)
        public static readonly Color TextPrimary = new Color(0.969f, 0.945f, 0.890f, 1.0f);       // #F7F1E3
        public static readonly Color TextSecondary = new Color(0.784f, 0.749f, 0.659f, 1.0f);     // #C8BFA8
        public static readonly Color TextMuted = new Color(0.580f, 0.537f, 0.467f, 1.0f);         // #948977
        public static readonly Color TextDisabled = new Color(0.369f, 0.337f, 0.294f, 1.0f);      // #5E564B
        public static readonly Color TextDarkInk = new Color(0.129f, 0.102f, 0.078f, 1.0f);       // #211A14

        // Typography scale hierarchy (11 / 12 / 14 / 17 / 22)
        public const int FontTitle = 22;
        public const int FontSubtitle = 17;
        public const int FontHeading = 15;
        public const int FontBody = 13;
        public const int FontSmall = 12;
        public const int FontCaption = 11;
        public const int FontKpiLabel = 10;
        public const int FontKpiValue = 17;

        // Layout
        public const float TopBarMargin = 10f;
        public const float TopBarMainHeight = 56f;
        public const float TopBarSubHeight = 0f;
        public const float TopBarTotalHeight = 92f;
        public const float OverdraftBannerHeight = 28f;
        public const float BottomMargin = 12f;
        public const float BottomDockHeight = 70f;
        public const float BottomHintHeight = 0f;
        public const float BottomBarHeight = 86f;
        public const float WorldLensBarHeight = 54f;
        public const float BottomTotalHeight = BottomBarHeight;
        public const float BuildTrayHeight = 104f;
        public const float DrawerWidth = 680f;
        public const float InspectorWidth = 348f;
        public const float LiveSidebarWidth = 256f;
        public const float EventTickerWidth = 270f;
        public const float EventTickerExpandedHeight = 108f;
        public const float EventTickerCollapsedHeight = 28f;

        public static bool HasDedicatedBoldFont
        {
            get
            {
                EnsureFontsLoaded();
                return _cachedBoldFont != null;
            }
        }

        public static Font GetFont()
        {
            EnsureFontsLoaded();
            return _cachedRegularFont;
        }

        public static Font GetBoldFont()
        {
            EnsureFontsLoaded();
            return _cachedBoldFont != null ? _cachedBoldFont : _cachedRegularFont;
        }

        public static void ApplyFont(Text label, FontStyle style)
        {
            if (label == null) return;
            EnsureFontsLoaded();

            bool wantsBold = (style & FontStyle.Bold) != 0;
            bool wantsItalic = (style & FontStyle.Italic) != 0;

            if (wantsBold && _cachedBoldFont != null)
            {
                label.font = _cachedBoldFont;
                label.fontStyle = wantsItalic ? FontStyle.Italic : FontStyle.Normal;
            }
            else
            {
                label.font = _cachedRegularFont;
                label.fontStyle = style;
            }
        }

        private static bool IsFontUsable(Font font)
        {
            if (font == null) return false;
            try
            {
                font.RequestCharactersInTexture("A0\u20AC", 16);
                CharacterInfo info;
                return font.GetCharacterInfo('A', out info, 16) && info.advance > 0;
            }
            catch
            {
                return false;
            }
        }

        private static void EnsureFontsLoaded()
        {
            bool resolvedAny = false;
            if (!_regularFontLoaded)
            {
                _regularFontLoaded = true;
                resolvedAny = true;

                Font candidate = Resources.Load<Font>("Fonts/Rubik-Regular");
                if (IsFontUsable(candidate))
                {
                    _cachedRegularFont = candidate;
                }
                else
                {
                    candidate = Resources.Load<Font>("Fonts/Inter-Regular");
                    if (IsFontUsable(candidate))
                    {
                        _cachedRegularFont = candidate;
                    }
                    else
                    {
                        if (candidate != null)
                        {
                            Debug.LogWarning("[Hotelium] Bundled regular fonts loaded but have no usable glyphs — falling back to LegacyRuntime.ttf.");
                        }

                        candidate = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                        if (IsFontUsable(candidate))
                        {
                            _cachedRegularFont = candidate;
                        }
                        else
                        {
                            _cachedRegularFont = Resources.GetBuiltinResource<Font>("Arial.ttf") ?? candidate;
                        }
                    }
                }
            }

            if (!_boldFontLoaded)
            {
                _boldFontLoaded = true;
                resolvedAny = true;

                Font boldCandidate = Resources.Load<Font>("Fonts/Rubik-Bold");
                if (IsFontUsable(boldCandidate))
                {
                    _cachedBoldFont = boldCandidate;
                }
                else
                {
                    boldCandidate = Resources.Load<Font>("Fonts/Inter-Bold");
                    if (IsFontUsable(boldCandidate))
                    {
                        _cachedBoldFont = boldCandidate;
                    }
                    else
                    {
                        if (boldCandidate != null)
                        {
                            Debug.LogWarning("[Hotelium] Bundled bold fonts loaded but have no usable glyphs — falling back to regular font + Bold style.");
                        }

                        _cachedBoldFont = null;
                    }
                }
            }

            if (resolvedAny)
            {
                Debug.Log(
                    "[Hotelium] UI Font resolved: regular=" + (_cachedRegularFont != null ? _cachedRegularFont.name : "NULL") +
                    " (usable=" + IsFontUsable(_cachedRegularFont) + "), bold=" +
                    (_cachedBoldFont != null ? _cachedBoldFont.name : "NULL") +
                    " (usable=" + IsFontUsable(_cachedBoldFont) + ")");
            }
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
                case RoomCategory.Elevator: return "Elevator";
                case RoomCategory.Spa: return "Spa";
                default: return category.ToString();
            }
        }

        public static string FormatStars(float starRating)
        {
            return starRating.ToString("0.0") + " / 5";
        }

        public static string FormatRoleShort(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist: return "REC";
                case EmployeeRole.Housekeeper: return "HK";
                case EmployeeRole.MaintenanceTechnician: return "MNT";
                case EmployeeRole.HotelManager: return "MGR";
                case EmployeeRole.RestaurantStaff: return "RST";
                case EmployeeRole.Security: return "SEC";
                case EmployeeRole.Accountant: return "ACC";
                default: return "STF";
            }
        }

        public static Color GetRoleColor(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist: return Info;
                case EmployeeRole.Housekeeper: return Success;
                case EmployeeRole.MaintenanceTechnician: return Warning;
                case EmployeeRole.HotelManager: return Purple;
                default: return TextSecondary;
            }
        }

        public static Color GetRoleBgColor(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist: return InfoBg;
                case EmployeeRole.Housekeeper: return SuccessBg;
                case EmployeeRole.MaintenanceTechnician: return WarningBg;
                case EmployeeRole.HotelManager: return PurpleBg;
                default: return BgInput;
            }
        }

        public static string FormatGuestState(GuestVisualState state)
        {
            switch (state)
            {
                case GuestVisualState.TaxiArriving: return "Arriving";
                case GuestVisualState.WalkingToReception: return "To Reception";
                case GuestVisualState.QueuingAtReception: return "Queuing";
                case GuestVisualState.CheckingIn: return "Checking In";
                case GuestVisualState.WalkingToRoom: return "To Room";
                case GuestVisualState.InRoomResting: return "In Room";
                case GuestVisualState.InRoomActive: return "In Room";
                case GuestVisualState.WalkingToCheckOut: return "To Checkout";
                case GuestVisualState.CheckingOut: return "Checking Out";
                case GuestVisualState.LeavingToTaxi: return "Leaving";
                case GuestVisualState.Departed: return "Departed";
                default: return state.ToString();
            }
        }

        public static string FormatTaskType(OperationalTaskType type)
        {
            switch (type)
            {
                case OperationalTaskType.CheckIn: return "Check-In";
                case OperationalTaskType.CheckOut: return "Check-Out";
                case OperationalTaskType.Cleaning: return "Cleaning";
                case OperationalTaskType.MinorRepair: return "Repair";
                case OperationalTaskType.OutOfOrderRepair: return "OOO Repair";
                case OperationalTaskType.Rest: return "Break";
                case OperationalTaskType.Inspection: return "Inspect";
                case OperationalTaskType.IncidentResponse: return "Incident";
                default: return type.ToString();
            }
        }

        public static string FormatWeatherShort(WeatherCondition weather)
        {
            switch (weather)
            {
                case WeatherCondition.Sunny: return "SUN";
                case WeatherCondition.Cloudy: return "CLD";
                case WeatherCondition.Rainy: return "RAIN";
                case WeatherCondition.Stormy: return "STRM";
                default: return weather.ToString().ToUpperInvariant();
            }
        }

        public static Sprite GetWeatherIcon(WeatherCondition weather)
        {
            switch (weather)
            {
                case WeatherCondition.Sunny: return UiIcons.WeatherSun;
                case WeatherCondition.Cloudy: return UiIcons.WeatherCloud;
                case WeatherCondition.Rainy:
                case WeatherCondition.Stormy:
                    return UiIcons.WeatherRain;
                default:
                    return UiIcons.WeatherSun;
            }
        }

        public static string FormatIncidentType(IncidentType type)
        {
            switch (type)
            {
                case IncidentType.PlumbingLeak: return "Plumbing Leak";
                case IncidentType.PowerFlicker: return "Power Flicker";
                case IncidentType.NoiseComplaint: return "Noise Complaint";
                case IncidentType.Lockout: return "Room Lockout";
                default: return type.ToString();
            }
        }

        public static string FormatPressureLevel(StaffPressureLevel level)
        {
            switch (level)
            {
                case StaffPressureLevel.Low: return "Low";
                case StaffPressureLevel.Normal: return "Normal";
                case StaffPressureLevel.High: return "High";
                default: return level.ToString();
            }
        }

        public static string FormatBookingChannel(BookingChannel channel)
        {
            switch (channel)
            {
                case BookingChannel.Direct: return "Direct";
                case BookingChannel.Ota: return "OTA";
                default: return channel.ToString();
            }
        }

        public static string FormatDifficulty(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Relaxed: return "Relaxed";
                case DifficultyPreset.Normal: return "Normal";
                case DifficultyPreset.Hard: return "Hard";
                case DifficultyPreset.Tycoon: return "Tycoon";
                default: return preset.ToString();
            }
        }

        public static Color GetDifficultyColor(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Relaxed: return Success;
                case DifficultyPreset.Normal: return Info;
                case DifficultyPreset.Hard: return Warning;
                case DifficultyPreset.Tycoon: return Danger;
                default: return TextSecondary;
            }
        }

        public static Color GetDifficultyBgColor(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Relaxed: return SuccessBg;
                case DifficultyPreset.Normal: return InfoBg;
                case DifficultyPreset.Hard: return WarningBg;
                case DifficultyPreset.Tycoon: return DangerBg;
                default: return BgCard;
            }
        }

        public static string GetDifficultySummary(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Relaxed:
                    return "Cash 120k  \u00B7  Debt 0  \u00B7  Tax 10%  \u00B7  Wages 0.85\u00D7  \u00B7  Rivals 0%  \u00B7  Wear 0.60\u00D7";
                case DifficultyPreset.Normal:
                    return "Cash 60k  \u00B7  Debt 0  \u00B7  Tax 15%  \u00B7  Wages 1.00\u00D7  \u00B7  Rivals 35%  \u00B7  Wear 1.00\u00D7";
                case DifficultyPreset.Hard:
                    return "Cash 40k  \u00B7  Debt 10k  \u00B7  Tax 20%  \u00B7  Wages 1.15\u00D7  \u00B7  Rivals 70%  \u00B7  Wear 1.35\u00D7";
                case DifficultyPreset.Tycoon:
                    return "Cash 28k  \u00B7  Debt 25k  \u00B7  Tax 25%  \u00B7  Wages 1.30\u00D7  \u00B7  Rivals 100%  \u00B7  Wear 1.75\u00D7";
                default:
                    return string.Empty;
            }
        }

        public static string FormatEconomicPhaseShort(EconomicPhase phase)
        {
            switch (phase)
            {
                case EconomicPhase.Boom: return "BOOM";
                case EconomicPhase.Prosperity: return "PROSP.";
                case EconomicPhase.Normal: return "NORMAL";
                case EconomicPhase.Recession: return "RECESS.";
                case EconomicPhase.Depression: return "DEPRESS.";
                default: return phase.ToString().ToUpperInvariant();
            }
        }

        public static string FormatEconomicPhase(EconomicPhase phase)
        {
            switch (phase)
            {
                case EconomicPhase.Boom: return "Boom";
                case EconomicPhase.Prosperity: return "Prosperity";
                case EconomicPhase.Normal: return "Normal";
                case EconomicPhase.Recession: return "Recession";
                case EconomicPhase.Depression: return "Depression";
                default: return phase.ToString();
            }
        }

        public static Color GetEconomicPhaseColor(EconomicPhase phase)
        {
            switch (phase)
            {
                case EconomicPhase.Boom: return Success;
                case EconomicPhase.Prosperity: return Info;
                case EconomicPhase.Normal: return TextSecondary;
                case EconomicPhase.Recession: return Warning;
                case EconomicPhase.Depression: return Danger;
                default: return TextSecondary;
            }
        }

        public static Color GetEconomicPhaseBgColor(EconomicPhase phase)
        {
            switch (phase)
            {
                case EconomicPhase.Boom: return SuccessBg;
                case EconomicPhase.Prosperity: return InfoBg;
                case EconomicPhase.Normal: return BgCard;
                case EconomicPhase.Recession: return WarningBg;
                case EconomicPhase.Depression: return DangerBg;
                default: return BgCard;
            }
        }

        public static string FormatRivalArchetype(RivalArchetype archetype)
        {
            switch (archetype)
            {
                case RivalArchetype.BudgetUndercutter: return "Budget";
                case RivalArchetype.BoutiqueQuality: return "Boutique";
                case RivalArchetype.CorporateChain: return "Chain";
                default: return archetype.ToString();
            }
        }

        public static string FormatRivalAction(RivalActionKind kind)
        {
            switch (kind)
            {
                case RivalActionKind.None: return "Steady";
                case RivalActionKind.TargetedRateUndercut: return "Rate Undercut";
                case RivalActionKind.MarketingBlitz: return "Mkt Blitz";
                case RivalActionKind.StaffPoachAttempt: return "Staff Poach";
                default: return kind.ToString();
            }
        }

        public static string FormatInspectionType(InspectionType type)
        {
            switch (type)
            {
                case InspectionType.Hygiene: return "Hygiene";
                case InspectionType.FireSafety: return "Fire Safety";
                default: return type.ToString();
            }
        }

        public static string FormatFurnitureBonusSummary(FurnitureItemDto item)
        {
            if (item == null) return string.Empty;
            var sb = new StringBuilder();
            AppendBonus(sb, item.CheckInSpeedBonusPct, "% CI");
            AppendBonus(sb, item.CleanSpeedBonusPct, "% Clean");
            AppendBonus(sb, item.RepairSpeedBonusPct, "% Rep");
            AppendBonus(sb, item.ComfortBonus, " Comf");
            AppendBonus(sb, item.PrestigeBonus, " Prest");
            AppendBonus(sb, item.RateBonusPct, "% Rate");
            AppendBonus(sb, item.MoraleRecoveryBonusPct, "% Mor");
            AppendBonus(sb, item.FatigueRecoveryBonusPct, "% Rest");
            return sb.Length > 0 ? sb.ToString() : "Decor";
        }

        private static void AppendBonus(StringBuilder sb, float value, string suffix)
        {
            if (Mathf.Abs(value) < 0.01f) return;
            if (sb.Length > 0) sb.Append("  ");
            sb.Append(value > 0f ? "+" : string.Empty).Append(value.ToString("0")).Append(suffix);
        }

        /// <summary>
        /// Builds a tofu-safe 5-star meter using crisp procedural <see cref="UiIcons.Star"/> sprites.
        /// </summary>
        public static RectTransform CreateStarRatingMeter(string name, Transform parent, int filledStars, int maxStars = 5, float pipSize = 12f, float spacing = 2f)
        {
            RectTransform row = UiFactory.CreateRow(name, parent, spacing, TextAnchor.MiddleLeft);
            for (int i = 0; i < maxStars; i++)
            {
                RectTransform pip = UiFactory.CreateRect("Star_" + i, row);
                Image img = UiFactory.AddIconImage(pip.gameObject, UiIcons.Star, i < filledStars ? Gold : BgTrack);
                img.preserveAspect = true;
                UiFactory.SetLayout(pip.gameObject, minWidth: pipSize, minHeight: pipSize, prefWidth: pipSize, prefHeight: pipSize);
            }

            return row;
        }

        public static void UpdateStarRatingMeter(RectTransform meter, int filledStars)
        {
            if (meter == null) return;
            for (int i = 0; i < meter.childCount; i++)
            {
                Image img = meter.GetChild(i).GetComponent<Image>();
                if (img != null)
                {
                    img.color = i < filledStars ? Gold : BgTrack;
                }
            }
        }

        public static ShiftCoverageView BuildShiftCoverageStrip(string name, Transform parent, float labelWidth = 34f, float rowHeight = 10f)
        {
            RectTransform root = UiFactory.CreateColumn(name, parent, 3f);

            // Hour tick header (00, 06, 12, 18, 24)
            RectTransform axisRow = UiFactory.CreateRow("Axis", root, 0f);
            RectTransform axisPad = UiFactory.CreateRect("Pad", axisRow);
            UiFactory.SetLayout(axisPad.gameObject, minWidth: labelWidth, prefWidth: labelWidth, prefHeight: 12f);
            string[] ticks = { "00", "06", "12", "18", "24" };
            for (int i = 0; i < ticks.Length; i++)
            {
                TextAnchor align = i == 0 ? TextAnchor.MiddleLeft : (i == ticks.Length - 1 ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter);
                Text tick = UiFactory.CreateLabel("T_" + ticks[i], axisRow, ticks[i], 9, TextMuted, align);
                UiFactory.SetLayout(tick.gameObject, flexWidth: 1f, prefHeight: 12f);
            }

            var view = new ShiftCoverageView();
            view.Root = root;
            view.RecCells = CreateCoverageRow(root, "REC", Info, labelWidth, rowHeight);
            view.HkCells = CreateCoverageRow(root, "HK", Success, labelWidth, rowHeight);
            view.MaintCells = CreateCoverageRow(root, "MNT", Warning, labelWidth, rowHeight);
            return view;
        }

        private static Image[] CreateCoverageRow(Transform parent, string label, Color labelColor, float labelWidth, float rowHeight)
        {
            RectTransform row = UiFactory.CreateRow("Cov_" + label, parent, 1f, TextAnchor.MiddleLeft);
            Text lbl = UiFactory.CreateLabel("Lbl", row, label, 9, labelColor, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, minWidth: labelWidth, prefWidth: labelWidth, prefHeight: rowHeight);

            var cells = new Image[24];
            for (int h = 0; h < 24; h++)
            {
                RectTransform cell = UiFactory.CreateRect("H" + h, row);
                Image img = UiFactory.AddSlicedImage(cell.gameObject, UiSprites.Pill(2), GapRed, false);
                UiFactory.SetLayout(cell.gameObject, minWidth: 2f, prefHeight: rowHeight, flexWidth: 1f);
                cells[h] = img;
            }

            return cells;
        }

        public static bool IsAgentOnShiftAtMinute(AgentProxyDto agent, int minuteOfDay)
        {
            if (agent == null || agent.State == EmployeeState.Resigned) return false;
            if (agent.ShiftDurationMinutes >= 1440) return true;
            if (agent.ShiftDurationMinutes <= 0) return false;
            int offset = ((minuteOfDay - agent.ShiftStartMinuteOfDay) % 1440 + 1440) % 1440;
            return offset < agent.ShiftDurationMinutes;
        }
    }

    public sealed class ShiftCoverageView
    {
        public RectTransform Root;
        public Image[] RecCells;
        public Image[] HkCells;
        public Image[] MaintCells;

        public void Update(IReadOnlyList<AgentProxyDto> agents, int currentMinuteOfDay = -1)
        {
            int currentHour = currentMinuteOfDay >= 0 ? (((currentMinuteOfDay % 1440) + 1440) % 1440) / 60 : -1;
            UpdateRow(RecCells, agents, EmployeeRole.Receptionist, currentHour);
            UpdateRow(HkCells, agents, EmployeeRole.Housekeeper, currentHour);
            UpdateRow(MaintCells, agents, EmployeeRole.MaintenanceTechnician, currentHour);
        }

        private static void UpdateRow(Image[] cells, IReadOnlyList<AgentProxyDto> agents, EmployeeRole role, int currentHour)
        {
            if (cells == null) return;
            for (int h = 0; h < 24; h++)
            {
                int sampleMinute = h * 60 + 30;
                bool covered = false;
                if (agents != null)
                {
                    for (int i = 0; i < agents.Count; i++)
                    {
                        if (agents[i].Role == role && UiTheme.IsAgentOnShiftAtMinute(agents[i], sampleMinute))
                        {
                            covered = true;
                            break;
                        }
                    }
                }

                Color c = covered ? UiTheme.StaffedGreen : UiTheme.GapRed;
                if (h == currentHour)
                {
                    c = covered ? Color.Lerp(c, Color.white, 0.35f) : Color.Lerp(c, UiTheme.Warning, 0.45f);
                }

                cells[h].color = c;
            }
        }
    }
}

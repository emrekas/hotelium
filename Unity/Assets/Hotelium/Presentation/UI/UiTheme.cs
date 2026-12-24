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
    /// Shared warm-slate + cream visual theme (Mad Games Tycoon 2 / Hearthside palette),
    /// typography, and formatting helpers. Zero business logic — presentation styling only.
    /// </summary>
    public static class UiTheme
    {
        private static Font _cachedFont;
        private static Sprite _whiteSprite;

        // Core warm navy-slate surfaces (#17202C / #1E2A3A)
        public static readonly Color BgPanelDark = new Color(0.090f, 0.125f, 0.173f, 0.93f);
        public static readonly Color BgPanelSolid = new Color(0.090f, 0.125f, 0.173f, 0.97f);
        public static readonly Color BgPanelHeader = new Color(0.118f, 0.165f, 0.227f, 0.99f);
        public static readonly Color BgCard = new Color(0.118f, 0.165f, 0.227f, 0.96f);
        public static readonly Color BgCardAlt = new Color(0.098f, 0.141f, 0.196f, 0.96f);
        public static readonly Color BgInput = new Color(0.063f, 0.090f, 0.125f, 1.0f);
        public static readonly Color BgTrack = new Color(0.145f, 0.204f, 0.278f, 1.0f);
        public static readonly Color BgModalBackdrop = new Color(0.045f, 0.068f, 0.105f, 0.72f);
        public static readonly Color BgOverlayStrip = new Color(0.082f, 0.114f, 0.157f, 0.90f);

        // Borders (#33475E subtle)
        public static readonly Color BorderSubtle = new Color(0.200f, 0.278f, 0.369f, 1.0f);
        public static readonly Color BorderStrong = new Color(0.278f, 0.376f, 0.494f, 1.0f);
        public static readonly Color BorderAccent = new Color(0.302f, 0.659f, 1.000f, 1.0f);

        // Accents & interactive states (sky #4DA8FF + amber-gold #F2B134)
        public static readonly Color AccentPrimary = new Color(0.180f, 0.545f, 0.910f, 1.0f);
        public static readonly Color AccentActive = new Color(0.129f, 0.427f, 0.741f, 1.0f);
        public static readonly Color AccentSoft = new Color(0.133f, 0.275f, 0.424f, 1.0f);
        public static readonly Color AccentGold = new Color(0.949f, 0.694f, 0.204f, 1.0f);
        public static readonly Color BtnNeutral = new Color(0.165f, 0.227f, 0.310f, 1.0f);
        public static readonly Color BtnHover = new Color(0.224f, 0.306f, 0.412f, 1.0f);
        public static readonly Color BtnDisabled = new Color(0.125f, 0.165f, 0.220f, 0.85f);

        // Status colors (teal #20C997, amber-gold #F2B134, coral #F05A5B, sky #4DA8FF)
        public static readonly Color Success = new Color(0.125f, 0.788f, 0.592f, 1.0f);
        public static readonly Color SuccessBtn = new Color(0.075f, 0.494f, 0.373f, 1.0f);
        public static readonly Color SuccessBg = new Color(0.051f, 0.216f, 0.176f, 0.96f);

        public static readonly Color Warning = new Color(0.949f, 0.694f, 0.204f, 1.0f);
        public static readonly Color WarningBtn = new Color(0.659f, 0.424f, 0.086f, 1.0f);
        public static readonly Color WarningBg = new Color(0.263f, 0.184f, 0.055f, 0.96f);

        public static readonly Color Danger = new Color(0.941f, 0.353f, 0.357f, 1.0f);
        public static readonly Color DangerBtn = new Color(0.663f, 0.196f, 0.212f, 1.0f);
        public static readonly Color DangerBg = new Color(0.267f, 0.086f, 0.102f, 0.96f);

        public static readonly Color Info = new Color(0.302f, 0.659f, 1.000f, 1.0f);
        public static readonly Color InfoBg = new Color(0.082f, 0.196f, 0.310f, 0.96f);

        public static readonly Color Purple = new Color(0.686f, 0.510f, 0.961f, 1.0f);
        public static readonly Color PurpleBg = new Color(0.176f, 0.125f, 0.286f, 0.96f);
        public static readonly Color Gold = new Color(0.949f, 0.694f, 0.204f, 1.0f);
        public static readonly Color GapRed = new Color(0.482f, 0.165f, 0.184f, 0.92f);
        public static readonly Color StaffedGreen = new Color(0.125f, 0.788f, 0.592f, 0.96f);

        // Warm cream typography (#F6F2EA)
        public static readonly Color TextPrimary = new Color(0.965f, 0.949f, 0.918f, 1.0f);
        public static readonly Color TextSecondary = new Color(0.847f, 0.824f, 0.780f, 1.0f);
        public static readonly Color TextMuted = new Color(0.612f, 0.659f, 0.718f, 1.0f);
        public static readonly Color TextDisabled = new Color(0.427f, 0.478f, 0.541f, 1.0f);

        // Font sizes
        public const int FontTitle = 18;
        public const int FontSubtitle = 14;
        public const int FontBody = 13;
        public const int FontSmall = 12;
        public const int FontCaption = 11;
        public const int FontKpiLabel = 10;
        public const int FontKpiValue = 16;

        // Shared layout dimensions (1920x1080 reference canvas)
        public const float TopBarMainHeight = 56f;
        public const float TopBarSubHeight = 40f;
        public const float TopBarTotalHeight = TopBarMainHeight + TopBarSubHeight;
        public const float OverdraftBannerHeight = 26f;
        public const float BottomHintHeight = 24f;
        public const float BottomBarHeight = 70f;
        public const float BottomTotalHeight = BottomHintHeight + BottomBarHeight;
        public const float DrawerWidth = 560f;
        public const float InspectorWidth = 342f;
        public const float LiveSidebarWidth = 276f;
        public const float EventTickerWidth = 352f;
        public const float EventTickerExpandedHeight = 132f;
        public const float EventTickerCollapsedHeight = 26f;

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
            UiFactory.SetLayout(axisPad.gameObject, minWidth: labelWidth, prefWidth: labelWidth, prefHeight: 11f);
            string[] ticks = { "00", "06", "12", "18", "24" };
            for (int i = 0; i < ticks.Length; i++)
            {
                TextAnchor align = i == 0 ? TextAnchor.MiddleLeft : (i == ticks.Length - 1 ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter);
                Text tick = UiFactory.CreateLabel("T_" + ticks[i], axisRow, ticks[i], 9, TextMuted, align);
                UiFactory.SetLayout(tick.gameObject, flexWidth: 1f, prefHeight: 11f);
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

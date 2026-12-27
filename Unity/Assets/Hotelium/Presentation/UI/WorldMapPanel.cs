using System;
using System.Collections.Generic;
using System.Text;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    public sealed class WorldMapPanel : MonoBehaviour
    {
        private static readonly Color32 OceanBg = new Color32(18, 30, 46, 255);
        private static readonly Color OceanBorder = UiTheme.BorderBrass;
        private static readonly Color32 GridLine = new Color32(204, 168, 92, 34);
        private static readonly Color32 LandFill = new Color32(44, 58, 54, 255);
        private static readonly Color32 LandOutline = new Color32(102, 114, 90, 210);

        private static readonly Color PinActive = UiTheme.AccentGold;
        private static readonly Color PinOwned = UiTheme.Success;
        private static readonly Color PinAvailable = UiTheme.Info;
        private static readonly Color PinLocked = UiTheme.TextMuted;

        private static readonly Color ChallengeBorder = UiTheme.BorderBrass;
        private static readonly Color ChallengeBg = UiTheme.WarningBg;

        private HoteliumUiRoot _root;
        private Text _ownedCountVal;
        private Text _activeLocVal;
        private Text _empireProfitVal;
        private Text _globalCashVal;

        private RectTransform _pinsLayer;
        private RectTransform _inspectorContent;
        private RectTransform _portfolioContent;

        private string _selectedCountryCode;
        private HotelConceptType _selectedLaunchConcept = HotelConceptType.StandardCity;
        private string _draftHotelName = string.Empty;
        private string _draftForCountry = string.Empty;
        private string _lastSig = string.Empty;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("WorldMapRoot", parent, 8f, new RectOffset(14, 14, 10, 10));
            UiFactory.Stretch(col);

            // Top Empire Summary Banner
            RectTransform banner = UiFactory.CreateRow("EmpireBanner", col, 8f);
            UiFactory.SetLayout(banner.gameObject, prefHeight: 50f);

            _ownedCountVal = CreateBannerStat(banner, "OWNED HOTELS", "0", PinOwned);
            _activeLocVal = CreateBannerStat(banner, "ACTIVE LOCATION", "-", PinActive);
            _empireProfitVal = CreateBannerStat(banner, "EMPIRE DAILY PROFIT", "+EUR 0/day", PinAvailable);
            _globalCashVal = CreateBannerStat(banner, "GLOBAL CASH", "EUR 0", UiTheme.TextPrimary);

            // Split Main Area: Left World Map Canvas + Right Inspector
            RectTransform splitRow = UiFactory.CreateRow("MainSplit", col, 10f, TextAnchor.UpperLeft);
            UiFactory.SetLayout(splitRow.gameObject, flexHeight: 1f, minHeight: 340f);

            BuildMapCanvas(splitRow);

            // Right Country Inspector inside ScrollView
            RectTransform inspPanel = UiFactory.CreatePanel("CountryInspector", splitRow, UiTheme.BgCard, UiTheme.BorderCard, 1f, true, 10, false);
            UiFactory.SetLayout(inspPanel.gameObject, minWidth: 320f, prefWidth: 348f, flexHeight: 1f);
            RectTransform inspFill = UiFactory.GetPanelFill(inspPanel);
            RectTransform inspScroll = UiFactory.CreateScrollView("InspectorScroll", inspFill, out _inspectorContent, out _, 8f, new RectOffset(10, 10, 10, 10));
            UiFactory.Stretch(inspScroll);

            // Bottom Owned Portfolio Strip
            Text portHdr = UiFactory.CreateLabel("PortfolioHdr", col, "OWNED PORTFOLIO", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(portHdr.gameObject, prefHeight: 15f);

            RectTransform portRoot = UiFactory.CreateRect("PortfolioScroll", col);
            UiFactory.SetLayout(portRoot.gameObject, prefHeight: 62f);
            var sr = portRoot.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = true;
            sr.vertical = false;
            sr.movementType = ScrollRect.MovementType.Clamped;

            RectTransform vp = UiFactory.CreateRect("Viewport", portRoot);
            UiFactory.Stretch(vp);
            vp.gameObject.AddComponent<RectMask2D>();
            UiFactory.AddImage(vp.gameObject, new Color(0f, 0f, 0f, 0f), true);

            _portfolioContent = UiFactory.CreateRect("Content", vp);
            _portfolioContent.anchorMin = new Vector2(0f, 0f);
            _portfolioContent.anchorMax = new Vector2(0f, 1f);
            _portfolioContent.pivot = new Vector2(0f, 0.5f);
            _portfolioContent.offsetMin = Vector2.zero;
            _portfolioContent.offsetMax = Vector2.zero;

            var hlg = _portfolioContent.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            var csf = _portfolioContent.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            sr.viewport = vp;
            sr.content = _portfolioContent;
        }

        private void BuildMapCanvas(Transform parent)
        {
            RectTransform mapOuter = UiFactory.CreatePanel("WorldMapCanvas", parent, OceanBg, OceanBorder, 1f, true, 10, false);
            UiFactory.SetLayout(mapOuter.gameObject, flexWidth: 1f, minWidth: 460f, flexHeight: 1f);

            RectTransform fill = UiFactory.GetPanelFill(mapOuter);
            fill.gameObject.AddComponent<RectMask2D>();

            // Subtle Lat / Lon gridlines
            for (int i = 1; i <= 5; i++)
            {
                float y = i / 6f;
                AddGridLine(fill, new Vector2(0f, y), new Vector2(1f, y), horizontal: true);
            }
            for (int i = 1; i <= 7; i++)
            {
                float x = i / 8f;
                AddGridLine(fill, new Vector2(x, 0f), new Vector2(x, 1f), horizontal: false);
            }

            // Stylized procedural continent silhouettes (normalized bottom-left anchors)
            AddLandmass(fill, "NA_Main", 0.08f, 0.48f, 0.23f, 0.34f, 16);
            AddLandmass(fill, "NA_Mex", 0.17f, 0.39f, 0.08f, 0.12f, 10);
            AddLandmass(fill, "Greenland", 0.31f, 0.78f, 0.08f, 0.13f, 12);
            AddLandmass(fill, "SA_Top", 0.23f, 0.24f, 0.11f, 0.18f, 14);
            AddLandmass(fill, "SA_Bot", 0.26f, 0.09f, 0.06f, 0.18f, 10);

            AddLandmass(fill, "EU_West", 0.44f, 0.59f, 0.11f, 0.17f, 12);
            AddLandmass(fill, "EU_North", 0.49f, 0.72f, 0.09f, 0.13f, 10);
            AddLandmass(fill, "UK", 0.43f, 0.69f, 0.028f, 0.06f, 6);

            AddLandmass(fill, "AF_North", 0.44f, 0.35f, 0.14f, 0.21f, 16);
            AddLandmass(fill, "AF_South", 0.49f, 0.16f, 0.09f, 0.22f, 14);

            AddLandmass(fill, "ME", 0.57f, 0.44f, 0.08f, 0.12f, 10);
            AddLandmass(fill, "AS_West", 0.55f, 0.55f, 0.19f, 0.26f, 18);
            AddLandmass(fill, "AS_East", 0.69f, 0.48f, 0.18f, 0.27f, 16);
            AddLandmass(fill, "AS_India", 0.65f, 0.35f, 0.07f, 0.16f, 10);
            AddLandmass(fill, "AS_SEA", 0.74f, 0.31f, 0.10f, 0.12f, 10);
            AddLandmass(fill, "Japan", 0.85f, 0.54f, 0.032f, 0.11f, 6);

            AddLandmass(fill, "Australia", 0.78f, 0.12f, 0.12f, 0.15f, 14);

            // Title watermark top-left
            Text wm = UiFactory.CreateLabel("MapTitle", fill, "GLOBAL EXPANSION MAP", 10, new Color(UiTheme.AccentGold.r, UiTheme.AccentGold.g, UiTheme.AccentGold.b, 0.72f), TextAnchor.UpperLeft, FontStyle.Bold);
            wm.rectTransform.anchorMin = new Vector2(0f, 1f);
            wm.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            wm.rectTransform.pivot = new Vector2(0f, 1f);
            wm.rectTransform.anchoredPosition = new Vector2(12f, -10f);
            wm.rectTransform.sizeDelta = new Vector2(240f, 20f);

            // Country pins layer
            _pinsLayer = UiFactory.CreateRect("PinsLayer", fill);
            UiFactory.Stretch(_pinsLayer);

            // Legend bottom-left
            RectTransform legend = UiFactory.CreateRow("Legend", fill, 10f, TextAnchor.MiddleLeft, new RectOffset(8, 8, 4, 4));
            legend.anchorMin = new Vector2(0f, 0f);
            legend.anchorMax = new Vector2(0f, 0f);
            legend.pivot = new Vector2(0f, 0f);
            legend.anchoredPosition = new Vector2(10f, 10f);
            legend.sizeDelta = new Vector2(310f, 24f);
            UiFactory.AddSlicedImage(legend.gameObject, UiSprites.RoundedCard(6), UiTheme.BgPanelDark, false);

            AddLegendItem(legend, PinActive, "Active");
            AddLegendItem(legend, PinOwned, "Owned");
            AddLegendItem(legend, PinAvailable, "Available");
            AddLegendItem(legend, PinLocked, "Locked");
        }

        private static void AddGridLine(Transform parent, Vector2 anchorMin, Vector2 anchorMax, bool horizontal)
        {
            RectTransform rt = UiFactory.CreateRect("Grid", parent);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = horizontal ? new Vector2(0f, 1f) : new Vector2(1f, 0f);
            UiFactory.AddImage(rt.gameObject, GridLine, false);
        }

        private static void AddLandmass(Transform parent, string name, float x, float y, float w, float h, int radius)
        {
            RectTransform rt = UiFactory.CreateRect(name, parent);
            rt.anchorMin = new Vector2(x, y);
            rt.anchorMax = new Vector2(x + w, y + h);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            UiFactory.AddSlicedImage(rt.gameObject, UiSprites.RoundedCard(radius), LandFill, false);

            RectTransform rim = UiFactory.CreateRect("Rim", rt);
            UiFactory.Stretch(rim);
            UiFactory.AddSlicedImage(rim.gameObject, UiSprites.RoundedOutline(radius, 1), LandOutline, false);
        }

        private static void AddLegendItem(Transform parent, Color col, string label)
        {
            RectTransform item = UiFactory.CreateRow("Leg_" + label, parent, 4f);
            RectTransform dot = UiFactory.CreateRect("Dot", item);
            UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, col, false);
            UiFactory.SetLayout(dot.gameObject, minWidth: 8f, minHeight: 8f, prefWidth: 8f, prefHeight: 8f);
            Text txt = UiFactory.CreateLabel("Txt", item, label, 9, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(txt.gameObject, prefWidth: 52f, prefHeight: 16f);
        }

        private static Text CreateBannerStat(Transform parent, string label, string initialValue, Color valueColor)
        {
            RectTransform card = UiFactory.CreateCard("Stat_" + label, parent, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(10, 10, 5, 5), 2f, horizontal: false, accentStripeColor: valueColor);
            UiFactory.SetLayout(UiFactory.GetCardRoot(card).gameObject, flexWidth: 1f, prefHeight: 46f);

            Text lbl = UiFactory.CreateLabel("Lbl", card, label, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 13f);

            Text val = UiFactory.CreateLabel("Val", card, initialValue, 14, valueColor, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(val.gameObject, prefHeight: 20f);
            return val;
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            WorldMapViewDto view = game.GetWorldMapView();
            if (view == null) return;

            // Default selection to active country
            if (string.IsNullOrEmpty(_selectedCountryCode))
            {
                _selectedCountryCode = view.ActiveCountryCode;
            }

            string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);
            string profitPrefix = view.TotalEmpireDailyProfit >= 0m ? "+" : "";

            _ownedCountVal.text = view.OwnedHotelsCount.ToString();
            _activeLocVal.text = view.ActiveCountryCode + " \u00B7 " + view.ActiveCityName;
            _empireProfitVal.text = profitPrefix + UiTheme.FormatMoney(view.TotalEmpireDailyProfit, sym) + "/day";
            _empireProfitVal.color = view.TotalEmpireDailyProfit >= 0m ? PinOwned : UiTheme.Danger;
            _globalCashVal.text = UiTheme.FormatMoney(view.GlobalCash, sym);

            string sig = BuildSignature(view);
            if (!force && sig == _lastSig) return;
            _lastSig = sig;

            RebuildPins(view);
            RebuildInspector(view, sym);
            RebuildPortfolioStrip(view, sym);
        }

        private string BuildSignature(WorldMapViewDto view)
        {
            var sb = new StringBuilder();
            sb.Append(view.ActiveBranchId).Append('|')
                .Append(_selectedCountryCode).Append('|')
                .Append((int)_selectedLaunchConcept).Append('|')
                .Append(view.OwnedHotelsCount).Append('|')
                .Append(Mathf.RoundToInt((float)view.GlobalCash / 100f));

            if (view.Countries != null)
            {
                for (int i = 0; i < view.Countries.Count; i++)
                {
                    CountryMarketDto c = view.Countries[i];
                    sb.Append(';').Append(c.CountryCode)
                        .Append(c.IsActive ? 'A' : (c.IsOwned ? 'O' : (c.IsUnlocked ? 'U' : 'L')));
                }
            }

            if (view.Branches != null)
            {
                for (int i = 0; i < view.Branches.Count; i++)
                {
                    OwnedHotelBranchDto b = view.Branches[i];
                    sb.Append('|').Append(b.BranchId).Append(':').Append(b.Level).Append(':').Append(b.RoomCount);
                }
            }

            if (view.UnlockedConcepts != null)
            {
                sb.Append("|UC:").Append(view.UnlockedConcepts.Count);
            }

            return sb.ToString();
        }

        private static Vector2 GetPinSpreadOffset(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode)) return Vector2.zero;
            switch (countryCode.ToUpperInvariant())
            {
                case "UK": return new Vector2(-44f, 40f);
                case "FR": return new Vector2(-72f, 4f);
                case "DE": return new Vector2(40f, 24f);
                case "CH": return new Vector2(-60f, -32f);
                case "IT": return new Vector2(46f, -34f);
                case "AE": return new Vector2(18f, -12f);
                default: return Vector2.zero;
            }
        }

        private void RebuildPins(WorldMapViewDto view)
        {
            UiFactory.ClearChildren(_pinsLayer);
            if (view.Countries == null) return;

            for (int i = 0; i < view.Countries.Count; i++)
            {
                CountryMarketDto c = view.Countries[i];
                bool selected = string.Equals(c.CountryCode, _selectedCountryCode, StringComparison.OrdinalIgnoreCase);

                Color pinCol = c.IsActive ? PinActive : (c.IsOwned ? PinOwned : (c.IsUnlocked ? PinAvailable : PinLocked));
                Color pillBg = selected ? UiTheme.BgPanelHeader : UiTheme.BgPanelDark;
                Color border = selected ? pinCol : new Color(pinCol.r, pinCol.g, pinCol.b, 0.55f);

                RectTransform pinRoot = UiFactory.CreateRect("Pin_" + c.CountryCode, _pinsLayer);
                Vector2 anchor = new Vector2(Mathf.Clamp(c.MapX, 0.05f, 0.95f), Mathf.Clamp(1f - c.MapY, 0.08f, 0.92f));
                pinRoot.anchorMin = anchor;
                pinRoot.anchorMax = anchor;
                pinRoot.pivot = new Vector2(0.5f, 0.5f);
                pinRoot.anchoredPosition = GetPinSpreadOffset(c.CountryCode);
                pinRoot.sizeDelta = new Vector2(selected ? 92f : 78f, 24f);

                UiFactory.AddSlicedImage(pinRoot.gameObject, UiSprites.Pill(10), border, true);
                RectTransform fill = UiFactory.CreateRect("Fill", pinRoot);
                UiFactory.Stretch(fill, 1.5f, 1.5f, 1.5f, 1.5f);
                Image fillImg = UiFactory.AddSlicedImage(fill.gameObject, UiSprites.Pill(9), pillBg, true);

                var hlg = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(6, 7, 2, 2);
                hlg.spacing = 4f;
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;

                RectTransform dot = UiFactory.CreateRect("Dot", fill);
                UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, pinCol, false);
                UiFactory.SetLayout(dot.gameObject, minWidth: 8f, minHeight: 8f, prefWidth: 8f, prefHeight: 8f);

                string shortCity = c.CityName != null && c.CityName.IndexOf(' ') > 0 && !c.CityName.StartsWith("New ", StringComparison.Ordinal)
                    ? c.CityName.Substring(0, c.CityName.IndexOf(' '))
                    : c.CityName;
                Text lbl = UiFactory.CreateLabel("Lbl", fill, c.CountryCode + " " + shortCity, 9, selected ? UiTheme.TextPrimary : UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
                lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
                UiFactory.SetLayout(lbl.gameObject, flexWidth: 1f, prefHeight: 16f);

                Button btn = pinRoot.gameObject.AddComponent<Button>();
                btn.targetGraphic = fillImg;
                string code = c.CountryCode;
                btn.onClick.AddListener(() =>
                {
                    if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                    _selectedCountryCode = code;
                    Refresh(_root.Game, force: true);
                });

                string status = c.IsActive ? "Active Hotel" : (c.IsOwned ? "Owned Branch" : (c.IsUnlocked ? "Available to Launch" : "Locked (Research)"));
                UiTooltipTrigger.Attach(pinRoot.gameObject, c.CountryName + " - " + c.CityName, status + "\n" + c.ChallengeTitle);
            }
        }

        private void RebuildInspector(WorldMapViewDto view, string sym)
        {
            UiFactory.ClearChildren(_inspectorContent);

            CountryMarketDto country = FindCountry(view.Countries, _selectedCountryCode);
            if (country == null)
            {
                Text empty = UiFactory.CreateLabel("Empty", _inspectorContent, "Select a country pin on the map.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 80f);
                return;
            }

            if (_draftForCountry != country.CountryCode)
            {
                _draftForCountry = country.CountryCode;
                _draftHotelName = country.CityName + " Hotel";
            }

            // Header
            RectTransform hdr = UiFactory.CreateRow("Hdr", _inspectorContent, 6f);
            Text cityTitle = UiFactory.CreateLabel("CityTitle", hdr, country.CountryCode + " \u00B7 " + country.CityName, 16, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(cityTitle.gameObject, flexWidth: 1f, prefHeight: 24f);

            Color badgeCol = country.IsActive ? PinActive : (country.IsOwned ? PinOwned : (country.IsUnlocked ? PinAvailable : PinLocked));
            string badgeTxt = country.IsActive ? "ACTIVE" : (country.IsOwned ? "OWNED" : (country.IsUnlocked ? "OPEN" : "LOCKED"));
            UiFactory.CreateBadge("Status", hdr, badgeTxt, UiTheme.BgPanelDark, badgeCol, 9, 18f);

            Text countrySub = UiFactory.CreateLabel("CountryName", _inspectorContent, country.CountryName + "  \u00B7  " + country.PrimarySegmentsSummary, UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(countrySub.gameObject, minHeight: 16f);

            // Market Multipliers grid (2x2)
            RectTransform multRow1 = UiFactory.CreateRow("MultRow1", _inspectorContent, 5f);
            CreateMultChip(multRow1, "Demand", "x" + country.DemandMultiplier.ToString("0.00"), country.DemandMultiplier >= 1f ? PinOwned : UiTheme.Warning);
            CreateMultChip(multRow1, "ADR", "x" + country.AdrMultiplier.ToString("0.00"), country.AdrMultiplier >= 1f ? PinOwned : UiTheme.Warning);

            RectTransform multRow2 = UiFactory.CreateRow("MultRow2", _inspectorContent, 5f);
            CreateMultChip(multRow2, "Wages", "x" + country.WageMultiplier.ToString("0.00"), country.WageMultiplier <= 1f ? PinOwned : UiTheme.Warning);
            CreateMultChip(multRow2, "Build", "x" + country.BuildCostMultiplier.ToString("0.00"), country.BuildCostMultiplier <= 1f ? PinOwned : UiTheme.Warning);

            // Regional Challenge Card (amber-bordered)
            RectTransform chCard = UiFactory.CreateCard("ChallengeCard", _inspectorContent, ChallengeBg, ChallengeBorder, new RectOffset(9, 9, 7, 7), 3f, horizontal: false, accentStripeColor: ChallengeBorder);
            Text chHdr = UiFactory.CreateLabel("ChHdr", chCard, "REGIONAL CHALLENGE: " + country.ChallengeTitle, 10, ChallengeBorder, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(chHdr.gameObject, minHeight: 15f);
            Text chDesc = UiFactory.CreateLabel("ChDesc", chCard, country.ChallengeDescription, UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(chDesc.gameObject, minHeight: 28f);

            // Local Competitors
            Text rivHdr = UiFactory.CreateLabel("RivalsHdr", _inspectorContent, "LOCAL COMPETITORS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(rivHdr.gameObject, prefHeight: 15f);

            if (country.Rivals != null && country.Rivals.Count > 0)
            {
                for (int i = 0; i < country.Rivals.Count; i++)
                {
                    CountryRivalPreviewDto r = country.Rivals[i];
                    RectTransform rCard = UiFactory.CreateCard("Rival_" + i, _inspectorContent, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(8, 8, 5, 5), 2f, horizontal: true);
                    Text rName = UiFactory.CreateLabel("Name", rCard, r.Name + " (" + r.Archetype + ")", 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                    UiFactory.SetLayout(rName.gameObject, flexWidth: 1f, prefHeight: 18f);
                    Text rRate = UiFactory.CreateLabel("Rate", rCard, UiTheme.FormatMoney(r.BaseRate, sym) + "/n", 10, UiTheme.TextSecondary, TextAnchor.MiddleRight, FontStyle.Bold);
                    UiFactory.SetLayout(rRate.gameObject, minWidth: 56f, prefHeight: 18f);
                }
            }

            UiFactory.CreateDivider(_inspectorContent);

            // Action Section
            if (!country.IsUnlocked && !country.IsOwned)
            {
                BuildLockedActions(country);
            }
            else if (country.IsOwned)
            {
                OwnedHotelBranchDto branch = FindBranch(view.Branches, country.OwnedBranchId);
                BuildOwnedActions(branch, sym);
            }
            else
            {
                BuildLaunchActions(view, country, sym);
            }
        }

        private void BuildLockedActions(CountryMarketDto country)
        {
            Text reqLbl = UiFactory.CreateLabel(
                "LockedInfo",
                _inspectorContent,
                "Locked — requires Research: " + (string.IsNullOrEmpty(country.RequiredResearchName) ? "Global License" : country.RequiredResearchName),
                UiTheme.FontSmall,
                UiTheme.Warning,
                TextAnchor.MiddleLeft,
                FontStyle.Bold,
                wrap: true);
            UiFactory.SetLayout(reqLbl.gameObject, minHeight: 32f);

            UiFactory.CreateButton(
                "OpenResearchBtn",
                _inspectorContent,
                "Open Research",
                UiTheme.InfoBg,
                PinAvailable,
                () =>
                {
                    if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                    _root.OpenResearchTab();
                },
                11,
                0f,
                32f,
                PinAvailable,
                FontStyle.Bold);
        }

        private void BuildLaunchActions(WorldMapViewDto view, CountryMarketDto country, string sym)
        {
            Text launchHdr = UiFactory.CreateLabel("LaunchHdr", _inspectorContent, "LAUNCH NEW HOTEL", UiTheme.FontCaption, PinAvailable, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(launchHdr.gameObject, prefHeight: 15f);

            // Concept selector pills
            if (view.UnlockedConcepts != null && view.UnlockedConcepts.Count > 0)
            {
                bool selectionValid = false;
                for (int i = 0; i < view.UnlockedConcepts.Count; i++)
                {
                    if (view.UnlockedConcepts[i].Concept == _selectedLaunchConcept)
                    {
                        selectionValid = true;
                        break;
                    }
                }
                if (!selectionValid) _selectedLaunchConcept = view.UnlockedConcepts[0].Concept;

                const int perRow = 2;
                for (int r = 0; r < view.UnlockedConcepts.Count; r += perRow)
                {
                    RectTransform row = UiFactory.CreateRow("ConceptSelRow_" + r, _inspectorContent, 4f);
                    int end = Mathf.Min(r + perRow, view.UnlockedConcepts.Count);
                    for (int i = r; i < end; i++)
                    {
                        HotelConceptDto c = view.UnlockedConcepts[i];
                        bool selected = c.Concept == _selectedLaunchConcept;
                        HotelConceptType captured = c.Concept;
                        Button pill = UiFactory.CreateButton(
                            "ConceptPill_" + c.Concept,
                            row,
                            c.DisplayName,
                            selected ? UiTheme.InfoBg : UiTheme.BtnNeutral,
                            selected ? PinAvailable : UiTheme.TextSecondary,
                            () =>
                            {
                                _selectedLaunchConcept = captured;
                                Refresh(_root.Game, force: true);
                            },
                            9,
                            0f,
                            24f,
                            selected ? PinAvailable : UiTheme.BorderSubtle,
                            FontStyle.Bold);
                        UiFactory.SetLayout(pill.gameObject, flexWidth: 1f, prefHeight: 24f);
                    }
                }
            }

            InputField nameInput = UiFactory.CreateInputField("HotelNameInput", _inspectorContent, "Hotel Name...", _draftHotelName, InputField.ContentType.Standard, 30f, UiTheme.FontSmall);
            nameInput.onValueChanged.AddListener(v => _draftHotelName = v);

            bool canAfford = view.GlobalCash >= country.LandAcquisitionCost;
            Text costLbl = UiFactory.CreateLabel(
                "LandCost",
                _inspectorContent,
                "Land Cost: " + UiTheme.FormatMoney(country.LandAcquisitionCost, sym),
                UiTheme.FontSmall,
                canAfford ? UiTheme.TextPrimary : UiTheme.Danger,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            UiFactory.SetLayout(costLbl.gameObject, prefHeight: 18f);

            string countryCode = country.CountryCode;
            Button launchBtn = UiFactory.CreateButton(
                "LaunchBtn",
                _inspectorContent,
                "Launch Hotel in " + country.CityName,
                canAfford ? UiTheme.SuccessBg : UiTheme.BtnDisabled,
                canAfford ? PinOwned : UiTheme.TextDisabled,
                () => OnLaunchHotelClicked(countryCode, country.CityName),
                11,
                0f,
                34f,
                canAfford ? PinOwned : UiTheme.BorderSubtle,
                FontStyle.Bold);
            launchBtn.interactable = canAfford;
        }

        private void BuildOwnedActions(OwnedHotelBranchDto branch, string sym)
        {
            if (branch == null) return;

            Text bName = UiFactory.CreateLabel("BranchName", _inspectorContent, branch.HotelName, 14, PinOwned, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(bName.gameObject, prefHeight: 20f);

            string stats = "Lv " + branch.Level + "/" + branch.MaxLevel +
                           "  \u00B7  " + branch.RoomCount + " Rooms  \u00B7  " +
                           branch.UnlockedFloors + " Floors\n" +
                           branch.ConceptName + "  \u00B7  " + branch.StarRating.ToString("0.0") + " Stars  \u00B7  " +
                           (branch.EstimatedDailyProfit >= 0m ? "+" : "") + UiTheme.FormatMoney(branch.EstimatedDailyProfit, sym) + "/day";
            Text bStats = UiFactory.CreateLabel("BranchStats", _inspectorContent, stats, UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(bStats.gameObject, minHeight: 34f);

            string branchId = branch.BranchId;
            if (branch.Level < branch.MaxLevel)
            {
                UiFactory.CreateButton(
                    "UpgradeBranchBtn",
                    _inspectorContent,
                    "Upgrade Branch (" + UiTheme.FormatMoney(branch.UpgradeCost, sym) + ")",
                    UiTheme.InfoBg,
                    PinAvailable,
                    () => OnUpgradeBranchClicked(branchId),
                    11,
                    0f,
                    30f,
                    PinAvailable,
                    FontStyle.Bold);
            }
            else
            {
                UiFactory.CreateBadge("MaxLvl", _inspectorContent, "MAX LEVEL", UiTheme.SuccessBg, PinOwned, 9, 22f, UiIcons.Check);
            }

            if (branch.IsActive)
            {
                UiFactory.CreateBadge("CurrentlyHere", _inspectorContent, "CURRENTLY VIEWING", UiTheme.WarningBg, PinActive, 9, 24f, UiIcons.Check);
            }
            else
            {
                UiFactory.CreateButton(
                    "EnterHotelBtn",
                    _inspectorContent,
                    "Enter 3D Hotel",
                    UiTheme.WarningBg,
                    PinActive,
                    () => OnEnterHotelClicked(branchId, branch.CityName),
                    11,
                    0f,
                    32f,
                    PinActive,
                    FontStyle.Bold);
            }
        }

        private void RebuildPortfolioStrip(WorldMapViewDto view, string sym)
        {
            UiFactory.ClearChildren(_portfolioContent);
            if (view.Branches == null) return;

            for (int i = 0; i < view.Branches.Count; i++)
            {
                OwnedHotelBranchDto b = view.Branches[i];
                Color border = b.IsActive ? PinActive : PinOwned;
                Color bg = b.IsActive ? UiTheme.WarningBg : UiTheme.BgCard;

                RectTransform chip = UiFactory.CreateCard("Branch_" + b.BranchId, _portfolioContent, bg, border, new RectOffset(8, 8, 5, 5), 6f, horizontal: true, accentStripeColor: border);
                UiFactory.SetLayout(UiFactory.GetCardRoot(chip).gameObject, minWidth: 224f, prefWidth: 238f, prefHeight: 54f);

                RectTransform info = UiFactory.CreateColumn("Info", chip, 2f);
                UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

                Text title = UiFactory.CreateLabel("Title", info, b.CountryCode + " \u00B7 " + b.CityName, 11, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(title.gameObject, prefHeight: 16f);

                string pfx = b.EstimatedDailyProfit >= 0m ? "+" : "";
                Text sub = UiFactory.CreateLabel("Sub", info, b.ConceptName + "  \u00B7  " + pfx + UiTheme.FormatMoney(b.EstimatedDailyProfit, sym) + "/d", 9, b.EstimatedDailyProfit >= 0m ? PinOwned : UiTheme.Danger, TextAnchor.MiddleLeft);
                UiFactory.SetLayout(sub.gameObject, prefHeight: 14f);

                string bId = b.BranchId;
                string city = b.CityName;
                if (b.IsActive)
                {
                    UiFactory.CreateBadge("Here", chip, "HERE", UiTheme.BgPanelDark, PinActive, 8, 20f);
                }
                else
                {
                    UiFactory.CreateButton("Enter", chip, "Enter", UiTheme.BtnNeutral, PinActive, () => OnEnterHotelClicked(bId, city), 9, 50f, 26f, PinActive, FontStyle.Bold);
                }
            }
        }

        private static void CreateMultChip(Transform parent, string label, string value, Color valueColor)
        {
            RectTransform card = UiFactory.CreateCard("Mult_" + label, parent, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(7, 7, 4, 4), 1f, horizontal: true);
            UiFactory.SetLayout(UiFactory.GetCardRoot(card).gameObject, flexWidth: 1f, prefHeight: 24f);
            Text l = UiFactory.CreateLabel("L", card, label, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(l.gameObject, flexWidth: 1f, prefHeight: 16f);
            Text v = UiFactory.CreateLabel("V", card, value, 10, valueColor, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(v.gameObject, minWidth: 42f, prefHeight: 16f);
        }

        private void OnLaunchHotelClicked(string countryCode, string cityName)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            string finalName = string.IsNullOrWhiteSpace(_draftHotelName) ? cityName + " Hotel" : _draftHotelName.Trim();
            CommandResult res = game.LaunchCountryHotel(countryCode, finalName, _selectedLaunchConcept);
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                _root.ShowToast("Launched " + finalName + " in " + cityName + "!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnUpgradeBranchClicked(string branchId)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.UpgradeBranchHotel(branchId);
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                _root.ShowToast("Branch upgraded!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnEnterHotelClicked(string branchId, string cityName)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.SwitchActiveHotel(branchId);
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                _root.ForceRefreshWorldView();
                _root.CloseDrawer();
                _root.ShowToast("Entered " + cityName + " hotel", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private static CountryMarketDto FindCountry(IReadOnlyList<CountryMarketDto> list, string code)
        {
            if (list == null || list.Count == 0) return null;
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].CountryCode, code, StringComparison.OrdinalIgnoreCase))
                    return list[i];
            }
            return list[0];
        }

        private static OwnedHotelBranchDto FindBranch(IReadOnlyList<OwnedHotelBranchDto> list, string branchId)
        {
            if (list == null || string.IsNullOrEmpty(branchId)) return null;
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].BranchId, branchId, StringComparison.OrdinalIgnoreCase))
                    return list[i];
            }
            return null;
        }
    }
}

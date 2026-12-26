using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Apaleo;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Simulation.Clock;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Property Browser modal: switch between LocalDemo (DEMO-MUC, DEMO-BRS),
    /// Apaleo read-only API (in-memory session credentials ONLY — never persisted or logged!),
    /// and Cached Properties (Offline). Lets player pick start mode before launching.
    /// </summary>
    public sealed class PropertyBrowserModal : MonoBehaviour
    {
        private enum SourceTab
        {
            LocalDemo = 0,
            Apaleo = 1,
            Cached = 2
        }

        private HoteliumUiRoot _root;
        private GameObject _backdropGo;
        private Text _titleLabel;

        private SourceTab _activeTab = SourceTab.LocalDemo;
        private PropertyStartMode _startMode = PropertyStartMode.EmptyGridWithStarterStub;
        private DifficultyPreset _selectedDifficulty = DifficultyPreset.Normal;
        private bool _isBusy;
        private bool _fromMainMenu;
        private Action _onClosedWithoutStart;

        private Button _btnStartEmpty;
        private Button _btnStartAuto;
        private Button[] _difficultyButtons = Array.Empty<Button>();
        private Text _difficultySummaryLabel;
        private Button _tabDemo;
        private Button _tabApaleo;
        private Button _tabCached;

        private GameObject _demoPane;
        private GameObject _apaleoPane;
        private GameObject _cachedPane;

        // Apaleo session-only inputs (never persisted or logged)
        private InputField _clientIdInput;
        private InputField _clientSecretInput;
        private InputField _baseUrlInput;
        private InputField _tokenUrlInput;
        private Text _apaleoStatusLabel;
        private Button _btnTestConn;
        private Button _btnBrowseApaleo;
        private RectTransform _apaleoListContent;

        private RectTransform _cachedListContent;

        public bool IsOpen { get { return _backdropGo != null && _backdropGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            if (root.Bootstrap != null)
            {
                _startMode = root.Bootstrap.DefaultStartMode;
                _selectedDifficulty = root.Bootstrap.DefaultDifficulty;
            }

            RectTransform backdrop = UiFactory.CreateModalBackdrop("PropertyBrowserBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            RectTransform modal = UiFactory.CreatePanel("PropertyBrowserModal", backdrop, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            modal.anchorMin = new Vector2(0.5f, 0.5f);
            modal.anchorMax = new Vector2(0.5f, 0.5f);
            modal.pivot = new Vector2(0.5f, 0.5f);
            modal.sizeDelta = new Vector2(920f, 720f);

            RectTransform fill = UiFactory.GetPanelFill(modal);
            var col = UiFactory.CreateColumn("Layout", fill, 12f, new RectOffset(20, 20, 16, 18));
            UiFactory.Stretch(col);

            // Header
            RectTransform header = UiFactory.CreateRow("Header", col, 8f);
            _titleLabel = UiFactory.CreateLabel("Title", header, "PROPERTY BROWSER", UiTheme.FontTitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _titleLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, prefHeight: 34f);
            UiFactory.CreateButton("Close", header, "Close [Esc]", UiTheme.BtnNeutral, UiTheme.TextSecondary, Close, 11, 90f, 28f);

            // Start mode selector
            RectTransform modeCard = UiFactory.CreateCard("StartModeCard", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 6), 8f, horizontal: true);
            Text modeLbl = UiFactory.CreateLabel("ModeLbl", modeCard, "Floor Start Mode:", UiTheme.FontSmall, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(modeLbl.gameObject, minWidth: 130f, prefWidth: 136f, prefHeight: 26f);

            _btnStartEmpty = UiFactory.CreateButton("ModeEmpty", modeCard, "Start From Scratch (Recommended)", UiTheme.AccentActive, UiTheme.TextPrimary, () => SetStartMode(PropertyStartMode.EmptyGridWithStarterStub), 11, 240f, 26f, UiTheme.BorderAccent);
            _btnStartAuto = UiFactory.CreateButton("ModeAuto", modeCard, "Pre-Built Hotel (Sandbox)", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetStartMode(PropertyStartMode.AutoPlaceImportedRooms), 11, 206f, 26f);

            // Difficulty Preset Selector (4 chips + one-line knob summary)
            RectTransform diffCard = UiFactory.CreateCard("DifficultyCard", col, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(10, 10, 8, 8), 5f);
            RectTransform diffRow = UiFactory.CreateRow("DiffRow", diffCard, 6f);
            Text diffLbl = UiFactory.CreateLabel("DiffLbl", diffRow, "Difficulty:", UiTheme.FontSmall, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(diffLbl.gameObject, minWidth: 130f, prefWidth: 136f, prefHeight: 26f);

            var presets = new[] { DifficultyPreset.Relaxed, DifficultyPreset.Normal, DifficultyPreset.Hard, DifficultyPreset.Tycoon };
            _difficultyButtons = new Button[presets.Length];
            for (int i = 0; i < presets.Length; i++)
            {
                DifficultyPreset captured = presets[i];
                Button btn = UiFactory.CreateButton("Diff_" + captured, diffRow, UiTheme.FormatDifficulty(captured), UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetDifficulty(captured), 11, 0f, 26f);
                UiFactory.SetLayout(btn.gameObject, flexWidth: 1f);
                _difficultyButtons[i] = btn;
            }

            _difficultySummaryLabel = UiFactory.CreateLabel("DiffSummary", diffCard, UiTheme.GetDifficultySummary(_selectedDifficulty), UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_difficultySummaryLabel.gameObject, prefHeight: 16f);

            // Source tabs
            RectTransform tabRow = UiFactory.CreateRow("Tabs", col, 6f);
            _tabDemo = UiFactory.CreateButton("TabDemo", tabRow, "Local Demo", UiTheme.AccentActive, UiTheme.TextPrimary, () => SwitchTab(SourceTab.LocalDemo), 12, 160f, 32f, UiTheme.BorderAccent);
            _tabApaleo = UiFactory.CreateButton("TabApaleo", tabRow, "Apaleo (Read-Only)", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SwitchTab(SourceTab.Apaleo), 12, 180f, 32f);
            _tabCached = UiFactory.CreateButton("TabCached", tabRow, "Cached Properties (Offline)", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SwitchTab(SourceTab.Cached), 12, 210f, 32f);

            UiFactory.CreateDivider(col);

            // Pane area
            RectTransform paneArea = UiFactory.CreateRect("PaneArea", col);
            UiFactory.SetLayout(paneArea.gameObject, flexHeight: 1f);

            BuildDemoPane(paneArea);
            BuildApaleoPane(paneArea);
            BuildCachedPane(paneArea);

            UpdateStartModeHighlights();
            UpdateDifficultyHighlights();
            SwitchTab(SourceTab.LocalDemo);
            _backdropGo.SetActive(false);
        }

        private void BuildDemoPane(RectTransform parent)
        {
            RectTransform pane = UiFactory.CreateColumn("DemoPane", parent, 10f);
            UiFactory.Stretch(pane);
            _demoPane = pane.gameObject;

            Text info = UiFactory.CreateLabel("Info", pane, "Built-in offline sample properties for instant play and testing (automatically cached for offline reuse).", UiTheme.FontSmall, UiTheme.TextSecondary, wrap: true);
            UiFactory.SetLayout(info.gameObject, prefHeight: 24f);

            BuildDemoCard(
                pane,
                LocalDemoHotelDataProvider.DemoMunichId,
                "Hotelium Demo Munich",
                "DEMO-MUC  \u00B7  Munich, DE  \u00B7  EUR (\u20AC)",
                "Balanced city demo property with Standard Single/Double, Family, Deluxe, and Suite archetypes.");

            BuildDemoCard(
                pane,
                LocalDemoHotelDataProvider.DemoBristolId,
                "Hotelium Demo Bristol",
                "DEMO-BRS  \u00B7  Bristol, GB  \u00B7  GBP (\u00A3)",
                "Compact UK boutique demo property using GBP currency display (1:1 vertical-slice pricing).");

            RectTransform sp = UiFactory.CreateRect("Spacer", pane);
            UiFactory.SetLayout(sp.gameObject, flexHeight: 1f);
        }

        private void BuildDemoCard(Transform parent, string propertyId, string name, string meta, string desc)
        {
            RectTransform card = UiFactory.CreateCard("Demo_" + propertyId, parent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(14, 14, 12, 12), 10f, horizontal: true);

            RectTransform info = UiFactory.CreateColumn("Info", card, 4f);
            UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

            Text title = UiFactory.CreateLabel("Name", info, name, UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, prefHeight: 25f);

            Text metaLbl = UiFactory.CreateLabel("Meta", info, meta, UiTheme.FontSmall, UiTheme.Info);
            UiFactory.SetLayout(metaLbl.gameObject, prefHeight: 18f);

            Text descLbl = UiFactory.CreateLabel("Desc", info, desc, UiTheme.FontCaption, UiTheme.TextMuted, wrap: true);
            UiFactory.SetLayout(descLbl.gameObject, prefHeight: 28f);

            string capturedId = propertyId;
            UiFactory.CreateButton("Play_" + propertyId, card, "Play Property", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => StartLocalDemo(capturedId), 12, 140f, 38f, UiTheme.Success);
        }

        private void BuildApaleoPane(RectTransform parent)
        {
            RectTransform pane = UiFactory.CreateColumn("ApaleoPane", parent, 8f);
            UiFactory.Stretch(pane);
            _apaleoPane = pane.gameObject;

            RectTransform credCard = UiFactory.CreateCard("CredentialsCard", pane, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(12, 12, 10, 10), 6f);

            Text warning = UiFactory.CreateLabel(
                "SecNotice",
                credCard,
                "Read-only Apaleo session credentials: kept strictly in memory for this session only. Never saved to disk, PlayerPrefs, or logs.",
                UiTheme.FontCaption,
                UiTheme.Warning,
                wrap: true);
            UiFactory.SetLayout(warning.gameObject, prefHeight: 20f);

            RectTransform row1 = UiFactory.CreateRow("Row1", credCard, 8f);
            _clientIdInput = UiFactory.CreateInputField("ClientId", row1, "Client ID (session only)", string.Empty, InputField.ContentType.Standard, 30f, 12);
            UiFactory.SetLayout(_clientIdInput.gameObject, flexWidth: 1f);
            _clientSecretInput = UiFactory.CreateInputField("ClientSecret", row1, "Client Secret (session only)", string.Empty, InputField.ContentType.Password, 30f, 12);
            UiFactory.SetLayout(_clientSecretInput.gameObject, flexWidth: 1f);

            RectTransform row2 = UiFactory.CreateRow("Row2", credCard, 8f);
            _baseUrlInput = UiFactory.CreateInputField("BaseUrl", row2, "API Base URL (optional override)", string.Empty, InputField.ContentType.Standard, 28f, 11);
            UiFactory.SetLayout(_baseUrlInput.gameObject, flexWidth: 1f);
            _tokenUrlInput = UiFactory.CreateInputField("TokenUrl", row2, "OAuth2 Token URL (optional override)", string.Empty, InputField.ContentType.Standard, 28f, 11);
            UiFactory.SetLayout(_tokenUrlInput.gameObject, flexWidth: 1f);

            RectTransform btnRow = UiFactory.CreateRow("Actions", credCard, 8f);
            _btnTestConn = UiFactory.CreateButton("TestConn", btnRow, "Test Connection", UiTheme.AccentSoft, UiTheme.TextPrimary, OnTestConnectionClicked, 11, 140f, 28f, UiTheme.BorderAccent);
            _btnBrowseApaleo = UiFactory.CreateButton("Browse", btnRow, "Browse Properties", UiTheme.AccentActive, UiTheme.TextPrimary, OnBrowseApaleoClicked, 11, 150f, 28f, UiTheme.BorderAccent);
            UiFactory.CreateButton("ClearCreds", btnRow, "Clear Credentials", UiTheme.DangerBg, UiTheme.Danger, OnClearCredentialsClicked, 11, 130f, 28f, UiTheme.Danger);

            _apaleoStatusLabel = UiFactory.CreateLabel("Status", btnRow, "Ready (enter credentials or use env/local config).", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, wrap: true);
            UiFactory.SetLayout(_apaleoStatusLabel.gameObject, flexWidth: 1f, prefHeight: 28f);

            Text listHdr = UiFactory.CreateLabel("ListHdr", pane, "DISCOVERED APALEO PROPERTIES", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(listHdr.gameObject, prefHeight: 16f);

            RectTransform scroll = UiFactory.CreateScrollView("ApaleoListScroll", pane, out _apaleoListContent, out _, 6f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);

            Text empty = UiFactory.CreateLabel("Empty", _apaleoListContent, "Click 'Browse Properties' after entering valid read-only Apaleo credentials.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
            UiFactory.SetLayout(empty.gameObject, prefHeight: 32f);
        }

        private void BuildCachedPane(RectTransform parent)
        {
            RectTransform pane = UiFactory.CreateColumn("CachedPane", parent, 8f);
            UiFactory.Stretch(pane);
            _cachedPane = pane.gameObject;

            RectTransform topRow = UiFactory.CreateRow("Top", pane, 8f);
            Text info = UiFactory.CreateLabel("Info", topRow, "Previously imported snapshots saved locally for offline play.", UiTheme.FontSmall, UiTheme.TextSecondary);
            UiFactory.SetLayout(info.gameObject, flexWidth: 1f, prefHeight: 24f);
            UiFactory.CreateButton("RefreshCache", topRow, "Refresh List", UiTheme.BtnNeutral, UiTheme.TextPrimary, RefreshCachedList, 11, 100f, 26f);

            RectTransform scroll = UiFactory.CreateScrollView("CachedListScroll", pane, out _cachedListContent, out _, 6f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);
        }

        public void Open(bool fromMainMenu = false, Action onClosedWithoutStart = null)
        {
            if (_backdropGo == null) return;
            _fromMainMenu = fromMainMenu;
            _onClosedWithoutStart = onClosedWithoutStart;
            if (_titleLabel != null)
            {
                _titleLabel.text = fromMainMenu ? "NEW GAME  \u00B7  SELECT PROPERTY" : "PROPERTY BROWSER & IMPORT";
            }

            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            if (_activeTab == SourceTab.Cached)
            {
                RefreshCachedList();
            }

            if (_root != null) _root.SyncInputBlocking();
        }

        public void Close()
        {
            CloseInternal(startedGame: false);
        }

        private void CloseInternal(bool startedGame)
        {
            bool wasOpen = _backdropGo != null && _backdropGo.activeSelf;
            if (wasOpen)
            {
                _backdropGo.SetActive(false);
            }

            Action cb = _onClosedWithoutStart;
            _onClosedWithoutStart = null;

            if (wasOpen && !startedGame && cb != null)
            {
                cb();
            }

            if (_root != null)
            {
                _root.SyncInputBlocking();
                _root.RefreshAll();
            }
        }

        private void SetStartMode(PropertyStartMode mode)
        {
            _startMode = mode;
            UpdateStartModeHighlights();
        }

        private void SetDifficulty(DifficultyPreset preset)
        {
            _selectedDifficulty = preset;
            UpdateDifficultyHighlights();
        }

        private void UpdateDifficultyHighlights()
        {
            var presets = new[] { DifficultyPreset.Relaxed, DifficultyPreset.Normal, DifficultyPreset.Hard, DifficultyPreset.Tycoon };
            for (int i = 0; i < _difficultyButtons.Length && i < presets.Length; i++)
            {
                bool active = _selectedDifficulty == presets[i];
                Color accent = UiTheme.GetDifficultyColor(presets[i]);
                Color bg = UiTheme.GetDifficultyBgColor(presets[i]);
                UiFactory.SetButtonStyle(
                    _difficultyButtons[i],
                    active ? bg : UiTheme.BtnNeutral,
                    active ? accent : UiTheme.TextSecondary,
                    active ? accent : UiTheme.BorderSubtle);
            }

            if (_difficultySummaryLabel != null)
            {
                _difficultySummaryLabel.text = UiTheme.GetDifficultySummary(_selectedDifficulty);
                _difficultySummaryLabel.color = UiTheme.GetDifficultyColor(_selectedDifficulty);
            }
        }

        private void UpdateStartModeHighlights()
        {
            UiFactory.SetButtonStyle(
                _btnStartEmpty,
                _startMode == PropertyStartMode.EmptyGridWithStarterStub ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                _startMode == PropertyStartMode.EmptyGridWithStarterStub ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                _startMode == PropertyStartMode.EmptyGridWithStarterStub ? UiTheme.BorderAccent : UiTheme.BorderSubtle);

            UiFactory.SetButtonStyle(
                _btnStartAuto,
                _startMode == PropertyStartMode.AutoPlaceImportedRooms ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                _startMode == PropertyStartMode.AutoPlaceImportedRooms ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                _startMode == PropertyStartMode.AutoPlaceImportedRooms ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void SwitchTab(SourceTab tab)
        {
            _activeTab = tab;
            _demoPane.SetActive(tab == SourceTab.LocalDemo);
            _apaleoPane.SetActive(tab == SourceTab.Apaleo);
            _cachedPane.SetActive(tab == SourceTab.Cached);

            StyleTab(_tabDemo, tab == SourceTab.LocalDemo);
            StyleTab(_tabApaleo, tab == SourceTab.Apaleo);
            StyleTab(_tabCached, tab == SourceTab.Cached);

            if (tab == SourceTab.Cached)
            {
                RefreshCachedList();
            }
        }

        private static void StyleTab(Button btn, bool active)
        {
            UiFactory.SetButtonStyle(
                btn,
                active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void StartLocalDemo(string propertyId)
        {
            GameBootstrap bootstrap = _root.Bootstrap;
            if (bootstrap == null) return;

            bootstrap.SwitchProvider(false);
            CommandResult res = bootstrap.StartLocalDemoGame(propertyId, 42UL, _startMode, SimulationSpeed.Normal1x, _selectedDifficulty);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
                return;
            }

            CloseInternal(startedGame: true);
            _root.EnterGameplayFromMenu(keepCurrentSpeed: true);
            _root.ShowToast("Loaded demo property " + propertyId + ".", ToastSeverity.Success);
            _root.NotifyStateChanged();
        }

        private void ApplySessionCredentialsToBootstrap()
        {
            GameBootstrap bootstrap = _root.Bootstrap;
            if (bootstrap == null) return;

            string clientId = _clientIdInput != null ? _clientIdInput.text.Trim() : string.Empty;
            string clientSecret = _clientSecretInput != null ? _clientSecretInput.text : string.Empty;
            string baseUrl = _baseUrlInput != null && !string.IsNullOrWhiteSpace(_baseUrlInput.text) ? _baseUrlInput.text.Trim() : null;
            string tokenUrl = _tokenUrlInput != null && !string.IsNullOrWhiteSpace(_tokenUrlInput.text) ? _tokenUrlInput.text.Trim() : null;

            // Only override in-memory credentials when user provided non-empty client fields or URL overrides.
            if (!string.IsNullOrEmpty(clientId) || !string.IsNullOrEmpty(clientSecret) || baseUrl != null || tokenUrl != null)
            {
                bootstrap.SetApaleoSessionCredentials(clientId, clientSecret, baseUrl, tokenUrl);
            }

            bootstrap.SwitchProvider(true);
        }

        private void OnClearCredentialsClicked()
        {
            if (_root.Bootstrap != null)
            {
                _root.Bootstrap.ClearApaleoSessionCredentials();
            }

            _clientIdInput.SetTextWithoutNotify(string.Empty);
            _clientSecretInput.SetTextWithoutNotify(string.Empty);
            _baseUrlInput.SetTextWithoutNotify(string.Empty);
            _tokenUrlInput.SetTextWithoutNotify(string.Empty);
            _apaleoStatusLabel.text = "Session credentials cleared from memory.";
            _apaleoStatusLabel.color = UiTheme.TextMuted;
            UiFactory.ClearChildren(_apaleoListContent);
        }

        private async void OnTestConnectionClicked()
        {
            if (_isBusy || _root.Game == null) return;
            _isBusy = true;
            SetApaleoButtonsEnabled(false);
            _apaleoStatusLabel.text = "Testing read-only connection...";
            _apaleoStatusLabel.color = UiTheme.Info;

            try
            {
                ApplySessionCredentialsToBootstrap();
                CommandResult<ProviderConnectionStatus> res = await _root.Game.TestProviderConnectionAsync();
                if (this == null) return;

                if (res.IsSuccess && res.Value != null && res.Value.IsConnected)
                {
                    string acct = string.IsNullOrEmpty(res.Value.AccountCode) ? "OK" : res.Value.AccountCode;
                    _apaleoStatusLabel.text = "Connected (" + acct + "). " + (res.Value.Message ?? string.Empty);
                    _apaleoStatusLabel.color = UiTheme.Success;
                    _root.ShowToast("Apaleo connection verified.", ToastSeverity.Success);
                }
                else
                {
                    string err = res.ErrorMessage ?? (res.Value != null ? res.Value.Message : "Connection failed.");
                    _apaleoStatusLabel.text = "Failed: " + err;
                    _apaleoStatusLabel.color = UiTheme.Danger;
                    _root.ShowToast("Apaleo connection failed.", ToastSeverity.Error);
                }
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _apaleoStatusLabel.text = "Error: " + ex.Message;
                _apaleoStatusLabel.color = UiTheme.Danger;
            }
            finally
            {
                _isBusy = false;
                if (this != null) SetApaleoButtonsEnabled(true);
            }
        }

        private async void OnBrowseApaleoClicked()
        {
            if (_isBusy || _root.Game == null) return;
            _isBusy = true;
            SetApaleoButtonsEnabled(false);
            _apaleoStatusLabel.text = "Browsing properties...";
            _apaleoStatusLabel.color = UiTheme.Info;

            try
            {
                ApplySessionCredentialsToBootstrap();
                CommandResult<IReadOnlyList<PropertySummaryDto>> res = await _root.Game.BrowsePropertiesAsync(new PropertyBrowserFilter());
                if (this == null) return;

                UiFactory.ClearChildren(_apaleoListContent);
                if (!res.IsSuccess || res.Value == null)
                {
                    _apaleoStatusLabel.text = "Browse failed: " + (res.ErrorMessage ?? "Unknown error.");
                    _apaleoStatusLabel.color = UiTheme.Danger;
                    return;
                }

                _apaleoStatusLabel.text = "Found " + res.Value.Count + " property(ies).";
                _apaleoStatusLabel.color = UiTheme.Success;

                if (res.Value.Count == 0)
                {
                    Text empty = UiFactory.CreateLabel("Empty", _apaleoListContent, "No properties returned.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                    UiFactory.SetLayout(empty.gameObject, prefHeight: 28f);
                    return;
                }

                for (int i = 0; i < res.Value.Count; i++)
                {
                    PropertySummaryDto p = res.Value[i];
                    RectTransform card = UiFactory.CreateCard("Apaleo_" + i, _apaleoListContent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 8f, horizontal: true);

                    RectTransform info = UiFactory.CreateColumn("Info", card, 2f);
                    UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

                    Text name = UiFactory.CreateLabel("Name", info, p.Name + " (" + p.ExternalCode + ")", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                    UiFactory.SetLayout(name.gameObject, prefHeight: 18f);

                    string units = p.UnitCountHint.HasValue ? ("  \u00B7  ~" + p.UnitCountHint.Value + " units") : string.Empty;
                    Text meta = UiFactory.CreateLabel("Meta", info, p.City + ", " + p.CountryCode + "  \u00B7  " + p.CurrencyCode + units + (p.IsTestProperty ? "  \u00B7  TEST" : string.Empty), UiTheme.FontCaption, UiTheme.TextSecondary);
                    UiFactory.SetLayout(meta.gameObject, prefHeight: 15f);

                    string extId = p.ExternalPropertyId;
                    string pName = p.Name;
                    UiFactory.CreateButton("Import_" + i, card, "Import & Play", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => OnImportAndPlayClicked(extId, pName), 11, 118f, 30f, UiTheme.Success);
                }
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _apaleoStatusLabel.text = "Error: " + ex.Message;
                _apaleoStatusLabel.color = UiTheme.Danger;
            }
            finally
            {
                _isBusy = false;
                if (this != null) SetApaleoButtonsEnabled(true);
            }
        }

        private async void OnImportAndPlayClicked(string externalPropertyId, string displayName)
        {
            if (_isBusy || _root.Game == null) return;
            _isBusy = true;
            SetApaleoButtonsEnabled(false);
            _apaleoStatusLabel.text = "Importing " + displayName + "...";
            _apaleoStatusLabel.color = UiTheme.Info;

            try
            {
                CommandResult<PropertySnapshot> imp = await _root.Game.ImportPropertyAsync(new ImportPropertyCommand(externalPropertyId));
                if (this == null) return;

                if (!imp.IsSuccess || imp.Value == null)
                {
                    _apaleoStatusLabel.text = "Import failed: " + (imp.ErrorMessage ?? "Unknown error.");
                    _apaleoStatusLabel.color = UiTheme.Danger;
                    _root.ShowToast("Property import failed.", ToastSeverity.Error);
                    return;
                }

                CommandResult start = _root.Game.StartNewGameFromSnapshot(imp.Value, 42UL, _startMode, SimulationSpeed.Normal1x, true, true, _selectedDifficulty);
                if (!start.IsSuccess)
                {
                    _apaleoStatusLabel.text = "Start failed: " + start.ErrorMessage;
                    _apaleoStatusLabel.color = UiTheme.Danger;
                    _root.ShowToast(start.ErrorMessage, ToastSeverity.Error);
                    return;
                }

                CloseInternal(startedGame: true);
                _root.EnterGameplayFromMenu(keepCurrentSpeed: true);
                _root.ShowToast("Imported & started " + imp.Value.Name + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _apaleoStatusLabel.text = "Error: " + ex.Message;
                _apaleoStatusLabel.color = UiTheme.Danger;
            }
            finally
            {
                _isBusy = false;
                if (this != null) SetApaleoButtonsEnabled(true);
            }
        }

        private void RefreshCachedList()
        {
            UiFactory.ClearChildren(_cachedListContent);
            if (_root.Game == null) return;

            IReadOnlyList<CachedPropertySummaryDto> cached = _root.Game.ListCachedProperties();
            if (cached == null || cached.Count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _cachedListContent, "No cached properties saved offline yet.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 32f);
                return;
            }

            for (int i = 0; i < cached.Count; i++)
            {
                CachedPropertySummaryDto c = cached[i];
                RectTransform card = UiFactory.CreateCard("Cache_" + i, _cachedListContent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 8f, horizontal: true);

                RectTransform info = UiFactory.CreateColumn("Info", card, 2f);
                UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

                Text name = UiFactory.CreateLabel("Name", info, c.Name + " (" + c.ExternalCode + ")", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(name.gameObject, prefHeight: 18f);

                Text meta = UiFactory.CreateLabel(
                    "Meta",
                    info,
                    c.ProviderName + "  \u00B7  " + c.City + ", " + c.CountryCode + "  \u00B7  " + c.CurrencyCode +
                    "  \u00B7  " + c.RoomTypeCount + " types / " + c.UnitCount + " units",
                    UiTheme.FontCaption,
                    UiTheme.TextSecondary);
                UiFactory.SetLayout(meta.gameObject, prefHeight: 15f);

                string provider = c.ProviderName;
                string extId = c.ExternalPropertyId;
                UiFactory.CreateButton("Play_" + i, card, "Play Offline", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => OnPlayCachedClicked(provider, extId), 11, 112f, 30f, UiTheme.Success);
            }
        }

        private async void OnPlayCachedClicked(string providerName, string externalPropertyId)
        {
            if (_isBusy || _root.Game == null) return;
            _isBusy = true;

            try
            {
                CommandResult<PropertySnapshot> loadRes = await _root.Game.LoadCachedPropertyAsync(providerName, externalPropertyId);
                if (this == null) return;

                if (!loadRes.IsSuccess || loadRes.Value == null)
                {
                    _root.ShowToast(loadRes.ErrorMessage ?? "Failed to load cached snapshot.", ToastSeverity.Error);
                    return;
                }

                CommandResult start = _root.Game.StartNewGameFromSnapshot(loadRes.Value, 42UL, _startMode, SimulationSpeed.Normal1x, true, true, _selectedDifficulty);
                if (!start.IsSuccess)
                {
                    _root.ShowToast(start.ErrorMessage, ToastSeverity.Error);
                    return;
                }

                CloseInternal(startedGame: true);
                _root.EnterGameplayFromMenu(keepCurrentSpeed: true);
                _root.ShowToast("Started offline from cache: " + loadRes.Value.Name, ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _root.ShowToast("Cache load error: " + ex.Message, ToastSeverity.Error);
            }
            finally
            {
                _isBusy = false;
            }
        }

        private void SetApaleoButtonsEnabled(bool enabled)
        {
            if (_btnTestConn != null) _btnTestConn.interactable = enabled;
            if (_btnBrowseApaleo != null) _btnBrowseApaleo.interactable = enabled;
        }
    }
}

using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Presentation.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Classic left-anchored Obsidian-Glass main menu floating over the orbiting 3D hotel diorama.
    /// </summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private GameObject _rootGo;
        private GameObject _continueCardRoot;
        private Text _continueMetaLabel;
        private string _continueSlotId;
        private Text _statusLabel;
        private Button _btnContinue;
        private Button _btnNewGame;
        private Button _btnMuteToggle;
        private HoteliumAudioManager _subscribedAudio;
        private bool _isBusy;

        public bool IsOpen => _rootGo != null && _rootGo.activeSelf;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform container = UiFactory.CreateRect("MainMenuRoot", parent);
            UiFactory.Stretch(container);
            _rootGo = container.gameObject;

            RectTransform heroPanel = UiFactory.CreatePanel(
                "MainMenuPanel",
                container,
                UiTheme.BgPanelDark,
                UiTheme.BorderStrong,
                1f,
                true,
                14,
                true);
            heroPanel.anchorMin = new Vector2(0f, 0f);
            heroPanel.anchorMax = new Vector2(0f, 1f);
            heroPanel.pivot = new Vector2(0f, 0.5f);
            heroPanel.offsetMin = new Vector2(36f, 36f);
            heroPanel.offsetMax = new Vector2(436f, -36f);

            RectTransform fill = UiFactory.GetPanelFill(heroPanel);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 11f, new RectOffset(28, 28, 32, 22));
            UiFactory.Stretch(col);

            // Subtle Big Ambitions executive brand accent bar
            RectTransform accentBarRow = UiFactory.CreateRow("BrandBar", col, 8f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(accentBarRow.gameObject, minHeight: 16f, prefHeight: 16f);

            RectTransform accentPill = UiFactory.CreateRect("AccentRule", accentBarRow);
            UiFactory.AddSlicedImage(accentPill.gameObject, UiSprites.Pill(2), UiTheme.AccentPrimary, false);
            UiFactory.SetLayout(accentPill.gameObject, minWidth: 24f, prefWidth: 24f, minHeight: 3f, prefHeight: 3f);

            Text eyebrow = UiFactory.CreateLabel(
                "Eyebrow",
                accentBarRow,
                "HOSPITALITY MANAGEMENT",
                10,
                UiTheme.AccentPrimary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            eyebrow.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(eyebrow.gameObject, flexWidth: 1f, minHeight: 16f, prefHeight: 16f);

            Text title = UiFactory.CreateLabel(
                "Title",
                col,
                "HOTELIUM",
                36,
                UiTheme.TextPrimary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            title.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(title.gameObject, minHeight: 46f, prefHeight: 46f);

            Text tagline = UiFactory.CreateLabel(
                "Tagline",
                col,
                "Build, staff, and scale your hospitality empire from street motel to city landmark.",
                UiTheme.FontSmall,
                UiTheme.TextSecondary,
                TextAnchor.MiddleLeft,
                FontStyle.Normal,
                wrap: true);
            UiFactory.SetLayout(tagline.gameObject, minHeight: 34f, prefHeight: 34f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Continue card (shown only when at least one valid save slot exists)
            RectTransform continueCard = UiFactory.CreateCard(
                "ContinueCard",
                col,
                UiTheme.BgCard,
                UiTheme.BorderSubtle,
                new RectOffset(10, 10, 10, 10),
                6f,
                false,
                UiTheme.Success);
            _continueCardRoot = UiFactory.GetCardRoot(continueCard).gameObject;

            _btnContinue = UiFactory.CreateButton(
                "ContinueBtn",
                continueCard,
                "Continue",
                UiIcons.Play,
                UiTheme.SuccessBtn,
                UiTheme.TextPrimary,
                OnContinueClicked,
                14,
                0f,
                44f,
                UiTheme.Success,
                FontStyle.Bold,
                15f);

            _continueMetaLabel = UiFactory.CreateLabel(
                "ContinueMeta",
                continueCard,
                string.Empty,
                UiTheme.FontCaption,
                UiTheme.TextSecondary,
                TextAnchor.MiddleLeft,
                FontStyle.Normal,
                wrap: true);
            _continueMetaLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_continueMetaLabel.gameObject, minHeight: 28f, prefHeight: 28f);
            _continueCardRoot.SetActive(false);

            // Primary navigation stack (clean flat Big Ambitions hierarchy)
            _btnNewGame = UiFactory.CreateButton(
                "NewGameBtn",
                col,
                "New Game",
                UiIcons.Building,
                UiTheme.AccentPrimary,
                UiTheme.TextPrimary,
                OnNewGameClicked,
                14,
                0f,
                44f,
                UiTheme.AccentPrimary,
                FontStyle.Bold,
                15f);

            UiFactory.CreateButton(
                "LoadGameBtn",
                col,
                "Load Game",
                UiIcons.Save,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                () => _root.OpenLoadGameFromMainMenu(),
                13,
                0f,
                42f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                14f);

            UiFactory.CreateButton(
                "SettingsBtn",
                col,
                "Settings",
                UiIcons.Settings,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                () => _root.OpenSettingsFromMainMenu(),
                13,
                0f,
                42f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                14f);

            UiFactory.CreateButton(
                "CreditsBtn",
                col,
                "Credits",
                UiIcons.InfoCircle,
                UiTheme.BtnNeutral,
                UiTheme.TextPrimary,
                () => _root.OpenCreditsModal(),
                13,
                0f,
                42f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                14f);

            UiFactory.CreateButton(
                "QuitBtn",
                col,
                "Quit to Desktop",
                UiTheme.BgCard,
                UiTheme.TextSecondary,
                () => _root.QuitGame(),
                13,
                0f,
                40f,
                UiTheme.BorderSubtle,
                FontStyle.Bold);

            _statusLabel = UiFactory.CreateLabel(
                "StatusLabel",
                col,
                string.Empty,
                UiTheme.FontCaption,
                UiTheme.Danger,
                TextAnchor.MiddleLeft,
                FontStyle.Normal,
                wrap: true);
            UiFactory.SetLayout(_statusLabel.gameObject, minHeight: 28f, prefHeight: 28f);
            _statusLabel.gameObject.SetActive(false);

            RectTransform spacer = UiFactory.CreateRect("Spacer", col);
            UiFactory.SetLayout(spacer.gameObject, flexHeight: 1f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            RectTransform footer = UiFactory.CreateRow("Footer", col, 8f, TextAnchor.MiddleLeft);
            Text versionLabel = UiFactory.CreateLabel(
                "VersionLabel",
                footer,
                "v" + UnityEngine.Application.version + "  \u00B7  Executive Edition",
                UiTheme.FontCaption,
                UiTheme.TextMuted,
                TextAnchor.MiddleLeft);
            versionLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(versionLabel.gameObject, flexWidth: 1f, minHeight: 24f, prefHeight: 24f);

            _btnMuteToggle = UiFactory.CreateButton(
                "MuteToggle",
                footer,
                "Audio On",
                UiIcons.SoundOn,
                UiTheme.BtnNeutral,
                UiTheme.TextSecondary,
                OnMuteToggleClicked,
                10,
                96f,
                28f,
                UiTheme.BorderSubtle,
                FontStyle.Bold,
                13f);

            EnsureAudioSubscription();
            SyncAudioUi();
            _rootGo.SetActive(false);
        }

        public void Show()
        {
            if (_rootGo == null) return;
            _rootGo.SetActive(true);
            _rootGo.transform.SetAsLastSibling();
            EnsureAudioSubscription();
            ClearStatus();
            RefreshContinueSlot();
            SyncAudioUi();
        }

        public void Hide()
        {
            if (_rootGo != null)
            {
                _rootGo.SetActive(false);
            }
        }

        public void RefreshContinueSlot()
        {
            if (_continueCardRoot == null || _btnNewGame == null) return;

            SaveSlotSummaryDto best = null;
            IGameApplicationService game = _root != null ? _root.Game : null;
            if (game != null)
            {
                IReadOnlyList<SaveSlotSummaryDto> slots = game.ListSaveSlots();
                if (slots != null)
                {
                    for (int i = 0; i < slots.Count; i++)
                    {
                        SaveSlotSummaryDto s = slots[i];
                        if (s == null || s.IsCorrupted) continue;
                        if (best == null || s.SavedAtUtc > best.SavedAtUtc)
                        {
                            best = s;
                        }
                    }
                }
            }

            if (best != null)
            {
                _continueSlotId = best.SlotId;
                _continueCardRoot.SetActive(true);
                if (_btnContinue != null) _btnContinue.interactable = !_isBusy;

                if (best.Summary != null)
                {
                    string sym = UiTheme.GetCurrencySymbol(best.Summary.CurrencyCode);
                    _continueMetaLabel.text =
                        best.Summary.HotelName + "  \u00B7  Day " + best.Summary.DayNumber +
                        "  \u00B7  " + UiTheme.FormatMoney(best.Summary.CashBalance, sym) +
                        "  \u00B7  " + UiTheme.FormatStars(best.Summary.StarRating);
                }
                else
                {
                    string label = string.IsNullOrEmpty(best.DisplayName) ? best.SlotId : best.DisplayName;
                    _continueMetaLabel.text = label + "  \u00B7  " + best.SavedAtUtc.LocalDateTime.ToString("yyyy-MM-dd HH:mm");
                }

                UiFactory.SetButtonStyle(_btnNewGame, UiTheme.AccentSoft, UiTheme.TextPrimary, UiTheme.BorderAccent);
            }
            else
            {
                _continueSlotId = null;
                _continueCardRoot.SetActive(false);
                UiFactory.SetButtonStyle(_btnNewGame, UiTheme.AccentActive, UiTheme.TextPrimary, UiTheme.BorderAccent);
            }
        }

        private void OnEnable()
        {
            EnsureAudioSubscription();
            SyncAudioUi();
        }

        private void OnDisable()
        {
            UnsubscribeAudio();
        }

        private void EnsureAudioSubscription()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr == null || ReferenceEquals(mgr, _subscribedAudio)) return;
            UnsubscribeAudio();
            _subscribedAudio = mgr;
            _subscribedAudio.OnAudioSettingsChanged += SyncAudioUi;
        }

        private void UnsubscribeAudio()
        {
            if (_subscribedAudio != null)
            {
                _subscribedAudio.OnAudioSettingsChanged -= SyncAudioUi;
                _subscribedAudio = null;
            }
        }

        private void SyncAudioUi()
        {
            if (_btnMuteToggle == null) return;
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            bool muted = mgr != null && mgr.Muted;

            UiFactory.SetButtonStyle(
                _btnMuteToggle,
                muted ? UiTheme.DangerBtn : UiTheme.BtnNeutral,
                muted ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                muted ? UiTheme.Danger : UiTheme.BorderSubtle,
                muted ? "Muted" : "Audio On");
            UiFactory.SetButtonIcon(
                _btnMuteToggle,
                muted ? UiIcons.SoundOff : UiIcons.SoundOn,
                muted ? UiTheme.TextPrimary : UiTheme.TextSecondary);
        }

        private void OnMuteToggleClicked()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr == null) return;
            EnsureAudioSubscription();
            mgr.ToggleMute();
            SyncAudioUi();
        }

        private void OnNewGameClicked()
        {
            if (_isBusy || _root == null) return;
            ClearStatus();
            _root.OpenNewGameFromMainMenu();
        }

        private async void OnContinueClicked()
        {
            if (_isBusy || string.IsNullOrEmpty(_continueSlotId) || _root == null || _root.Game == null) return;
            _isBusy = true;
            if (_btnContinue != null) _btnContinue.interactable = false;
            ClearStatus();

            string slotId = _continueSlotId;
            try
            {
                CommandResult res = await _root.Game.LoadGameAsync(slotId, false);
                if (this == null) return;

                if (!res.IsSuccess)
                {
                    SetStatus("Failed to load '" + slotId + "': " + (res.ErrorMessage ?? "Unknown error."));
                    RefreshContinueSlot();
                    return;
                }

                _root.EnterGameplayFromMenu(keepCurrentSpeed: true);
                _root.ShowToast("Resumed '" + slotId + "'.", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
            catch (Exception ex)
            {
                if (this == null) return;
                SetStatus("Load error: " + ex.Message);
                RefreshContinueSlot();
            }
            finally
            {
                _isBusy = false;
                if (this != null && _btnContinue != null)
                {
                    _btnContinue.interactable = !string.IsNullOrEmpty(_continueSlotId);
                }
            }
        }

        private void SetStatus(string message)
        {
            if (_statusLabel == null) return;
            _statusLabel.text = message;
            _statusLabel.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }

        private void ClearStatus()
        {
            SetStatus(string.Empty);
        }
    }
}

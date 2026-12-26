using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Save / Load slots modal with named slot save, load, delete, and automatic
    /// Corrupt Primary Recovery prompt (Load Backup / Load Autosave when LastLoadFailure != null).
    /// </summary>
    public sealed class SaveLoadModal : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private GameObject _backdropGo;

        private GameObject _recoveryBanner;
        private Text _recoveryText;
        private Button _btnRecoverBackup;
        private Button _btnRecoverAutosave;

        private Text _titleLabel;
        private GameObject _saveCardRoot;
        private InputField _slotIdInput;
        private InputField _displayNameInput;
        private Button _btnSave;
        private RectTransform _slotsContent;

        private bool _isBusy;
        private bool _allowSave = true;
        private Action _onClosedWithoutLoad;
        private string _recoverySlotId = string.Empty;
        private string _recoveryAutosaveSlotId = string.Empty;

        public bool IsOpen { get { return _backdropGo != null && _backdropGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform backdrop = UiFactory.CreateModalBackdrop("SaveLoadBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            RectTransform modal = UiFactory.CreatePanel("SaveLoadModal", backdrop, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            modal.anchorMin = new Vector2(0.5f, 0.5f);
            modal.anchorMax = new Vector2(0.5f, 0.5f);
            modal.pivot = new Vector2(0.5f, 0.5f);
            modal.sizeDelta = new Vector2(800f, 600f);

            RectTransform fill = UiFactory.GetPanelFill(modal);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 12f, new RectOffset(20, 20, 16, 18));
            UiFactory.Stretch(col);

            // Header
            RectTransform header = UiFactory.CreateRow("Header", col, 8f);
            _titleLabel = UiFactory.CreateLabel("Title", header, "SAVE / LOAD GAMES", UiTheme.FontTitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _titleLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, prefHeight: 34f);
            UiFactory.CreateButton("Refresh", header, "Refresh", UiTheme.BtnNeutral, UiTheme.TextSecondary, RefreshView, 11, 74f, 28f);
            UiFactory.CreateButton("Close", header, "Close [Esc]", UiTheme.BtnNeutral, UiTheme.TextSecondary, Close, 11, 90f, 28f);

            // Corrupt Primary Recovery Prompt (shown only when LastLoadFailure != null)
            RectTransform recCard = UiFactory.CreateCard("RecoveryBanner", col, UiTheme.DangerBg, UiTheme.Danger, new RectOffset(10, 10, 8, 8), 6f, false, UiTheme.Danger);
            _recoveryBanner = UiFactory.GetCardRoot(recCard).gameObject;

            Text recTitle = UiFactory.CreateLabel("RecTitle", recCard, "CORRUPT SAVE RECOVERY AVAILABLE", UiTheme.FontSmall, UiTheme.Danger, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(recTitle.gameObject, prefHeight: 18f);

            _recoveryText = UiFactory.CreateLabel("RecText", recCard, string.Empty, UiTheme.FontCaption, UiTheme.TextPrimary, wrap: true);
            UiFactory.SetLayout(_recoveryText.gameObject, prefHeight: 30f);

            RectTransform recBtns = UiFactory.CreateRow("RecButtons", recCard, 8f);
            _btnRecoverBackup = UiFactory.CreateButton("RecoverBackup", recBtns, "Load Backup (.bak)", UiTheme.WarningBtn, UiTheme.TextPrimary, OnRecoverBackupClicked, 11, 150f, 28f, UiTheme.Warning);
            _btnRecoverAutosave = UiFactory.CreateButton("RecoverAutosave", recBtns, "Load Autosave", UiTheme.AccentActive, UiTheme.TextPrimary, OnRecoverAutosaveClicked, 11, 150f, 28f, UiTheme.BorderAccent);
            _recoveryBanner.SetActive(false);

            // Save New / Overwrite Slot section
            RectTransform saveCard = UiFactory.CreateCard("SaveCard", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 6f);
            _saveCardRoot = UiFactory.GetCardRoot(saveCard).gameObject;
            Text saveHdr = UiFactory.CreateLabel("SaveHdr", saveCard, "SAVE CURRENT HOTEL", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(saveHdr.gameObject, prefHeight: 16f);

            RectTransform saveRow = UiFactory.CreateRow("SaveRow", saveCard, 8f);
            _slotIdInput = UiFactory.CreateInputField("SlotId", saveRow, "Slot ID (e.g. slot-1)", "slot-1", InputField.ContentType.Standard, 30f, 12);
            UiFactory.SetLayout(_slotIdInput.gameObject, minWidth: 160f, prefWidth: 180f);
            _displayNameInput = UiFactory.CreateInputField("DisplayName", saveRow, "Display Name (optional)", string.Empty, InputField.ContentType.Standard, 30f, 12);
            UiFactory.SetLayout(_displayNameInput.gameObject, flexWidth: 1f);
            _btnSave = UiFactory.CreateButton("SaveBtn", saveRow, "Save Slot", UiTheme.SuccessBtn, UiTheme.TextPrimary, OnSaveClicked, 12, 110f, 30f, UiTheme.Success);

            // Existing slots list
            Text listHdr = UiFactory.CreateLabel("ListHdr", col, "SAVED SLOTS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(listHdr.gameObject, prefHeight: 16f);

            RectTransform scroll = UiFactory.CreateScrollView("SlotsScroll", col, out _slotsContent, out _, 6f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);

            _backdropGo.SetActive(false);
        }

        public void Open(bool allowSave = true, Action onClosedWithoutLoad = null)
        {
            if (_backdropGo == null) return;
            _allowSave = allowSave;
            _onClosedWithoutLoad = onClosedWithoutLoad;
            if (_saveCardRoot != null) _saveCardRoot.SetActive(allowSave);
            if (_titleLabel != null) _titleLabel.text = allowSave ? "SAVE / LOAD GAMES" : "LOAD GAME";

            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            RefreshView();
            if (_root != null) _root.SyncInputBlocking();
        }

        public void Close()
        {
            CloseInternal(loadedSuccessfully: false);
        }

        private void CloseInternal(bool loadedSuccessfully)
        {
            bool wasOpen = _backdropGo != null && _backdropGo.activeSelf;
            if (wasOpen)
            {
                _backdropGo.SetActive(false);
            }

            Action cb = _onClosedWithoutLoad;
            _onClosedWithoutLoad = null;

            if (wasOpen && !loadedSuccessfully && cb != null)
            {
                cb();
            }

            if (_root != null)
            {
                _root.SyncInputBlocking();
                _root.RefreshAll();
            }
        }

        public void RefreshView()
        {
            IGameApplicationService game = _root.Game;
            if (game == null) return;

            _btnSave.interactable = _allowSave && game.HasActiveGame && !_isBusy;
            RefreshRecoveryBanner(game.LastLoadFailure);
            RebuildSlots(game.ListSaveSlots());
        }

        private void RefreshRecoveryBanner(SaveRecoveryInfoDto info)
        {
            if (info == null)
            {
                _recoveryBanner.SetActive(false);
                _recoverySlotId = string.Empty;
                _recoveryAutosaveSlotId = string.Empty;
                return;
            }

            _recoveryBanner.SetActive(true);
            _recoverySlotId = info.SlotId ?? string.Empty;
            _recoveryAutosaveSlotId = info.LatestAutosaveSlotId ?? string.Empty;

            _recoveryText.text = "Slot '" + info.SlotId + "' failed to load (" + info.ErrorCode + "): " + info.ErrorMessage;
            _btnRecoverBackup.gameObject.SetActive(info.BackupAvailable);
            _btnRecoverBackup.interactable = info.BackupAvailable && !_isBusy;

            bool hasAuto = !string.IsNullOrEmpty(info.LatestAutosaveSlotId);
            _btnRecoverAutosave.gameObject.SetActive(hasAuto);
            _btnRecoverAutosave.interactable = hasAuto && !_isBusy;
            if (hasAuto)
            {
                UiFactory.SetButtonText(_btnRecoverAutosave, "Load Autosave (" + info.LatestAutosaveSlotId + ")");
            }
        }

        private void RebuildSlots(IReadOnlyList<SaveSlotSummaryDto> slots)
        {
            UiFactory.ClearChildren(_slotsContent);
            if (slots == null || slots.Count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _slotsContent, "No save slots found yet.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 32f);
                return;
            }

            for (int i = 0; i < slots.Count; i++)
            {
                SaveSlotSummaryDto s = slots[i];
                Color border = s.IsCorrupted ? UiTheme.Danger : UiTheme.BorderSubtle;
                RectTransform card = UiFactory.CreateCard("Slot_" + i, _slotsContent, UiTheme.BgCard, border, new RectOffset(10, 10, 8, 8), 8f, horizontal: true);

                RectTransform info = UiFactory.CreateColumn("Info", card, 2f);
                UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

                RectTransform topRow = UiFactory.CreateRow("Top", info, 6f);
                string titleStr = string.IsNullOrEmpty(s.DisplayName) ? s.SlotId : (s.DisplayName + "  [" + s.SlotId + "]");
                Text title = UiFactory.CreateLabel("Title", topRow, titleStr, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 18f);

                if (s.IsCorrupted)
                {
                    UiFactory.CreateBadge("Corrupt", topRow, "CORRUPTED", UiTheme.DangerBg, UiTheme.Danger, 9, 17f);
                }

                if (s.BackupAvailable)
                {
                    UiFactory.CreateBadge("Bak", topRow, "BAK", UiTheme.WarningBg, UiTheme.Warning, 9, 17f);
                }

                string sumStr;
                if (s.Summary != null && !s.IsCorrupted)
                {
                    string sym = UiTheme.GetCurrencySymbol(s.Summary.CurrencyCode);
                    sumStr = s.Summary.HotelName + "  \u00B7  Day " + s.Summary.DayNumber +
                             "  \u00B7  " + UiTheme.FormatMoney(s.Summary.CashBalance, sym) +
                             "  \u00B7  " + UiTheme.FormatStars(s.Summary.StarRating) +
                             "  \u00B7  " + s.Summary.RoomCount + " rm" +
                             "  \u00B7  " + s.SavedAtUtc.LocalDateTime.ToString("yyyy-MM-dd HH:mm");
                }
                else
                {
                    sumStr = "Schema v" + s.SchemaVersion + "  \u00B7  Saved " + s.SavedAtUtc.LocalDateTime.ToString("yyyy-MM-dd HH:mm");
                }

                Text meta = UiFactory.CreateLabel("Meta", info, sumStr, UiTheme.FontCaption, UiTheme.TextSecondary);
                UiFactory.SetLayout(meta.gameObject, prefHeight: 16f);

                string slotId = s.SlotId;
                Button loadBtn = UiFactory.CreateButton("Load_" + i, card, "Load", UiTheme.AccentActive, UiTheme.TextPrimary, () => OnLoadClicked(slotId, false), 11, 64f, 28f, UiTheme.BorderAccent);
                loadBtn.interactable = !_isBusy;

                if (s.BackupAvailable)
                {
                    Button bakBtn = UiFactory.CreateButton("Bak_" + i, card, "Load Bak", UiTheme.WarningBtn, UiTheme.TextPrimary, () => OnLoadClicked(slotId, true), 11, 78f, 28f, UiTheme.Warning);
                    bakBtn.interactable = !_isBusy;
                }

                Button delBtn = UiFactory.CreateButton("Del_" + i, card, "Delete", UiTheme.DangerBg, UiTheme.Danger, () => OnDeleteClicked(slotId), 11, 62f, 28f, UiTheme.Danger);
                delBtn.interactable = !_isBusy;
            }
        }

        private async void OnSaveClicked()
        {
            if (_isBusy || _root.Game == null || !_root.Game.HasActiveGame) return;

            string slotId = _slotIdInput.text != null ? _slotIdInput.text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(slotId))
            {
                _root.ShowToast("Please enter a slot ID.", ToastSeverity.Warning);
                return;
            }

            string displayName = _displayNameInput.text != null ? _displayNameInput.text.Trim() : string.Empty;
            _isBusy = true;
            _btnSave.interactable = false;

            try
            {
                CommandResult res = await _root.Game.SaveGameAsync(slotId, string.IsNullOrEmpty(displayName) ? slotId : displayName);
                if (this == null) return;

                if (!res.IsSuccess)
                {
                    _root.ShowToast("Save failed: " + res.ErrorMessage, ToastSeverity.Error);
                }
                else
                {
                    _root.ShowToast("Saved slot '" + slotId + "'.", ToastSeverity.Success);
                }

                RefreshView();
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _root.ShowToast("Save error: " + ex.Message, ToastSeverity.Error);
            }
            finally
            {
                _isBusy = false;
                if (this != null) RefreshView();
            }
        }

        private async void OnLoadClicked(string slotId, bool useBackup)
        {
            if (_isBusy || _root.Game == null) return;
            _isBusy = true;

            try
            {
                CommandResult res = await _root.Game.LoadGameAsync(slotId, useBackup);
                if (this == null) return;

                if (!res.IsSuccess)
                {
                    _root.ShowToast("Load failed: " + res.ErrorMessage, ToastSeverity.Error);
                    RefreshView();
                    return;
                }

                CloseInternal(loadedSuccessfully: true);
                _root.EnterGameplayFromMenu(keepCurrentSpeed: true);
                _root.ShowToast("Loaded '" + slotId + (useBackup ? "' (backup)." : "'."), ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _root.ShowToast("Load error: " + ex.Message, ToastSeverity.Error);
            }
            finally
            {
                _isBusy = false;
                if (this != null && IsOpen) RefreshView();
            }
        }

        private async void OnDeleteClicked(string slotId)
        {
            if (_isBusy || _root.Game == null) return;
            _isBusy = true;

            try
            {
                CommandResult res = await _root.Game.DeleteSaveSlotAsync(slotId);
                if (this == null) return;

                if (!res.IsSuccess)
                {
                    _root.ShowToast("Delete failed: " + res.ErrorMessage, ToastSeverity.Error);
                }
                else
                {
                    _root.ShowToast("Deleted slot '" + slotId + "'.", ToastSeverity.Info);
                }

                RefreshView();
            }
            catch (Exception ex)
            {
                if (this == null) return;
                _root.ShowToast("Delete error: " + ex.Message, ToastSeverity.Error);
            }
            finally
            {
                _isBusy = false;
                if (this != null && IsOpen) RefreshView();
            }
        }

        private void OnRecoverBackupClicked()
        {
            if (!string.IsNullOrEmpty(_recoverySlotId))
            {
                OnLoadClicked(_recoverySlotId, true);
            }
        }

        private void OnRecoverAutosaveClicked()
        {
            if (!string.IsNullOrEmpty(_recoveryAutosaveSlotId))
            {
                OnLoadClicked(_recoveryAutosaveSlotId, false);
            }
        }
    }
}

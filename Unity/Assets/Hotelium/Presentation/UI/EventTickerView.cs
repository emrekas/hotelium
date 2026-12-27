using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Ultra-sleek collapsible bottom-left live event ticker (310x108px, zero overlap with centered dock).
    /// Reads latest formatted messages from <see cref="IGameApplicationService.GetEventLog"/>.
    /// </summary>
    public sealed class EventTickerView : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private RectTransform _panelRt;
        private GameObject _bodyGo;
        private RectTransform _linesContainer;
        private Button _toggleBtn;
        private Text _latestCountLabel;

        private bool _isExpanded = true;
        private long _lastTopSequenceId = -1;
        private int _lastEntryCount = -1;

        public event Action<float> OnHeightChanged;

        public bool IsExpanded { get { return _isExpanded; } }
        public float CurrentHeight
        {
            get { return _isExpanded ? UiTheme.EventTickerExpandedHeight : UiTheme.EventTickerCollapsedHeight; }
        }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _panelRt = UiFactory.CreatePanel("EventTickerPanel", parent, UiTheme.BgPanelDark, UiTheme.BorderBrassDim, 2f, true, 5, true);
            _panelRt.anchorMin = new Vector2(0f, 0f);
            _panelRt.anchorMax = new Vector2(0f, 0f);
            _panelRt.pivot = new Vector2(0f, 0f);
            _panelRt.sizeDelta = new Vector2(UiTheme.EventTickerWidth, UiTheme.EventTickerExpandedHeight);
            _panelRt.anchoredPosition = new Vector2(16f, 12f);

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 0f);
            UiFactory.Stretch(col);

            // Header bar (26px)
            RectTransform header = UiFactory.CreatePanel("Header", col, UiTheme.BgPanelHeader, null, 0f, false, 3, false);
            UiFactory.SetLayout(header.gameObject, minHeight: 26f, prefHeight: 26f);
            var hlg = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 6, 2, 2);
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            RectTransform dot = UiFactory.CreateRect("LiveDot", header);
            UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, UiTheme.Success, false);
            UiFactory.SetLayout(dot.gameObject, minWidth: 6f, minHeight: 6f, prefWidth: 6f, prefHeight: 6f);

            Text title = UiFactory.CreateLabel("Title", header, "LIVE LOG", 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 18f);

            _latestCountLabel = UiFactory.CreateLabel("Count", header, string.Empty, 10, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_latestCountLabel.gameObject, minWidth: 36f, prefWidth: 42f, prefHeight: 18f);

            _toggleBtn = UiFactory.CreateButton("Toggle", header, "v", UiTheme.BtnNeutral, UiTheme.TextSecondary, ToggleExpanded, 10, 22f, 18f, Color.clear);

            // Body (newest on top, up to 4 readable lines)
            RectTransform body = UiFactory.CreateRect("Body", col);
            UiFactory.SetLayout(body.gameObject, flexHeight: 1f);
            _bodyGo = body.gameObject;

            RectTransform mask = UiFactory.CreateRect("Mask", body);
            UiFactory.Stretch(mask, 8f, 6f, 8f, 4f);
            mask.gameObject.AddComponent<RectMask2D>();

            _linesContainer = UiFactory.CreateColumn("Lines", mask, 3f);
            UiFactory.Stretch(_linesContainer);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame)
            {
                if (_lastEntryCount != 0)
                {
                    _lastEntryCount = 0;
                    _lastTopSequenceId = -1;
                    UiFactory.ClearChildren(_linesContainer);
                    _latestCountLabel.text = string.Empty;
                }

                return;
            }

            IReadOnlyList<EventLogEntryDto> entries = game.GetEventLog(5);
            int count = entries != null ? entries.Count : 0;
            long topSeq = count > 0 ? entries[count - 1].SequenceId : -1;

            if (!force && count == _lastEntryCount && topSeq == _lastTopSequenceId)
            {
                return;
            }

            _lastEntryCount = count;
            _lastTopSequenceId = topSeq;
            _latestCountLabel.text = count > 0 ? ("#" + topSeq) : string.Empty;

            UiFactory.ClearChildren(_linesContainer);
            if (count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _linesContainer, "Waiting for hotel events...", 10, UiTheme.TextMuted);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 16f);
                return;
            }

            bool ascending = count >= 2 && entries[0].SequenceId < entries[count - 1].SequenceId;
            int shown = 0;
            for (int i = 0; i < count && shown < 4; i++)
            {
                int idx = ascending ? (count - 1 - i) : i;
                EventLogEntryDto e = entries[idx];
                Color msgColor = ClassifyEventColor(e.EventType, e.Message);

                RectTransform row = UiFactory.CreateRow("Log_" + shown, _linesContainer, 5f, TextAnchor.MiddleLeft);
                UiFactory.SetLayout(row.gameObject, minHeight: 14f, prefHeight: 15f);

                RectTransform pip = UiFactory.CreateRect("Pip", row);
                UiFactory.AddSlicedImage(pip.gameObject, UiSprites.Pill(2), msgColor, false);
                UiFactory.SetLayout(pip.gameObject, minWidth: 3f, minHeight: 11f, prefWidth: 3f, prefHeight: 11f);

                string stamp = "D" + e.DayNumber + " " + UiTheme.FormatMinutes((int)(e.TotalGameMinutes % 1440));
                Text ts = UiFactory.CreateLabel("Ts", row, stamp, 10, UiTheme.TextMuted, TextAnchor.MiddleLeft);
                UiFactory.SetLayout(ts.gameObject, minWidth: 48f, prefWidth: 50f, prefHeight: 14f);

                string text = string.IsNullOrEmpty(e.Message) ? e.EventType : e.Message;
                if (text.Length > 28)
                {
                    text = text.Substring(0, 26) + "..";
                }

                Text msg = UiFactory.CreateLabel("Msg", row, text, 10, msgColor, TextAnchor.MiddleLeft);
                UiFactory.SetLayout(msg.gameObject, flexWidth: 1f, prefHeight: 14f);
                shown++;
            }
        }

        private void ToggleExpanded()
        {
            SetExpanded(!_isExpanded);
        }

        public void SetExpanded(bool expanded)
        {
            if (_isExpanded == expanded) return;
            _isExpanded = expanded;
            _bodyGo.SetActive(_isExpanded);
            _panelRt.sizeDelta = new Vector2(UiTheme.EventTickerWidth, CurrentHeight);
            UiFactory.SetButtonText(_toggleBtn, _isExpanded ? "v" : "^");

            Action<float> handler = OnHeightChanged;
            if (handler != null) handler(CurrentHeight);
        }

        private static Color ClassifyEventColor(string eventType, string message)
        {
            string t = (eventType ?? string.Empty).ToLowerInvariant();
            string m = (message ?? string.Empty).ToLowerInvariant();

            if (t.Contains("tier") || t.Contains("nightaudit") || t.Contains("monthly") || t.Contains("autoplace") ||
                m.Contains("tier unlocked") || m.Contains("milestone") || m.Contains("day "))
            {
                return UiTheme.Purple;
            }

            if (t.Contains("resign") || t.Contains("bankrupt") || t.Contains("overdraft") || t.Contains("lowmorale") ||
                t.Contains("turnedaway") || t.Contains("maintenance") || m.Contains("warning") || m.Contains("broken") ||
                m.Contains("out of order") || m.Contains("resigned"))
            {
                return (t.Contains("resign") || t.Contains("bankrupt") || m.Contains("resigned")) ? UiTheme.Danger : UiTheme.Warning;
            }

            if (t.Contains("clean") || t.Contains("repair") || t.Contains("taskcompleted") || t.Contains("furniture") ||
                t.Contains("condition") || m.Contains("clean") || m.Contains("repair") || m.Contains("upgrad"))
            {
                return UiTheme.Info;
            }

            if (t.Contains("checkin") || t.Contains("checkout") || t.Contains("revenue") || t.Contains("reservation") ||
                t.Contains("hired") || t.Contains("raise") || m.Contains("check-in") || m.Contains("checked in") || m.Contains("+"))
            {
                return UiTheme.Success;
            }

            return UiTheme.TextSecondary;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Clean in-game Credits &amp; Attribution modal summarizing CREDITS.md.
    /// </summary>
    public sealed class CreditsModal : MonoBehaviour
    {
        private GameObject _backdropGo;

        public bool IsOpen { get { return _backdropGo != null && _backdropGo.activeSelf; } }

        public void Initialize(RectTransform parent)
        {
            RectTransform backdrop = UiFactory.CreateModalBackdrop("CreditsBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            RectTransform modal = UiFactory.CreatePanel("CreditsModal", backdrop, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            modal.anchorMin = new Vector2(0.5f, 0.5f);
            modal.anchorMax = new Vector2(0.5f, 0.5f);
            modal.pivot = new Vector2(0.5f, 0.5f);
            modal.sizeDelta = new Vector2(700f, 560f);

            RectTransform fill = UiFactory.GetPanelFill(modal);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 12f, new RectOffset(20, 20, 16, 18));
            UiFactory.Stretch(col);

            RectTransform header = UiFactory.CreateRow("Header", col, 8f);
            RectTransform hIcon = UiFactory.CreateRect("Icon", header);
            UiFactory.AddIconImage(hIcon.gameObject, UiIcons.InfoCircle, UiTheme.Info, false);
            UiFactory.SetLayout(hIcon.gameObject, minWidth: 22f, minHeight: 22f, prefWidth: 22f, prefHeight: 22f);

            Text title = UiFactory.CreateLabel("Title", header, "CREDITS & LICENSES", UiTheme.FontTitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 34f);

            UiFactory.CreateButton("Close", header, "Close [Esc]", UiTheme.BtnNeutral, UiTheme.TextSecondary, Close, 11, 96f, 36f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            RectTransform content;
            RectTransform scroll = UiFactory.CreateScrollView("CreditsScroll", col, out content, out _, 8f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);

            AddSection(content, "ENGINE & FRAMEWORK", UiTheme.Info,
                "Unity 6 - Game engine and runtime environment (Unity Terms of Service). Unity is a trademark of Unity Technologies.\n" +
                "Universal Render Pipeline (URP) - Rendering pipeline used for in-game visuals.");

            AddSection(content, "THIRD-PARTY LIBRARIES", UiTheme.Success,
                "Newtonsoft.Json (MIT License) - JSON serialization/deserialization. Copyright (c) 2007-2026 James Newton-King.\n" +
                "NUnit (MIT License) - Unit testing framework. Copyright (c) 2023 NUnit Project.");

            AddSection(content, "AUDIO, UI & ART", UiTheme.AccentGold,
                "Procedural In-House Content & SIL OFL Fonts - All in-game audio cues, UI widgets, icons, charts, and low-poly visual assets are generated procedurally in-house. UI typography supports Inter (SIL Open Font License 1.1) when bundled under Resources/Fonts.");

            AddSection(content, "EXTERNAL DATA & SERVICES", UiTheme.Purple,
                "Apaleo Read-Only API Notice - Connects to Apaleo property/booking endpoints in read-only mode where configured. Independent work; not endorsed, affiliated, or certified by Apaleo. Zero personally identifiable guest information (PII) is processed, stored, or displayed.");

            AddSection(content, "OPEN CONCEPTS & INSPIRATION", UiTheme.Info,
                "Offline-Baked Demand Calendar inspired conceptually by Open-Meteo (weather/climate concepts) and Nager.Date (public holiday concepts). No live calls are made during offline play.");

            AddSection(content, "FUTURE OPEN-LICENSE SLOTS", UiTheme.TextSecondary,
                "Planned optional asset slots: CC0 Public Domain (Kenney.nl), SIL Open Font License 1.1 (OFL), and Quaternius Asset License (QAL) compatible assets with full attribution when added.");

            Text foot = UiFactory.CreateLabel(
                "Footer",
                col,
                "This game is a work of fiction. Full license details are located in CREDITS.md.",
                UiTheme.FontCaption,
                UiTheme.TextMuted,
                TextAnchor.MiddleCenter);
            UiFactory.SetLayout(foot.gameObject, prefHeight: 18f);

            _backdropGo.SetActive(false);
        }

        public void Open()
        {
            if (_backdropGo == null) return;
            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
        }

        public void Close()
        {
            if (_backdropGo != null && _backdropGo.activeSelf)
            {
                _backdropGo.SetActive(false);
            }
        }

        private static void AddSection(Transform parent, string heading, Color accent, string body)
        {
            RectTransform card = UiFactory.CreateCard("Sec_" + heading, parent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(12, 12, 8, 8), 4f, false, accent);
            Text hdr = UiFactory.CreateLabel("Hdr", card, heading, 11, accent, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(hdr.gameObject, prefHeight: 16f);

            Text txt = UiFactory.CreateLabel("Body", card, body, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(txt.gameObject, minHeight: 18f);
        }
    }
}

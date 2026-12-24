using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Reusable runtime uGUI widget builders for crisp flat dark-slate management dashboards.
    /// Zero prefabs required; uses Unity 6 built-in LegacyRuntime.ttf font.
    /// </summary>
    public static class UiFactory
    {
        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.localScale = Vector3.one;
            return rt;
        }

        public static void Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static Image AddImage(GameObject go, Color color, bool raycastTarget = true)
        {
            var img = go.GetComponent<Image>();
            if (img == null)
            {
                img = go.AddComponent<Image>();
            }

            img.sprite = UiTheme.GetWhiteSprite();
            img.color = color;
            img.raycastTarget = raycastTarget;
            return img;
        }

        public static RectTransform CreatePanel(
            string name,
            Transform parent,
            Color bgColor,
            Color? borderColor = null,
            float borderThickness = 1f,
            bool raycastTarget = true)
        {
            if (!borderColor.HasValue)
            {
                RectTransform flat = CreateRect(name, parent);
                AddImage(flat.gameObject, bgColor, raycastTarget);
                return flat;
            }

            // Crisp 1px inset border without blurry Outline double-draw.
            RectTransform outer = CreateRect(name, parent);
            AddImage(outer.gameObject, borderColor.Value, raycastTarget);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, borderThickness, borderThickness, borderThickness, borderThickness);
            AddImage(inner.gameObject, bgColor, raycastTarget);
            return outer;
        }

        public static RectTransform GetPanelFill(RectTransform panel)
        {
            if (panel == null) return null;
            Transform child = panel.Find("Fill");
            return child != null ? child.GetComponent<RectTransform>() : panel;
        }

        public static RectTransform CreateCard(
            string name,
            Transform parent,
            Color? bgColor = null,
            Color? borderColor = null,
            RectOffset padding = null,
            float spacing = 4f,
            bool horizontal = false)
        {
            RectTransform outer = CreateRect(name, parent);
            AddImage(outer.gameObject, borderColor ?? UiTheme.BorderSubtle, true);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, 1f, 1f, 1f, 1f);
            AddImage(inner.gameObject, bgColor ?? UiTheme.BgCard, true);

            if (horizontal)
            {
                var hlg = inner.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = padding ?? new RectOffset(8, 8, 6, 6);
                hlg.spacing = spacing;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;
            }
            else
            {
                var vlg = inner.gameObject.AddComponent<VerticalLayoutGroup>();
                vlg.padding = padding ?? new RectOffset(8, 8, 6, 6);
                vlg.spacing = spacing;
                vlg.childAlignment = TextAnchor.UpperLeft;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;
            }

            var outerLayout = outer.gameObject.AddComponent<VerticalLayoutGroup>();
            outerLayout.padding = new RectOffset(1, 1, 1, 1);
            outerLayout.childControlWidth = true;
            outerLayout.childControlHeight = true;
            outerLayout.childForceExpandWidth = true;
            outerLayout.childForceExpandHeight = false;

            return inner;
        }

        public static RectTransform GetCardRoot(RectTransform cardFill)
        {
            if (cardFill == null) return null;
            return cardFill.parent != null && cardFill.name == "Fill"
                ? cardFill.parent.GetComponent<RectTransform>()
                : cardFill;
        }

        public static Text CreateLabel(
            string name,
            Transform parent,
            string text,
            int fontSize = UiTheme.FontBody,
            Color? color = null,
            TextAnchor alignment = TextAnchor.MiddleLeft,
            FontStyle fontStyle = FontStyle.Normal,
            bool wrap = false,
            bool raycastTarget = false)
        {
            RectTransform rt = CreateRect(name, parent);
            var label = rt.gameObject.AddComponent<Text>();
            label.font = UiTheme.GetFont();
            label.fontSize = fontSize;
            label.fontStyle = fontStyle;
            label.color = color ?? UiTheme.TextPrimary;
            label.alignment = alignment;
            label.text = text ?? string.Empty;
            label.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            label.verticalOverflow = wrap ? VerticalWrapMode.Overflow : VerticalWrapMode.Truncate;
            label.supportRichText = false;
            label.raycastTarget = raycastTarget;
            return label;
        }

        public static RectTransform CreateBadge(
            string name,
            Transform parent,
            string text,
            Color bgColor,
            Color textColor,
            int fontSize = UiTheme.FontCaption,
            float height = 20f)
        {
            RectTransform rt = CreateRect(name, parent);
            AddImage(rt.gameObject, bgColor, false);

            var hlg = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 1, 1);
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            Text lbl = CreateLabel("Text", rt, text, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold, false, false);
            lbl.gameObject.AddComponent<LayoutElement>().minHeight = height - 2f;

            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            return rt;
        }

        public static void SetBadgeText(RectTransform badge, string text, Color? bgColor = null, Color? textColor = null)
        {
            if (badge == null) return;
            if (bgColor.HasValue)
            {
                Image img = badge.GetComponent<Image>();
                if (img != null) img.color = bgColor.Value;
            }

            Text lbl = badge.GetComponentInChildren<Text>();
            if (lbl != null)
            {
                lbl.text = text ?? string.Empty;
                if (textColor.HasValue) lbl.color = textColor.Value;
            }
        }

        public static Button CreateButton(
            string name,
            Transform parent,
            string text,
            Color bgColor,
            Color textColor,
            UnityAction onClick,
            int fontSize = UiTheme.FontSmall,
            float minWidth = 0f,
            float height = 28f,
            Color? borderColor = null,
            FontStyle fontStyle = FontStyle.Bold)
        {
            RectTransform outer = CreateRect(name, parent);
            Image borderImg = AddImage(outer.gameObject, borderColor ?? UiTheme.BorderSubtle, true);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, 1f, 1f, 1f, 1f);
            Image bgImg = AddImage(inner.gameObject, bgColor, false);

            var button = outer.gameObject.AddComponent<Button>();
            button.targetGraphic = bgImg;
            button.transition = Selectable.Transition.ColorTint;
            ApplyButtonColorBlock(button, bgColor);

            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            Text label = CreateLabel("Label", inner, text, fontSize, textColor, TextAnchor.MiddleCenter, fontStyle, false, false);
            Stretch(label.rectTransform, 6f, 0f, 6f, 0f);

            var le = outer.gameObject.AddComponent<LayoutElement>();
            if (minWidth > 0f)
            {
                le.minWidth = minWidth;
                le.preferredWidth = minWidth;
            }

            if (height > 0f)
            {
                le.minHeight = height;
                le.preferredHeight = height;
            }

            // Ensure raycast hits the outer border image cleanly.
            borderImg.raycastTarget = true;
            return button;
        }

        public static void SetButtonStyle(Button button, Color bgColor, Color textColor, Color? borderColor = null, string text = null)
        {
            if (button == null) return;

            Image borderImg = button.GetComponent<Image>();
            if (borderImg != null && borderColor.HasValue)
            {
                borderImg.color = borderColor.Value;
            }

            Transform fill = button.transform.Find("Fill");
            if (fill != null)
            {
                Image fillImg = fill.GetComponent<Image>();
                if (fillImg != null)
                {
                    fillImg.color = bgColor;
                }
            }

            ApplyButtonColorBlock(button, bgColor);

            Text lbl = button.GetComponentInChildren<Text>();
            if (lbl != null)
            {
                lbl.color = textColor;
                if (text != null)
                {
                    lbl.text = text;
                }
            }
        }

        public static void ApplyButtonColorBlock(Button button, Color baseColor)
        {
            ColorBlock cb = button.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.16f, 1.16f, 1.16f, 1f);
            cb.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.65f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            button.colors = cb;
        }

        public static void SetButtonText(Button button, string text)
        {
            if (button == null) return;
            Text lbl = button.GetComponentInChildren<Text>();
            if (lbl != null)
            {
                lbl.text = text ?? string.Empty;
            }
        }

        public static RectTransform CreateRow(string name, Transform parent, float spacing = 6f, TextAnchor alignment = TextAnchor.MiddleLeft, RectOffset padding = null)
        {
            RectTransform rt = CreateRect(name, parent);
            var hlg = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.padding = padding ?? new RectOffset(0, 0, 0, 0);
            hlg.childAlignment = alignment;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            return rt;
        }

        public static RectTransform CreateColumn(string name, Transform parent, float spacing = 4f, RectOffset padding = null)
        {
            RectTransform rt = CreateRect(name, parent);
            var vlg = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = padding ?? new RectOffset(0, 0, 0, 0);
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return rt;
        }

        public static RectTransform CreateDivider(Transform parent, Color? color = null, float thickness = 1f, bool horizontal = true)
        {
            RectTransform rt = CreateRect("Divider", parent);
            AddImage(rt.gameObject, color ?? UiTheme.BorderSubtle, false);
            var le = rt.gameObject.AddComponent<LayoutElement>();
            if (horizontal)
            {
                le.minHeight = thickness;
                le.preferredHeight = thickness;
                le.flexibleWidth = 1f;
            }
            else
            {
                le.minWidth = thickness;
                le.preferredWidth = thickness;
                le.flexibleHeight = 1f;
            }

            return rt;
        }

        public static RectTransform CreateProgressBar(string name, Transform parent, float normalizedValue, Color fillColor, float height = 8f)
        {
            RectTransform bg = CreateRect(name, parent);
            AddImage(bg.gameObject, UiTheme.BgTrack, false);
            var le = bg.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            le.flexibleWidth = 1f;

            RectTransform fill = CreateRect("BarFill", bg);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(Mathf.Clamp01(normalizedValue), 1f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
            AddImage(fill.gameObject, fillColor, false);

            return bg;
        }

        public static void SetProgressBarValue(RectTransform bar, float normalizedValue, Color? fillColor = null)
        {
            if (bar == null) return;
            Transform fill = bar.Find("BarFill");
            if (fill == null) return;
            var rt = fill.GetComponent<RectTransform>();
            rt.anchorMax = new Vector2(Mathf.Clamp01(normalizedValue), 1f);
            if (fillColor.HasValue)
            {
                var img = fill.GetComponent<Image>();
                if (img != null) img.color = fillColor.Value;
            }
        }

        public static RectTransform CreateScrollView(
            string name,
            Transform parent,
            out RectTransform content,
            out ScrollRect scrollRect,
            float spacing = 4f,
            RectOffset padding = null,
            bool showScrollbar = true)
        {
            RectTransform root = CreateRect(name, parent);
            AddImage(root.gameObject, new Color(0f, 0f, 0f, 0.01f), true);

            scrollRect = root.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 28f;

            float rightInset = showScrollbar ? 10f : 0f;

            RectTransform viewport = CreateRect("Viewport", root);
            Stretch(viewport, 0f, 0f, rightInset, 0f);
            viewport.gameObject.AddComponent<RectMask2D>();
            AddImage(viewport.gameObject, new Color(0f, 0f, 0f, 0.0f), true);

            content = CreateRect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = padding ?? new RectOffset(2, 4, 2, 6);
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewport;
            scrollRect.content = content;

            if (showScrollbar)
            {
                RectTransform sbRt = CreateRect("ScrollbarV", root);
                sbRt.anchorMin = new Vector2(1f, 0f);
                sbRt.anchorMax = new Vector2(1f, 1f);
                sbRt.pivot = new Vector2(1f, 0.5f);
                sbRt.sizeDelta = new Vector2(6f, 0f);
                sbRt.anchoredPosition = new Vector2(-1f, 0f);
                AddImage(sbRt.gameObject, UiTheme.BgInput, true);

                var sb = sbRt.gameObject.AddComponent<Scrollbar>();
                sb.direction = Scrollbar.Direction.BottomToTop;

                RectTransform slidingArea = CreateRect("SlidingArea", sbRt);
                Stretch(slidingArea, 0f, 2f, 0f, 2f);

                RectTransform handle = CreateRect("Handle", slidingArea);
                Stretch(handle);
                Image handleImg = AddImage(handle.gameObject, UiTheme.BorderStrong, true);

                sb.handleRect = handle;
                sb.targetGraphic = handleImg;

                scrollRect.verticalScrollbar = sb;
                scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
                scrollRect.verticalScrollbarSpacing = 2f;
            }

            return root;
        }

        public static Slider CreateSlider(
            string name,
            Transform parent,
            float min,
            float max,
            float initialValue,
            UnityAction<float> onValueChanged,
            bool wholeNumbers = false,
            float height = 22f)
        {
            RectTransform root = CreateRect(name, parent);
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            le.flexibleWidth = 1f;

            var slider = root.gameObject.AddComponent<Slider>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.wholeNumbers = wholeNumbers;
            slider.minValue = min;
            slider.maxValue = Mathf.Max(min + 0.01f, max);

            RectTransform bg = CreateRect("Background", root);
            bg.anchorMin = new Vector2(0f, 0.35f);
            bg.anchorMax = new Vector2(1f, 0.65f);
            bg.offsetMin = Vector2.zero;
            bg.offsetMax = Vector2.zero;
            AddImage(bg.gameObject, UiTheme.BgTrack, false);

            RectTransform fillArea = CreateRect("FillArea", root);
            fillArea.anchorMin = new Vector2(0f, 0.35f);
            fillArea.anchorMax = new Vector2(1f, 0.65f);
            fillArea.offsetMin = Vector2.zero;
            fillArea.offsetMax = Vector2.zero;

            RectTransform fill = CreateRect("Fill", fillArea);
            Stretch(fill);
            AddImage(fill.gameObject, UiTheme.AccentPrimary, false);

            RectTransform handleArea = CreateRect("HandleSlideArea", root);
            Stretch(handleArea, 6f, 0f, 6f, 0f);

            RectTransform handle = CreateRect("Handle", handleArea);
            handle.sizeDelta = new Vector2(14f, 18f);
            Image handleImg = AddImage(handle.gameObject, UiTheme.TextPrimary, true);

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handleImg;
            slider.SetValueWithoutNotify(Mathf.Clamp(initialValue, slider.minValue, slider.maxValue));

            if (onValueChanged != null)
            {
                slider.onValueChanged.AddListener(onValueChanged);
            }

            return slider;
        }

        public static InputField CreateInputField(
            string name,
            Transform parent,
            string placeholderText,
            string initialValue = "",
            InputField.ContentType contentType = InputField.ContentType.Standard,
            float height = 30f,
            int fontSize = UiTheme.FontSmall)
        {
            RectTransform outer = CreateRect(name, parent);
            AddImage(outer.gameObject, UiTheme.BorderSubtle, true);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, 1f, 1f, 1f, 1f);
            AddImage(inner.gameObject, UiTheme.BgInput, true);

            var field = inner.gameObject.AddComponent<InputField>();
            field.contentType = contentType;
            field.caretColor = UiTheme.BorderAccent;
            field.customCaretColor = true;
            field.selectionColor = new Color(0.05f, 0.65f, 0.91f, 0.35f);

            Text text = CreateLabel("Text", inner, initialValue, fontSize, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Normal, false, false);
            Stretch(text.rectTransform, 8f, 2f, 8f, 2f);

            Text placeholder = CreateLabel("Placeholder", inner, placeholderText, fontSize, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Italic, false, false);
            Stretch(placeholder.rectTransform, 8f, 2f, 8f, 2f);

            field.textComponent = text;
            field.placeholder = placeholder;
            field.text = initialValue ?? string.Empty;

            var le = outer.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;

            return field;
        }

        public static RectTransform CreateModalBackdrop(string name, Transform parent)
        {
            RectTransform backdrop = CreateRect(name, parent);
            Stretch(backdrop);
            AddImage(backdrop.gameObject, UiTheme.BgModalBackdrop, true);
            return backdrop;
        }

        public static void SetLayout(
            GameObject go,
            float minWidth = -1f,
            float minHeight = -1f,
            float prefWidth = -1f,
            float prefHeight = -1f,
            float flexWidth = -1f,
            float flexHeight = -1f)
        {
            var le = go.GetComponent<LayoutElement>();
            if (le == null)
            {
                le = go.AddComponent<LayoutElement>();
            }

            if (minWidth >= 0f) le.minWidth = minWidth;
            if (minHeight >= 0f) le.minHeight = minHeight;
            if (prefWidth >= 0f) le.preferredWidth = prefWidth;
            if (prefHeight >= 0f) le.preferredHeight = prefHeight;
            if (flexWidth >= 0f) le.flexibleWidth = flexWidth;
            if (flexHeight >= 0f) le.flexibleHeight = flexHeight;
        }

        public static void ClearChildren(Transform parent)
        {
            if (parent == null) return;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
            }
        }
    }
}

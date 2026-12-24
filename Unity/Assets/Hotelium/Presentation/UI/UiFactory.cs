using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Reusable runtime uGUI widget builders featuring obsidian-glass 9-slice rounded cards,
    /// subtle top inner highlight lines, drop shadows, crisp borders, and Inter typography.
    /// Zero prefabs required; loads Inter-Regular/Inter-Bold from Resources/Fonts with fallback.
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
            img.type = Image.Type.Simple;
            img.color = color;
            img.raycastTarget = raycastTarget;
            return img;
        }

        public static Image AddSlicedImage(GameObject go, Sprite sprite, Color color, bool raycastTarget = true)
        {
            var img = go.GetComponent<Image>();
            if (img == null)
            {
                img = go.AddComponent<Image>();
            }

            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
            img.color = color;
            img.raycastTarget = raycastTarget;
            return img;
        }

        public static Image AddIconImage(GameObject go, Sprite icon, Color color, bool raycastTarget = false)
        {
            var img = go.GetComponent<Image>();
            if (img == null)
            {
                img = go.AddComponent<Image>();
            }

            img.sprite = icon;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.color = color;
            img.raycastTarget = raycastTarget;
            return img;
        }

        public static RectTransform AddDropShadow(RectTransform target, int radiusPx = 10, int blurPx = 10, float alpha = 0.72f)
        {
            if (target == null) return null;
            RectTransform shadow = CreateRect("DropShadow", target);
            shadow.SetAsFirstSibling();
            Stretch(shadow, -blurPx, -(blurPx + 3f), -blurPx, -(blurPx - 1f));
            AddSlicedImage(shadow.gameObject, UiSprites.DropShadow(radiusPx, blurPx), new Color(1f, 1f, 1f, alpha), false);

            var le = shadow.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            return shadow;
        }

        public static RectTransform AddInnerHighlight(RectTransform fill, float horizontalInset = 8f, float alpha = 0.07f)
        {
            if (fill == null) return null;
            RectTransform line = CreateRect("InnerHighlight", fill);
            line.anchorMin = new Vector2(0f, 1f);
            line.anchorMax = new Vector2(1f, 1f);
            line.pivot = new Vector2(0.5f, 1f);
            line.offsetMin = new Vector2(horizontalInset, -2f);
            line.offsetMax = new Vector2(-horizontalInset, -1f);

            var img = line.gameObject.AddComponent<Image>();
            img.sprite = UiTheme.GetWhiteSprite();
            img.type = Image.Type.Simple;
            img.color = new Color(1f, 1f, 1f, alpha);
            img.raycastTarget = false;

            var le = line.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            return line;
        }

        public static RectTransform AddHeaderSheen(RectTransform fill, float heightPx = 22f, float alpha = 0.045f)
        {
            if (fill == null) return null;
            RectTransform sheen = CreateRect("HeaderSheen", fill);
            sheen.SetAsFirstSibling();
            sheen.anchorMin = new Vector2(0f, 1f);
            sheen.anchorMax = new Vector2(1f, 1f);
            sheen.pivot = new Vector2(0.5f, 1f);
            sheen.offsetMin = new Vector2(2f, -heightPx);
            sheen.offsetMax = new Vector2(-2f, -1f);

            var img = sheen.gameObject.AddComponent<Image>();
            img.sprite = UiSprites.VerticalSheen;
            img.type = Image.Type.Simple;
            img.color = new Color(1f, 1f, 1f, alpha);
            img.raycastTarget = false;

            var le = sheen.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            return sheen;
        }

        public static RectTransform AddAccentStripe(RectTransform container, Color color, bool leftSide = true, float thickness = 3f, float inset = 4f)
        {
            if (container == null) return null;
            RectTransform stripe = CreateRect("AccentStripe", container);
            if (leftSide)
            {
                stripe.anchorMin = new Vector2(0f, 0f);
                stripe.anchorMax = new Vector2(0f, 1f);
                stripe.pivot = new Vector2(0f, 0.5f);
                stripe.offsetMin = new Vector2(2f, inset);
                stripe.offsetMax = new Vector2(2f + thickness, -inset);
            }
            else
            {
                stripe.anchorMin = new Vector2(0f, 1f);
                stripe.anchorMax = new Vector2(1f, 1f);
                stripe.pivot = new Vector2(0.5f, 1f);
                stripe.offsetMin = new Vector2(inset, -(2f + thickness));
                stripe.offsetMax = new Vector2(-inset, -2f);
            }

            AddSlicedImage(stripe.gameObject, UiSprites.AccentStripe(2), color, false);
            var le = stripe.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            return stripe;
        }

        public static Shadow AddTextShadow(Text label, float alpha = 0.45f)
        {
            if (label == null) return null;
            var sh = label.GetComponent<Shadow>();
            if (sh == null)
            {
                sh = label.gameObject.AddComponent<Shadow>();
            }

            sh.effectColor = new Color(0f, 0f, 0f, alpha);
            sh.effectDistance = new Vector2(0f, -1f);
            sh.useGraphicAlpha = true;
            return sh;
        }

        public static RectTransform CreatePanel(
            string name,
            Transform parent,
            Color bgColor,
            Color? borderColor = null,
            float borderThickness = 1f,
            bool raycastTarget = true)
        {
            return CreatePanel(name, parent, bgColor, borderColor, borderThickness, raycastTarget, cornerRadius: 8, dropShadow: false);
        }

        public static RectTransform CreatePanel(
            string name,
            Transform parent,
            Color bgColor,
            Color? borderColor,
            float borderThickness,
            bool raycastTarget,
            int cornerRadius,
            bool dropShadow)
        {
            if (!borderColor.HasValue)
            {
                RectTransform flat = CreateRect(name, parent);
                AddSlicedImage(flat.gameObject, UiSprites.RoundedCard(Mathf.Min(cornerRadius, 6)), bgColor, raycastTarget);
                if (dropShadow)
                {
                    AddDropShadow(flat, Mathf.Min(cornerRadius, 6), 10, 0.55f);
                }

                return flat;
            }

            int r = Mathf.Clamp(cornerRadius, 4, 18);
            int outlinePx = Mathf.Clamp(Mathf.RoundToInt(borderThickness) + 1, 2, 4);

            // Outer holds RoundedOutline so EventBannerView and existing callers reading GetComponent<Image>()
            // tint the crisp anti-aliased border directly while Fill holds RoundedCard.
            RectTransform outer = CreateRect(name, parent);
            AddSlicedImage(outer.gameObject, UiSprites.RoundedOutline(r, outlinePx), borderColor.Value, raycastTarget);

            if (dropShadow)
            {
                AddDropShadow(outer, r, 10, 0.72f);
            }

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, borderThickness, borderThickness, borderThickness, borderThickness);
            AddSlicedImage(inner.gameObject, UiSprites.RoundedCard(Mathf.Max(2, r - 1)), bgColor, raycastTarget);

            if (dropShadow || r >= 8)
            {
                AddHeaderSheen(inner, 22f, dropShadow ? 0.045f : 0.025f);
                AddInnerHighlight(inner, Mathf.Max(6f, r * 0.7f), UiTheme.InnerHighlight.a);
            }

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
            return CreateCard(name, parent, bgColor, borderColor, padding, spacing, horizontal, accentStripeColor: null);
        }

        public static RectTransform CreateCard(
            string name,
            Transform parent,
            Color? bgColor,
            Color? borderColor,
            RectOffset padding,
            float spacing,
            bool horizontal,
            Color? accentStripeColor)
        {
            const int radius = 8;
            RectTransform outer = CreateRect(name, parent);
            AddSlicedImage(outer.gameObject, UiSprites.RoundedOutline(radius, 2), borderColor ?? UiTheme.BorderCard, true);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, 1f, 1f, 1f, 1f);
            AddSlicedImage(inner.gameObject, UiSprites.RoundedCard(radius - 1), bgColor ?? UiTheme.BgCard, true);

            AddHeaderSheen(inner, 14f, 0.025f);
            AddInnerHighlight(inner, 7f, 0.055f);
            if (accentStripeColor.HasValue)
            {
                AddAccentStripe(inner, accentStripeColor.Value, leftSide: true, thickness: 3f, inset: 5f);
            }

            RectOffset pad = padding ?? new RectOffset(12, 12, 10, 10);
            if (accentStripeColor.HasValue && pad.left < 11)
            {
                pad = new RectOffset(11, pad.right, pad.top, pad.bottom);
            }

            if (horizontal)
            {
                var hlg = inner.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = pad;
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
                vlg.padding = pad;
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
            UiTheme.ApplyFont(label, fontStyle);
            label.fontSize = fontSize;
            label.color = color ?? UiTheme.TextPrimary;
            label.alignment = alignment;
            label.text = text ?? string.Empty;
            label.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            label.verticalOverflow = wrap ? VerticalWrapMode.Overflow : VerticalWrapMode.Truncate;
            label.supportRichText = false;
            label.raycastTarget = raycastTarget;

            if (fontStyle == FontStyle.Bold && fontSize >= 15)
            {
                AddTextShadow(label, 0.35f);
            }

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
            return CreateBadge(name, parent, text, bgColor, textColor, fontSize, height, icon: null);
        }

        public static RectTransform CreateBadge(
            string name,
            Transform parent,
            string text,
            Color bgColor,
            Color textColor,
            int fontSize,
            float height,
            Sprite icon)
        {
            int pillR = Mathf.Clamp(Mathf.RoundToInt(height * 0.5f), 5, 14);
            RectTransform rt = CreateRect(name, parent);
            AddSlicedImage(rt.gameObject, UiSprites.Pill(pillR), bgColor, false);

            var hlg = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(icon != null ? 5 : 7, 7, 1, 1);
            hlg.spacing = 4f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            if (icon != null)
            {
                float iconSize = Mathf.Max(9f, height - 7f);
                RectTransform iconRt = CreateRect("Icon", rt);
                AddIconImage(iconRt.gameObject, icon, textColor, false);
                SetLayout(iconRt.gameObject, minWidth: iconSize, minHeight: iconSize, prefWidth: iconSize, prefHeight: iconSize);
            }

            Text lbl = CreateLabel("Text", rt, text, fontSize, textColor, TextAnchor.MiddleCenter, FontStyle.Bold, false, false);
            lbl.gameObject.AddComponent<LayoutElement>().minHeight = Mathf.Max(8f, height - 2f);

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

            if (textColor.HasValue)
            {
                Transform iconTf = badge.Find("Icon");
                if (iconTf != null)
                {
                    Image iconImg = iconTf.GetComponent<Image>();
                    if (iconImg != null) iconImg.color = textColor.Value;
                }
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
            return CreateButton(name, parent, text, null, bgColor, textColor, onClick, fontSize, minWidth, height, borderColor, fontStyle, 14f);
        }

        public static Button CreateButton(
            string name,
            Transform parent,
            string text,
            Sprite icon,
            Color bgColor,
            Color textColor,
            UnityAction onClick,
            int fontSize = UiTheme.FontSmall,
            float minWidth = 0f,
            float height = 28f,
            Color? borderColor = null,
            FontStyle fontStyle = FontStyle.Bold,
            float iconSize = 14f)
        {
            const int radius = 7;
            RectTransform outer = CreateRect(name, parent);
            Image borderImg = AddSlicedImage(outer.gameObject, UiSprites.RoundedOutline(radius, 2), borderColor ?? UiTheme.BorderSubtle, true);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, 1f, 1f, 1f, 1f);
            Image bgImg = AddSlicedImage(inner.gameObject, UiSprites.RoundedButton(radius - 1), bgColor, false);

            var button = outer.gameObject.AddComponent<Button>();
            button.targetGraphic = bgImg;
            button.transition = Selectable.Transition.ColorTint;
            ApplyButtonColorBlock(button, bgColor);

            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            bool hasText = !string.IsNullOrEmpty(text);
            bool stackedIcon = icon != null && hasText && height >= 42f && text.IndexOf('\n') >= 0;

            if (icon != null && !hasText)
            {
                RectTransform iconRt = CreateRect("Icon", inner);
                iconRt.anchorMin = new Vector2(0.5f, 0.5f);
                iconRt.anchorMax = new Vector2(0.5f, 0.5f);
                iconRt.pivot = new Vector2(0.5f, 0.5f);
                iconRt.sizeDelta = new Vector2(iconSize, iconSize);
                iconRt.anchoredPosition = Vector2.zero;
                AddIconImage(iconRt.gameObject, icon, textColor, false);
            }
            else if (stackedIcon)
            {
                RectTransform iconRt = CreateRect("Icon", inner);
                iconRt.anchorMin = new Vector2(0.5f, 1f);
                iconRt.anchorMax = new Vector2(0.5f, 1f);
                iconRt.pivot = new Vector2(0.5f, 1f);
                iconRt.sizeDelta = new Vector2(iconSize, iconSize);
                iconRt.anchoredPosition = new Vector2(0f, -5f);
                AddIconImage(iconRt.gameObject, icon, textColor, false);

                Text label = CreateLabel("Label", inner, text, fontSize, textColor, TextAnchor.MiddleCenter, fontStyle, false, false);
                Stretch(label.rectTransform, 4f, 3f, 4f, iconSize + 5f);
                if (fontSize >= 14) AddTextShadow(label, 0.30f);
            }
            else if (icon != null)
            {
                RectTransform contentRow = CreateRow("Content", inner, 5f, TextAnchor.MiddleCenter, new RectOffset(6, 6, 0, 0));
                Stretch(contentRow);

                RectTransform iconRt = CreateRect("Icon", contentRow);
                AddIconImage(iconRt.gameObject, icon, textColor, false);
                SetLayout(iconRt.gameObject, minWidth: iconSize, minHeight: iconSize, prefWidth: iconSize, prefHeight: iconSize);

                Text label = CreateLabel("Label", contentRow, text, fontSize, textColor, TextAnchor.MiddleCenter, fontStyle, false, false);
                SetLayout(label.gameObject, prefHeight: Mathf.Max(12f, height - 2f));
                if (fontSize >= 14) AddTextShadow(label, 0.30f);
            }
            else
            {
                Text label = CreateLabel("Label", inner, text, fontSize, textColor, TextAnchor.MiddleCenter, fontStyle, false, false);
                Stretch(label.rectTransform, 6f, 0f, 6f, 0f);
                if (fontSize >= 14) AddTextShadow(label, 0.30f);
            }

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

            borderImg.raycastTarget = true;
            outer.gameObject.AddComponent<UiButtonJuice>();
            return button;
        }

        public static void SetButtonIcon(Button button, Sprite icon, Color? iconColor = null)
        {
            if (button == null) return;
            Transform iconTf = button.transform.Find("Fill/Icon") ?? button.transform.Find("Fill/Content/Icon");
            if (iconTf == null) return;
            Image img = iconTf.GetComponent<Image>();
            if (img == null) return;
            if (icon != null) img.sprite = icon;
            if (iconColor.HasValue) img.color = iconColor.Value;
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

            SetButtonIcon(button, null, textColor);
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
            int pillR = Mathf.Clamp(Mathf.RoundToInt(height * 0.5f), 2, 10);
            Sprite pillSprite = UiSprites.Pill(pillR);

            RectTransform bg = CreateRect(name, parent);
            AddSlicedImage(bg.gameObject, pillSprite, UiTheme.BgTrack, false);
            var le = bg.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            le.flexibleWidth = 1f;

            RectTransform fill = CreateRect("BarFill", bg);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(Mathf.Clamp01(normalizedValue), 1f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
            AddSlicedImage(fill.gameObject, pillSprite, fillColor, false);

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
                AddSlicedImage(sbRt.gameObject, UiSprites.Pill(3), UiTheme.BgInput, true);

                var sb = sbRt.gameObject.AddComponent<Scrollbar>();
                sb.direction = Scrollbar.Direction.BottomToTop;

                RectTransform slidingArea = CreateRect("SlidingArea", sbRt);
                Stretch(slidingArea, 0f, 2f, 0f, 2f);

                RectTransform handle = CreateRect("Handle", slidingArea);
                Stretch(handle);
                Image handleImg = AddSlicedImage(handle.gameObject, UiSprites.Pill(3), UiTheme.BorderStrong, true);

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
            bg.anchorMin = new Vector2(0f, 0.34f);
            bg.anchorMax = new Vector2(1f, 0.66f);
            bg.offsetMin = Vector2.zero;
            bg.offsetMax = Vector2.zero;
            AddSlicedImage(bg.gameObject, UiSprites.Pill(4), UiTheme.BgTrack, false);

            RectTransform fillArea = CreateRect("FillArea", root);
            fillArea.anchorMin = new Vector2(0f, 0.34f);
            fillArea.anchorMax = new Vector2(1f, 0.66f);
            fillArea.offsetMin = Vector2.zero;
            fillArea.offsetMax = Vector2.zero;

            RectTransform fill = CreateRect("Fill", fillArea);
            Stretch(fill);
            AddSlicedImage(fill.gameObject, UiSprites.Pill(4), UiTheme.AccentPrimary, false);

            RectTransform handleArea = CreateRect("HandleSlideArea", root);
            Stretch(handleArea, 8f, 0f, 8f, 0f);

            RectTransform handle = CreateRect("Handle", handleArea);
            handle.sizeDelta = new Vector2(16f, 16f);
            Image handleImg = AddIconImage(handle.gameObject, UiSprites.Circle, UiTheme.TextPrimary, true);

            RectTransform handleDot = CreateRect("Rim", handle);
            Stretch(handleDot, -1f, -1f, -1f, -1f);
            AddIconImage(handleDot.gameObject, UiSprites.CircleOutline, UiTheme.BorderAccent, false);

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
            const int radius = 6;
            RectTransform outer = CreateRect(name, parent);
            AddSlicedImage(outer.gameObject, UiSprites.RoundedOutline(radius, 2), UiTheme.BorderSubtle, true);

            RectTransform inner = CreateRect("Fill", outer);
            Stretch(inner, 1f, 1f, 1f, 1f);
            AddSlicedImage(inner.gameObject, UiSprites.RoundedCard(radius - 1), UiTheme.BgInput, true);

            var field = inner.gameObject.AddComponent<InputField>();
            field.contentType = contentType;
            field.caretColor = UiTheme.BorderAccent;
            field.customCaretColor = true;
            field.selectionColor = new Color(0.18f, 0.55f, 0.91f, 0.35f);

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

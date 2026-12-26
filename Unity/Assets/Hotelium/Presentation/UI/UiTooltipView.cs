using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Floating brass-bordered hover tooltip modeled on Mad Games Tycoon 2's GUI_Tooltip.
    /// Non-raycasting, clamped inside the canvas rect, and driven by unscaled time so it works while paused.
    /// </summary>
    public sealed class UiTooltipView : MonoBehaviour
    {
        private const float ShowDelaySeconds = 0.22f;
        private const float MaxWidth = 260f;
        private const float CursorOffsetX = 18f;
        private const float CursorOffsetY = 18f;
        private const float ScreenPad = 12f;

        public static UiTooltipView Instance { get; private set; }

        private RectTransform _canvasRoot;
        private RectTransform _panelRt;
        private Text _titleLabel;
        private GameObject _hotkeyChipGo;
        private Text _hotkeyLabel;
        private Text _bodyLabel;

        private bool _pending;
        private bool _visible;
        private float _delayTimer;
        private string _pendingTitle;
        private string _pendingBody;
        private string _pendingHotkey;

        public void Initialize(RectTransform canvasRoot)
        {
            _canvasRoot = canvasRoot;
            Instance = this;

            _panelRt = UiFactory.CreatePanel(
                "UiTooltipPanel",
                canvasRoot,
                UiTheme.BgPanelSolid,
                UiTheme.BorderStrong,
                1f,
                false,
                10,
                true);
            _panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            _panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            _panelRt.pivot = new Vector2(0f, 0f);
            _panelRt.sizeDelta = new Vector2(MaxWidth, 56f);

            var outerCsf = _panelRt.gameObject.AddComponent<ContentSizeFitter>();
            outerCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            outerCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var outerHlg = _panelRt.gameObject.AddComponent<HorizontalLayoutGroup>();
            outerHlg.padding = new RectOffset(1, 1, 1, 1);
            outerHlg.childControlWidth = true;
            outerHlg.childControlHeight = true;
            outerHlg.childForceExpandWidth = false;
            outerHlg.childForceExpandHeight = false;

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            var col = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            col.padding = new RectOffset(10, 10, 7, 8);
            col.spacing = 3f;
            col.childAlignment = TextAnchor.UpperLeft;
            col.childControlWidth = true;
            col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;

            var fillLe = fill.gameObject.AddComponent<LayoutElement>();
            fillLe.minWidth = 140f;
            fillLe.preferredWidth = MaxWidth;

            RectTransform hdr = UiFactory.CreateRow("Header", fill, 6f, TextAnchor.MiddleLeft);
            _titleLabel = UiFactory.CreateLabel("Title", hdr, string.Empty, 11, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _titleLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, minHeight: 16f, prefHeight: 16f);

            RectTransform keyChip = UiFactory.CreatePanel("HotkeyChip", hdr, UiTheme.BgCard, UiTheme.BorderSubtle, 1f, false, 4, false);
            _hotkeyChipGo = keyChip.gameObject;
            var keyLe = keyChip.gameObject.AddComponent<LayoutElement>();
            keyLe.minHeight = 16f;
            keyLe.preferredHeight = 16f;
            var keyCsf = keyChip.gameObject.AddComponent<ContentSizeFitter>();
            keyCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            keyCsf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            RectTransform keyFill = UiFactory.GetPanelFill(keyChip);
            var keyHlg = keyFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            keyHlg.padding = new RectOffset(5, 5, 1, 1);
            keyHlg.childControlWidth = true;
            keyHlg.childControlHeight = true;
            keyHlg.childForceExpandWidth = false;
            keyHlg.childForceExpandHeight = true;

            _hotkeyLabel = UiFactory.CreateLabel("Key", keyFill, string.Empty, 9, UiTheme.TextSecondary, TextAnchor.MiddleCenter, FontStyle.Bold);
            _hotkeyLabel.verticalOverflow = VerticalWrapMode.Overflow;

            _bodyLabel = UiFactory.CreateLabel("Body", fill, string.Empty, 10, UiTheme.TextSecondary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            _bodyLabel.verticalOverflow = VerticalWrapMode.Overflow;

            DisableRaycasts(_panelRt.gameObject);
            _panelRt.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void RequestShow(string title, string body, string hotkey = null)
        {
            if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(body))
            {
                Hide();
                return;
            }

            _pendingTitle = title ?? string.Empty;
            _pendingBody = body ?? string.Empty;
            _pendingHotkey = hotkey;
            _pending = true;
            _delayTimer = ShowDelaySeconds;
            if (_visible)
            {
                ApplyContent();
                UpdatePosition();
            }
        }

        public void Hide()
        {
            _pending = false;
            _visible = false;
            _delayTimer = 0f;
            if (_panelRt != null)
            {
                _panelRt.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (_panelRt == null || _canvasRoot == null)
            {
                return;
            }

            if (_pending && !_visible)
            {
                _delayTimer -= Time.unscaledDeltaTime;
                if (_delayTimer <= 0f)
                {
                    _visible = true;
                    _pending = false;
                    ApplyContent();
                    _panelRt.gameObject.SetActive(true);
                    _panelRt.SetAsLastSibling();
                    UpdatePosition();
                }
            }
            else if (_visible)
            {
                UpdatePosition();
            }
        }

        private void ApplyContent()
        {
            if (_titleLabel != null)
            {
                _titleLabel.text = _pendingTitle;
            }

            bool hasKey = !string.IsNullOrEmpty(_pendingHotkey);
            if (_hotkeyChipGo != null)
            {
                _hotkeyChipGo.SetActive(hasKey);
            }

            if (hasKey && _hotkeyLabel != null)
            {
                _hotkeyLabel.text = _pendingHotkey;
            }

            if (_bodyLabel != null)
            {
                _bodyLabel.gameObject.SetActive(!string.IsNullOrEmpty(_pendingBody));
                _bodyLabel.text = _pendingBody;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRt);
        }

        private void UpdatePosition()
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRoot, Input.mousePosition, null, out Vector2 localPos))
            {
                return;
            }

            Rect canvasRect = _canvasRoot.rect;
            Vector2 size = _panelRt.rect.size;
            float x = localPos.x + CursorOffsetX;
            float y = localPos.y + CursorOffsetY;

            if (x + size.x > canvasRect.xMax - ScreenPad)
            {
                x = localPos.x - size.x - 10f;
            }

            if (y + size.y > canvasRect.yMax - ScreenPad)
            {
                y = localPos.y - size.y - 10f;
            }

            x = Mathf.Clamp(x, canvasRect.xMin + ScreenPad, Mathf.Max(canvasRect.xMin + ScreenPad, canvasRect.xMax - size.x - ScreenPad));
            y = Mathf.Clamp(y, canvasRect.yMin + ScreenPad, Mathf.Max(canvasRect.yMin + ScreenPad, canvasRect.yMax - size.y - ScreenPad));
            _panelRt.anchoredPosition = new Vector2(x, y);
        }

        private static void DisableRaycasts(GameObject root)
        {
            Graphic[] graphics = root.GetComponentsInChildren<Graphic>(true);
            for (int i = 0; i < graphics.Length; i++)
            {
                graphics[i].raycastTarget = false;
            }
        }
    }

    public sealed class UiTooltipTrigger : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler
    {
        private string _title;
        private string _body;
        private string _hotkey;

        public static UiTooltipTrigger Attach(GameObject target, string title, string body, string hotkey = null)
        {
            if (target == null)
            {
                return null;
            }

            UiTooltipTrigger trigger = target.GetComponent<UiTooltipTrigger>();
            if (trigger == null)
            {
                trigger = target.AddComponent<UiTooltipTrigger>();
            }

            trigger._title = title;
            trigger._body = body;
            trigger._hotkey = hotkey;
            return trigger;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (UiTooltipView.Instance != null)
            {
                UiTooltipView.Instance.RequestShow(_title, _body, _hotkey);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (UiTooltipView.Instance != null)
            {
                UiTooltipView.Instance.Hide();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (UiTooltipView.Instance != null)
            {
                UiTooltipView.Instance.Hide();
            }
        }

        private void OnDisable()
        {
            if (UiTooltipView.Instance != null)
            {
                UiTooltipView.Instance.Hide();
            }
        }
    }
}

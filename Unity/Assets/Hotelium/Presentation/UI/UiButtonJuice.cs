using Hotelium.Presentation.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Adds snappy tactile scale juice and subtle hover/click SFX to runtime UI buttons.
    /// Automatically attached by <see cref="UiFactory.CreateButton"/>.
    /// </summary>
    public sealed class UiButtonJuice : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler
    {
        private const float HoverScale = 1.018f;
        private const float PressScale = 0.985f;
        private const float PressDepressY = -1.5f;
        private const float LerpSpeed = 28f;

        private Button _button;
        private RectTransform _fillRt;
        private Vector2 _fillBasePos;
        private Vector3 _baseScale = Vector3.one;
        private float _targetScale = 1f;
        private float _currentScale = 1f;
        private float _targetPressOffset;
        private float _currentPressOffset;
        private bool _isHovered;
        private bool _isPressed;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _fillRt = transform.Find("Fill") as RectTransform;
            if (_fillRt != null)
            {
                _fillBasePos = _fillRt.anchoredPosition;
            }

            _baseScale = transform.localScale;
            if (_baseScale == Vector3.zero)
            {
                _baseScale = Vector3.one;
            }
        }

        private void OnDisable()
        {
            _isHovered = false;
            _isPressed = false;
            _targetScale = 1f;
            _currentScale = 1f;
            _targetPressOffset = 0f;
            _currentPressOffset = 0f;
            transform.localScale = _baseScale;
            if (_fillRt != null)
            {
                _fillRt.anchoredPosition = _fillBasePos;
            }
        }

        private void Update()
        {
            bool scaleSettled = Mathf.Abs(_currentScale - _targetScale) < 0.001f;
            bool pressSettled = Mathf.Abs(_currentPressOffset - _targetPressOffset) < 0.01f;
            if (scaleSettled && pressSettled)
            {
                if (!Mathf.Approximately(_currentScale, _targetScale))
                {
                    _currentScale = _targetScale;
                    transform.localScale = _baseScale * _currentScale;
                }

                if (_fillRt != null && !Mathf.Approximately(_currentPressOffset, _targetPressOffset))
                {
                    _currentPressOffset = _targetPressOffset;
                    _fillRt.anchoredPosition = new Vector2(_fillBasePos.x, _fillBasePos.y + _currentPressOffset);
                }

                return;
            }

            float t = 1f - Mathf.Exp(-LerpSpeed * Time.unscaledDeltaTime);
            _currentScale = Mathf.Lerp(_currentScale, _targetScale, t);
            transform.localScale = _baseScale * _currentScale;

            if (_fillRt != null)
            {
                _currentPressOffset = Mathf.Lerp(_currentPressOffset, _targetPressOffset, t);
                _fillRt.anchoredPosition = new Vector2(_fillBasePos.x, _fillBasePos.y + _currentPressOffset);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            if (!IsInteractable()) return;
            _targetScale = _isPressed ? PressScale : HoverScale;
            HoteliumAudioManager audio = HoteliumAudioManager.Instance;
            if (audio != null)
            {
                audio.PlayUiHover();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _isPressed = false;
            _targetScale = 1f;
            _targetPressOffset = 0f;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (!IsInteractable()) return;
            _isPressed = true;
            _targetScale = PressScale;
            _targetPressOffset = PressDepressY;
            HoteliumAudioManager audio = HoteliumAudioManager.Instance;
            if (audio != null)
            {
                audio.PlayUiClick();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            _isPressed = false;
            _targetScale = (_isHovered && IsInteractable()) ? HoverScale : 1f;
            _targetPressOffset = 0f;
        }

        private bool IsInteractable()
        {
            return _button == null || _button.IsInteractable();
        }
    }
}

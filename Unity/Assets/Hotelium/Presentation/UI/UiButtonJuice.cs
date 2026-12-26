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
        private const float LerpSpeed = 28f;

        private Button _button;
        private Vector3 _baseScale = Vector3.one;
        private float _targetScale = 1f;
        private float _currentScale = 1f;
        private bool _isHovered;
        private bool _isPressed;

        private void Awake()
        {
            _button = GetComponent<Button>();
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
            transform.localScale = _baseScale;
        }

        private void Update()
        {
            if (Mathf.Abs(_currentScale - _targetScale) < 0.001f)
            {
                if (!Mathf.Approximately(_currentScale, _targetScale))
                {
                    _currentScale = _targetScale;
                    transform.localScale = _baseScale * _currentScale;
                }

                return;
            }

            float t = 1f - Mathf.Exp(-LerpSpeed * Time.unscaledDeltaTime);
            _currentScale = Mathf.Lerp(_currentScale, _targetScale, t);
            transform.localScale = _baseScale * _currentScale;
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
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (!IsInteractable()) return;
            _isPressed = true;
            _targetScale = PressScale;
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
        }

        private bool IsInteractable()
        {
            return _button == null || _button.IsInteractable();
        }
    }
}

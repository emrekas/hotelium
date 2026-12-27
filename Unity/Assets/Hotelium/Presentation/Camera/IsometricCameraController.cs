using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.World;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Hotelium.Presentation.Camera
{
    /// <summary>
    /// Mad Games Tycoon-style god-view isometric camera controller supporting
    /// WASD/Arrow panning, middle/right-mouse drag pan, scroll wheel zoom,
    /// Q/E smooth rotation, and clamped hotel grid bounds.
    /// </summary>
    [RequireComponent(typeof(UnityEngine.Camera))]
    public sealed class IsometricCameraController : MonoBehaviour
    {
        [Header("Framing")]
        [SerializeField] private Vector3 _focusPoint = new Vector3(10f, 0f, 8f);
        [SerializeField] private float _yawDegrees = 45f;
        [SerializeField] private float _pitchDegrees = 48f;
        [SerializeField] private float _distance = 24f;
        [SerializeField] private bool _useOrthographic = false;

        [Header("Controls")]
        [SerializeField] private float _keyboardPanSpeed = 16f;
        [SerializeField] private float _dragPanScale = 1.0f;
        [SerializeField] private float _zoomSpeed = 6f;
        [SerializeField] private float _minDistance = 8f;
        [SerializeField] private float _maxDistance = 54f;
        [SerializeField] private float _rotateSpeedDegrees = 90f;
        [SerializeField] private float _boundsPadding = 2.5f;

        private UnityEngine.Camera _camera;
        private Vector2 _minBounds = new Vector2(-2.5f, -2.5f);
        private Vector2 _maxBounds = new Vector2(22.5f, 18.5f);
        private bool _isDragging;
        private Vector3 _dragOriginWorld;
        private bool _hasFramedInitialGrid;
        private bool _isFocusingTile;
        private Vector3 _focusTargetWorld;
        private bool _inputBlocked;
        private bool _menuOrbitMode;
        private float _panSpeedMultiplier = 1f;
        private float _zoomSpeedMultiplier = 1f;
        private HotelWorldView _worldView;
        private float _targetFocusY;
        private float _currentFocusY;

        public Vector3 FocusPoint { get { return _focusPoint; } }
        public float YawDegrees { get { return _yawDegrees; } }
        public float Distance { get { return _distance; } }
        public bool IsOrthographic { get { return _useOrthographic; } }

        public void SetInputBlocked(bool blocked)
        {
            _inputBlocked = blocked;
            if (blocked)
            {
                _isDragging = false;
            }
        }

        public void SetMenuOrbitMode(bool orbiting)
        {
            _menuOrbitMode = orbiting;
            if (orbiting)
            {
                _isDragging = false;
                _isFocusingTile = false;
            }
        }

        public void SetSpeedMultipliers(float panMult, float zoomMult)
        {
            _panSpeedMultiplier = Mathf.Clamp(panMult, 0.5f, 2.0f);
            _zoomSpeedMultiplier = Mathf.Clamp(zoomMult, 0.5f, 2.0f);
        }

        private void Awake()
        {
            _camera = GetComponent<UnityEngine.Camera>();
            _camera.orthographic = _useOrthographic;
            _camera.clearFlags = RenderSettings.skybox != null
                ? CameraClearFlags.Skybox
                : CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.529f, 0.808f, 0.922f, 1f); // #87CEEB sky
            if (!_useOrthographic)
            {
                _camera.fieldOfView = 32f;
            }
            ApplyClipPlanes();
            BindWorldViewIfNeeded();
            ApplyCameraTransform();
        }

        private void OnDisable()
        {
            if (_worldView != null)
            {
                _worldView.OnActiveFloorChanged -= HandleActiveFloorChanged;
            }
        }

        private void BindWorldViewIfNeeded()
        {
            if (_worldView != null)
            {
                return;
            }

            _worldView = FindAnyObjectByType<HotelWorldView>();
            if (_worldView != null)
            {
                _worldView.OnActiveFloorChanged -= HandleActiveFloorChanged;
                _worldView.OnActiveFloorChanged += HandleActiveFloorChanged;
                _targetFocusY = _worldView.ActiveFloorIndex * HotelWorldView.FloorHeight;
                _currentFocusY = _targetFocusY;
            }
        }

        private void HandleActiveFloorChanged(int floorIndex)
        {
            _targetFocusY = floorIndex * HotelWorldView.FloorHeight;
        }

        private void Update()
        {
            if (_menuOrbitMode)
            {
                _isDragging = false;
                _yawDegrees = Mathf.Repeat(_yawDegrees + 5.5f * Time.unscaledDeltaTime, 360f);
                ClampFocus();
                ApplyCameraTransform();
                return;
            }

            if (_inputBlocked)
            {
                _isDragging = false;
                ApplyCameraTransform();
                return;
            }

            bool textFocused = SimulationHost.IsTextInputFocused();
            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (!textFocused)
            {
                HandleKeyboardPan();
                HandleRotation();
            }

            HandleMouseDragPan(pointerOverUi);
            HandleZoom(pointerOverUi);

            BindWorldViewIfNeeded();
            float desiredY = _worldView != null ? _worldView.ActiveFloorIndex * HotelWorldView.FloorHeight : _targetFocusY;
            _targetFocusY = desiredY;
            if (Mathf.Abs(_currentFocusY - _targetFocusY) > 0.002f)
            {
                _currentFocusY = Mathf.Lerp(_currentFocusY, _targetFocusY, Mathf.Clamp01(Time.unscaledDeltaTime * 7f));
            }
            else
            {
                _currentFocusY = _targetFocusY;
            }

            if (_isFocusingTile && !_isDragging)
            {
                Vector3 targetWithY = new Vector3(_focusTargetWorld.x, _currentFocusY, _focusTargetWorld.z);
                _focusPoint = Vector3.Lerp(_focusPoint, targetWithY, Mathf.Clamp01(Time.unscaledDeltaTime * 8f));
                if ((_focusPoint - targetWithY).sqrMagnitude < 0.0025f)
                {
                    _focusPoint = targetWithY;
                    _isFocusingTile = false;
                }
            }

            ClampFocus();
            ApplyCameraTransform();
        }

        /// <summary>
        /// Smoothly pans the camera focus point to the center of the given grid tile.
        /// </summary>
        public void FocusTile(int tileX, int tileY, float tileSize = 1f)
        {
            _focusTargetWorld = new Vector3((tileX + 0.5f) * tileSize, _targetFocusY, (tileY + 0.5f) * tileSize);
            _focusTargetWorld.x = Mathf.Clamp(_focusTargetWorld.x, _minBounds.x, _maxBounds.x);
            _focusTargetWorld.z = Mathf.Clamp(_focusTargetWorld.z, _minBounds.y, _maxBounds.y);
            _isFocusingTile = true;
        }

        public void SetBounds(int gridWidth, int gridHeight, float tileSize)
        {
            float maxX = gridWidth * tileSize;
            float maxZ = gridHeight * tileSize;
            _minBounds = new Vector2(-_boundsPadding, -_boundsPadding);
            _maxBounds = new Vector2(maxX + _boundsPadding, maxZ + _boundsPadding);
            ClampFocus();
            ApplyCameraTransform();
        }

        public void FrameGrid(int gridWidth, int gridHeight, float tileSize, bool onlyIfFirstTime = false)
        {
            if (onlyIfFirstTime && _hasFramedInitialGrid)
            {
                SetBounds(gridWidth, gridHeight, tileSize);
                return;
            }

            _hasFramedInitialGrid = true;
            _focusPoint = new Vector3(gridWidth * tileSize * 0.5f, 0f, gridHeight * tileSize * 0.5f);
            float maxSpan = Mathf.Max(gridWidth, gridHeight) * tileSize;
            _distance = Mathf.Clamp(maxSpan * 1.15f, _minDistance, _maxDistance);
            SetBounds(gridWidth, gridHeight, tileSize);
        }

        public void SnapRotate45(int direction)
        {
            float step = direction >= 0 ? 45f : -45f;
            _yawDegrees = Mathf.Repeat(_yawDegrees + step, 360f);
            ApplyCameraTransform();
        }

        public void SetOrthographic(bool orthographic)
        {
            _useOrthographic = orthographic;
            if (_camera != null)
            {
                _camera.orthographic = orthographic;
                ApplyClipPlanes();
            }

            ApplyCameraTransform();
        }

        private void ApplyClipPlanes()
        {
            if (_camera == null)
            {
                return;
            }

            if (_camera.orthographic)
            {
                _camera.nearClipPlane = -60f;
                _camera.farClipPlane = 200f;
            }
            else
            {
                _camera.nearClipPlane = 1.2f;
                _camera.farClipPlane = 180f;
            }
        }

        private void HandleKeyboardPan()
        {
            float h = 0f;
            float v = 0f;

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;

            if (Mathf.Approximately(h, 0f) && Mathf.Approximately(v, 0f))
            {
                return;
            }

            Vector3 forward = Quaternion.Euler(0f, _yawDegrees, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, _yawDegrees, 0f) * Vector3.right;
            Vector3 move = (right * h + forward * v).normalized;
            float speedScale = Mathf.Lerp(0.65f, 1.65f, Mathf.InverseLerp(_minDistance, _maxDistance, _distance));
            _focusPoint += move * (_keyboardPanSpeed * _panSpeedMultiplier * speedScale * Time.unscaledDeltaTime);
            _isFocusingTile = false;
        }

        private void HandleRotation()
        {
            float dir = 0f;
            if (Input.GetKey(KeyCode.Q)) dir += 1f;
            if (Input.GetKey(KeyCode.E)) dir -= 1f;

            if (!Mathf.Approximately(dir, 0f))
            {
                _yawDegrees = Mathf.Repeat(_yawDegrees + dir * _rotateSpeedDegrees * Time.unscaledDeltaTime, 360f);
            }
        }

        private void HandleMouseDragPan(bool pointerOverUi)
        {
            bool dragButtonDown = Input.GetMouseButtonDown(2) || Input.GetMouseButtonDown(1);
            bool dragButtonHeld = Input.GetMouseButton(2) || Input.GetMouseButton(1);

            if (dragButtonDown && !pointerOverUi)
            {
                if (TryRaycastGround(Input.mousePosition, out Vector3 hit))
                {
                    _isDragging = true;
                    _dragOriginWorld = hit;
                }
            }

            if (!dragButtonHeld)
            {
                _isDragging = false;
                return;
            }

            if (_isDragging && TryRaycastGround(Input.mousePosition, out Vector3 currentHit))
            {
                Vector3 delta = (_dragOriginWorld - currentHit) * _dragPanScale;
                _focusPoint.x += delta.x;
                _focusPoint.z += delta.z;
                _isFocusingTile = false;
            }
        }

        private void HandleZoom(bool pointerOverUi)
        {
            if (pointerOverUi)
            {
                return;
            }

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _distance = Mathf.Clamp(_distance - scroll * _zoomSpeed * _zoomSpeedMultiplier, _minDistance, _maxDistance);
            }
        }

        private bool TryRaycastGround(Vector3 screenPosition, out Vector3 worldHit)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            Plane plane = new Plane(Vector3.up, new Vector3(0f, _currentFocusY, 0f));
            if (plane.Raycast(ray, out float enter))
            {
                worldHit = ray.GetPoint(enter);
                return true;
            }

            worldHit = Vector3.zero;
            return false;
        }

        private void ClampFocus()
        {
            _focusPoint.x = Mathf.Clamp(_focusPoint.x, _minBounds.x, _maxBounds.x);
            _focusPoint.z = Mathf.Clamp(_focusPoint.z, _minBounds.y, _maxBounds.y);
            _focusPoint.y = _currentFocusY;
        }

        private void ApplyCameraTransform()
        {
            Quaternion rot = Quaternion.Euler(_pitchDegrees, _yawDegrees, 0f);
            Vector3 offset = rot * new Vector3(0f, 0f, -_distance);
            transform.position = _focusPoint + offset;
            transform.rotation = rot;

            if (_camera != null && _camera.orthographic)
            {
                _camera.orthographicSize = _distance * 0.45f;
            }
        }
    }
}

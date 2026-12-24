using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Low-poly capsule proxy representing a staff member on the isometric floor grid.
    /// Smoothly interpolates between discrete simulation tiles and bobs slightly when walking/working.
    /// </summary>
    public sealed class AgentProxyView : MonoBehaviour
    {
        private Transform _visualRoot;
        private Renderer _bodyRenderer;
        private Renderer _headRenderer;
        private GameObject _workIndicator;

        private Vector3 _previousTilePos;
        private Vector3 _currentTilePos;
        private int _lastTileX = int.MinValue;
        private int _lastTileY = int.MinValue;
        private float _interpolationAlpha;
        private float _bobPhase;
        private EmployeeState _state;
        private EmployeeRole _role;
        private bool _hasPosition;

        public EmployeeId EmployeeId { get; private set; }
        public AgentProxyDto CurrentData { get; private set; }

        public void Bind(AgentProxyDto dto, float tileSize)
        {
            EnsureGeometry();

            EmployeeId = dto.EmployeeId;
            CurrentData = dto;
            _state = dto.State;
            _interpolationAlpha = Mathf.Clamp01((float)dto.InterpolationAlpha);

            if (_role != dto.Role || !_hasPosition)
            {
                _role = dto.Role;
                _bobPhase = Mathf.Abs(dto.EmployeeId.GetHashCode() % 628) * 0.01f;
            }

            Color baseColor = RoomPalette.GetAgentRoleColor(dto.Role);
            if (_state == EmployeeState.OffShift || _state == EmployeeState.Resting)
            {
                baseColor = Color.Lerp(baseColor, new Color(0.50f, 0.52f, 0.55f, 1f), 0.45f);
            }

            _bodyRenderer.sharedMaterial = RoomPalette.GetOpaque(baseColor);
            _headRenderer.sharedMaterial = RoomPalette.GetOpaque(new Color(0.95f, 0.82f, 0.72f, 1f));

            Vector3 tileWorld = new Vector3((dto.CurrentTileX + 0.5f) * tileSize, 0f, (dto.CurrentTileY + 0.5f) * tileSize);
            if (!_hasPosition)
            {
                _hasPosition = true;
                _previousTilePos = tileWorld;
                _currentTilePos = tileWorld;
                _lastTileX = dto.CurrentTileX;
                _lastTileY = dto.CurrentTileY;
                transform.position = tileWorld;
            }
            else if (dto.CurrentTileX != _lastTileX || dto.CurrentTileY != _lastTileY)
            {
                float jumpDist = Vector3.Distance(_currentTilePos, tileWorld);
                if (jumpDist > tileSize * 3.5f)
                {
                    _previousTilePos = tileWorld;
                }
                else
                {
                    _previousTilePos = transform.position;
                }

                _currentTilePos = tileWorld;
                _lastTileX = dto.CurrentTileX;
                _lastTileY = dto.CurrentTileY;
            }

            if (_workIndicator != null)
            {
                _workIndicator.SetActive(_state == EmployeeState.Working);
            }
        }

        public void TickVisual(float deltaTime, float tileSize)
        {
            if (!_hasPosition)
            {
                return;
            }

            // Blend discrete tile target with SimulationClock InterpolationAlpha plus smooth damping.
            Vector3 alphaTarget = Vector3.Lerp(_previousTilePos, _currentTilePos, Mathf.Clamp01(Mathf.Max(_interpolationAlpha, 0.15f)));
            Vector3 currentPos = transform.position;
            Vector3 flatTarget = Vector3.MoveTowards(currentPos, _currentTilePos, tileSize * 6f * deltaTime);
            Vector3 nextPos = Vector3.Lerp(alphaTarget, flatTarget, 0.5f);
            nextPos.y = 0f;

            Vector3 moveDelta = nextPos - currentPos;
            moveDelta.y = 0f;
            if (moveDelta.sqrMagnitude > 0.00005f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDelta.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, deltaTime * 12f);
            }

            transform.position = nextPos;

            float bobY = 0f;
            if (_state == EmployeeState.Walking)
            {
                bobY = Mathf.Abs(Mathf.Sin(Time.time * 10f + _bobPhase)) * 0.09f;
            }
            else if (_state == EmployeeState.Working)
            {
                bobY = Mathf.Abs(Mathf.Sin(Time.time * 6f + _bobPhase)) * 0.045f;
            }

            _visualRoot.localPosition = new Vector3(0f, bobY, 0f);

            if (_workIndicator != null && _workIndicator.activeSelf)
            {
                float s = 0.13f + Mathf.Sin(Time.time * 8f + _bobPhase) * 0.025f;
                _workIndicator.transform.localScale = new Vector3(s, s, s);
            }
        }

        public void ResetState()
        {
            _hasPosition = false;
            _lastTileX = int.MinValue;
            _lastTileY = int.MinValue;
        }

        private void EnsureGeometry()
        {
            if (_visualRoot != null)
            {
                return;
            }

            _visualRoot = new GameObject("Visual").transform;
            _visualRoot.SetParent(transform, false);

            // Body capsule
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(_visualRoot, false);
            body.transform.localPosition = new Vector3(0f, 0.36f, 0f);
            body.transform.localScale = new Vector3(0.30f, 0.30f, 0.30f);
            _bodyRenderer = body.GetComponent<Renderer>();
            Destroy(body.GetComponent<Collider>());

            // Head sphere
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(_visualRoot, false);
            head.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            head.transform.localScale = new Vector3(0.24f, 0.24f, 0.24f);
            _headRenderer = head.GetComponent<Renderer>();
            Destroy(head.GetComponent<Collider>());

            // Work pulse indicator hovering above head while Working
            _workIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _workIndicator.name = "WorkPulse";
            _workIndicator.transform.SetParent(_visualRoot, false);
            _workIndicator.transform.localPosition = new Vector3(0f, 1.02f, 0f);
            _workIndicator.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            _workIndicator.transform.localScale = new Vector3(0.14f, 0.14f, 0.14f);
            _workIndicator.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(new Color(1.0f, 0.85f, 0.20f, 1f));
            Destroy(_workIndicator.GetComponent<Collider>());
            _workIndicator.SetActive(false);

            // Subtle grounded base disk
            var baseDisk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseDisk.name = "BaseDisk";
            baseDisk.transform.SetParent(transform, false);
            baseDisk.transform.localPosition = new Vector3(0f, 0.055f, 0f);
            baseDisk.transform.localScale = new Vector3(0.34f, 0.01f, 0.34f);
            baseDisk.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetTransparent(new Color(0f, 0f, 0f, 0.25f));
            baseDisk.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(baseDisk.GetComponent<Collider>());
        }
    }
}

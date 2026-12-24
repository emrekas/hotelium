using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Low-poly stylized hotel guest with GuestSegment-colored coat, oversized head, swinging limbs,
    /// rolling brown suitcase prop, smooth Lerp(CurrentTile, TargetTile, MoveProgress) movement,
    /// relaxing lower stance inside rooms, ASCII mood/state badge, and click picker collider.
    /// </summary>
    public sealed class GuestProxyView : MonoBehaviour
    {
        private Transform _visualRoot;
        private Transform _headPivot;
        private Transform _armL;
        private Transform _armR;
        private Transform _legL;
        private Transform _legR;
        private GameObject _suitcase;

        private Renderer _torsoRenderer;
        private Renderer _armLRenderer;
        private Renderer _armRRenderer;
        private Renderer _legLRenderer;
        private Renderer _legRRenderer;
        private Renderer _headRenderer;
        private TextMesh _stateBadge;
        private GuestPickerTarget _pickerTarget;

        private Vector3 _targetWorldPos;
        private GuestVisualState _visualState;
        private GuestSegment _segment;
        private float _moodScore = 70f;
        private float _bobPhase;
        private float _walkCycle;
        private bool _hasPosition;
        private UnityEngine.Camera _cachedCam;

        public ReservationId ReservationId { get; private set; }
        public GuestProxyDto CurrentData { get; private set; }

        public void Bind(GuestProxyDto dto, float tileSize)
        {
            EnsureGeometry();

            ReservationId = dto.ReservationId;
            CurrentData = dto;
            _visualState = dto.VisualState;
            _moodScore = dto.MoodScore;

            if (_pickerTarget != null)
            {
                _pickerTarget.ReservationId = dto.ReservationId;
            }

            if (_segment != dto.Segment || !_hasPosition)
            {
                _segment = dto.Segment;
                _bobPhase = Mathf.Abs(dto.ReservationId.GetHashCode() % 628) * 0.01f;
            }

            Color coatColor = RoomPalette.GetGuestSegmentColor(dto.Segment);
            Material coatMat = RoomPalette.GetOpaque(coatColor);
            Material trousersMat = RoomPalette.GetOpaque(Color.Lerp(coatColor, Color.black, 0.45f));
            Material skinMat = RoomPalette.GetOpaque(RoomPalette.Hex("#F4D1B4"));

            _torsoRenderer.sharedMaterial = coatMat;
            _armLRenderer.sharedMaterial = coatMat;
            _armRRenderer.sharedMaterial = coatMat;
            _legLRenderer.sharedMaterial = trousersMat;
            _legRRenderer.sharedMaterial = trousersMat;
            _headRenderer.sharedMaterial = skinMat;

            // Smooth tile interpolation directly from CurrentTile -> TargetTile using MoveProgress.
            float mp = Mathf.Clamp01(dto.MoveProgress);
            float fx = Mathf.Lerp(dto.CurrentTileX, dto.TargetTileX, mp);
            float fy = Mathf.Lerp(dto.CurrentTileY, dto.TargetTileY, mp);
            Vector3 desiredPos = new Vector3((fx + 0.5f) * tileSize, 0f, (fy + 0.5f) * tileSize);

            if (!_hasPosition)
            {
                _hasPosition = true;
                _targetWorldPos = desiredPos;
                transform.position = desiredPos;
            }
            else
            {
                if (Vector3.Distance(_targetWorldPos, desiredPos) > tileSize * 6.5f)
                {
                    transform.position = desiredPos;
                }

                _targetWorldPos = desiredPos;
            }

            bool showSuitcase =
                _visualState == GuestVisualState.TaxiArriving ||
                _visualState == GuestVisualState.WalkingToReception ||
                _visualState == GuestVisualState.QueuingAtReception ||
                _visualState == GuestVisualState.CheckingIn ||
                _visualState == GuestVisualState.WalkingToRoom ||
                _visualState == GuestVisualState.WalkingToCheckOut ||
                _visualState == GuestVisualState.CheckingOut ||
                _visualState == GuestVisualState.LeavingToTaxi;
            if (_suitcase != null)
            {
                _suitcase.SetActive(showSuitcase);
            }

            UpdateBadge();
        }

        public void TickVisual(float deltaTime, float tileSize)
        {
            if (!_hasPosition)
            {
                return;
            }

            Vector3 currentPos = transform.position;
            Vector3 nextPos = Vector3.Lerp(currentPos, _targetWorldPos, Mathf.Clamp01(deltaTime * 9f));
            nextPos.y = 0f;

            Vector3 delta = nextPos - currentPos;
            delta.y = 0f;
            float speed = deltaTime > 0.0001f ? delta.magnitude / deltaTime : 0f;
            if (delta.sqrMagnitude > 0.00003f)
            {
                Quaternion targetRot = Quaternion.LookRotation(delta.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, deltaTime * 11f);
            }

            transform.position = nextPos;

            bool isWalking = speed > 0.22f * tileSize ||
                             _visualState == GuestVisualState.WalkingToReception ||
                             _visualState == GuestVisualState.WalkingToRoom ||
                             _visualState == GuestVisualState.WalkingToCheckOut ||
                             _visualState == GuestVisualState.LeavingToTaxi;

            float bodyY = 0f;
            float armL = 0f;
            float armR = 0f;
            float legAngle = 0f;
            float headTilt = 0f;

            if (_visualState == GuestVisualState.InRoomResting)
            {
                bodyY = -0.18f;
                legAngle = -68f;
                armL = -25f;
                armR = -25f;
                headTilt = 12f;
            }
            else if (_visualState == GuestVisualState.InRoomActive)
            {
                bodyY = -0.06f + Mathf.Abs(Mathf.Sin(Time.time * 2.8f + _bobPhase)) * 0.02f;
                legAngle = -20f;
            }
            else if (isWalking)
            {
                _walkCycle += deltaTime * 10.5f;
                float s = Mathf.Sin(_walkCycle + _bobPhase);
                bodyY = Mathf.Abs(s) * 0.055f;
                armL = s * 30f;
                armR = _suitcase != null && _suitcase.activeSelf ? 20f : -s * 30f;
                legAngle = s * 32f;
            }
            else
            {
                bodyY = Mathf.Sin(Time.time * 2.1f + _bobPhase) * 0.01f;
            }

            _visualRoot.localPosition = new Vector3(0f, bodyY, 0f);
            _armL.localRotation = Quaternion.Euler(armL, 0f, 0f);
            _armR.localRotation = Quaternion.Euler(armR, 0f, 0f);
            _legL.localRotation = Quaternion.Euler(legAngle, 0f, 0f);
            _legR.localRotation = Quaternion.Euler(_visualState == GuestVisualState.InRoomResting ? legAngle : -legAngle, 0f, 0f);
            _headPivot.localRotation = Quaternion.Euler(headTilt, 0f, 0f);

            if (_cachedCam == null)
            {
                _cachedCam = UnityEngine.Camera.main;
            }

            if (_cachedCam != null && _stateBadge != null && _stateBadge.gameObject.activeSelf)
            {
                _stateBadge.transform.rotation = Quaternion.LookRotation(_cachedCam.transform.forward, _cachedCam.transform.up);
                float badgeY = 1.12f + Mathf.Sin(Time.time * 3.2f + _bobPhase) * 0.03f;
                _stateBadge.transform.localPosition = new Vector3(0f, badgeY, 0f);
            }
        }

        public void ResetState()
        {
            _hasPosition = false;
            if (_stateBadge != null) _stateBadge.gameObject.SetActive(false);
        }

        private void UpdateBadge()
        {
            if (_stateBadge == null)
            {
                return;
            }

            string text = string.Empty;
            Color color = Color.white;

            if (_moodScore < 38f &&
                _visualState != GuestVisualState.InRoomResting &&
                _visualState != GuestVisualState.Departed)
            {
                text = "MAD";
                color = RoomPalette.Hex("#FF5252");
            }
            else
            {
                switch (_visualState)
                {
                    case GuestVisualState.QueuingAtReception:
                        text = "WAIT";
                        color = RoomPalette.Hex("#FFD166");
                        break;
                    case GuestVisualState.CheckingIn:
                        text = "KEY";
                        color = RoomPalette.Hex("#4ECDC4");
                        break;
                    case GuestVisualState.InRoomResting:
                        text = "ZZZ";
                        color = RoomPalette.Hex("#A8DADC");
                        break;
                    case GuestVisualState.InRoomActive:
                        text = "OK";
                        color = RoomPalette.Hex("#7AE582");
                        break;
                    case GuestVisualState.WalkingToCheckOut:
                    case GuestVisualState.CheckingOut:
                        text = "PAY";
                        color = RoomPalette.Hex("#F9C74F");
                        break;
                    case GuestVisualState.WalkingToRoom:
                        text = "KEY";
                        color = RoomPalette.Hex("#90E0EF");
                        break;
                    case GuestVisualState.LeavingToTaxi:
                        text = _moodScore >= 65f ? "OK" : "MAD";
                        color = _moodScore >= 65f ? RoomPalette.Hex("#7AE582") : RoomPalette.Hex("#FF7675");
                        break;
                    case GuestVisualState.TaxiArriving:
                    case GuestVisualState.WalkingToReception:
                        text = "WAIT";
                        color = new Color(1f, 0.96f, 0.85f, 1f);
                        break;
                }
            }

            _stateBadge.gameObject.SetActive(!string.IsNullOrEmpty(text));
            _stateBadge.text = text;
            _stateBadge.color = color;
        }

        private void EnsureGeometry()
        {
            if (_visualRoot != null)
            {
                return;
            }

            // Pick collider & marker on root for BuildToolController raycast.
            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.45f, 0f);
            col.size = new Vector3(0.46f, 0.92f, 0.46f);
            _pickerTarget = gameObject.AddComponent<GuestPickerTarget>();

            var shadow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shadow.name = "ShadowDisk";
            shadow.transform.SetParent(transform, false);
            shadow.transform.localPosition = new Vector3(0f, 0.055f, 0f);
            shadow.transform.localScale = new Vector3(0.32f, 0.008f, 0.32f);
            var sr = shadow.GetComponent<Renderer>();
            sr.sharedMaterial = RoomPalette.GetTransparent(new Color(0f, 0f, 0f, 0.24f));
            sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(shadow.GetComponent<Collider>());

            _visualRoot = new GameObject("Visual").transform;
            _visualRoot.SetParent(transform, false);

            _legL = CreateLimbPivot(_visualRoot, "LegL", new Vector3(-0.065f, 0.22f, 0f), new Vector3(0.085f, 0.22f, 0.095f), out _legLRenderer);
            _legR = CreateLimbPivot(_visualRoot, "LegR", new Vector3(0.065f, 0.22f, 0f), new Vector3(0.085f, 0.22f, 0.095f), out _legRRenderer);

            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Coat";
            torso.transform.SetParent(_visualRoot, false);
            torso.transform.localPosition = new Vector3(0f, 0.39f, 0f);
            torso.transform.localScale = new Vector3(0.26f, 0.32f, 0.17f);
            _torsoRenderer = torso.GetComponent<Renderer>();
            Destroy(torso.GetComponent<Collider>());

            _armL = CreateLimbPivot(_visualRoot, "ArmL", new Vector3(-0.17f, 0.52f, 0f), new Vector3(0.075f, 0.24f, 0.075f), out _armLRenderer);
            _armR = CreateLimbPivot(_visualRoot, "ArmR", new Vector3(0.17f, 0.52f, 0f), new Vector3(0.075f, 0.24f, 0.075f), out _armRRenderer);

            // Rolling brown suitcase pulled behind right hand
            _suitcase = new GameObject("Suitcase");
            _suitcase.transform.SetParent(_visualRoot, false);
            _suitcase.transform.localPosition = new Vector3(0.24f, 0.14f, -0.14f);

            var caseBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
            caseBody.transform.SetParent(_suitcase.transform, false);
            caseBody.transform.localPosition = Vector3.zero;
            caseBody.transform.localScale = new Vector3(0.11f, 0.22f, 0.18f);
            caseBody.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#6E472B"));
            Destroy(caseBody.GetComponent<Collider>());

            var handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handle.transform.SetParent(_suitcase.transform, false);
            handle.transform.localPosition = new Vector3(0f, 0.18f, 0.02f);
            handle.transform.localScale = new Vector3(0.03f, 0.16f, 0.03f);
            handle.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#2F3640"));
            Destroy(handle.GetComponent<Collider>());

            // Oversized stylized head
            _headPivot = new GameObject("HeadPivot").transform;
            _headPivot.SetParent(_visualRoot, false);
            _headPivot.localPosition = new Vector3(0f, 0.57f, 0f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(_headPivot, false);
            head.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            head.transform.localScale = new Vector3(0.30f, 0.28f, 0.28f);
            _headRenderer = head.GetComponent<Renderer>();
            Destroy(head.GetComponent<Collider>());

            Material hairMat = RoomPalette.GetOpaque(RoomPalette.Hex("#4A3525"));
            var hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hair.transform.SetParent(_headPivot, false);
            hair.transform.localPosition = new Vector3(0f, 0.20f, -0.02f);
            hair.transform.localScale = new Vector3(0.31f, 0.18f, 0.29f);
            hair.GetComponent<Renderer>().sharedMaterial = hairMat;
            Destroy(hair.GetComponent<Collider>());

            Material eyeMat = RoomPalette.GetOpaque(RoomPalette.Hex("#1E2228"));
            for (int side = -1; side <= 1; side += 2)
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(_headPivot, false);
                eye.transform.localPosition = new Vector3(side * 0.055f, 0.145f, 0.125f);
                eye.transform.localScale = new Vector3(0.034f, 0.034f, 0.022f);
                eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
                Destroy(eye.GetComponent<Collider>());
            }

            // ASCII mood/state micro-badge
            var badgeGo = new GameObject("StateBadge");
            badgeGo.transform.SetParent(transform, false);
            badgeGo.transform.localPosition = new Vector3(0f, 1.12f, 0f);
            _stateBadge = badgeGo.AddComponent<TextMesh>();
            _stateBadge.font = RoomPalette.GetBuiltinFont();
            _stateBadge.fontSize = 34;
            _stateBadge.characterSize = 0.056f;
            _stateBadge.fontStyle = FontStyle.Bold;
            _stateBadge.alignment = TextAlignment.Center;
            _stateBadge.anchor = TextAnchor.MiddleCenter;
            _stateBadge.gameObject.SetActive(false);
        }

        private static Transform CreateLimbPivot(Transform parent, string name, Vector3 pivotLocal, Vector3 size, out Renderer rend)
        {
            var pivot = new GameObject(name + "_Pivot").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pivotLocal;

            var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mesh.name = name;
            mesh.transform.SetParent(pivot, false);
            mesh.transform.localPosition = new Vector3(0f, -size.y * 0.5f, 0f);
            mesh.transform.localScale = size;
            rend = mesh.GetComponent<Renderer>();
            Destroy(mesh.GetComponent<Collider>());
            return pivot;
        }
    }
}

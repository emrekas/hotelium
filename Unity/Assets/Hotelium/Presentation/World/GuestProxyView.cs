using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Charming tapered stylized low-poly hotel guest with deterministic hair & skin tone per ReservationId,
    /// segment-colored coat + scarf collar, rolling suitcase with twin-rail handle & twin wheels,
    /// subtle breathing idle animation, soft contact shadow disc, ASCII state badge, and click picker.
    /// </summary>
    public sealed class GuestProxyView : MonoBehaviour
    {
        private Transform _visualRoot;
        private GameObject _shadowDisc;
        private Transform _headPivot;
        private Transform _armL;
        private Transform _armR;
        private Transform _legL;
        private Transform _legR;
        private GameObject _suitcase;

        private Renderer _torsoRenderer;
        private Renderer _scarfRenderer;
        private Renderer _neckRenderer;
        private Renderer _armLRenderer;
        private Renderer _armRRenderer;
        private Renderer _legLRenderer;
        private Renderer _legRRenderer;
        private Renderer _headRenderer;
        private Renderer _hairRenderer;
        private TextMesh _stateBadge;
        private GuestPickerTarget _pickerTarget;

        private Vector3 _targetWorldPos;
        private GuestVisualState _visualState;
        private GuestSegment _segment;
        private float _moodScore = 70f;
        private float _bobPhase;
        private GameObject _humanoidRoot;
        private Animator _humanoidAnimator;
        private string _loadedAvatarName;

        private static readonly string[] GuestAvatarPool =
        {
            "Female_Adult_01",
            "Female_Adult_04",
            "Male_Adult_01",
            "Male_Adult_05",
            "Business_Female_01",
            "Business_Male_01",
            "Business_Female_02",
            "Business_Male_02",
        };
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

            int idHash = dto.ReservationId.GetHashCode();
            if (_segment != dto.Segment || !_hasPosition)
            {
                _segment = dto.Segment;
                _bobPhase = Mathf.Abs(idHash % 628) * 0.01f;
                EnsureHumanoidPrefab(idHash);
            }

            Color coatColor = RoomPalette.GetGuestSegmentColor(dto.Segment);
            Material coatMat = RoomPalette.GetOpaque(coatColor);
            Material scarfMat = RoomPalette.GetOpaque(Color.Lerp(coatColor, RoomPalette.HousekeeperApronColor, 0.55f));
            Material trousersMat = RoomPalette.GetOpaque(Color.Lerp(coatColor, RoomPalette.WallCapColor, 0.55f));
            Material skinMat = RoomPalette.GetOpaque(RoomPalette.GetSkinToneForHash(idHash));
            Material hairMat = RoomPalette.GetOpaque(RoomPalette.GetHairColorForHash(idHash));

            _torsoRenderer.sharedMaterial = coatMat;
            _scarfRenderer.sharedMaterial = scarfMat;
            _armLRenderer.sharedMaterial = coatMat;
            _armRRenderer.sharedMaterial = coatMat;
            _legLRenderer.sharedMaterial = trousersMat;
            _legRRenderer.sharedMaterial = trousersMat;
            _headRenderer.sharedMaterial = skinMat;
            _neckRenderer.sharedMaterial = skinMat;
            _hairRenderer.sharedMaterial = hairMat;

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
            ApplyPose(false);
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

            if (isWalking)
            {
                _walkCycle += deltaTime * 10.5f;
            }

            ApplyPose(isWalking);

            if (_cachedCam == null)
            {
                _cachedCam = UnityEngine.Camera.main;
            }

            if (_cachedCam != null && _stateBadge != null && _stateBadge.gameObject.activeSelf)
            {
                _stateBadge.transform.rotation = Quaternion.LookRotation(_cachedCam.transform.forward, _cachedCam.transform.up);
                float badgeY = _visualRoot.localPosition.y + 1.15f + Mathf.Sin(Time.time * 3.2f + _bobPhase) * 0.03f;
                _stateBadge.transform.localPosition = new Vector3(_visualRoot.localPosition.x, badgeY, _visualRoot.localPosition.z);
            }
        }

        private void ApplyPose(bool isWalking)
        {
            if (_humanoidAnimator != null && _humanoidRoot != null && _humanoidRoot.activeSelf)
            {
                bool resting = _visualState == GuestVisualState.InRoomResting;
                bool activeInRoom = _visualState == GuestVisualState.InRoomActive;
                Vector3 pos = resting ? new Vector3(0f, 0.36f, 0.16f)
                    : activeInRoom ? new Vector3(-0.72f, 0.056f, 0f)
                    : new Vector3(0f, 0.056f, 0f);
                _humanoidRoot.transform.localPosition = pos;
                _humanoidAnimator.SetFloat("Speed", (!resting && isWalking) ? 1f : 0f);
                _humanoidAnimator.SetBool("IsSitting", resting);

                if (_shadowDisc != null)
                {
                    _shadowDisc.SetActive(!resting);
                    _shadowDisc.transform.localPosition = new Vector3(pos.x, 0.064f, pos.z);
                }

                if (_stateBadge != null && _stateBadge.gameObject.activeSelf)
                {
                    _stateBadge.transform.localPosition = new Vector3(pos.x, pos.y + 1.15f, pos.z);
                }

                return;
            }

            if (_visualRoot == null)
            {
                return;
            }

            float breathe = Mathf.Sin(Time.time * 3.55f + _bobPhase);
            float bodyX = 0f;
            float bodyY = 0f;
            float bodyZ = 0f;
            float bodyPitch = 0f;
            float bodyScaleY = 1f + breathe * 0.018f;
            float armL = 0f;
            float armR = 0f;
            float legAngle = 0f;
            float headTilt = 0f;
            bool showShadow = true;

            if (_visualState == GuestVisualState.InRoomResting)
            {
                bodyY = 0.43f;
                bodyZ = 0.16f;
                bodyPitch = -18f;
                legAngle = -72f;
                armL = -24f;
                armR = -24f;
                headTilt = 10f;
                showShadow = false;
            }
            else if (_visualState == GuestVisualState.InRoomActive)
            {
                bodyX = -0.72f;
                bodyY = 0.056f + Mathf.Abs(Mathf.Sin(Time.time * 2.8f + _bobPhase)) * 0.02f;
                legAngle = 0f;
                armL = breathe * 3.5f;
                armR = -breathe * 3.5f;
            }
            else if (isWalking)
            {
                float s = Mathf.Sin(_walkCycle + _bobPhase);
                bodyY = Mathf.Abs(s) * 0.055f;
                armL = s * 30f;
                armR = _suitcase != null && _suitcase.activeSelf ? 20f : -s * 30f;
                legAngle = s * 32f;
            }
            else
            {
                bodyY = breathe * 0.013f;
                armL = breathe * 2.4f;
                armR = -breathe * 2.4f;
                headTilt = breathe * 2.0f;
            }

            _visualRoot.localPosition = new Vector3(bodyX, bodyY, bodyZ);
            _visualRoot.localRotation = Quaternion.Euler(bodyPitch, 0f, 0f);
            _visualRoot.localScale = new Vector3(1f, bodyScaleY, 1f);
            _armL.localRotation = Quaternion.Euler(armL, 0f, -4f);
            _armR.localRotation = Quaternion.Euler(armR, 0f, 4f);
            _legL.localRotation = Quaternion.Euler(legAngle, 0f, 0f);
            _legR.localRotation = Quaternion.Euler(_visualState == GuestVisualState.InRoomResting ? legAngle : -legAngle, 0f, 0f);
            _headPivot.localRotation = Quaternion.Euler(headTilt, 0f, 0f);

            if (_shadowDisc != null)
            {
                _shadowDisc.SetActive(showShadow);
                _shadowDisc.transform.localPosition = new Vector3(bodyX, 0.064f, bodyZ);
            }

            if (_stateBadge != null && _stateBadge.gameObject.activeSelf)
            {
                _stateBadge.transform.localPosition = new Vector3(bodyX, bodyY + 1.15f, bodyZ);
            }
        }

        private void EnsureHumanoidPrefab(int idHash)
        {
            int idx = Mathf.Abs(idHash) % GuestAvatarPool.Length;
            string avatarName = GuestAvatarPool[idx];
            if (_humanoidRoot != null && _loadedAvatarName == avatarName)
            {
                if (_visualRoot != null) _visualRoot.gameObject.SetActive(false);
                _humanoidRoot.SetActive(true);
                return;
            }

            if (_humanoidRoot != null)
            {
                RoomPalette.SafeDestroy(_humanoidRoot);
                _humanoidRoot = null;
                _humanoidAnimator = null;
                _loadedAvatarName = null;
            }

            GameObject prefab = Resources.Load<GameObject>("Visuals/Characters/" + avatarName);
            if (prefab == null)
            {
                if (_visualRoot != null) _visualRoot.gameObject.SetActive(true);
                return;
            }

            _humanoidRoot = Instantiate(prefab, transform, false);
            _humanoidRoot.name = "HumanoidModel";
            _humanoidRoot.transform.localPosition = new Vector3(0f, 0.056f, 0f);
            _humanoidRoot.transform.localRotation = Quaternion.identity;
            _humanoidAnimator = _humanoidRoot.GetComponentInChildren<Animator>();
            _loadedAvatarName = avatarName;

            if (_visualRoot != null)
            {
                _visualRoot.gameObject.SetActive(false);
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
            Color color = RoomPalette.HousekeeperApronColor;

            if (_moodScore < 38f &&
                _visualState != GuestVisualState.InRoomResting &&
                _visualState != GuestVisualState.Departed)
            {
                text = "MAD!";
                color = RoomPalette.Hex("#FF5252");
            }
            else
            {
                switch (_visualState)
                {
                    case GuestVisualState.QueuingAtReception:
                        text = "WAIT";
                        color = _moodScore < 55f ? RoomPalette.Hex("#FF8A65") : RoomPalette.Hex("#FFD166");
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
                        text = _moodScore >= 70f ? "PAY+" : "PAY";
                        color = RoomPalette.Hex("#F9C74F");
                        break;
                    case GuestVisualState.WalkingToRoom:
                        text = "KEY";
                        color = RoomPalette.Hex("#90E0EF");
                        break;
                    case GuestVisualState.LeavingToTaxi:
                        text = _moodScore >= 65f ? "OK" : "MAD!";
                        color = _moodScore >= 65f ? RoomPalette.Hex("#7AE582") : RoomPalette.Hex("#FF7675");
                        break;
                    case GuestVisualState.TaxiArriving:
                    case GuestVisualState.WalkingToReception:
                        text = "WAIT";
                        color = RoomPalette.Hex("#FFF5D9");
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

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.45f, 0f);
            col.size = new Vector3(0.46f, 0.92f, 0.46f);
            _pickerTarget = gameObject.AddComponent<GuestPickerTarget>();

            // Soft feathered contact shadow disc
            _shadowDisc = RoomPalette.CreateSoftShadowDisc(transform, new Vector3(0f, 0.064f, 0f), 0.23f, 0.23f, 0.25f);

            _visualRoot = new GameObject("Visual").transform;
            _visualRoot.SetParent(transform, false);

            _legL = CreateTaperedLimbPivot(_visualRoot, "LegL", new Vector3(-0.068f, 0.23f, 0f), new Vector3(0.09f, 0.23f, 0.10f), out _legLRenderer);
            _legR = CreateTaperedLimbPivot(_visualRoot, "LegR", new Vector3(0.068f, 0.23f, 0f), new Vector3(0.09f, 0.23f, 0.10f), out _legRRenderer);

            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Coat";
            torso.transform.SetParent(_visualRoot, false);
            torso.transform.localPosition = new Vector3(0f, 0.40f, 0f);
            torso.transform.localScale = new Vector3(0.26f, 0.32f, 0.17f);
            _torsoRenderer = torso.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(torso.GetComponent<Collider>());

            // Cozy scarf / collar ring
            var scarf = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            scarf.name = "Scarf";
            scarf.transform.SetParent(_visualRoot, false);
            scarf.transform.localPosition = new Vector3(0f, 0.56f, 0f);
            scarf.transform.localScale = new Vector3(0.21f, 0.032f, 0.18f);
            _scarfRenderer = scarf.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(scarf.GetComponent<Collider>());

            var neck = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            neck.name = "Neck";
            neck.transform.SetParent(_visualRoot, false);
            neck.transform.localPosition = new Vector3(0f, 0.60f, 0f);
            neck.transform.localScale = new Vector3(0.088f, 0.04f, 0.088f);
            _neckRenderer = neck.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(neck.GetComponent<Collider>());

            _armL = CreateTaperedLimbPivot(_visualRoot, "ArmL", new Vector3(-0.175f, 0.53f, 0f), new Vector3(0.08f, 0.24f, 0.08f), out _armLRenderer);
            _armR = CreateTaperedLimbPivot(_visualRoot, "ArmR", new Vector3(0.175f, 0.53f, 0f), new Vector3(0.08f, 0.24f, 0.08f), out _armRRenderer);

            // Rolling hard-shell suitcase with straps, twin-rail telescoping handle & twin bottom wheels
            _suitcase = new GameObject("Suitcase");
            _suitcase.transform.SetParent(_visualRoot, false);
            _suitcase.transform.localPosition = new Vector3(0.25f, 0.15f, -0.15f);

            var caseBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
            caseBody.transform.SetParent(_suitcase.transform, false);
            caseBody.transform.localPosition = Vector3.zero;
            caseBody.transform.localScale = new Vector3(0.12f, 0.23f, 0.19f);
            caseBody.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#6E472B"));
            RoomPalette.SafeDestroy(caseBody.GetComponent<Collider>());

            Material metalMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            Material wheelMat = RoomPalette.GetOpaque(RoomPalette.Hex("#1A1D22"));
            var strap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strap.transform.SetParent(_suitcase.transform, false);
            strap.transform.localPosition = Vector3.zero;
            strap.transform.localScale = new Vector3(0.128f, 0.236f, 0.035f);
            strap.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            RoomPalette.SafeDestroy(strap.GetComponent<Collider>());

            // Twin telescoping handle rails + horizontal grip bar
            for (int r = -1; r <= 1; r += 2)
            {
                var rail = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                rail.transform.SetParent(_suitcase.transform, false);
                rail.transform.localPosition = new Vector3(0f, 0.19f, r * 0.045f);
                rail.transform.localScale = new Vector3(0.018f, 0.09f, 0.018f);
                rail.GetComponent<Renderer>().sharedMaterial = metalMat;
                RoomPalette.SafeDestroy(rail.GetComponent<Collider>());
            }

            var grip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            grip.transform.SetParent(_suitcase.transform, false);
            grip.transform.localPosition = new Vector3(0f, 0.28f, 0f);
            grip.transform.localScale = new Vector3(0.025f, 0.026f, 0.11f);
            grip.GetComponent<Renderer>().sharedMaterial = metalMat;
            RoomPalette.SafeDestroy(grip.GetComponent<Collider>());

            // Twin rolling bottom wheels
            for (int w = -1; w <= 1; w += 2)
            {
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.transform.SetParent(_suitcase.transform, false);
                wheel.transform.localPosition = new Vector3(0f, -0.115f, w * 0.068f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.055f, 0.022f, 0.055f);
                wheel.GetComponent<Renderer>().sharedMaterial = wheelMat;
                RoomPalette.SafeDestroy(wheel.GetComponent<Collider>());
            }

            // Oversized stylized head + hair + eyes
            _headPivot = new GameObject("HeadPivot").transform;
            _headPivot.SetParent(_visualRoot, false);
            _headPivot.localPosition = new Vector3(0f, 0.61f, 0f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(_headPivot, false);
            head.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            head.transform.localScale = new Vector3(0.30f, 0.28f, 0.28f);
            _headRenderer = head.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(head.GetComponent<Collider>());

            var hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hair.transform.SetParent(_headPivot, false);
            hair.transform.localPosition = new Vector3(0f, 0.20f, -0.02f);
            hair.transform.localScale = new Vector3(0.31f, 0.18f, 0.29f);
            _hairRenderer = hair.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(hair.GetComponent<Collider>());

            Material eyeMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            for (int side = -1; side <= 1; side += 2)
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(_headPivot, false);
                eye.transform.localPosition = new Vector3(side * 0.055f, 0.145f, 0.125f);
                eye.transform.localScale = new Vector3(0.034f, 0.036f, 0.022f);
                eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
                RoomPalette.SafeDestroy(eye.GetComponent<Collider>());
            }

            var badgeGo = new GameObject("StateBadge");
            badgeGo.transform.SetParent(transform, false);
            badgeGo.transform.localPosition = new Vector3(0f, 1.15f, 0f);
            _stateBadge = badgeGo.AddComponent<TextMesh>();
            _stateBadge.font = RoomPalette.GetBuiltinFont();
            _stateBadge.fontSize = 34;
            _stateBadge.characterSize = 0.056f;
            _stateBadge.fontStyle = FontStyle.Bold;
            _stateBadge.alignment = TextAlignment.Center;
            _stateBadge.anchor = TextAnchor.MiddleCenter;
            _stateBadge.gameObject.SetActive(false);
        }

        private static Transform CreateTaperedLimbPivot(Transform parent, string name, Vector3 pivotLocal, Vector3 size, out Renderer rend)
        {
            var pivot = new GameObject(name + "_Pivot").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pivotLocal;

            var mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            mesh.name = name;
            mesh.transform.SetParent(pivot, false);
            mesh.transform.localPosition = new Vector3(0f, -size.y * 0.5f, 0f);
            mesh.transform.localScale = new Vector3(size.x * 0.92f, size.y * 0.54f, size.z * 0.92f);
            rend = mesh.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(mesh.GetComponent<Collider>());
            return pivot;
        }
    }
}

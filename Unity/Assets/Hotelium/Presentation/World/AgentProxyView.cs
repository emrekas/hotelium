using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Charming tapered stylized low-poly employee character:
    /// deterministic hair & skin tone per EmployeeId hash, neck/collar ring,
    /// Receptionist lapels/tie/cap, Housekeeper pleated apron/hair bun/wooden mop with fanned bristles,
    /// Maintenance high-vis stripe/tool belt/brimmed hard hat/curved wrench, subtle idle breathing,
    /// soft contact shadow disc, floating status badge, and circular progress ring.
    /// </summary>
    public sealed class AgentProxyView : MonoBehaviour
    {
        private const int RingSegments = 20;

        private Transform _visualRoot;
        private Transform _headPivot;
        private Transform _armL;
        private Transform _armR;
        private Transform _legL;
        private Transform _legR;
        private Transform _propPivot;

        private Renderer _torsoRenderer;
        private Renderer _neckRenderer;
        private Renderer _headRenderer;
        private Renderer _hairRenderer;
        private Renderer _hairBunRenderer;
        private Renderer _armLRenderer;
        private Renderer _armRRenderer;
        private Renderer _legLRenderer;
        private Renderer _legRRenderer;

        private GameObject _receptionCap;
        private GameObject _lapelsGroup;
        private GameObject _hkApron;
        private GameObject _hkBun;
        private GameObject _hkMop;
        private GameObject _maintVest;
        private GameObject _maintHardhat;
        private GameObject _maintWrench;
        private GameObject _managerTie;

        private Transform _ringRoot;
        private LineRenderer _ringBg;
        private LineRenderer _ringFill;
        private TextMesh _statusBadge;
        private EmployeePickerTarget _pickerTarget;

        private Vector3 _targetWorldPos;
        private float _bobPhase;
        private GameObject _humanoidRoot;
        private Animator _humanoidAnimator;
        private string _loadedAvatarName;
        private float _walkCycle;
        private float _taskProgress01;
        private EmployeeState _state;
        private EmployeeRole _role;
        private bool _hasPosition;
        private bool _hasBuiltRoleProps;
        private bool _lowMoraleWarning;
        private OperationalTaskType? _currentTaskType;
        private float _fatigue;
        private UnityEngine.Camera _cachedCam;

        private static Material _lineMaterial;

        public EmployeeId EmployeeId { get; private set; }
        public AgentProxyDto CurrentData { get; private set; }

        public void Bind(AgentProxyDto dto, float tileSize)
        {
            EnsureGeometry();

            EmployeeId = dto.EmployeeId;
            CurrentData = dto;
            _state = dto.State;
            _lowMoraleWarning = dto.LowMoraleWarning;
            _currentTaskType = dto.CurrentTaskType;
            _fatigue = dto.Fatigue;
            _taskProgress01 = Mathf.Clamp01(dto.CurrentTaskProgress01);

            if (_pickerTarget != null)
            {
                _pickerTarget.EmployeeId = dto.EmployeeId;
            }

            int idHash = dto.EmployeeId.GetHashCode();
            if (_role != dto.Role || !_hasBuiltRoleProps)
            {
                _role = dto.Role;
                _hasBuiltRoleProps = true;
                _bobPhase = Mathf.Abs(idHash % 628) * 0.01f;
                ApplyRoleAppearance(dto.Role);
                EnsureHumanoidPrefab(dto.Role, idHash);
            }

            Color uniformColor = RoomPalette.GetAgentRoleColor(dto.Role);
            if (_state == EmployeeState.OffShift || _state == EmployeeState.Resting)
            {
                uniformColor = Color.Lerp(uniformColor, RoomPalette.Hex("#8E969E"), 0.36f);
            }

            Material torsoMat = RoomPalette.GetOpaque(uniformColor);
            Material pantsMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            Material skinMat = RoomPalette.GetOpaque(RoomPalette.GetSkinToneForHash(idHash));
            Material hairMat = RoomPalette.GetOpaque(RoomPalette.GetHairColorForHash(idHash));

            _torsoRenderer.sharedMaterial = torsoMat;
            _armLRenderer.sharedMaterial = torsoMat;
            _armRRenderer.sharedMaterial = torsoMat;
            _legLRenderer.sharedMaterial = pantsMat;
            _legRRenderer.sharedMaterial = pantsMat;
            _headRenderer.sharedMaterial = skinMat;
            _neckRenderer.sharedMaterial = skinMat;
            _hairRenderer.sharedMaterial = hairMat;
            _hairBunRenderer.sharedMaterial = hairMat;

            float fx = dto.CurrentTileX;
            float fy = dto.CurrentTileY;
            if (dto.TargetTileX.HasValue && dto.TargetTileY.HasValue && _state == EmployeeState.Walking)
            {
                int dx = Mathf.Abs(dto.TargetTileX.Value - dto.CurrentTileX);
                int dy = Mathf.Abs(dto.TargetTileY.Value - dto.CurrentTileY);
                if (dx <= 2 && dy <= 2)
                {
                    float mp = Mathf.Clamp01(dto.MoveProgress);
                    fx = Mathf.Lerp(dto.CurrentTileX, dto.TargetTileX.Value, mp);
                    fy = Mathf.Lerp(dto.CurrentTileY, dto.TargetTileY.Value, mp);
                }
            }

            Vector3 tileWorld = new Vector3((fx + 0.5f) * tileSize, 0f, (fy + 0.5f) * tileSize);
            if (!_hasPosition)
            {
                _hasPosition = true;
                _targetWorldPos = tileWorld;
                transform.position = tileWorld;
            }
            else
            {
                float jumpDist = Vector3.Distance(_targetWorldPos, tileWorld);
                if (jumpDist > tileSize * 5.0f)
                {
                    transform.position = tileWorld;
                }

                _targetWorldPos = tileWorld;
            }

            UpdateStatusBadge();
            UpdateProgressRingVisual(_state == EmployeeState.Working && _taskProgress01 >= 0f);
        }

        public void TickVisual(float deltaTime, float tileSize)
        {
            if (!_hasPosition)
            {
                return;
            }

            Vector3 currentPos = transform.position;
            float smoothRate = Mathf.Clamp01(deltaTime * 10f);
            Vector3 nextPos = Vector3.Lerp(currentPos, _targetWorldPos, smoothRate);
            nextPos.y = 0f;

            Vector3 moveDelta = nextPos - currentPos;
            moveDelta.y = 0f;
            float speed = deltaTime > 0.0001f ? moveDelta.magnitude / deltaTime : 0f;
            if (moveDelta.sqrMagnitude > 0.00003f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDelta.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, deltaTime * 12f);
            }

            transform.position = nextPos;

            bool walking = _state == EmployeeState.Walking || speed > 0.25f * tileSize;
            if (_humanoidAnimator != null && _humanoidRoot != null && _humanoidRoot.activeSelf)
            {
                _humanoidAnimator.SetFloat("Speed", walking ? 1f : 0f);
                _humanoidAnimator.SetBool("IsWorking", !walking && _state == EmployeeState.Working);
                _humanoidAnimator.SetBool("IsSitting", !walking && _state == EmployeeState.Resting);
            }
            else
            {
                float breathe = Mathf.Sin(Time.time * 3.77f + _bobPhase);
                float bobY = 0f;
                float armSwingL = 0f;
                float armSwingR = 0f;
                float legSwing = 0f;
                float headNod = 0f;
                float propSwing = 0f;
                float bodyScaleY = 1f + breathe * 0.018f;

                if (walking)
                {
                    _walkCycle += deltaTime * 11f;
                    float s = Mathf.Sin(_walkCycle + _bobPhase);
                    bobY = Mathf.Abs(s) * 0.06f;
                    armSwingL = s * 32f;
                    armSwingR = -s * 32f;
                    legSwing = s * 34f;
                    propSwing = s * 10f;
                }
                else if (_state == EmployeeState.Working)
                {
                    float t = Time.time * 7f + _bobPhase;
                    bobY = Mathf.Abs(Mathf.Sin(t)) * 0.025f;
                    if (_role == EmployeeRole.Receptionist)
                    {
                        armSwingL = -52f + Mathf.Sin(t * 2.2f) * 14f;
                        armSwingR = -52f - Mathf.Sin(t * 2.4f) * 14f;
                        headNod = 10f + Mathf.Sin(t * 1.1f) * 5f;
                    }
                    else if (_role == EmployeeRole.Housekeeper)
                    {
                        armSwingR = -48f + Mathf.Sin(t * 1.3f) * 20f;
                        armSwingL = -25f + Mathf.Sin(t * 1.3f) * 10f;
                        propSwing = Mathf.Sin(t * 1.3f) * 26f;
                    }
                    else if (_role == EmployeeRole.MaintenanceTechnician)
                    {
                        armSwingR = -68f + Mathf.Sin(t * 2.0f) * 26f;
                        propSwing = Mathf.Sin(t * 2.0f) * 32f;
                    }
                    else
                    {
                        armSwingR = -35f + Mathf.Sin(t) * 15f;
                    }
                }
                else if (_state == EmployeeState.Resting)
                {
                    bobY = -0.05f + breathe * 0.015f;
                    headNod = 14f;
                }
                else
                {
                    bobY = breathe * 0.014f;
                    armSwingL = breathe * 2.5f;
                    armSwingR = -breathe * 2.5f;
                    headNod = breathe * 2.0f;
                }

                _visualRoot.localPosition = new Vector3(0f, bobY, 0f);
                _visualRoot.localScale = new Vector3(1f, bodyScaleY, 1f);
                _armL.localRotation = Quaternion.Euler(armSwingL, 0f, -4f);
                _armR.localRotation = Quaternion.Euler(armSwingR, 0f, 4f);
                _legL.localRotation = Quaternion.Euler(legSwing, 0f, 0f);
                _legR.localRotation = Quaternion.Euler(-legSwing, 0f, 0f);
                _headPivot.localRotation = Quaternion.Euler(headNod, 0f, 0f);
                if (_propPivot != null)
                {
                    _propPivot.localRotation = Quaternion.Euler(propSwing, 0f, 0f);
                }
            }

            if (_cachedCam == null)
            {
                _cachedCam = UnityEngine.Camera.main;
            }

            if (_cachedCam != null)
            {
                Vector3 camForward = _cachedCam.transform.forward;
                Vector3 camUp = _cachedCam.transform.up;
                if (_ringRoot != null && _ringRoot.gameObject.activeSelf)
                {
                    _ringRoot.rotation = Quaternion.LookRotation(camForward, camUp);
                }

                if (_statusBadge != null && _statusBadge.gameObject.activeSelf)
                {
                    _statusBadge.transform.rotation = Quaternion.LookRotation(camForward, camUp);
                    float floatOffset = 1.18f + Mathf.Sin(Time.time * 3.5f + _bobPhase) * 0.04f;
                    _statusBadge.transform.localPosition = new Vector3(0f, floatOffset, 0f);
                }
            }
        }

        private void EnsureHumanoidPrefab(EmployeeRole role, int idHash)
        {
            string avatarName;
            switch (role)
            {
                case EmployeeRole.Receptionist:
                    avatarName = (Mathf.Abs(idHash) % 2 == 0) ? "Business_Female_01" : "Business_Male_01";
                    break;
                case EmployeeRole.Housekeeper:
                    avatarName = (Mathf.Abs(idHash) % 2 == 0) ? "Chef_Female_01" : "Business_Female_02";
                    break;
                case EmployeeRole.MaintenanceTechnician:
                    avatarName = "Security_Male_01";
                    break;
                default:
                    avatarName = "Business_Male_02";
                    break;
            }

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
            _taskProgress01 = 0f;
            if (_ringRoot != null) _ringRoot.gameObject.SetActive(false);
            if (_statusBadge != null) _statusBadge.gameObject.SetActive(false);
        }

        private void ApplyRoleAppearance(EmployeeRole role)
        {
            bool isRec = role == EmployeeRole.Receptionist || role == EmployeeRole.Security;
            bool isHk = role == EmployeeRole.Housekeeper;
            bool isMaint = role == EmployeeRole.MaintenanceTechnician;
            bool isMgr = role == EmployeeRole.HotelManager;

            _receptionCap.SetActive(isRec);
            _lapelsGroup.SetActive(isRec || isMgr);
            _managerTie.SetActive(isRec || isMgr);
            _hkApron.SetActive(isHk);
            _hkBun.SetActive(isHk);
            _hkMop.SetActive(isHk);
            _maintVest.SetActive(isMaint);
            _maintHardhat.SetActive(isMaint);
            _maintWrench.SetActive(isMaint);
        }

        private void UpdateStatusBadge()
        {
            if (_statusBadge == null)
            {
                return;
            }

            if (_lowMoraleWarning)
            {
                _statusBadge.gameObject.SetActive(true);
                _statusBadge.text = "! MORALE";
                _statusBadge.color = RoomPalette.Hex("#FF4D4D");
            }
            else if (_fatigue >= 80f && _state != EmployeeState.Resting && _state != EmployeeState.OffShift)
            {
                _statusBadge.gameObject.SetActive(true);
                _statusBadge.text = "TIRED";
                _statusBadge.color = RoomPalette.Hex("#FFA726");
            }
            else if (_state == EmployeeState.Resting)
            {
                _statusBadge.gameObject.SetActive(true);
                _statusBadge.text = "Zzz";
                _statusBadge.color = RoomPalette.Hex("#B0D8FF");
            }
            else if (_state == EmployeeState.OffShift)
            {
                _statusBadge.gameObject.SetActive(true);
                _statusBadge.text = "OFF";
                _statusBadge.color = new Color(0.82f, 0.84f, 0.86f, 0.9f);
            }
            else if (_state == EmployeeState.Working && _currentTaskType.HasValue)
            {
                _statusBadge.gameObject.SetActive(true);
                switch (_currentTaskType.Value)
                {
                    case OperationalTaskType.CheckIn:
                    case OperationalTaskType.CheckOut:
                        _statusBadge.text = "DESK";
                        _statusBadge.color = RoomPalette.Hex("#4ECDC4");
                        break;
                    case OperationalTaskType.Cleaning:
                        _statusBadge.text = "CLEAN";
                        _statusBadge.color = RoomPalette.Hex("#7AE582");
                        break;
                    case OperationalTaskType.MinorRepair:
                    case OperationalTaskType.OutOfOrderRepair:
                        _statusBadge.text = "FIX";
                        _statusBadge.color = RoomPalette.Hex("#FFD166");
                        break;
                    case OperationalTaskType.Inspection:
                        _statusBadge.text = "INSP";
                        _statusBadge.color = RoomPalette.Hex("#90E0EF");
                        break;
                    case OperationalTaskType.IncidentResponse:
                        _statusBadge.text = "HELP";
                        _statusBadge.color = RoomPalette.Hex("#FF8A65");
                        break;
                    case OperationalTaskType.Rest:
                        _statusBadge.text = "Zzz";
                        _statusBadge.color = RoomPalette.Hex("#B0D8FF");
                        break;
                    default:
                        _statusBadge.gameObject.SetActive(false);
                        break;
                }
            }
            else if (_state == EmployeeState.Walking && _currentTaskType.HasValue)
            {
                _statusBadge.gameObject.SetActive(true);
                _statusBadge.color = RoomPalette.Hex("#BEE9E8");
                switch (_currentTaskType.Value)
                {
                    case OperationalTaskType.CheckIn:
                    case OperationalTaskType.CheckOut:
                        _statusBadge.text = "->DESK";
                        break;
                    case OperationalTaskType.Cleaning:
                        _statusBadge.text = "->CLN";
                        break;
                    case OperationalTaskType.MinorRepair:
                    case OperationalTaskType.OutOfOrderRepair:
                        _statusBadge.text = "->FIX";
                        break;
                    case OperationalTaskType.Inspection:
                        _statusBadge.text = "->INSP";
                        break;
                    case OperationalTaskType.IncidentResponse:
                        _statusBadge.text = "->HELP";
                        break;
                    default:
                        _statusBadge.gameObject.SetActive(false);
                        break;
                }
            }
            else
            {
                _statusBadge.gameObject.SetActive(false);
            }
        }

        private void UpdateProgressRingVisual(bool show)
        {
            if (_ringRoot == null)
            {
                return;
            }

            _ringRoot.gameObject.SetActive(show);
            if (!show)
            {
                return;
            }

            float radius = 0.21f;
            int activeCount = Mathf.Clamp(Mathf.CeilToInt(_taskProgress01 * RingSegments) + 1, 2, RingSegments + 1);
            if (_taskProgress01 <= 0.01f)
            {
                _ringFill.positionCount = 0;
                return;
            }

            _ringFill.positionCount = activeCount;
            for (int i = 0; i < activeCount; i++)
            {
                float frac = (float)i / RingSegments;
                float angle = Mathf.PI * 0.5f - frac * Mathf.PI * 2f;
                _ringFill.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, -0.005f));
            }

            Color ringCol = _taskProgress01 > 0.75f
                ? RoomPalette.DoorConnectedColor
                : RoomPalette.AccentGoldColor;
            _ringFill.startColor = ringCol;
            _ringFill.endColor = ringCol;
        }

        private void EnsureGeometry()
        {
            if (_visualRoot != null)
            {
                return;
            }

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.50f, 0f);
            col.size = new Vector3(0.48f, 1.00f, 0.48f);
            _pickerTarget = gameObject.AddComponent<EmployeePickerTarget>();

            // Soft feathered contact shadow disc
            RoomPalette.CreateSoftShadowDisc(transform, new Vector3(0f, 0.064f, 0f), 0.25f, 0.25f, 0.28f);

            _visualRoot = new GameObject("Visual").transform;
            _visualRoot.SetParent(transform, false);

            // Tapered legs pivoted from hips
            _legL = CreateTaperedLimbPivot(_visualRoot, "LegL", new Vector3(-0.072f, 0.25f, 0f), new Vector3(0.095f, 0.25f, 0.105f), out _legLRenderer);
            _legR = CreateTaperedLimbPivot(_visualRoot, "LegR", new Vector3(0.072f, 0.25f, 0f), new Vector3(0.095f, 0.25f, 0.105f), out _legRRenderer);

            // Tapered torso (broader upper chest over trim waist)
            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Torso";
            torso.transform.SetParent(_visualRoot, false);
            torso.transform.localPosition = new Vector3(0f, 0.43f, 0f);
            torso.transform.localScale = new Vector3(0.28f, 0.34f, 0.18f);
            _torsoRenderer = torso.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(torso.GetComponent<Collider>());

            // Crisp white shirt collar ring
            var collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            collar.name = "ShirtCollar";
            collar.transform.SetParent(_visualRoot, false);
            collar.transform.localPosition = new Vector3(0f, 0.595f, 0f);
            collar.transform.localScale = new Vector3(0.18f, 0.028f, 0.15f);
            collar.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.HousekeeperApronColor);
            RoomPalette.SafeDestroy(collar.GetComponent<Collider>());

            // Neck
            var neck = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            neck.name = "Neck";
            neck.transform.SetParent(_visualRoot, false);
            neck.transform.localPosition = new Vector3(0f, 0.635f, 0f);
            neck.transform.localScale = new Vector3(0.095f, 0.045f, 0.095f);
            _neckRenderer = neck.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(neck.GetComponent<Collider>());

            // Blazer lapels (Receptionist / HotelManager)
            _lapelsGroup = new GameObject("BlazerLapels");
            _lapelsGroup.transform.SetParent(_visualRoot, false);
            Material lapelMat = RoomPalette.GetOpaque(RoomPalette.ReceptionistCapColor);
            for (int side = -1; side <= 1; side += 2)
            {
                var lapel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lapel.transform.SetParent(_lapelsGroup.transform, false);
                lapel.transform.localPosition = new Vector3(side * 0.065f, 0.51f, 0.096f);
                lapel.transform.localRotation = Quaternion.Euler(0f, 0f, side * -18f);
                lapel.transform.localScale = new Vector3(0.06f, 0.18f, 0.025f);
                lapel.GetComponent<Renderer>().sharedMaterial = lapelMat;
                RoomPalette.SafeDestroy(lapel.GetComponent<Collider>());
            }

            // Tie accent
            _managerTie = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _managerTie.name = "Tie";
            _managerTie.transform.SetParent(_visualRoot, false);
            _managerTie.transform.localPosition = new Vector3(0f, 0.45f, 0.102f);
            _managerTie.transform.localScale = new Vector3(0.048f, 0.21f, 0.02f);
            _managerTie.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.AwningRedColor);
            RoomPalette.SafeDestroy(_managerTie.GetComponent<Collider>());

            // Housekeeper pleated apron + waist sash
            _hkApron = new GameObject("PleatedApron");
            _hkApron.transform.SetParent(_visualRoot, false);
            Material apronMat = RoomPalette.GetOpaque(RoomPalette.HousekeeperApronColor);
            for (int p = -1; p <= 1; p++)
            {
                var pleat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pleat.transform.SetParent(_hkApron.transform, false);
                pleat.transform.localPosition = new Vector3(p * 0.075f, 0.32f, 0.10f);
                pleat.transform.localRotation = Quaternion.Euler(-4f, 0f, p * 4f);
                pleat.transform.localScale = new Vector3(0.085f, 0.28f, 0.028f);
                pleat.GetComponent<Renderer>().sharedMaterial = apronMat;
                RoomPalette.SafeDestroy(pleat.GetComponent<Collider>());
            }

            var sash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sash.transform.SetParent(_hkApron.transform, false);
            sash.transform.localPosition = new Vector3(0f, 0.42f, 0.004f);
            sash.transform.localScale = new Vector3(0.295f, 0.04f, 0.195f);
            sash.GetComponent<Renderer>().sharedMaterial = apronMat;
            RoomPalette.SafeDestroy(sash.GetComponent<Collider>());

            // Maintenance high-vis safety stripe + tool belt + pouch
            _maintVest = new GameObject("MaintGear");
            _maintVest.transform.SetParent(_visualRoot, false);
            Material stripeMat = RoomPalette.GetOpaque(RoomPalette.SafetyStripeColor);
            Material beltMat = RoomPalette.GetOpaque(RoomPalette.WallTrimColor);

            var hStripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hStripe.transform.SetParent(_maintVest.transform, false);
            hStripe.transform.localPosition = new Vector3(0f, 0.39f, 0f);
            hStripe.transform.localScale = new Vector3(0.295f, 0.045f, 0.195f);
            hStripe.GetComponent<Renderer>().sharedMaterial = stripeMat;
            RoomPalette.SafeDestroy(hStripe.GetComponent<Collider>());

            for (int side = -1; side <= 1; side += 2)
            {
                var vStripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                vStripe.transform.SetParent(_maintVest.transform, false);
                vStripe.transform.localPosition = new Vector3(side * 0.085f, 0.48f, 0f);
                vStripe.transform.localScale = new Vector3(0.04f, 0.18f, 0.195f);
                vStripe.GetComponent<Renderer>().sharedMaterial = stripeMat;
                RoomPalette.SafeDestroy(vStripe.GetComponent<Collider>());
            }

            var belt = GameObject.CreatePrimitive(PrimitiveType.Cube);
            belt.transform.SetParent(_maintVest.transform, false);
            belt.transform.localPosition = new Vector3(0f, 0.27f, 0f);
            belt.transform.localScale = new Vector3(0.30f, 0.05f, 0.20f);
            belt.GetComponent<Renderer>().sharedMaterial = beltMat;
            RoomPalette.SafeDestroy(belt.GetComponent<Collider>());

            var pouch = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pouch.transform.SetParent(_maintVest.transform, false);
            pouch.transform.localPosition = new Vector3(-0.155f, 0.26f, 0.05f);
            pouch.transform.localScale = new Vector3(0.06f, 0.10f, 0.09f);
            pouch.GetComponent<Renderer>().sharedMaterial = beltMat;
            RoomPalette.SafeDestroy(pouch.GetComponent<Collider>());

            // Tapered arms pivoted from shoulders
            _armL = CreateTaperedLimbPivot(_visualRoot, "ArmL", new Vector3(-0.185f, 0.56f, 0f), new Vector3(0.085f, 0.26f, 0.085f), out _armLRenderer);
            _armR = CreateTaperedLimbPivot(_visualRoot, "ArmR", new Vector3(0.185f, 0.56f, 0f), new Vector3(0.085f, 0.26f, 0.085f), out _armRRenderer);

            _propPivot = new GameObject("ToolPivot").transform;
            _propPivot.SetParent(_armR, false);
            _propPivot.localPosition = new Vector3(0f, -0.22f, 0.08f);

            // Housekeeper wooden mop handle + fanned bristle head
            _hkMop = new GameObject("Mop");
            _hkMop.transform.SetParent(_propPivot, false);
            var mopStick = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mopStick.transform.SetParent(_hkMop.transform, false);
            mopStick.transform.localPosition = new Vector3(0f, -0.02f, 0.10f);
            mopStick.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            mopStick.transform.localScale = new Vector3(0.032f, 0.30f, 0.032f);
            mopStick.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#8D6242"));
            RoomPalette.SafeDestroy(mopStick.GetComponent<Collider>());

            var ferrule = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ferrule.transform.SetParent(_hkMop.transform, false);
            ferrule.transform.localPosition = new Vector3(0f, -0.24f, 0.21f);
            ferrule.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            ferrule.transform.localScale = new Vector3(0.055f, 0.035f, 0.055f);
            ferrule.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#CBD5E1"));
            RoomPalette.SafeDestroy(ferrule.GetComponent<Collider>());

            Material bristleMat = RoomPalette.GetOpaque(RoomPalette.Hex("#F5ECC2"));
            for (int f = -1; f <= 1; f++)
            {
                var bristle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bristle.transform.SetParent(_hkMop.transform, false);
                bristle.transform.localPosition = new Vector3(f * 0.06f, -0.30f, 0.23f);
                bristle.transform.localRotation = Quaternion.Euler(10f, f * 18f, f * -16f);
                bristle.transform.localScale = new Vector3(0.065f, 0.055f, 0.14f);
                bristle.GetComponent<Renderer>().sharedMaterial = bristleMat;
                RoomPalette.SafeDestroy(bristle.GetComponent<Collider>());
            }

            // Maintenance curved jaw wrench
            _maintWrench = new GameObject("Wrench");
            _maintWrench.transform.SetParent(_propPivot, false);
            Material steelMat = RoomPalette.GetOpaque(RoomPalette.Hex("#C3CCD5"));
            var wHandle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wHandle.transform.SetParent(_maintWrench.transform, false);
            wHandle.transform.localPosition = new Vector3(0f, 0f, 0.10f);
            wHandle.transform.localScale = new Vector3(0.042f, 0.038f, 0.24f);
            wHandle.GetComponent<Renderer>().sharedMaterial = steelMat;
            RoomPalette.SafeDestroy(wHandle.GetComponent<Collider>());

            var wJawL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wJawL.transform.SetParent(_maintWrench.transform, false);
            wJawL.transform.localPosition = new Vector3(-0.045f, 0f, 0.23f);
            wJawL.transform.localRotation = Quaternion.Euler(0f, -24f, 0f);
            wJawL.transform.localScale = new Vector3(0.035f, 0.042f, 0.085f);
            wJawL.GetComponent<Renderer>().sharedMaterial = steelMat;
            RoomPalette.SafeDestroy(wJawL.GetComponent<Collider>());

            var wJawR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wJawR.transform.SetParent(_maintWrench.transform, false);
            wJawR.transform.localPosition = new Vector3(0.045f, 0f, 0.23f);
            wJawR.transform.localRotation = Quaternion.Euler(0f, 24f, 0f);
            wJawR.transform.localScale = new Vector3(0.035f, 0.042f, 0.085f);
            wJawR.GetComponent<Renderer>().sharedMaterial = steelMat;
            RoomPalette.SafeDestroy(wJawR.GetComponent<Collider>());

            // Oversized stylized head + hair + bun
            _headPivot = new GameObject("HeadPivot").transform;
            _headPivot.SetParent(_visualRoot, false);
            _headPivot.localPosition = new Vector3(0f, 0.65f, 0f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(_headPivot, false);
            head.transform.localPosition = new Vector3(0f, 0.145f, 0f);
            head.transform.localScale = new Vector3(0.32f, 0.30f, 0.30f);
            _headRenderer = head.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(head.GetComponent<Collider>());

            var hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hair.name = "Hair";
            hair.transform.SetParent(_headPivot, false);
            hair.transform.localPosition = new Vector3(0f, 0.20f, -0.025f);
            hair.transform.localScale = new Vector3(0.33f, 0.18f, 0.31f);
            _hairRenderer = hair.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(hair.GetComponent<Collider>());

            _hkBun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _hkBun.name = "HairBun";
            _hkBun.transform.SetParent(_headPivot, false);
            _hkBun.transform.localPosition = new Vector3(0f, 0.20f, -0.175f);
            _hkBun.transform.localScale = new Vector3(0.14f, 0.13f, 0.13f);
            _hairBunRenderer = _hkBun.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(_hkBun.GetComponent<Collider>());

            Material eyeMat = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            for (int side = -1; side <= 1; side += 2)
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(_headPivot, false);
                eye.transform.localPosition = new Vector3(side * 0.06f, 0.15f, 0.135f);
                eye.transform.localScale = new Vector3(0.036f, 0.038f, 0.025f);
                eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
                RoomPalette.SafeDestroy(eye.GetComponent<Collider>());
            }

            // Receptionist cap with gold emblem
            _receptionCap = new GameObject("ReceptionCap");
            _receptionCap.transform.SetParent(_headPivot, false);
            var capTop = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            capTop.transform.SetParent(_receptionCap.transform, false);
            capTop.transform.localPosition = new Vector3(0f, 0.28f, 0f);
            capTop.transform.localScale = new Vector3(0.31f, 0.06f, 0.31f);
            capTop.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.ReceptionistCapColor);
            RoomPalette.SafeDestroy(capTop.GetComponent<Collider>());

            var capBrim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            capBrim.transform.SetParent(_receptionCap.transform, false);
            capBrim.transform.localPosition = new Vector3(0f, 0.24f, 0.145f);
            capBrim.transform.localScale = new Vector3(0.24f, 0.025f, 0.12f);
            capBrim.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.ReceptionistCapColor);
            RoomPalette.SafeDestroy(capBrim.GetComponent<Collider>());

            var capBadge = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            capBadge.transform.SetParent(_receptionCap.transform, false);
            capBadge.transform.localPosition = new Vector3(0f, 0.28f, 0.15f);
            capBadge.transform.localScale = new Vector3(0.055f, 0.055f, 0.025f);
            capBadge.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            RoomPalette.SafeDestroy(capBadge.GetComponent<Collider>());

            // Maintenance brimmed yellow hard hat with crown ridge
            _maintHardhat = new GameObject("Hardhat");
            _maintHardhat.transform.SetParent(_headPivot, false);
            Material hatMat = RoomPalette.GetOpaque(RoomPalette.MaintenanceHardhatColor);
            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.transform.SetParent(_maintHardhat.transform, false);
            dome.transform.localPosition = new Vector3(0f, 0.245f, 0f);
            dome.transform.localScale = new Vector3(0.36f, 0.20f, 0.35f);
            dome.GetComponent<Renderer>().sharedMaterial = hatMat;
            RoomPalette.SafeDestroy(dome.GetComponent<Collider>());

            var ridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ridge.transform.SetParent(_maintHardhat.transform, false);
            ridge.transform.localPosition = new Vector3(0f, 0.335f, 0f);
            ridge.transform.localScale = new Vector3(0.055f, 0.045f, 0.28f);
            ridge.GetComponent<Renderer>().sharedMaterial = hatMat;
            RoomPalette.SafeDestroy(ridge.GetComponent<Collider>());

            var brim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            brim.transform.SetParent(_maintHardhat.transform, false);
            brim.transform.localPosition = new Vector3(0f, 0.215f, 0.025f);
            brim.transform.localScale = new Vector3(0.41f, 0.018f, 0.43f);
            brim.GetComponent<Renderer>().sharedMaterial = hatMat;
            RoomPalette.SafeDestroy(brim.GetComponent<Collider>());

            EnsureProgressRing();

            var badgeGo = new GameObject("StatusBadge");
            badgeGo.transform.SetParent(transform, false);
            badgeGo.transform.localPosition = new Vector3(0f, 1.26f, 0f);
            _statusBadge = badgeGo.AddComponent<TextMesh>();
            _statusBadge.font = RoomPalette.GetBuiltinFont();
            _statusBadge.fontSize = 36;
            _statusBadge.characterSize = 0.065f;
            _statusBadge.fontStyle = FontStyle.Bold;
            _statusBadge.alignment = TextAlignment.Center;
            _statusBadge.anchor = TextAnchor.MiddleCenter;
            _statusBadge.gameObject.SetActive(false);

            ApplyRoleAppearance(_role);
        }

        private void EnsureProgressRing()
        {
            if (_lineMaterial == null)
            {
                Shader sh = RoomPalette.FindUnlitShader();
                _lineMaterial = new Material(sh) { name = "Hotelium_ProgressRing" };
            }

            _ringRoot = new GameObject("TaskProgressRing").transform;
            _ringRoot.SetParent(transform, false);
            _ringRoot.localPosition = new Vector3(0f, 1.20f, 0f);

            var bgGo = new GameObject("RingBg");
            bgGo.transform.SetParent(_ringRoot, false);
            _ringBg = bgGo.AddComponent<LineRenderer>();
            ConfigureLine(_ringBg, 0.045f, new Color(0.12f, 0.14f, 0.18f, 0.78f));
            _ringBg.loop = true;
            _ringBg.positionCount = RingSegments;
            const float radius = 0.21f;
            for (int i = 0; i < RingSegments; i++)
            {
                float angle = (float)i / RingSegments * Mathf.PI * 2f;
                _ringBg.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
            }

            var fillGo = new GameObject("RingFill");
            fillGo.transform.SetParent(_ringRoot, false);
            _ringFill = fillGo.AddComponent<LineRenderer>();
            ConfigureLine(_ringFill, 0.055f, RoomPalette.DoorConnectedColor);
            _ringFill.loop = false;
            _ringFill.positionCount = 0;

            _ringRoot.gameObject.SetActive(false);
        }

        private static void ConfigureLine(LineRenderer lr, float width, Color color)
        {
            lr.sharedMaterial = _lineMaterial;
            lr.useWorldSpace = false;
            lr.startWidth = width;
            lr.endWidth = width;
            lr.startColor = color;
            lr.endColor = color;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.numCornerVertices = 2;
            lr.numCapVertices = 2;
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

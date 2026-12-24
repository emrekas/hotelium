using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Stylized Mad Games Tycoon 2 low-poly employee character:
    /// torso, oversized head, swinging arms and legs on walk cycle, role hats/aprons/props
    /// (Receptionist blazer+cap, Housekeeper teal+white apron+mop, Maintenance orange vest+hardhat+wrench),
    /// floating status badge (Zzz / !), circular world-space task progress ring, and click picker collider.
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
        private Renderer _headRenderer;
        private Renderer _armLRenderer;
        private Renderer _armRRenderer;
        private Renderer _legLRenderer;
        private Renderer _legRRenderer;

        private GameObject _receptionCap;
        private GameObject _hkApron;
        private GameObject _hkMop;
        private GameObject _maintHardhat;
        private GameObject _maintWrench;
        private GameObject _managerTie;

        private Transform _ringRoot;
        private LineRenderer _ringBg;
        private LineRenderer _ringFill;
        private TextMesh _statusBadge;
        private EmployeePickerTarget _pickerTarget;

        private Vector3 _targetWorldPos;
        private int _lastTileX = int.MinValue;
        private int _lastTileY = int.MinValue;
        private float _bobPhase;
        private float _walkCycle;
        private float _taskProgress01;
        private EmployeeState _state;
        private EmployeeRole _role;
        private bool _hasPosition;
        private bool _hasBuiltRoleProps;
        private bool _lowMoraleWarning;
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
            _taskProgress01 = Mathf.Clamp01(dto.CurrentTaskProgress01);

            if (_pickerTarget != null)
            {
                _pickerTarget.EmployeeId = dto.EmployeeId;
            }

            if (_role != dto.Role || !_hasBuiltRoleProps)
            {
                _role = dto.Role;
                _hasBuiltRoleProps = true;
                _bobPhase = Mathf.Abs(dto.EmployeeId.GetHashCode() % 628) * 0.01f;
                ApplyRoleAppearance(dto.Role);
            }

            Color uniformColor = RoomPalette.GetAgentRoleColor(dto.Role);
            if (_state == EmployeeState.OffShift || _state == EmployeeState.Resting)
            {
                uniformColor = Color.Lerp(uniformColor, new Color(0.56f, 0.58f, 0.60f, 1f), 0.38f);
            }

            Material torsoMat = RoomPalette.GetOpaque(uniformColor);
            Material pantsMat = RoomPalette.GetOpaque(RoomPalette.Hex("#2C3440"));
            Material skinMat = RoomPalette.GetOpaque(RoomPalette.Hex("#F3CEB0"));

            _torsoRenderer.sharedMaterial = torsoMat;
            _armLRenderer.sharedMaterial = torsoMat;
            _armRRenderer.sharedMaterial = torsoMat;
            _legLRenderer.sharedMaterial = pantsMat;
            _legRRenderer.sharedMaterial = pantsMat;
            _headRenderer.sharedMaterial = skinMat;

            // Compute smooth target position using MoveProgress toward TargetTile when available.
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
                _lastTileX = dto.CurrentTileX;
                _lastTileY = dto.CurrentTileY;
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
                _lastTileX = dto.CurrentTileX;
                _lastTileY = dto.CurrentTileY;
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
            float bobY = 0f;
            float armSwingL = 0f;
            float armSwingR = 0f;
            float legSwing = 0f;
            float headNod = 0f;
            float propSwing = 0f;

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
                    // Typing bob at front desk
                    armSwingL = -52f + Mathf.Sin(t * 2.2f) * 14f;
                    armSwingR = -52f - Mathf.Sin(t * 2.4f) * 14f;
                    headNod = 10f + Mathf.Sin(t * 1.1f) * 5f;
                }
                else if (_role == EmployeeRole.Housekeeper)
                {
                    // Sweeping/mopping motion
                    armSwingR = -48f + Mathf.Sin(t * 1.3f) * 20f;
                    armSwingL = -25f + Mathf.Sin(t * 1.3f) * 10f;
                    propSwing = Mathf.Sin(t * 1.3f) * 26f;
                }
                else if (_role == EmployeeRole.MaintenanceTechnician)
                {
                    // Wrench turning motion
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
                bobY = -0.05f + Mathf.Sin(Time.time * 2.2f + _bobPhase) * 0.015f;
                headNod = 14f;
            }
            else
            {
                bobY = Mathf.Sin(Time.time * 2.4f + _bobPhase) * 0.012f;
            }

            _visualRoot.localPosition = new Vector3(0f, bobY, 0f);
            _armL.localRotation = Quaternion.Euler(armSwingL, 0f, 0f);
            _armR.localRotation = Quaternion.Euler(armSwingR, 0f, 0f);
            _legL.localRotation = Quaternion.Euler(legSwing, 0f, 0f);
            _legR.localRotation = Quaternion.Euler(-legSwing, 0f, 0f);
            _headPivot.localRotation = Quaternion.Euler(headNod, 0f, 0f);
            if (_propPivot != null)
            {
                _propPivot.localRotation = Quaternion.Euler(propSwing, 0f, 0f);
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
                    float floatOffset = 1.24f + Mathf.Sin(Time.time * 3.5f + _bobPhase) * 0.04f;
                    _statusBadge.transform.localPosition = new Vector3(0f, floatOffset, 0f);
                }
            }
        }

        public void ResetState()
        {
            _hasPosition = false;
            _lastTileX = int.MinValue;
            _lastTileY = int.MinValue;
            _taskProgress01 = 0f;
            if (_ringRoot != null) _ringRoot.gameObject.SetActive(false);
            if (_statusBadge != null) _statusBadge.gameObject.SetActive(false);
        }

        private void ApplyRoleAppearance(EmployeeRole role)
        {
            _receptionCap.SetActive(role == EmployeeRole.Receptionist || role == EmployeeRole.Security);
            _hkApron.SetActive(role == EmployeeRole.Housekeeper);
            _hkMop.SetActive(role == EmployeeRole.Housekeeper);
            _maintHardhat.SetActive(role == EmployeeRole.MaintenanceTechnician);
            _maintWrench.SetActive(role == EmployeeRole.MaintenanceTechnician);
            _managerTie.SetActive(role == EmployeeRole.HotelManager || role == EmployeeRole.Receptionist);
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
                _statusBadge.text = "!";
                _statusBadge.color = RoomPalette.Hex("#FF4D4D");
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
                ? RoomPalette.Hex("#2ECC71")
                : RoomPalette.Hex("#F1C40F");
            _ringFill.startColor = ringCol;
            _ringFill.endColor = ringCol;
        }

        private void EnsureGeometry()
        {
            if (_visualRoot != null)
            {
                return;
            }

            // Pick collider & marker on root for BuildToolController raycast.
            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.50f, 0f);
            col.size = new Vector3(0.48f, 1.00f, 0.48f);
            _pickerTarget = gameObject.AddComponent<EmployeePickerTarget>();

            // Soft grounded shadow disk
            var shadow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shadow.name = "ShadowDisk";
            shadow.transform.SetParent(transform, false);
            shadow.transform.localPosition = new Vector3(0f, 0.055f, 0f);
            shadow.transform.localScale = new Vector3(0.36f, 0.008f, 0.36f);
            var sr = shadow.GetComponent<Renderer>();
            sr.sharedMaterial = RoomPalette.GetTransparent(new Color(0f, 0f, 0f, 0.28f));
            sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(shadow.GetComponent<Collider>());

            _visualRoot = new GameObject("Visual").transform;
            _visualRoot.SetParent(transform, false);

            // Legs pivoted from hips
            _legL = CreateLimbPivot(_visualRoot, "LegL", new Vector3(-0.07f, 0.24f, 0f), new Vector3(0.09f, 0.24f, 0.10f), out _legLRenderer);
            _legR = CreateLimbPivot(_visualRoot, "LegR", new Vector3(0.07f, 0.24f, 0f), new Vector3(0.09f, 0.24f, 0.10f), out _legRRenderer);

            // Torso
            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Torso";
            torso.transform.SetParent(_visualRoot, false);
            torso.transform.localPosition = new Vector3(0f, 0.42f, 0f);
            torso.transform.localScale = new Vector3(0.28f, 0.34f, 0.18f);
            _torsoRenderer = torso.GetComponent<Renderer>();
            Destroy(torso.GetComponent<Collider>());

            // Manager/Reception tie accent
            _managerTie = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _managerTie.name = "Tie";
            _managerTie.transform.SetParent(_visualRoot, false);
            _managerTie.transform.localPosition = new Vector3(0f, 0.44f, 0.095f);
            _managerTie.transform.localScale = new Vector3(0.05f, 0.20f, 0.02f);
            _managerTie.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#E74C3C"));
            Destroy(_managerTie.GetComponent<Collider>());

            // Housekeeper white apron
            _hkApron = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _hkApron.name = "Apron";
            _hkApron.transform.SetParent(_visualRoot, false);
            _hkApron.transform.localPosition = new Vector3(0f, 0.34f, 0.095f);
            _hkApron.transform.localScale = new Vector3(0.24f, 0.30f, 0.03f);
            _hkApron.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.HousekeeperApronColor);
            Destroy(_hkApron.GetComponent<Collider>());

            // Arms pivoted from shoulders
            _armL = CreateLimbPivot(_visualRoot, "ArmL", new Vector3(-0.18f, 0.56f, 0f), new Vector3(0.08f, 0.26f, 0.08f), out _armLRenderer);
            _armR = CreateLimbPivot(_visualRoot, "ArmR", new Vector3(0.18f, 0.56f, 0f), new Vector3(0.08f, 0.26f, 0.08f), out _armRRenderer);

            // Tool prop pivot attached to right arm
            _propPivot = new GameObject("ToolPivot").transform;
            _propPivot.SetParent(_armR, false);
            _propPivot.localPosition = new Vector3(0f, -0.22f, 0.08f);

            // Housekeeper Mop
            _hkMop = new GameObject("Mop");
            _hkMop.transform.SetParent(_propPivot, false);
            var mopStick = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mopStick.transform.SetParent(_hkMop.transform, false);
            mopStick.transform.localPosition = new Vector3(0f, -0.02f, 0.10f);
            mopStick.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            mopStick.transform.localScale = new Vector3(0.035f, 0.28f, 0.035f);
            mopStick.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#8D6E63"));
            Destroy(mopStick.GetComponent<Collider>());

            var mopHead = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mopHead.transform.SetParent(_hkMop.transform, false);
            mopHead.transform.localPosition = new Vector3(0f, -0.28f, 0.22f);
            mopHead.transform.localScale = new Vector3(0.18f, 0.06f, 0.12f);
            mopHead.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#F5EEC2"));
            Destroy(mopHead.GetComponent<Collider>());

            // Maintenance Wrench
            _maintWrench = new GameObject("Wrench");
            _maintWrench.transform.SetParent(_propPivot, false);
            var wHandle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wHandle.transform.SetParent(_maintWrench.transform, false);
            wHandle.transform.localPosition = new Vector3(0f, 0f, 0.10f);
            wHandle.transform.localScale = new Vector3(0.04f, 0.04f, 0.24f);
            wHandle.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#BDC3C7"));
            Destroy(wHandle.GetComponent<Collider>());

            var wHead = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wHead.transform.SetParent(_maintWrench.transform, false);
            wHead.transform.localPosition = new Vector3(0f, 0f, 0.22f);
            wHead.transform.localScale = new Vector3(0.11f, 0.05f, 0.07f);
            wHead.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.Hex("#95A5A6"));
            Destroy(wHead.GetComponent<Collider>());

            // Oversized stylized MGT2 head
            _headPivot = new GameObject("HeadPivot").transform;
            _headPivot.SetParent(_visualRoot, false);
            _headPivot.localPosition = new Vector3(0f, 0.62f, 0f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(_headPivot, false);
            head.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            head.transform.localScale = new Vector3(0.32f, 0.30f, 0.30f);
            _headRenderer = head.GetComponent<Renderer>();
            Destroy(head.GetComponent<Collider>());

            // Simple cute eyes
            Material eyeMat = RoomPalette.GetOpaque(RoomPalette.Hex("#1E2228"));
            for (int side = -1; side <= 1; side += 2)
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(_headPivot, false);
                eye.transform.localPosition = new Vector3(side * 0.06f, 0.16f, 0.135f);
                eye.transform.localScale = new Vector3(0.038f, 0.038f, 0.025f);
                eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
                Destroy(eye.GetComponent<Collider>());
            }

            // Receptionist cap
            _receptionCap = new GameObject("ReceptionCap");
            _receptionCap.transform.SetParent(_headPivot, false);
            var capTop = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            capTop.transform.SetParent(_receptionCap.transform, false);
            capTop.transform.localPosition = new Vector3(0f, 0.28f, 0f);
            capTop.transform.localScale = new Vector3(0.30f, 0.06f, 0.30f);
            capTop.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.ReceptionistCapColor);
            Destroy(capTop.GetComponent<Collider>());

            var capBrim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            capBrim.transform.SetParent(_receptionCap.transform, false);
            capBrim.transform.localPosition = new Vector3(0f, 0.24f, 0.14f);
            capBrim.transform.localScale = new Vector3(0.24f, 0.025f, 0.12f);
            capBrim.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.ReceptionistCapColor);
            Destroy(capBrim.GetComponent<Collider>());

            // Maintenance yellow hardhat
            _maintHardhat = new GameObject("Hardhat");
            _maintHardhat.transform.SetParent(_headPivot, false);
            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.transform.SetParent(_maintHardhat.transform, false);
            dome.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            dome.transform.localScale = new Vector3(0.35f, 0.19f, 0.34f);
            dome.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.MaintenanceHardhatColor);
            Destroy(dome.GetComponent<Collider>());

            var brim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            brim.transform.SetParent(_maintHardhat.transform, false);
            brim.transform.localPosition = new Vector3(0f, 0.22f, 0.01f);
            brim.transform.localScale = new Vector3(0.38f, 0.018f, 0.39f);
            brim.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.MaintenanceHardhatColor);
            Destroy(brim.GetComponent<Collider>());

            // Circular world-space task progress ring
            EnsureProgressRing();

            // Status micro-badge (Zzz / !)
            var badgeGo = new GameObject("StatusBadge");
            badgeGo.transform.SetParent(transform, false);
            badgeGo.transform.localPosition = new Vector3(0f, 1.24f, 0f);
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
                Shader sh = Shader.Find("Sprites/Default");
                if (sh == null) sh = Shader.Find("Standard");
                _lineMaterial = new Material(sh) { name = "Hotelium_ProgressRing" };
            }

            _ringRoot = new GameObject("TaskProgressRing").transform;
            _ringRoot.SetParent(transform, false);
            _ringRoot.localPosition = new Vector3(0f, 1.18f, 0f);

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
            ConfigureLine(_ringFill, 0.055f, RoomPalette.Hex("#2ECC71"));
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

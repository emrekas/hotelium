using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Sculpted low-poly sedan taxi driving along the south street lane to the hotel entrance drop-off bay:
    /// lower body with bumpers, recessed cabin, angled windshield/rear glass, 4 wheels with hubcaps,
    /// glowing yellow roof "TAXI" lightbox, headlights, red taillights, and soft contact shadow disc.
    /// </summary>
    public sealed class TaxiShuttleView : MonoBehaviour
    {
        private enum TaxiState
        {
            Hidden = 0,
            Approaching = 1,
            Paused = 2,
            Departing = 3
        }

        [SerializeField] private GuestProxyManager _guestManager;
        [SerializeField] private HotelWorldView _worldView;
        [SerializeField] private DayNightController _dayNightController;

        private GameObject _carRoot;
        private Material _headlightMat;
        private Material _signMat;
        private Material _taillightMat;
        private TaxiState _state = TaxiState.Hidden;
        private float _pauseTimer;
        private float _cooldownTimer;
        private float _currentX;

        private void Awake()
        {
            if (_guestManager == null) _guestManager = FindAnyObjectByType<GuestProxyManager>();
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();
            if (_dayNightController == null) _dayNightController = FindAnyObjectByType<DayNightController>();

            BuildTaxiModel();
            _carRoot.SetActive(false);
        }

        public void ShowParkedForCapture(Vector3 worldPos)
        {
            if (_carRoot == null)
            {
                if (_dayNightController == null) _dayNightController = FindAnyObjectByType<DayNightController>();
                BuildTaxiModel();
            }

            _carRoot.SetActive(true);
            _carRoot.transform.position = new Vector3(worldPos.x, -0.060f, worldPos.z);
            _currentX = worldPos.x;
            _state = TaxiState.Paused;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            FloorGridReadModel grid = _worldView != null ? _worldView.CurrentGrid : null;
            float bayX = grid != null ? (grid.EntranceX + 0.5f) * tileSize : 10f * tileSize;
            float gridW = grid != null ? grid.Width * tileSize : 20f * tileSize;
            float laneZ = -2.85f * tileSize;
            float spawnX = -14f * tileSize;
            float exitX = gridW + 14f * tileSize;
            float speed = 9.5f * tileSize;

            bool needTaxi = _guestManager != null && _guestManager.HasTaxiActivity;

            switch (_state)
            {
                case TaxiState.Hidden:
                    if (needTaxi && _cooldownTimer <= 0f)
                    {
                        _state = TaxiState.Approaching;
                        _currentX = spawnX;
                        _carRoot.SetActive(true);
                        _carRoot.transform.position = new Vector3(_currentX, -0.060f, laneZ);
                    }
                    break;

                case TaxiState.Approaching:
                    _currentX = Mathf.MoveTowards(_currentX, bayX, speed * Time.deltaTime);
                    _carRoot.transform.position = new Vector3(_currentX, -0.060f, laneZ);
                    if (Mathf.Abs(_currentX - bayX) < 0.05f)
                    {
                        _state = TaxiState.Paused;
                        _pauseTimer = 2.6f;
                    }
                    break;

                case TaxiState.Paused:
                    _pauseTimer -= Time.deltaTime;
                    if (_pauseTimer <= 0f && !needTaxi)
                    {
                        _state = TaxiState.Departing;
                    }
                    else if (_pauseTimer <= -1.2f)
                    {
                        _state = TaxiState.Departing;
                    }
                    break;

                case TaxiState.Departing:
                    _currentX += speed * 1.15f * Time.deltaTime;
                    _carRoot.transform.position = new Vector3(_currentX, -0.060f, laneZ);
                    if (_currentX >= exitX)
                    {
                        _state = TaxiState.Hidden;
                        _cooldownTimer = 1.5f;
                        _carRoot.SetActive(false);
                    }
                    break;
            }
        }

        private void BuildTaxiModel()
        {
            _carRoot = new GameObject("YellowTaxi");
            // Lower chassis onto asphalt (-0.060) so wheels rest flush without floating.
            _carRoot.transform.localPosition = new Vector3(0f, -0.060f, 0f);
            _carRoot.transform.SetParent(transform, false);

            // Soft grounded contact shadow disc underneath the taxi.
            RoomPalette.CreateSoftShadowDisc(_carRoot.transform, new Vector3(0f, 0.018f, 0f), 1.48f, 0.78f, 0.38f);

            GameObject taxiPrefab = Resources.Load<GameObject>("Visuals/Vehicles/TaxiPrefab");
            if (taxiPrefab != null)
            {
                GameObject instance = Instantiate(taxiPrefab, _carRoot.transform, false);
                instance.name = "TaxiMesh";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                return;
            }

            Material yellow = RoomPalette.GetOpaque(RoomPalette.AccentGoldColor);
            Material yellowShade = RoomPalette.GetOpaque(RoomPalette.Hex("#D89B22"));
            Material darkTrim = RoomPalette.GetOpaque(RoomPalette.WallCapColor);
            Material tireBlack = RoomPalette.GetOpaque(RoomPalette.Hex("#1E2228"));
            Material hubcap = RoomPalette.GetOpaque(RoomPalette.Hex("#DCE2E8"));
            Material glass = RoomPalette.GetOpaque(RoomPalette.Hex("#4B6E8A"));
            Material chrome = RoomPalette.GetOpaque(RoomPalette.Hex("#D0D7DE"));

            // Lower sedan chassis body (slightly tapered waist + hood + trunk)
            CreateBox("ChassisCore", new Vector3(0f, 0.31f, 0f), new Vector3(2.26f, 0.34f, 1.06f), yellow);
            CreateBox("LowerSkirt", new Vector3(0f, 0.16f, 0f), new Vector3(2.14f, 0.10f, 1.08f), yellowShade);
            CreateBox("HoodSlope", new Vector3(0.84f, 0.44f, 0f), new Vector3(0.62f, 0.10f, 0.96f), yellow);
            CreateBox("HoodSlopeTilt", new Vector3(0.95f, 0.41f, 0f), new Vector3(0.42f, 0.08f, 0.94f), yellow, Quaternion.Euler(0f, 0f, -10f));
            CreateBox("TrunkDeck", new Vector3(-0.88f, 0.45f, 0f), new Vector3(0.50f, 0.10f, 0.96f), yellow);

            // Chrome front & rear bumpers + radiator grille
            CreateBox("FrontBumper", new Vector3(1.16f, 0.18f, 0f), new Vector3(0.10f, 0.11f, 1.10f), chrome);
            CreateBox("RearBumper", new Vector3(-1.16f, 0.18f, 0f), new Vector3(0.10f, 0.11f, 1.10f), chrome);
            CreateBox("Grille", new Vector3(1.14f, 0.30f, 0f), new Vector3(0.05f, 0.14f, 0.50f), darkTrim);

            // Checker trim band along both sides
            CreateBox("CheckerBand", new Vector3(0f, 0.33f, 0f), new Vector3(1.94f, 0.065f, 1.08f), darkTrim);

            // Recessed cabin + roof cap + pillars
            CreateBox("CabinGlassCore", new Vector3(-0.08f, 0.61f, 0f), new Vector3(1.06f, 0.27f, 0.88f), glass);
            CreateBox("CabinRoof", new Vector3(-0.10f, 0.76f, 0f), new Vector3(1.00f, 0.07f, 0.88f), yellow);
            CreateBox("WindowPillarMid", new Vector3(-0.08f, 0.62f, 0f), new Vector3(0.08f, 0.28f, 0.91f), yellowShade);

            // Angled windshield & rear glass
            CreateBox("Windshield", new Vector3(0.49f, 0.60f, 0f), new Vector3(0.07f, 0.34f, 0.82f), glass, Quaternion.Euler(0f, 0f, 30f));
            CreateBox("RearWindow", new Vector3(-0.65f, 0.60f, 0f), new Vector3(0.07f, 0.34f, 0.82f), glass, Quaternion.Euler(0f, 0f, -28f));

            // Side wing mirrors
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBox("SideMirror", new Vector3(0.44f, 0.50f, side * 0.56f), new Vector3(0.09f, 0.08f, 0.11f), yellowShade);
            }

            // Yellow roof "TAXI" lightbox
            _signMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#FFE87C"),
                RoomPalette.Hex("#FFD147"),
                0.35f,
                "TaxiRoofSign");
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    _signMat,
                    new Color(1.6f, 1.25f, 0.42f, 1f),
                    RoomPalette.Hex("#FFF1B8"),
                    RoomPalette.Hex("#FFE270"));
            }

            CreateBox("TaxiSignBase", new Vector3(-0.08f, 0.81f, 0f), new Vector3(0.26f, 0.04f, 0.46f), darkTrim);
            CreateBox("TaxiSignBox", new Vector3(-0.08f, 0.88f, 0f), new Vector3(0.22f, 0.12f, 0.40f), _signMat);

            // 4 dark wheels with bright silver hubcaps
            float[] wx = { -0.68f, 0.68f };
            float[] wz = { -0.53f, 0.53f };
            for (int ix = 0; ix < wx.Length; ix++)
            {
                for (int iz = 0; iz < wz.Length; iz++)
                {
                    float zSign = wz[iz] < 0f ? -1f : 1f;
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = "Wheel";
                    wheel.transform.SetParent(_carRoot.transform, false);
                    wheel.transform.localPosition = new Vector3(wx[ix], 0.16f, wz[iz]);
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    wheel.transform.localScale = new Vector3(0.32f, 0.09f, 0.32f);
                    wheel.GetComponent<Renderer>().sharedMaterial = tireBlack;
                    RoomPalette.SafeDestroy(wheel.GetComponent<Collider>());

                    var cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    cap.name = "Hubcap";
                    cap.transform.SetParent(_carRoot.transform, false);
                    cap.transform.localPosition = new Vector3(wx[ix], 0.16f, wz[iz] + zSign * 0.065f);
                    cap.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    cap.transform.localScale = new Vector3(0.18f, 0.03f, 0.18f);
                    cap.GetComponent<Renderer>().sharedMaterial = hubcap;
                    RoomPalette.SafeDestroy(cap.GetComponent<Collider>());
                }
            }

            // Glowing headlights + red taillights
            _headlightMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#FFF4C8"),
                new Color(1.4f, 1.15f, 0.65f, 1f),
                0.2f,
                "TaxiHeadlights");
            _taillightMat = RoomPalette.CreateDynamicEmissiveMaterial(
                RoomPalette.Hex("#E74C3C"),
                new Color(1.5f, 0.22f, 0.16f, 1f),
                0.25f,
                "TaxiTaillights");
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(
                    _headlightMat,
                    new Color(1.6f, 1.35f, 0.72f, 1f),
                    RoomPalette.Hex("#F5F0DA"),
                    RoomPalette.Hex("#FFF7C8"));
                _dayNightController.RegisterGlowMaterial(
                    _taillightMat,
                    new Color(1.7f, 0.25f, 0.18f, 1f),
                    RoomPalette.Hex("#C0392B"),
                    RoomPalette.Hex("#FF5E4D"));
            }

            for (int side = -1; side <= 1; side += 2)
            {
                CreateBox("Headlight", new Vector3(1.14f, 0.31f, side * 0.36f), new Vector3(0.05f, 0.11f, 0.20f), _headlightMat);
                CreateBox("Taillight", new Vector3(-1.14f, 0.31f, side * 0.36f), new Vector3(0.05f, 0.11f, 0.20f), _taillightMat);
            }
        }

        private void CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(_carRoot.transform, false);
            go.transform.localPosition = pos;
            if (rot.HasValue)
            {
                go.transform.localRotation = rot.Value;
            }
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            RoomPalette.SafeDestroy(go.GetComponent<Collider>());
        }

        private void OnDestroy()
        {
            if (_dayNightController != null)
            {
                _dayNightController.UnregisterGlowMaterial(_headlightMat);
                _dayNightController.UnregisterGlowMaterial(_signMat);
                _dayNightController.UnregisterGlowMaterial(_taillightMat);
            }

            if (_headlightMat != null) RoomPalette.SafeDestroy(_headlightMat);
            if (_signMat != null) RoomPalette.SafeDestroy(_signMat);
            if (_taillightMat != null) RoomPalette.SafeDestroy(_taillightMat);
        }
    }
}

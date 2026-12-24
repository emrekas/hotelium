using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Low-poly yellow taxi driving along the south street lane to the hotel entrance drop-off bay
    /// whenever guests are arriving by taxi or leaving to catch a taxi.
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
                        _carRoot.transform.position = new Vector3(_currentX, 0f, laneZ);
                    }
                    break;

                case TaxiState.Approaching:
                    _currentX = Mathf.MoveTowards(_currentX, bayX, speed * Time.deltaTime);
                    _carRoot.transform.position = new Vector3(_currentX, 0f, laneZ);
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
                        // Don't park forever if continuous stream of guests queues up.
                        _state = TaxiState.Departing;
                    }
                    break;

                case TaxiState.Departing:
                    _currentX += speed * 1.15f * Time.deltaTime;
                    _carRoot.transform.position = new Vector3(_currentX, 0f, laneZ);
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
            _carRoot.transform.SetParent(transform, false);

            Material yellow = RoomPalette.GetOpaque(RoomPalette.Hex("#F4C430"));
            Material black = RoomPalette.GetOpaque(RoomPalette.Hex("#20242A"));
            Material window = RoomPalette.GetOpaque(RoomPalette.Hex("#4A6B82"));
            Material white = RoomPalette.GetOpaque(Color.white);
            Material tailRed = RoomPalette.GetOpaque(RoomPalette.Hex("#E74C3C"));

            // Lower chassis body
            CreateBox("Chassis", new Vector3(0f, 0.30f, 0f), new Vector3(2.2f, 0.38f, 1.05f), yellow);
            // Upper cabin
            CreateBox("Cabin", new Vector3(-0.08f, 0.62f, 0f), new Vector3(1.18f, 0.34f, 0.92f), yellow);
            // Windows
            CreateBox("Windshield", new Vector3(0.49f, 0.61f, 0f), new Vector3(0.08f, 0.25f, 0.80f), window);
            CreateBox("RearWindow", new Vector3(-0.66f, 0.61f, 0f), new Vector3(0.08f, 0.25f, 0.80f), window);
            CreateBox("SideWindows", new Vector3(-0.08f, 0.61f, 0f), new Vector3(0.95f, 0.22f, 0.95f), window);

            // Roof TAXI sign
            CreateBox("TaxiSign", new Vector3(-0.05f, 0.85f, 0f), new Vector3(0.32f, 0.14f, 0.44f), white);
            // Side checker trim strip
            CreateBox("CheckerBand", new Vector3(0f, 0.34f, 0f), new Vector3(2.0f, 0.07f, 1.07f), black);

            // 4 Wheels
            float[] wx = { -0.68f, 0.68f };
            float[] wz = { -0.52f, 0.52f };
            for (int ix = 0; ix < wx.Length; ix++)
            {
                for (int iz = 0; iz < wz.Length; iz++)
                {
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = "Wheel";
                    wheel.transform.SetParent(_carRoot.transform, false);
                    wheel.transform.localPosition = new Vector3(wx[ix], 0.16f, wz[iz]);
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    wheel.transform.localScale = new Vector3(0.32f, 0.09f, 0.32f);
                    wheel.GetComponent<Renderer>().sharedMaterial = black;
                    Destroy(wheel.GetComponent<Collider>());
                }
            }

            // Headlights (glow softly at dusk/night)
            _headlightMat = RoomPalette.CreateDynamicEmissiveMaterial(
                new Color(1f, 0.95f, 0.72f, 1f),
                new Color(1.2f, 1.0f, 0.55f, 1f),
                0f,
                "TaxiHeadlights");
            if (_dayNightController != null)
            {
                _dayNightController.RegisterGlowMaterial(_headlightMat, new Color(1.25f, 1.05f, 0.55f, 1f));
            }

            for (int side = -1; side <= 1; side += 2)
            {
                var hl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hl.transform.SetParent(_carRoot.transform, false);
                hl.transform.localPosition = new Vector3(1.11f, 0.30f, side * 0.34f);
                hl.transform.localScale = new Vector3(0.05f, 0.12f, 0.18f);
                hl.GetComponent<Renderer>().sharedMaterial = _headlightMat;
                Destroy(hl.GetComponent<Collider>());

                CreateBox("Taillight", new Vector3(-1.11f, 0.30f, side * 0.34f), new Vector3(0.05f, 0.12f, 0.18f), tailRed);
            }
        }

        private void CreateBox(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(_carRoot.transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(go.GetComponent<Collider>());
        }

        private void OnDestroy()
        {
            if (_headlightMat != null)
            {
                Destroy(_headlightMat);
            }
        }
    }
}

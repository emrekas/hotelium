using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Low-poly doorway marker positioned cleanly on the shared edge between a room tile and its adjacent tile.
    /// Tinted green when connected to Reception, red when disconnected/unreachable.
    /// </summary>
    public sealed class DoorView : MonoBehaviour
    {
        private Renderer _statusPanelRenderer;
        private Renderer _frameLeftRenderer;
        private Renderer _frameRightRenderer;
        private Transform _geometryRoot;

        public void Configure(DoorDto door, float tileSize, bool isConnected)
        {
            EnsureGeometry();

            Vector3 edgeCenter = new Vector3((door.RoomEdgeX + 0.5f) * tileSize, 0f, (door.RoomEdgeY + 0.5f) * tileSize);
            Vector3 adjCenter = new Vector3((door.AdjacentX + 0.5f) * tileSize, 0f, (door.AdjacentY + 0.5f) * tileSize);
            Vector3 boundary = (edgeCenter + adjCenter) * 0.5f;
            Vector3 dir = (adjCenter - edgeCenter).normalized;

            transform.position = new Vector3(boundary.x, 0.04f, boundary.z);
            transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            _geometryRoot.localScale = new Vector3(tileSize, 1f, 1f);

            Color tint = isConnected ? RoomPalette.DoorConnectedColor : RoomPalette.DoorDisconnectedColor;
            _statusPanelRenderer.sharedMaterial = RoomPalette.GetOpaque(tint);
            _frameLeftRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.DoorFrameColor);
            _frameRightRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.DoorFrameColor);
        }

        private void EnsureGeometry()
        {
            if (_geometryRoot != null)
            {
                return;
            }

            _geometryRoot = new GameObject("DoorGeometry").transform;
            _geometryRoot.SetParent(transform, false);

            // Threshold strip tinted green/red for connectivity clarity.
            var threshold = GameObject.CreatePrimitive(PrimitiveType.Cube);
            threshold.name = "DoorThreshold";
            threshold.transform.SetParent(_geometryRoot, false);
            threshold.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            threshold.transform.localScale = new Vector3(0.68f, 0.06f, 0.22f);
            _statusPanelRenderer = threshold.GetComponent<Renderer>();
            Destroy(threshold.GetComponent<Collider>());

            // Low-poly side jambs framing the carved doorway.
            var left = GameObject.CreatePrimitive(PrimitiveType.Cube);
            left.name = "DoorJamb_L";
            left.transform.SetParent(_geometryRoot, false);
            left.transform.localPosition = new Vector3(-0.34f, 0.34f, 0f);
            left.transform.localScale = new Vector3(0.08f, 0.68f, 0.16f);
            _frameLeftRenderer = left.GetComponent<Renderer>();
            Destroy(left.GetComponent<Collider>());

            var right = GameObject.CreatePrimitive(PrimitiveType.Cube);
            right.name = "DoorJamb_R";
            right.transform.SetParent(_geometryRoot, false);
            right.transform.localPosition = new Vector3(0.34f, 0.34f, 0f);
            right.transform.localScale = new Vector3(0.08f, 0.68f, 0.16f);
            _frameRightRenderer = right.GetComponent<Renderer>();
            Destroy(right.GetComponent<Collider>());
        }
    }
}

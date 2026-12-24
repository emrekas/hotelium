using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Low-poly doorway with wooden frame, lintel, threshold status strip, and a thin hinged door leaf
    /// that swings slightly open when connected/active for clear architectural readability.
    /// </summary>
    public sealed class DoorView : MonoBehaviour
    {
        private Renderer _statusPanelRenderer;
        private Renderer _frameLeftRenderer;
        private Renderer _frameRightRenderer;
        private Renderer _lintelRenderer;
        private Transform _hingePivot;
        private Renderer _leafRenderer;
        private Transform _geometryRoot;

        public void Configure(DoorDto door, float tileSize, bool isConnected)
        {
            Configure(door, tileSize, isConnected, isConnected);
        }

        public void Configure(DoorDto door, float tileSize, bool isConnected, bool swingOpen)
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
            _lintelRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.DoorFrameColor);
            _leafRenderer.sharedMaterial = RoomPalette.GetOpaque(RoomPalette.DoorLeafColor);

            float openAngle = swingOpen ? -34f : 0f;
            _hingePivot.localRotation = Quaternion.Euler(0f, openAngle, 0f);
        }

        private void EnsureGeometry()
        {
            if (_geometryRoot != null)
            {
                return;
            }

            _geometryRoot = new GameObject("DoorGeometry").transform;
            _geometryRoot.SetParent(transform, false);

            // Threshold strip tinted green/red for connectivity clarity (world y = 0.040..0.062, above corridor 0.036 and room 0.056).
            var threshold = GameObject.CreatePrimitive(PrimitiveType.Cube);
            threshold.name = "DoorThreshold";
            threshold.transform.SetParent(_geometryRoot, false);
            threshold.transform.localPosition = new Vector3(0f, 0.011f, 0f);
            threshold.transform.localScale = new Vector3(0.70f, 0.022f, 0.22f);
            _statusPanelRenderer = threshold.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(threshold.GetComponent<Collider>());

            // Side jambs framing the carved doorway (world y = 0.062..0.722, zero overlap with threshold or lintel).
            var left = GameObject.CreatePrimitive(PrimitiveType.Cube);
            left.name = "DoorJamb_L";
            left.transform.SetParent(_geometryRoot, false);
            left.transform.localPosition = new Vector3(-0.34f, 0.352f, 0f);
            left.transform.localScale = new Vector3(0.08f, 0.66f, 0.16f);
            _frameLeftRenderer = left.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(left.GetComponent<Collider>());

            var right = GameObject.CreatePrimitive(PrimitiveType.Cube);
            right.name = "DoorJamb_R";
            right.transform.SetParent(_geometryRoot, false);
            right.transform.localPosition = new Vector3(0.34f, 0.352f, 0f);
            right.transform.localScale = new Vector3(0.08f, 0.66f, 0.16f);
            _frameRightRenderer = right.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(right.GetComponent<Collider>());

            // Top lintel header bar resting cleanly atop jambs (world y = 0.722..0.790).
            var lintel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lintel.name = "DoorLintel";
            lintel.transform.SetParent(_geometryRoot, false);
            lintel.transform.localPosition = new Vector3(0f, 0.716f, 0f);
            lintel.transform.localScale = new Vector3(0.76f, 0.068f, 0.18f);
            _lintelRenderer = lintel.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(lintel.GetComponent<Collider>());

            // Hinged door leaf + tiny brass knob (world y = 0.068..0.716, clears threshold cleanly).
            _hingePivot = new GameObject("DoorHinge").transform;
            _hingePivot.SetParent(_geometryRoot, false);
            _hingePivot.localPosition = new Vector3(-0.29f, 0f, 0f);

            var leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = "DoorLeaf";
            leaf.transform.SetParent(_hingePivot, false);
            leaf.transform.localPosition = new Vector3(0.29f, 0.352f, 0f);
            leaf.transform.localScale = new Vector3(0.56f, 0.648f, 0.05f);
            _leafRenderer = leaf.GetComponent<Renderer>();
            RoomPalette.SafeDestroy(leaf.GetComponent<Collider>());

            var knob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            knob.name = "DoorKnob";
            knob.transform.SetParent(_hingePivot, false);
            knob.transform.localPosition = new Vector3(0.49f, 0.32f, -0.045f);
            knob.transform.localScale = new Vector3(0.055f, 0.055f, 0.055f);
            knob.GetComponent<Renderer>().sharedMaterial = RoomPalette.GetOpaque(RoomPalette.BrassColor);
            RoomPalette.SafeDestroy(knob.GetComponent<Collider>());
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    public static class VisualPrefabLibrary
    {
        private static readonly Dictionary<string, GameObject> Cache = new Dictionary<string, GameObject>();

        public static GameObject GetPrefab(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            if (Cache.TryGetValue(key, out GameObject cached) && cached != null)
            {
                return cached;
            }

            GameObject loaded = Resources.Load<GameObject>("Visuals/" + key);
            if (loaded != null)
            {
                Cache[key] = loaded;
            }

            return loaded;
        }

        public static GameObject TrySpawn(
            string key,
            Transform parent,
            Vector3 localPos,
            Quaternion localRot,
            Vector3? scaleMul = null)
        {
            GameObject prefab = GetPrefab(key);
            if (prefab == null)
            {
                return null;
            }

            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.name = key.Replace("/", "_");
            instance.transform.localPosition = localPos;
            instance.transform.localRotation = localRot;
            if (scaleMul.HasValue)
            {
                instance.transform.localScale = Vector3.Scale(instance.transform.localScale, scaleMul.Value);
            }

            foreach (Collider col in instance.GetComponentsInChildren<Collider>(true))
            {
                RoomPalette.SafeDestroy(col);
            }

            return instance;
        }
    }
}

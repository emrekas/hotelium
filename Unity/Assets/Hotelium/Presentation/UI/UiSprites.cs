using System.Collections.Generic;
using UnityEngine;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Runtime-generated anti-aliased 9-slice sprites (rounded cards, outlines,
    /// glossy buttons, pills, circles, drop shadows, accent stripes, and vertical sheen).
    /// Zero external texture assets required; all sprites are cached by key.
    /// </summary>
    public static class UiSprites
    {
        private static readonly Dictionary<int, Sprite> RoundedCardCache = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> RoundedOutlineCache = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> RoundedButtonCache = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> PillCache = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> DropShadowCache = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> AccentStripeCache = new Dictionary<int, Sprite>();

        private static Sprite _circle;
        private static Sprite _circleOutline;
        private static Sprite _verticalSheen;

        public static Sprite RoundedCard(int radiusPx = 10)
        {
            int r = Mathf.Clamp(radiusPx, 2, 24);
            if (RoundedCardCache.TryGetValue(r, out Sprite cached) && cached != null)
            {
                return cached;
            }

            int border = r + 2;
            int size = border * 2 + 12;
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            float innerHalf = half - 1f - r;

            for (int y = 0; y < size; y++)
            {
                float py = (y + 0.5f) - half;
                // Gentle enamel top-to-bottom sheen so panels feel like physical game plaques.
                float v = (y + 0.5f) / size;
                float shade = Mathf.Lerp(0.91f, 1.0f, Mathf.SmoothStep(0f, 1f, v));

                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) - half;
                    float d = SdRoundedBox(px, py, innerHalf, innerHalf, r);
                    float a = Mathf.Clamp01(0.5f - d);

                    byte localRgb = ToByte(shade);
                    if (v > 0.80f && d < -0.5f && d > -2.0f)
                    {
                        localRgb = ToByte(Mathf.Clamp01(shade + 0.08f));
                    }

                    pixels[y * size + x] = new Color32(localRgb, localRgb, localRgb, ToByte(a));
                }
            }

            Sprite sprite = CreateSlicedSprite("Hotelium_UiRoundedCard_" + r, size, size, pixels, border);
            RoundedCardCache[r] = sprite;
            return sprite;
        }

        public static Sprite RoundedOutline(int radiusPx = 10, int thicknessPx = 2)
        {
            int r = Mathf.Clamp(radiusPx, 2, 24);
            int t = Mathf.Clamp(thicknessPx, 1, 6);
            int key = (r << 8) | t;
            if (RoundedOutlineCache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            int border = r + t + 2;
            int size = border * 2 + 8;
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            float innerHalf = half - 1f - r;

            for (int y = 0; y < size; y++)
            {
                float py = (y + 0.5f) - half;
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) - half;
                    float d = SdRoundedBox(px, py, innerHalf, innerHalf, r);
                    float outerA = Mathf.Clamp01(0.5f - d);
                    // Overlap slightly inward (+0.45) so inset rounded fills never leave corner pinholes.
                    float innerA = Mathf.Clamp01(d + t + 0.45f);
                    float a = outerA * innerA;
                    pixels[y * size + x] = new Color32(255, 255, 255, ToByte(a));
                }
            }

            Sprite sprite = CreateSlicedSprite("Hotelium_UiRoundedOutline_" + r + "_" + t, size, size, pixels, border);
            RoundedOutlineCache[key] = sprite;
            return sprite;
        }

        public static Sprite RoundedButton(int radiusPx = 7)
        {
            int r = Mathf.Clamp(radiusPx, 2, 20);
            if (RoundedButtonCache.TryGetValue(r, out Sprite cached) && cached != null)
            {
                return cached;
            }

            int border = r + 2;
            int size = Mathf.Max(border * 2 + 12, 32);
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            float innerHalf = half - 1f - r;

            for (int y = 0; y < size; y++)
            {
                float py = (y + 0.5f) - half;
                // Unity Texture2D y=0 is bottom, y=size-1 is top.
                float v = (y + 0.5f) / size;
                // Chunky 3D-beveled game button sheen: glossy upper half, tactile lower body.
                float shade = Mathf.Lerp(0.80f, 1.0f, Mathf.SmoothStep(0f, 1f, v));
                if (v > 0.50f)
                {
                    float sheen = Mathf.SmoothStep(0.50f, 0.90f, v) * 0.09f;
                    shade = Mathf.Clamp01(shade + sheen);
                }

                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) - half;
                    float d = SdRoundedBox(px, py, innerHalf, innerHalf, r);
                    float a = Mathf.Clamp01(0.5f - d);

                    float localShade = shade;
                    // Physical 3D underside lip along the bottom edge.
                    if (v < 0.16f && d < -0.5f && d > -4.2f)
                    {
                        localShade *= 0.60f;
                    }
                    // Bright crisp top specular bevel rim.
                    else if (v > 0.78f && d < -0.5f && d > -2.8f)
                    {
                        localShade = Mathf.Clamp01(shade + 0.20f);
                    }

                    byte localRgb = ToByte(localShade);
                    pixels[y * size + x] = new Color32(localRgb, localRgb, localRgb, ToByte(a));
                }
            }

            Sprite sprite = CreateSlicedSprite("Hotelium_UiRoundedBtn_" + r, size, size, pixels, border);
            RoundedButtonCache[r] = sprite;
            return sprite;
        }

        public static Sprite Pill(int radiusPx = 12)
        {
            int r = Mathf.Clamp(radiusPx, 2, 24);
            if (PillCache.TryGetValue(r, out Sprite cached) && cached != null)
            {
                return cached;
            }

            int height = r * 2 + 2;
            int width = r * 2 + 8;
            var pixels = new Color32[width * height];
            float halfW = width * 0.5f;
            float halfH = height * 0.5f;
            float innerHalfW = halfW - 1f - r;
            float innerHalfH = Mathf.Max(0f, halfH - 1f - r);

            for (int y = 0; y < height; y++)
            {
                float py = (y + 0.5f) - halfH;
                for (int x = 0; x < width; x++)
                {
                    float px = (x + 0.5f) - halfW;
                    float d = SdRoundedBox(px, py, innerHalfW, innerHalfH, r);
                    float a = Mathf.Clamp01(0.5f - d);
                    pixels[y * width + x] = new Color32(255, 255, 255, ToByte(a));
                }
            }

            Sprite sprite = CreateSlicedSprite("Hotelium_UiPill_" + r, width, height, pixels, r + 1, r);
            PillCache[r] = sprite;
            return sprite;
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle != null)
                {
                    return _circle;
                }

                const int size = 64;
                var pixels = new Color32[size * size];
                float half = size * 0.5f;
                float radius = half - 2f;

                for (int y = 0; y < size; y++)
                {
                    float py = (y + 0.5f) - half;
                    for (int x = 0; x < size; x++)
                    {
                        float px = (x + 0.5f) - half;
                        float d = Mathf.Sqrt(px * px + py * py) - radius;
                        float a = Mathf.Clamp01(0.5f - d);
                        pixels[y * size + x] = new Color32(255, 255, 255, ToByte(a));
                    }
                }

                _circle = CreateFullSprite("Hotelium_UiCircle", size, size, pixels);
                return _circle;
            }
        }

        public static Sprite CircleOutline
        {
            get
            {
                if (_circleOutline != null)
                {
                    return _circleOutline;
                }

                const int size = 64;
                const float stroke = 5.5f;
                var pixels = new Color32[size * size];
                float half = size * 0.5f;
                float radius = half - 4f;

                for (int y = 0; y < size; y++)
                {
                    float py = (y + 0.5f) - half;
                    for (int x = 0; x < size; x++)
                    {
                        float px = (x + 0.5f) - half;
                        float d = Mathf.Sqrt(px * px + py * py) - radius;
                        float outerA = Mathf.Clamp01(0.5f - d);
                        float innerA = Mathf.Clamp01(d + stroke + 0.5f);
                        pixels[y * size + x] = new Color32(255, 255, 255, ToByte(outerA * innerA));
                    }
                }

                _circleOutline = CreateFullSprite("Hotelium_UiCircleOutline", size, size, pixels);
                return _circleOutline;
            }
        }

        /// <summary>
        /// Soft dark outer shadow with transparent interior cutout so it can safely sit as a child
        /// of a panel without darkening translucent fills or adding layout siblings.
        /// </summary>
        public static Sprite DropShadow(int radiusPx = 12, int blurPx = 10)
        {
            int r = Mathf.Clamp(radiusPx, 2, 24);
            int b = Mathf.Clamp(blurPx, 4, 24);
            int key = (r << 8) | b;
            if (DropShadowCache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            int border = r + b + 2;
            int size = border * 2 + 8;
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            float innerHalf = half - b - r;

            for (int y = 0; y < size; y++)
            {
                float py = (y + 0.5f) - half;
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) - half;
                    float d = SdRoundedBox(px, py, innerHalf, innerHalf, r);
                    float a = 0f;
                    if (d > -1.0f)
                    {
                        float t = Mathf.Clamp01(d / b);
                        float falloff = (1f - t) * (1f - t);
                        // Smooth fade-in across the inner 1px seam to avoid harsh shadow cutout edges.
                        float edgeMask = Mathf.Clamp01((d + 1.0f) / 1.5f);
                        a = falloff * edgeMask * 0.62f;
                    }

                    pixels[y * size + x] = new Color32(0, 0, 0, ToByte(a));
                }
            }

            Sprite sprite = CreateSlicedSprite("Hotelium_UiDropShadow_" + r + "_" + b, size, size, pixels, border);
            DropShadowCache[key] = sprite;
            return sprite;
        }

        public static Sprite AccentStripe(int radiusPx = 4)
        {
            int r = Mathf.Clamp(radiusPx, 1, 12);
            if (AccentStripeCache.TryGetValue(r, out Sprite cached) && cached != null)
            {
                return cached;
            }

            int size = r * 2 + 6;
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            float innerHalf = half - 0.5f - r;

            for (int y = 0; y < size; y++)
            {
                float py = (y + 0.5f) - half;
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) - half;
                    float d = SdRoundedBox(px, py, innerHalf, innerHalf, r);
                    float a = Mathf.Clamp01(0.5f - d);
                    pixels[y * size + x] = new Color32(255, 255, 255, ToByte(a));
                }
            }

            Sprite sprite = CreateSlicedSprite("Hotelium_UiAccentStripe_" + r, size, size, pixels, r + 1);
            AccentStripeCache[r] = sprite;
            return sprite;
        }

        /// <summary>
        /// Vertical white highlight fading from opaque at the top to transparent at the bottom.
        /// </summary>
        public static Sprite VerticalSheen
        {
            get
            {
                if (_verticalSheen != null)
                {
                    return _verticalSheen;
                }

                const int width = 4;
                const int height = 32;
                var pixels = new Color32[width * height];
                for (int y = 0; y < height; y++)
                {
                    float v = (y + 0.5f) / height;
                    float a = v * v;
                    byte ab = ToByte(a);
                    for (int x = 0; x < width; x++)
                    {
                        pixels[y * width + x] = new Color32(255, 255, 255, ab);
                    }
                }

                _verticalSheen = CreateFullSprite("Hotelium_UiVerticalSheen", width, height, pixels);
                return _verticalSheen;
            }
        }

        private static float SdRoundedBox(float px, float py, float halfW, float halfH, float r)
        {
            float qx = Mathf.Abs(px) - Mathf.Max(0f, halfW);
            float qy = Mathf.Abs(py) - Mathf.Max(0f, halfH);
            float outX = Mathf.Max(qx, 0f);
            float outY = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(outX * outX + outY * outY) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static Sprite CreateSlicedSprite(string name, int width, int height, Color32[] pixels, int borderXY)
        {
            return CreateSlicedSprite(name, width, height, pixels, borderXY, borderXY);
        }

        private static Sprite CreateSlicedSprite(string name, int width, int height, Color32[] pixels, int borderX, int borderY)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(pixels);
            tex.Apply(false, true);

            return Sprite.Create(
                tex,
                new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(borderX, borderY, borderX, borderY));
        }

        private static Sprite CreateFullSprite(string name, int width, int height, Color32[] pixels)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(pixels);
            tex.Apply(false, true);

            return Sprite.Create(
                tex,
                new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
        }

        private static byte ToByte(float v)
        {
            return (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);
        }
    }
}

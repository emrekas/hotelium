using System;
using System.Collections.Generic;
using Hotelium.Application.Queries;
using UnityEngine;

namespace Hotelium.Presentation.UI
{
    public struct ChartBounds
    {
        public float MinValue;
        public float MaxValue;
        public int FirstDay;
        public int LastDay;
        public int PointCount;
    }

    /// <summary>
    /// Procedural anti-aliased Texture2D chart renderer for executive tycoon dashboards:
    /// 1) Multi-line/area chart (Revenue vs Expenses vs Net Profit) with subtle gridlines.
    /// 2) Occupancy % vertical bar sparkline with color-graded performance bands.
    /// Zero external charting packages required.
    /// </summary>
    public static class UiChartBuilder
    {
        private static readonly Color PlotBg = new Color(0.043f, 0.067f, 0.110f, 1.0f);
        private static readonly Color GridLine = new Color(0.153f, 0.212f, 0.294f, 0.55f);
        private static readonly Color ZeroLine = new Color(0.392f, 0.455f, 0.545f, 0.70f);
        private static readonly Color RevenueColor = new Color(0.133f, 0.773f, 0.369f, 1.0f);
        private static readonly Color ExpensesColor = new Color(0.957f, 0.247f, 0.369f, 1.0f);
        private static readonly Color ProfitColor = new Color(0.961f, 0.718f, 0.231f, 1.0f);
        private static readonly Color OccMidColor = new Color(0.231f, 0.510f, 0.965f, 1.0f);
        private static readonly Color TrackBarColor = new Color(0.118f, 0.173f, 0.259f, 0.45f);

        public static Texture2D EnsureTexture(Texture2D existing, int width, int height, string name)
        {
            if (existing != null && existing.width == width && existing.height == height)
            {
                return existing;
            }

            if (existing != null)
            {
                UnityEngine.Object.Destroy(existing);
            }

            return new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
        }

        public static ChartBounds RenderFinancialLineChart(
            Texture2D tex,
            IReadOnlyList<DailyFinancialSnapshotDto> snapshots,
            int maxDays)
        {
            int w = tex.width;
            int h = tex.height;
            var pixels = new Color32[w * h];
            Color32 bg32 = PlotBg;
            for (int i = 0; i < pixels.Length; i++) pixels[i] = bg32;

            const int padL = 8;
            const int padR = 8;
            const int padT = 10;
            const int padB = 10;
            float plotW = Mathf.Max(1f, w - padL - padR);
            float plotH = Mathf.Max(1f, h - padT - padB);

            // Subtle horizontal gridlines (4 divisions)
            for (int g = 0; g <= 4; g++)
            {
                int gy = Mathf.RoundToInt(padB + plotH * (g / 4f));
                DrawHLine(pixels, w, h, padL, w - padR - 1, gy, GridLine, g == 0 || g == 4 ? 1f : 0.7f);
            }

            int total = snapshots != null ? snapshots.Count : 0;
            if (total <= 0)
            {
                tex.SetPixels32(pixels);
                tex.Apply(false, false);
                return new ChartBounds { MinValue = 0f, MaxValue = 1000f, FirstDay = 0, LastDay = 0, PointCount = 0 };
            }

            int window = Mathf.Clamp(maxDays, 2, total);
            int start = Math.Max(0, total - window);
            int count = total - start;

            float minV = 0f;
            float maxV = 100f;
            for (int i = 0; i < count; i++)
            {
                DailyFinancialSnapshotDto s = snapshots[start + i];
                float rev = (float)s.RoomRevenue;
                float exp = (float)s.OperatingExpenses;
                float net = (float)s.OperatingProfit;
                if (i == 0)
                {
                    minV = Mathf.Min(0f, Mathf.Min(rev, Mathf.Min(exp, net)));
                    maxV = Mathf.Max(100f, Mathf.Max(rev, Mathf.Max(exp, net)));
                }
                else
                {
                    minV = Mathf.Min(minV, Mathf.Min(rev, Mathf.Min(exp, net)));
                    maxV = Mathf.Max(maxV, Mathf.Max(rev, Mathf.Max(exp, net)));
                }
            }

            float span = Mathf.Max(100f, maxV - minV);
            maxV += span * 0.12f;
            if (minV < 0f) minV -= span * 0.10f;
            float totalSpan = Mathf.Max(1f, maxV - minV);

            float zeroY = padB + Mathf.Clamp01((0f - minV) / totalSpan) * plotH;
            if (minV < 0f)
            {
                DrawHLine(pixels, w, h, padL, w - padR - 1, Mathf.RoundToInt(zeroY), ZeroLine, 1.1f);
            }

            var xs = new float[count];
            var ysRev = new float[count];
            var ysExp = new float[count];
            var ysNet = new float[count];

            for (int i = 0; i < count; i++)
            {
                DailyFinancialSnapshotDto s = snapshots[start + i];
                xs[i] = count == 1
                    ? padL + plotW * 0.5f
                    : padL + (plotW * i / (count - 1));
                ysRev[i] = padB + ((float)s.RoomRevenue - minV) / totalSpan * plotH;
                ysExp[i] = padB + ((float)s.OperatingExpenses - minV) / totalSpan * plotH;
                ysNet[i] = padB + ((float)s.OperatingProfit - minV) / totalSpan * plotH;
            }

            // Soft area fills (behind strokes)
            if (count >= 2)
            {
                DrawAreaFill(pixels, w, h, xs, ysRev, zeroY, RevenueColor, 0.16f);
                DrawAreaFill(pixels, w, h, xs, ysExp, zeroY, ExpensesColor, 0.11f);
                DrawAreaFill(pixels, w, h, xs, ysNet, zeroY, ProfitColor, 0.08f);
            }

            // Crisp anti-aliased strokes (Expenses -> Revenue -> Net Profit foreground)
            if (count >= 2)
            {
                DrawPolyline(pixels, w, h, xs, ysExp, ExpensesColor, 1.9f);
                DrawPolyline(pixels, w, h, xs, ysRev, RevenueColor, 2.2f);
                DrawPolyline(pixels, w, h, xs, ysNet, ProfitColor, 2.3f);
            }

            // Data point nodes when readable
            if (count <= 16)
            {
                float dotR = count <= 10 ? 3.2f : 2.6f;
                for (int i = 0; i < count; i++)
                {
                    DrawDisc(pixels, w, h, xs[i], ysExp[i], dotR - 0.3f, ExpensesColor);
                    DrawDisc(pixels, w, h, xs[i], ysRev[i], dotR, RevenueColor);
                    DrawDisc(pixels, w, h, xs[i], ysNet[i], dotR, ProfitColor);
                    DrawDisc(pixels, w, h, xs[i], ysNet[i], dotR * 0.45f, PlotBg);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, false);

            return new ChartBounds
            {
                MinValue = minV,
                MaxValue = maxV,
                FirstDay = snapshots[start].DayNumber,
                LastDay = snapshots[total - 1].DayNumber,
                PointCount = count
            };
        }

        public static float RenderOccupancyBarChart(
            Texture2D tex,
            IReadOnlyList<DailyFinancialSnapshotDto> snapshots,
            int maxDays)
        {
            int w = tex.width;
            int h = tex.height;
            var pixels = new Color32[w * h];
            Color32 bg32 = PlotBg;
            for (int i = 0; i < pixels.Length; i++) pixels[i] = bg32;

            const int padL = 8;
            const int padR = 8;
            const int padT = 6;
            const int padB = 4;
            float plotW = Mathf.Max(1f, w - padL - padR);
            float plotH = Mathf.Max(1f, h - padT - padB);

            DrawHLine(pixels, w, h, padL, w - padR - 1, Mathf.RoundToInt(padB + plotH * 0.5f), GridLine, 0.7f);
            DrawHLine(pixels, w, h, padL, w - padR - 1, Mathf.RoundToInt(padB + plotH), GridLine, 0.7f);

            int total = snapshots != null ? snapshots.Count : 0;
            if (total <= 0)
            {
                tex.SetPixels32(pixels);
                tex.Apply(false, false);
                return 0f;
            }

            int slots = Mathf.Clamp(maxDays, 7, 30);
            int start = Math.Max(0, total - slots);
            int count = total - start;
            float slotW = plotW / slots;
            float barW = Mathf.Clamp(slotW * 0.66f, 4f, 24f);

            float sumOcc = 0f;
            for (int s = 0; s < slots; s++)
            {
                float cx = padL + slotW * (s + 0.5f);
                float x0 = cx - barW * 0.5f;
                float x1 = cx + barW * 0.5f;

                // Empty slot backdrop track
                DrawRoundedBar(pixels, w, h, x0, padB, x1, padB + plotH, 2.5f, TrackBarColor);

                // Right-align filled bars so latest day sits on right edge.
                int dataIdx = s - (slots - count);
                if (dataIdx >= 0)
                {
                    float occ = Mathf.Clamp(snapshots[start + dataIdx].OccupancyPercent, 0f, 100f);
                    sumOcc += occ;
                    float barH = Mathf.Max(3f, plotH * (occ / 100f));
                    Color col = occ >= 70f ? RevenueColor : (occ >= 40f ? OccMidColor : ProfitColor);
                    if (dataIdx == count - 1)
                    {
                        col = Color.Lerp(col, Color.white, 0.16f);
                    }

                    DrawRoundedBar(pixels, w, h, x0, padB, x1, padB + barH, 2.5f, col);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            return count > 0 ? (sumOcc / count) : 0f;
        }

        private static void DrawHLine(Color32[] pixels, int w, int h, int x0, int x1, int y, Color col, float alphaScale)
        {
            if (y < 0 || y >= h) return;
            float a = col.a * alphaScale;
            for (int x = Math.Max(0, x0); x <= Math.Min(w - 1, x1); x++)
            {
                BlendPixel(pixels, y * w + x, col, a);
            }
        }

        private static void DrawAreaFill(
            Color32[] pixels,
            int w,
            int h,
            float[] xs,
            float[] ys,
            float baselineY,
            Color col,
            float maxAlpha)
        {
            int count = xs.Length;
            for (int seg = 0; seg < count - 1; seg++)
            {
                float x0 = xs[seg];
                float x1 = xs[seg + 1];
                float y0 = ys[seg];
                float y1 = ys[seg + 1];
                int ix0 = Math.Max(0, Mathf.FloorToInt(x0));
                int ix1 = Math.Min(w - 1, Mathf.CeilToInt(x1));
                float segLen = Mathf.Max(0.001f, x1 - x0);

                for (int x = ix0; x <= ix1; x++)
                {
                    float t = Mathf.Clamp01((x - x0) / segLen);
                    float topY = Mathf.Lerp(y0, y1, t);
                    float lo = Mathf.Min(topY, baselineY);
                    float hi = Mathf.Max(topY, baselineY);
                    float span = Mathf.Max(1f, hi - lo);
                    int iy0 = Math.Max(0, Mathf.FloorToInt(lo));
                    int iy1 = Math.Min(h - 1, Mathf.CeilToInt(hi));

                    for (int y = iy0; y <= iy1; y++)
                    {
                        float grad = topY >= baselineY
                            ? Mathf.Clamp01((y - lo) / span)
                            : Mathf.Clamp01((hi - y) / span);
                        float a = maxAlpha * (0.15f + 0.85f * grad * grad);
                        BlendPixel(pixels, y * w + x, col, a);
                    }
                }
            }
        }

        private static void DrawPolyline(Color32[] pixels, int w, int h, float[] xs, float[] ys, Color col, float thickness)
        {
            float halfT = thickness * 0.5f;
            for (int i = 0; i < xs.Length - 1; i++)
            {
                float ax = xs[i];
                float ay = ys[i];
                float bx = xs[i + 1];
                float by = ys[i + 1];
                int minX = Math.Max(0, Mathf.FloorToInt(Mathf.Min(ax, bx) - halfT - 2f));
                int maxX = Math.Min(w - 1, Mathf.CeilToInt(Mathf.Max(ax, bx) + halfT + 2f));
                int minY = Math.Max(0, Mathf.FloorToInt(Mathf.Min(ay, by) - halfT - 2f));
                int maxY = Math.Min(h - 1, Mathf.CeilToInt(Mathf.Max(ay, by) + halfT + 2f));

                float dx = bx - ax;
                float dy = by - ay;
                float lenSq = dx * dx + dy * dy;

                for (int y = minY; y <= maxY; y++)
                {
                    float py = y + 0.5f;
                    for (int x = minX; x <= maxX; x++)
                    {
                        float px = x + 0.5f;
                        float t = lenSq > 0.0001f ? Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / lenSq) : 0f;
                        float projX = ax + dx * t;
                        float projY = ay + dy * t;
                        float dist = Mathf.Sqrt((px - projX) * (px - projX) + (py - projY) * (py - projY));
                        float cov = Mathf.Clamp01(halfT + 0.65f - dist);
                        if (cov > 0f)
                        {
                            BlendPixel(pixels, y * w + x, col, cov * col.a);
                        }
                    }
                }
            }
        }

        private static void DrawDisc(Color32[] pixels, int w, int h, float cx, float cy, float r, Color col)
        {
            int minX = Math.Max(0, Mathf.FloorToInt(cx - r - 2f));
            int maxX = Math.Min(w - 1, Mathf.CeilToInt(cx + r + 2f));
            int minY = Math.Max(0, Mathf.FloorToInt(cy - r - 2f));
            int maxY = Math.Min(h - 1, Mathf.CeilToInt(cy + r + 2f));

            for (int y = minY; y <= maxY; y++)
            {
                float py = y + 0.5f - cy;
                for (int x = minX; x <= maxX; x++)
                {
                    float px = x + 0.5f - cx;
                    float dist = Mathf.Sqrt(px * px + py * py);
                    float cov = Mathf.Clamp01(r + 0.6f - dist);
                    if (cov > 0f)
                    {
                        BlendPixel(pixels, y * w + x, col, cov * col.a);
                    }
                }
            }
        }

        private static void DrawRoundedBar(Color32[] pixels, int w, int h, float x0, float y0, float x1, float y1, float r, Color col)
        {
            float cx = (x0 + x1) * 0.5f;
            float cy = (y0 + y1) * 0.5f;
            float hw = Mathf.Max(0f, (x1 - x0) * 0.5f);
            float hh = Mathf.Max(0f, (y1 - y0) * 0.5f);
            float radius = Mathf.Min(r, Mathf.Min(hw, hh));
            int minX = Math.Max(0, Mathf.FloorToInt(x0 - 1f));
            int maxX = Math.Min(w - 1, Mathf.CeilToInt(x1 + 1f));
            int minY = Math.Max(0, Mathf.FloorToInt(y0 - 1f));
            int maxY = Math.Min(h - 1, Mathf.CeilToInt(y1 + 1f));

            for (int y = minY; y <= maxY; y++)
            {
                float py = y + 0.5f - cy;
                for (int x = minX; x <= maxX; x++)
                {
                    float px = x + 0.5f - cx;
                    float qx = Mathf.Abs(px) - (hw - radius);
                    float qy = Mathf.Abs(py) - (hh - radius);
                    float ox = Mathf.Max(qx, 0f);
                    float oy = Mathf.Max(qy, 0f);
                    float d = Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                    float cov = Mathf.Clamp01(0.55f - d);
                    if (cov > 0f)
                    {
                        // Subtle vertical shading inside bar so bars feel sculptural, not flat.
                        float v = Mathf.Clamp01(((y + 0.5f) - y0) / Mathf.Max(1f, y1 - y0));
                        Color shaded = Color.Lerp(col * 0.80f, col, v);
                        shaded.a = col.a;
                        BlendPixel(pixels, y * w + x, shaded, cov * shaded.a);
                    }
                }
            }
        }

        private static void BlendPixel(Color32[] pixels, int idx, Color src, float alpha)
        {
            if (alpha <= 0.001f) return;
            Color32 dst = pixels[idx];
            float inv = 1f - alpha;
            float r = (dst.r / 255f) * inv + src.r * alpha;
            float g = (dst.g / 255f) * inv + src.g * alpha;
            float b = (dst.b / 255f) * inv + src.b * alpha;
            pixels[idx] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(r * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(g * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(b * 255f), 0, 255),
                255);
        }
    }
}

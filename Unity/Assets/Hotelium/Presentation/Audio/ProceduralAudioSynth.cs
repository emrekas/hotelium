using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hotelium.Presentation.Audio
{
    /// <summary>
    /// Runtime procedural PCM synthesizer for all Hotelium ambient and SFX cues.
    /// Every generated clip receives a 5 ms cosine fade-in/fade-out envelope to prevent clicks/pops.
    /// </summary>
    public static class ProceduralAudioSynth
    {
        public const int SampleRate = 44100;
        public const float FadeSeconds = 0.005f;
        private const float TwoPi = Mathf.PI * 2f;

        public const int PriorityRoutine = 0;
        public const int PriorityInteractive = 1;
        public const int PriorityAlert = 2;
        public const int PriorityFanfare = 3;

        public sealed class CueData
        {
            public readonly AudioClip Clip;
            public readonly float BaseVolume;
            public readonly bool IsLoop;
            public readonly int Priority;

            public CueData(AudioClip clip, float baseVolume, bool isLoop)
                : this(clip, baseVolume, isLoop, PriorityRoutine)
            {
            }

            public CueData(AudioClip clip, float baseVolume, bool isLoop, int priority)
            {
                Clip = clip;
                BaseVolume = baseVolume;
                IsLoop = isLoop;
                Priority = priority;
            }
        }

        public static Dictionary<string, CueData> BuildAllCues()
        {
            var cues = new Dictionary<string, CueData>(StringComparer.Ordinal);

            cues["ambient_lobby_loop"] = new CueData(CreateAmbientLobbyLoop(), 0.08f, true, PriorityRoutine);
            cues["ui_click"] = new CueData(CreateUiClick(), 0.15f, false, PriorityInteractive);
            cues["ui_hover"] = new CueData(CreateUiHover(), 0.05f, false, PriorityInteractive);
            cues["undo_tick"] = new CueData(CreateUndoTick(), 0.15f, false, PriorityInteractive);
            cues["build_place"] = new CueData(CreateBuildPlace(), 0.25f, false, PriorityInteractive);
            cues["demolish"] = new CueData(CreateDemolish(), 0.30f, false, PriorityInteractive);
            cues["cash_in"] = new CueData(CreateCashIn(), 0.20f, false, PriorityRoutine);
            cues["cash_out"] = new CueData(CreateCashOut(), 0.16f, false, PriorityRoutine);
            cues["checkin_bell"] = new CueData(CreateCheckinBell(), 0.22f, false, PriorityRoutine);
            cues["clean_sparkle"] = new CueData(CreateCleanSparkle(), 0.18f, false, PriorityRoutine);
            cues["repair_wrench"] = new CueData(CreateRepairWrench(), 0.22f, false, PriorityRoutine);
            cues["tier_unlock"] = new CueData(CreateTierUnlock(), 0.32f, false, PriorityFanfare);
            cues["critic_reveal"] = new CueData(CreateCriticReveal(), 0.30f, false, PriorityFanfare);
            cues["alert_warn"] = new CueData(CreateAlertWarn(), 0.22f, false, PriorityAlert);
            cues["incident_alert"] = new CueData(CreateIncidentAlert(), 0.24f, false, PriorityAlert);
            cues["incident_resolved"] = new CueData(CreateIncidentResolved(), 0.22f, false, PriorityInteractive);
            cues["guest_review"] = new CueData(CreateGuestReview(), 0.18f, false, PriorityRoutine);

            return cues;
        }

        private static AudioClip CreateAmbientLobbyLoop()
        {
            const float durationSeconds = 12.0f;
            const float crossfadeSeconds = 1.0f;
            int totalSamples = Mathf.RoundToInt(durationSeconds * SampleRate);
            int crossfadeSamples = Mathf.RoundToInt(crossfadeSeconds * SampleRate);
            int rawLength = totalSamples + crossfadeSamples;

            var rng = new System.Random(101);
            float[] raw = new float[rawLength];

            float brown = 0f;
            float lp = 0f;
            float dt = 1f / SampleRate;
            float rc = 1f / (TwoPi * 240f);
            float lpAlpha = dt / (rc + dt);

            for (int i = 0; i < rawLength; i++)
            {
                float t = i * dt;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                brown = brown * 0.994f + white * 0.036f;
                brown = Mathf.Clamp(brown, -1f, 1f);
                lp += lpAlpha * (brown - lp);

                float drone = Mathf.Sin(TwoPi * 110f * t) * 0.26f;
                float lfo = 0.65f + 0.35f * Mathf.Sin(TwoPi * 0.3f * t);
                raw[i] = (lp * 0.95f + drone) * lfo;
            }

            float[] samples = new float[totalSamples];
            for (int i = 0; i < totalSamples; i++)
            {
                if (i < crossfadeSamples)
                {
                    float w = 0.5f * (1f - Mathf.Cos(Mathf.PI * i / crossfadeSamples));
                    samples[i] = raw[i] * w + raw[totalSamples + i] * (1f - w);
                }
                else
                {
                    samples[i] = raw[i];
                }
            }

            NormalizePeak(samples, 0.75f);
            ApplyEdgeFade(samples);
            return CreateClip("ambient_lobby_loop", samples);
        }

        private static AudioClip CreateUiClick()
        {
            int count = Mathf.RoundToInt(0.060f * SampleRate);
            float[] samples = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float p = (float)i / count;
                float freq = Mathf.Lerp(880f, 660f, p);
                phase += TwoPi * freq / SampleRate;
                float attack = Mathf.Min(1f, p / 0.10f);
                float env = attack * Mathf.Exp(-p * 5.2f);
                samples[i] = Mathf.Sin(phase) * env * 0.85f;
            }

            ApplyEdgeFade(samples);
            return CreateClip("ui_click", samples);
        }

        private static AudioClip CreateUiHover()
        {
            int count = Mathf.RoundToInt(0.040f * SampleRate);
            float[] samples = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float p = (float)i / count;
                phase += TwoPi * 1200f / SampleRate;
                float env = Mathf.Sin(Mathf.PI * p);
                samples[i] = TriangleWave(phase) * env * 0.75f;
            }

            ApplyEdgeFade(samples);
            return CreateClip("ui_hover", samples);
        }

        private static AudioClip CreateBuildPlace()
        {
            int count = Mathf.RoundToInt(0.300f * SampleRate);
            float[] samples = new float[count];
            int stepTwoStart = Mathf.RoundToInt(0.115f * SampleRate);
            float phase1 = 0f;
            float phase2 = 0f;

            for (int i = 0; i < count; i++)
            {
                float value = 0f;

                if (i < Mathf.RoundToInt(0.160f * SampleRate))
                {
                    float t1 = (float)i / (0.160f * SampleRate);
                    phase1 += TwoPi * 220f / SampleRate;
                    float env1 = Mathf.Min(1f, t1 / 0.06f) * Mathf.Exp(-t1 * 6.5f);
                    value += (Mathf.Sin(phase1) * 0.8f + Mathf.Sin(phase1 * 2f) * 0.2f) * env1;
                }

                if (i >= stepTwoStart)
                {
                    int j = i - stepTwoStart;
                    int len2 = count - stepTwoStart;
                    float t2 = (float)j / len2;
                    phase2 += TwoPi * 440f / SampleRate;
                    float env2 = Mathf.Min(1f, t2 / 0.05f) * Mathf.Exp(-t2 * 5.0f);
                    value += (Mathf.Sin(phase2) * 0.75f + Mathf.Sin(phase2 * 0.5f) * 0.25f) * env2;
                }

                samples[i] = Mathf.Clamp(value * 0.75f, -1f, 1f);
            }

            ApplyEdgeFade(samples);
            return CreateClip("build_place", samples);
        }

        private static AudioClip CreateDemolish()
        {
            int count = Mathf.RoundToInt(0.500f * SampleRate);
            float[] samples = new float[count];
            var rng = new System.Random(205);
            float dt = 1f / SampleRate;
            float lp = 0f;
            float thudPhase = 0f;

            for (int i = 0; i < count; i++)
            {
                float p = (float)i / count;
                float cutoff = Mathf.Lerp(1400f, 120f, p);
                float rc = 1f / (TwoPi * cutoff);
                float alpha = dt / (rc + dt);

                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp += alpha * (white - lp);
                float noiseEnv = Mathf.Min(1f, p / 0.04f) * Mathf.Exp(-p * 3.2f);

                thudPhase += TwoPi * 60f / SampleRate;
                float thudEnv = Mathf.Exp(-p * 5.5f);
                float thud = Mathf.Sin(thudPhase) * thudEnv * 0.7f;

                samples[i] = Mathf.Clamp(lp * noiseEnv * 1.4f + thud, -1f, 1f);
            }

            NormalizePeak(samples, 0.85f);
            ApplyEdgeFade(samples);
            return CreateClip("demolish", samples);
        }

        private static AudioClip CreateCashIn()
        {
            int count = Mathf.RoundToInt(0.250f * SampleRate);
            float[] samples = new float[count];
            AddNote(samples, 523.25f, 0.000f, 0.145f, 0.65f, false);
            AddNote(samples, 783.99f, 0.105f, 0.145f, 0.80f, false);
            NormalizePeak(samples, 0.85f);
            ApplyEdgeFade(samples);
            return CreateClip("cash_in", samples);
        }

        private static AudioClip CreateCashOut()
        {
            int count = Mathf.RoundToInt(0.250f * SampleRate);
            float[] samples = new float[count];
            AddNote(samples, 783.99f, 0.000f, 0.145f, 0.70f, false);
            AddNote(samples, 392.00f, 0.105f, 0.145f, 0.75f, false);
            NormalizePeak(samples, 0.80f);
            ApplyEdgeFade(samples);
            return CreateClip("cash_out", samples);
        }

        private static AudioClip CreateCheckinBell()
        {
            int count = Mathf.RoundToInt(0.400f * SampleRate);
            float[] samples = new float[count];
            float p1 = 0f;
            float p2 = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float p = (float)i / count;
                p1 += TwoPi * 1046.50f / SampleRate;
                p2 += TwoPi * 2093.00f / SampleRate;

                float attack = Mathf.Min(1f, t / 0.004f);
                float bodyEnv = attack * Mathf.Exp(-t * 9.0f);
                float overtoneEnv = attack * Mathf.Exp(-t * 14.0f);
                float sig = Mathf.Sin(p1) * bodyEnv * 0.75f + TriangleWave(p2) * overtoneEnv * 0.30f;
                samples[i] = Mathf.Clamp(sig * (1f - p * 0.1f), -1f, 1f);
            }

            ApplyEdgeFade(samples);
            return CreateClip("checkin_bell", samples);
        }

        private static AudioClip CreateCleanSparkle()
        {
            int count = Mathf.RoundToInt(0.350f * SampleRate);
            float[] samples = new float[count];
            AddNote(samples, 1400f, 0.000f, 0.140f, 0.65f, true);
            AddNote(samples, 1800f, 0.100f, 0.140f, 0.72f, true);
            AddNote(samples, 2800f, 0.200f, 0.150f, 0.80f, true);
            NormalizePeak(samples, 0.82f);
            ApplyEdgeFade(samples);
            return CreateClip("clean_sparkle", samples);
        }

        private static AudioClip CreateRepairWrench()
        {
            int count = Mathf.RoundToInt(0.200f * SampleRate);
            float[] samples = new float[count];
            var rng = new System.Random(309);
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                phase += TwoPi * 300f / SampleRate;

                float sq = SoftSquare(phase) * Mathf.Exp(-t * 16f) * 0.68f;
                float transient = t < 0.030f
                    ? (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 95f) * 0.55f
                    : 0f;

                samples[i] = Mathf.Clamp(sq + transient, -1f, 1f);
            }

            ApplyEdgeFade(samples);
            return CreateClip("repair_wrench", samples);
        }

        private static AudioClip CreateTierUnlock()
        {
            int count = Mathf.RoundToInt(0.800f * SampleRate);
            float[] samples = new float[count];
            AddWarmNote(samples, 392.00f, 0.000f, 0.220f, 0.55f, 0.30f);
            AddWarmNote(samples, 523.25f, 0.140f, 0.220f, 0.62f, 0.30f);
            AddWarmNote(samples, 659.25f, 0.280f, 0.240f, 0.68f, 0.30f);
            AddWarmNote(samples, 783.99f, 0.420f, 0.380f, 0.85f, 0.35f);
            NormalizePeak(samples, 0.88f);
            ApplyEdgeFade(samples);
            return CreateClip("tier_unlock", samples);
        }

        private static AudioClip CreateAlertWarn()
        {
            int count = Mathf.RoundToInt(0.300f * SampleRate);
            float[] samples = new float[count];
            AddPulse(samples, 440f, 0.000f, 0.115f, 0.78f);
            AddPulse(samples, 440f, 0.160f, 0.140f, 0.78f);
            ApplyEdgeFade(samples);
            return CreateClip("alert_warn", samples);
        }

        private static AudioClip CreateGuestReview()
        {
            int count = Mathf.RoundToInt(0.300f * SampleRate);
            float[] samples = new float[count];
            AddNote(samples, 659.25f, 0.000f, 0.165f, 0.68f, true);
            AddNote(samples, 880.00f, 0.130f, 0.170f, 0.78f, true);
            NormalizePeak(samples, 0.82f);
            ApplyEdgeFade(samples);
            return CreateClip("guest_review", samples);
        }

        private static AudioClip CreateCriticReveal()
        {
            int count = Mathf.RoundToInt(0.950f * SampleRate);
            float[] samples = new float[count];
            AddSparkleNote(samples, 523.25f, 0.000f, 0.450f, 0.56f);
            AddSparkleNote(samples, 659.25f, 0.110f, 0.450f, 0.62f);
            AddSparkleNote(samples, 783.99f, 0.220f, 0.480f, 0.68f);
            AddSparkleNote(samples, 1174.66f, 0.330f, 0.620f, 0.78f);
            NormalizePeak(samples, 0.86f);
            ApplyEdgeFade(samples);
            return CreateClip("critic_reveal", samples);
        }

        private static AudioClip CreateIncidentAlert()
        {
            int count = Mathf.RoundToInt(0.420f * SampleRate);
            float[] samples = new float[count];
            AddMarimbaNote(samples, 587.33f, 0.000f, 0.200f, 0.78f);
            AddMarimbaNote(samples, 440.00f, 0.155f, 0.265f, 0.72f);
            NormalizePeak(samples, 0.80f);
            ApplyEdgeFade(samples);
            return CreateClip("incident_alert", samples);
        }

        private static AudioClip CreateIncidentResolved()
        {
            int count = Mathf.RoundToInt(0.240f * SampleRate);
            float[] samples = new float[count];

            int popLen = Mathf.RoundToInt(0.115f * SampleRate);
            float popPhase = 0f;
            for (int i = 0; i < popLen && i < count; i++)
            {
                float p = (float)i / popLen;
                float freq = Mathf.Lerp(340f, 760f, 1f - (1f - p) * (1f - p));
                popPhase += TwoPi * freq / SampleRate;
                float attack = Mathf.Min(1f, p / 0.08f);
                float env = attack * Mathf.Exp(-p * 3.8f);
                samples[i] += Mathf.Sin(popPhase) * env * 0.72f;
            }

            AddWarmNote(samples, 783.99f, 0.075f, 0.165f, 0.78f, 0.25f);
            NormalizePeak(samples, 0.82f);
            ApplyEdgeFade(samples);
            return CreateClip("incident_resolved", samples);
        }

        private static AudioClip CreateUndoTick()
        {
            int count = Mathf.RoundToInt(0.055f * SampleRate);
            float[] samples = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float p = (float)i / count;
                float freq = Mathf.Lerp(580f, 460f, p);
                phase += TwoPi * freq / SampleRate;

                float env;
                if (p < 0.78f)
                {
                    float r = p / 0.78f;
                    env = r * r;
                }
                else
                {
                    float tail = (p - 0.78f) / 0.22f;
                    env = Mathf.Exp(-tail * 5.0f);
                }

                float wave = Mathf.Sin(phase) * 0.75f + TriangleWave(phase * 1.5f) * 0.25f;
                samples[i] = wave * env * 0.80f;
            }

            NormalizePeak(samples, 0.72f);
            ApplyEdgeFade(samples);
            return CreateClip("undo_tick", samples);
        }

        private static void AddSparkleNote(float[] buffer, float freq, float startSec, float durSec, float amp)
        {
            int start = Mathf.Max(0, Mathf.RoundToInt(startSec * SampleRate));
            int len = Mathf.Max(1, Mathf.RoundToInt(durSec * SampleRate));
            int end = Mathf.Min(buffer.Length, start + len);
            float phase = 0f;
            float shimmerPhase = 0f;

            for (int i = start; i < end; i++)
            {
                float p = (float)(i - start) / len;
                phase += TwoPi * freq / SampleRate;
                shimmerPhase += TwoPi * (freq * 2f) / SampleRate;

                float attack = Mathf.Min(1f, p / 0.04f);
                float bodyEnv = attack * Mathf.Exp(-p * 3.1f);
                float shimmerEnv = attack * Mathf.Exp(-p * 5.4f);

                float body = Mathf.Sin(phase) * 0.74f + TriangleWave(phase) * 0.26f;
                float shimmer = Mathf.Sin(shimmerPhase) * 0.24f;
                buffer[i] += (body * bodyEnv + shimmer * shimmerEnv) * amp;
            }
        }

        private static void AddMarimbaNote(float[] buffer, float freq, float startSec, float durSec, float amp)
        {
            int start = Mathf.Max(0, Mathf.RoundToInt(startSec * SampleRate));
            int len = Mathf.Max(1, Mathf.RoundToInt(durSec * SampleRate));
            int end = Mathf.Min(buffer.Length, start + len);
            float phase = 0f;
            float overtonePhase = 0f;

            for (int i = start; i < end; i++)
            {
                float t = (float)(i - start) / SampleRate;
                float p = (float)(i - start) / len;
                phase += TwoPi * freq / SampleRate;
                overtonePhase += TwoPi * (freq * 4f) / SampleRate;

                float attack = Mathf.Min(1f, t / 0.003f);
                float bodyEnv = attack * Mathf.Exp(-p * 5.8f);
                float barEnv = attack * Mathf.Exp(-p * 26.0f);

                float fundamental = Mathf.Sin(phase) * 0.88f;
                float barOvertone = Mathf.Sin(overtonePhase) * 0.16f;
                buffer[i] += (fundamental * bodyEnv + barOvertone * barEnv) * amp;
            }
        }

        private static void AddNote(float[] buffer, float freq, float startSec, float durSec, float amp, bool triangle)
        {
            int start = Mathf.Max(0, Mathf.RoundToInt(startSec * SampleRate));
            int len = Mathf.Max(1, Mathf.RoundToInt(durSec * SampleRate));
            int end = Mathf.Min(buffer.Length, start + len);
            float phase = 0f;

            for (int i = start; i < end; i++)
            {
                float p = (float)(i - start) / len;
                phase += TwoPi * freq / SampleRate;
                float attack = Mathf.Min(1f, p / 0.06f);
                float env = attack * Mathf.Exp(-p * 4.5f);
                float wave = triangle ? TriangleWave(phase) : Mathf.Sin(phase);
                buffer[i] += wave * env * amp;
            }
        }

        private static void AddWarmNote(float[] buffer, float freq, float startSec, float durSec, float amp, float triangleMix)
        {
            int start = Mathf.Max(0, Mathf.RoundToInt(startSec * SampleRate));
            int len = Mathf.Max(1, Mathf.RoundToInt(durSec * SampleRate));
            int end = Mathf.Min(buffer.Length, start + len);
            float phase = 0f;

            for (int i = start; i < end; i++)
            {
                float p = (float)(i - start) / len;
                phase += TwoPi * freq / SampleRate;
                float attack = Mathf.Min(1f, p / 0.05f);
                float env = attack * Mathf.Exp(-p * 3.2f);
                float wave = Mathf.Sin(phase) * (1f - triangleMix) + TriangleWave(phase) * triangleMix;
                buffer[i] += wave * env * amp;
            }
        }

        private static void AddPulse(float[] buffer, float freq, float startSec, float durSec, float amp)
        {
            int start = Mathf.Max(0, Mathf.RoundToInt(startSec * SampleRate));
            int len = Mathf.Max(1, Mathf.RoundToInt(durSec * SampleRate));
            int end = Mathf.Min(buffer.Length, start + len);
            float phase = 0f;

            for (int i = start; i < end; i++)
            {
                float p = (float)(i - start) / len;
                phase += TwoPi * freq / SampleRate;
                float attack = Mathf.Min(1f, p / 0.08f);
                float release = Mathf.Min(1f, (1f - p) / 0.14f);
                float env = attack * release;
                buffer[i] += SoftSquare(phase) * env * amp;
            }
        }

        private static float TriangleWave(float phase)
        {
            float wrapped = (phase / TwoPi) % 1f;
            if (wrapped < 0f)
            {
                wrapped += 1f;
            }

            return 1f - 4f * Mathf.Abs(wrapped - 0.5f);
        }

        private static float SoftSquare(float phase)
        {
            float s = Mathf.Sin(phase);
            return (s + Mathf.Sin(phase * 3f) * 0.33f + Mathf.Sin(phase * 5f) * 0.18f) * 0.72f;
        }

        private static void NormalizePeak(float[] samples, float targetPeak)
        {
            float maxAbs = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float abs = Mathf.Abs(samples[i]);
                if (abs > maxAbs)
                {
                    maxAbs = abs;
                }
            }

            if (maxAbs > 0.0001f)
            {
                float scale = targetPeak / maxAbs;
                for (int i = 0; i < samples.Length; i++)
                {
                    samples[i] *= scale;
                }
            }
        }

        private static void ApplyEdgeFade(float[] samples)
        {
            int fadeSamples = Mathf.Min(samples.Length / 2, Mathf.RoundToInt(FadeSeconds * SampleRate));
            if (fadeSamples <= 0)
            {
                return;
            }

            for (int i = 0; i < fadeSamples; i++)
            {
                float t = (float)i / fadeSamples;
                float gain = 0.5f * (1f - Mathf.Cos(Mathf.PI * t));
                samples[i] *= gain;
                samples[samples.Length - 1 - i] *= gain;
            }
        }

        private static AudioClip CreateClip(string clipName, float[] samples)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}

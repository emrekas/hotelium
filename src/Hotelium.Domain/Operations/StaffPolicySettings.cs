using System;

namespace Hotelium.Domain.Operations
{
    public sealed class StaffPolicySettings
    {
        public const float MinBreakFatigueThreshold = 40f;
        public const float MaxBreakFatigueThreshold = 95f;

        public float BreakFatigueThreshold { get; set; } = 75f;
        public Common.StaffPressureLevel PressureLevel { get; set; } = Common.StaffPressureLevel.Normal;
        public bool AutoBreakEnabled { get; set; } = true;

        public StaffPolicySettings()
        {
        }

        public StaffPolicySettings(
            float breakFatigueThreshold,
            Common.StaffPressureLevel pressureLevel,
            bool autoBreakEnabled)
        {
            BreakFatigueThreshold = ClampThreshold(breakFatigueThreshold);
            PressureLevel = pressureLevel;
            AutoBreakEnabled = autoBreakEnabled;
        }

        public void Normalize()
        {
            BreakFatigueThreshold = ClampThreshold(BreakFatigueThreshold);
            if (!Enum.IsDefined(typeof(Common.StaffPressureLevel), PressureLevel))
            {
                PressureLevel = Common.StaffPressureLevel.Normal;
            }
        }

        public StaffPolicySettings Clone()
        {
            return new StaffPolicySettings(BreakFatigueThreshold, PressureLevel, AutoBreakEnabled);
        }

        public float GetWorkSpeedMultiplier()
        {
            switch (PressureLevel)
            {
                case Common.StaffPressureLevel.Low: return 0.85f;
                case Common.StaffPressureLevel.High: return 1.18f;
                default: return 1.0f;
            }
        }

        public float GetFatigueGainMultiplier()
        {
            switch (PressureLevel)
            {
                case Common.StaffPressureLevel.Low: return 0.75f;
                case Common.StaffPressureLevel.High: return 1.35f;
                default: return 1.0f;
            }
        }

        public float GetDailyMoraleDelta()
        {
            switch (PressureLevel)
            {
                case Common.StaffPressureLevel.Low: return 2.0f;
                case Common.StaffPressureLevel.High: return -3.0f;
                default: return 0.0f;
            }
        }

        public static float ClampThreshold(float value)
        {
            if (value < MinBreakFatigueThreshold) return MinBreakFatigueThreshold;
            if (value > MaxBreakFatigueThreshold) return MaxBreakFatigueThreshold;
            return value;
        }
    }
}

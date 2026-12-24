using Hotelium.Domain.Common;

namespace Hotelium.Domain.Reservations
{
    public readonly struct SatisfactionBreakdown
    {
        public float Cleanliness { get; }
        public float RoomQuality { get; }
        public float CheckInService { get; }
        public float ValueForMoney { get; }
        public float Facilities { get; }

        public SatisfactionBreakdown(
            float cleanliness,
            float roomQuality,
            float checkInService,
            float valueForMoney,
            float facilities)
        {
            Cleanliness = Clamp0100(cleanliness);
            RoomQuality = Clamp0100(roomQuality);
            CheckInService = Clamp0100(checkInService);
            ValueForMoney = Clamp0100(valueForMoney);
            Facilities = Clamp0100(facilities);
        }

        public float ComputeWeightedTotal(SatisfactionWeightsConfig? weights = null)
        {
            float wClean = weights?.Cleanliness ?? 0.30f;
            float wQuality = weights?.RoomQuality ?? 0.20f;
            float wCheckIn = weights?.CheckInService ?? 0.20f;
            float wValue = weights?.ValueForMoney ?? 0.20f;
            float wFacilities = weights?.Facilities ?? 0.10f;

            float total =
                (Cleanliness * wClean) +
                (RoomQuality * wQuality) +
                (CheckInService * wCheckIn) +
                (ValueForMoney * wValue) +
                (Facilities * wFacilities);

            return Clamp0100(total);
        }

        private static float Clamp0100(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}

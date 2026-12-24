using Hotelium.Domain.Common;

namespace Hotelium.Domain.Economy
{
    public sealed class DailyFinancialSnapshot
    {
        public GameDate Day { get; }
        public int HouseCount { get; }
        public int OutOfOrderCount { get; }
        public int AvailableRooms { get; }
        public int SoldRooms { get; }
        public Money RoomRevenue { get; }
        public Money OperatingExpenses { get; }
        public Money OperatingProfit { get; }
        public Money CapExNet { get; }
        public Money DebtService { get; }
        public Money NetCashFlow { get; }
        public float OccupancyPercent { get; }
        public Money Adr { get; }
        public Money RevPar { get; }
        public Money EndingCash { get; }
        public float CashRunwayDays { get; }
        public Money AncillaryRevenue { get; }
        public Money Goppar { get; }

        public DailyFinancialSnapshot(
            GameDate day,
            int houseCount,
            int outOfOrderCount,
            int availableRooms,
            int soldRooms,
            Money roomRevenue,
            Money operatingExpenses,
            Money operatingProfit,
            Money capExNet,
            Money debtService,
            Money netCashFlow,
            float occupancyPercent,
            Money adr,
            Money revPar,
            Money endingCash,
            float cashRunwayDays,
            Money? ancillaryRevenue = null,
            Money? goppar = null)
        {
            Day = day;
            HouseCount = houseCount;
            OutOfOrderCount = outOfOrderCount;
            AvailableRooms = availableRooms;
            SoldRooms = soldRooms;
            RoomRevenue = roomRevenue;
            OperatingExpenses = operatingExpenses;
            OperatingProfit = operatingProfit;
            CapExNet = capExNet;
            DebtService = debtService;
            NetCashFlow = netCashFlow;
            OccupancyPercent = occupancyPercent;
            Adr = adr;
            RevPar = revPar;
            EndingCash = endingCash;
            CashRunwayDays = cashRunwayDays;
            AncillaryRevenue = ancillaryRevenue ?? Money.Zero(roomRevenue.CurrencyCode);
            Goppar = goppar ?? (availableRooms > 0
                ? (operatingProfit + AncillaryRevenue) / availableRooms
                : Money.Zero(roomRevenue.CurrencyCode));
        }

        /// <summary>
        /// Computes Night Audit hospitality KPIs cleanly (FR-051) including GOPPAR.
        /// </summary>
        public static DailyFinancialSnapshot ComputeAndCreate(
            GameDate day,
            int houseCount,
            int outOfOrderCount,
            int soldRooms,
            Money roomRevenue,
            Money operatingExpenses,
            Money capExNet,
            Money debtService,
            Money netCashFlow,
            Money endingCash,
            float cashRunwayDays,
            Money? ancillaryRevenue = null)
        {
            string currency = roomRevenue.CurrencyCode;
            Money ancillary = ancillaryRevenue ?? Money.Zero(currency);
            int availableRooms = houseCount - outOfOrderCount;
            if (availableRooms < 0) availableRooms = 0;

            float occupancyPercent = availableRooms > 0
                ? ((float)soldRooms / availableRooms) * 100f
                : 0f;

            Money adr = soldRooms > 0 ? roomRevenue / soldRooms : Money.Zero(currency);
            Money revPar = availableRooms > 0 ? roomRevenue / availableRooms : Money.Zero(currency);
            Money operatingProfit = roomRevenue - operatingExpenses;
            Money goppar = availableRooms > 0
                ? (operatingProfit + ancillary) / availableRooms
                : Money.Zero(currency);

            return new DailyFinancialSnapshot(
                day,
                houseCount,
                outOfOrderCount,
                availableRooms,
                soldRooms,
                roomRevenue,
                operatingExpenses,
                operatingProfit,
                capExNet,
                debtService,
                netCashFlow,
                occupancyPercent,
                adr,
                revPar,
                endingCash,
                cashRunwayDays,
                ancillary,
                goppar);
        }
    }
}

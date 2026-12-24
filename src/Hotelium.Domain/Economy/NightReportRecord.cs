using System;

namespace Hotelium.Domain.Economy
{
    public sealed class NightReportRecord
    {
        public int DayNumber { get; }
        public float OccupancyPercent { get; }
        public decimal Adr { get; }
        public decimal RevPar { get; }
        public decimal Goppar { get; }
        public decimal Revenue { get; }
        public decimal Expenses { get; }
        public decimal NetProfit { get; }
        public int CheckIns { get; }
        public int CheckOuts { get; }
        public float AvgSatisfaction { get; }
        public int CriticVisits { get; }
        public int IncidentsResolved { get; }
        public int IncidentsEscalated { get; }
        public string TopPositiveDriver { get; }
        public string TopNegativeDriver { get; }
        public string SuggestedTip { get; }

        public NightReportRecord(
            int dayNumber,
            float occupancyPercent,
            decimal adr,
            decimal revPar,
            decimal goppar,
            decimal revenue,
            decimal expenses,
            decimal netProfit,
            int checkIns,
            int checkOuts,
            float avgSatisfaction,
            int criticVisits,
            int incidentsResolved,
            int incidentsEscalated,
            string topPositiveDriver,
            string topNegativeDriver,
            string suggestedTip)
        {
            DayNumber = dayNumber;
            OccupancyPercent = occupancyPercent;
            Adr = adr;
            RevPar = revPar;
            Goppar = goppar;
            Revenue = revenue;
            Expenses = expenses;
            NetProfit = netProfit;
            CheckIns = checkIns;
            CheckOuts = checkOuts;
            AvgSatisfaction = avgSatisfaction;
            CriticVisits = criticVisits;
            IncidentsResolved = incidentsResolved;
            IncidentsEscalated = incidentsEscalated;
            TopPositiveDriver = topPositiveDriver ?? string.Empty;
            TopNegativeDriver = topNegativeDriver ?? string.Empty;
            SuggestedTip = suggestedTip ?? string.Empty;
        }
    }
}

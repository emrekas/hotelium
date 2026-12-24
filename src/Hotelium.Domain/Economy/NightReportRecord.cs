using System;
using Hotelium.Domain.Common;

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

        // Wave I challenge breakdown fields
        public decimal DailyRent { get; }
        public decimal DailyUtilities { get; }
        public decimal DailyPropertyTaxAccrual { get; }
        public decimal DailyInterest { get; }
        public decimal DailyInspectionFines { get; }
        public bool InsolvencyWarningActive { get; }
        public int InsolvencyDaysRemaining { get; }
        public EconomicPhase EconomicPhase { get; }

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
            string suggestedTip,
            decimal dailyRent = 0m,
            decimal dailyUtilities = 0m,
            decimal dailyPropertyTaxAccrual = 0m,
            decimal dailyInterest = 0m,
            decimal dailyInspectionFines = 0m,
            bool insolvencyWarningActive = false,
            int insolvencyDaysRemaining = 0,
            EconomicPhase economicPhase = EconomicPhase.Normal)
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
            DailyRent = dailyRent;
            DailyUtilities = dailyUtilities;
            DailyPropertyTaxAccrual = dailyPropertyTaxAccrual;
            DailyInterest = dailyInterest;
            DailyInspectionFines = dailyInspectionFines;
            InsolvencyWarningActive = insolvencyWarningActive;
            InsolvencyDaysRemaining = Math.Max(0, insolvencyDaysRemaining);
            EconomicPhase = economicPhase;
        }
    }
}

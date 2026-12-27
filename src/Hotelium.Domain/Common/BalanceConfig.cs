using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotelium.Domain.Common
{
    /// <summary>
    /// Externalizable GDD §12 balance table loaded from config/balance.json (NFR-010).
    /// All nested classes use parameterless constructors and public setters for JSON binding.
    /// </summary>
    public sealed class BalanceConfig
    {
        public string Version { get; set; } = "1.0.0";

        // Core starting numbers (GDD §12.1)
        public decimal StartingCash { get; set; } = 60000m;
        public decimal OverdraftLimit { get; set; } = -5000m;
        public int OverdraftGraceDays { get; set; } = 14;
        public float StartingReputation { get; set; } = 50f;
        public int StartingMinuteOfDay { get; set; } = 420; // 07:00
        public int DefaultCheckInMinuteOfDay { get; set; } = 900; // 15:00
        public int DefaultCheckOutMinuteOfDay { get; set; } = 660; // 11:00

        // Grid & expansion
        public int DefaultGridWidth { get; set; } = 20;
        public int DefaultGridHeight { get; set; } = 16;
        public int DefaultEntranceX { get; set; } = 10;
        public int DefaultEntranceY { get; set; } = 0;
        public int Tier3ExpandWidth { get; set; } = 8;
        public int Tier3ExpandHeight { get; set; } = 4;
        public decimal Tier3ExpandCost { get; set; } = 15000m;
        public decimal DemolishRefundRatio { get; set; } = 0.50m;

        // Staff & recruiting
        public decimal CandidateRefreshFee { get; set; } = 100m;
        public int CandidateRefreshDays { get; set; } = 7;
        public int CandidatesPerRole { get; set; } = 3;
        public int DefaultShiftDurationMinutes { get; set; } = 480;
        public float MissingHousekeepingRoomCleaningMultiplier { get; set; } = 2.0f;
        public float MissingStaffRoomFatigueMultiplier { get; set; } = 2.0f;
        public float MissingStaffRoomDailyMoraleDecay { get; set; } = 4.0f;
        public float LowMoraleSpeedThreshold { get; set; } = 40f;
        public float LowMoraleSpeedMultiplier { get; set; } = 0.75f;
        public float ResignMoraleThreshold { get; set; } = 20f;
        public int LowMoraleWarningDays { get; set; } = 3;
        public int LowMoraleResignDays { get; set; } = 7;
        public float HighFatigueThreshold { get; set; } = 80f;
        public float HighFatigueSpeedMultiplier { get; set; } = 0.70f;
        public float FatigueGainPerWorkMinute { get; set; } = 0.18f;
        public float FatigueRecoveryPerRestMinute { get; set; } = 1.0f;
        public float SalarySkillMin { get; set; } = 20f;
        public float SalarySkillMax { get; set; } = 100f;
        public decimal SalarySkillMinMultiplier { get; set; } = 0.70m;
        public decimal SalarySkillMaxMultiplier { get; set; } = 1.30m;

        // Operations & maintenance
        public decimal BaseDailyUtilities { get; set; } = 35m;
        public decimal UtilitiesPerRoom { get; set; } = 4m;
        public decimal CleaningSuppliesCost { get; set; } = 6m;
        public decimal MinorRepairCost { get; set; } = 45m;
        public decimal OutOfOrderRepairCost { get; set; } = 180m;
        public decimal EmergencyRepairCost { get; set; } = 250m;
        public float WearPerOccupiedNight { get; set; } = 6.0f;
        public float OutOfServiceWearThreshold { get; set; } = 60.0f;
        public float OutOfOrderWearThreshold { get; set; } = 85.0f;
        public float BaseCleaningMinutes { get; set; } = 45f;
        public float BaseCheckInMinutes { get; set; } = 10f;
        public float BaseCheckOutMinutes { get; set; } = 8f;
        public float BaseMinorRepairMinutes { get; set; } = 30f;
        public float BaseOutOfOrderRepairMinutes { get; set; } = 60f;
        public float BaseInspectionMinutes { get; set; } = 10f;

        // Demand, pricing & reputation
        public float BaseDemandInquiriesPerDay { get; set; } = 5.5f;
        public float[] DayOfWeekDemandMultipliers { get; set; } = new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.2f, 1.2f, 1.0f };
        public float ReputationEmaNewWeight { get; set; } = 0.08f;
        public decimal MinRateMultiplier { get; set; } = 0.50m;
        public decimal MaxRateMultiplier { get; set; } = 2.00m;
        public float ElasticityOffset { get; set; } = 0.85f;
        public float ElasticitySlope { get; set; } = 1.80f;
        public float MinBookingConversion { get; set; } = 0.05f;
        public float MaxBookingConversion { get; set; } = 0.98f;
        public int MaxConcurrentLoans { get; set; } = 2;
        public int PayrollCycleDays { get; set; } = 30;

        // ADR-017 open gameplay defaults (configurable without rewrite)
        public bool EnableInspectionStep { get; set; } = false;
        public CurrencyDisplayMode CurrencyDisplayMode { get; set; } = CurrencyDisplayMode.OneToOne;
        public PropertyStartMode DefaultStartMode { get; set; } = PropertyStartMode.EmptyGridWithStarterStub;

        // Satisfaction weights (sum = 1.0)
        public SatisfactionWeightsConfig SatisfactionWeights { get; set; } = new SatisfactionWeightsConfig();

        // Offline baked calendar & climate demand config (optional sibling config/calendar.json)
        public CalendarConfig Calendar { get; set; } = CalendarConfig.CreateDefault();

        // Tables
        public List<RoomCategoryCostConfig> RoomCategoryCosts { get; set; } = new List<RoomCategoryCostConfig>();
        public List<RoomArchetypeConfig> RoomArchetypes { get; set; } = new List<RoomArchetypeConfig>();
        public List<StaffRoleConfig> StaffRoles { get; set; } = new List<StaffRoleConfig>();
        public List<GuestSegmentConfig> GuestSegments { get; set; } = new List<GuestSegmentConfig>();
        public List<LoanTierConfig> LoanTiers { get; set; } = new List<LoanTierConfig>();
        public List<MarketingTierConfig> MarketingTiers { get; set; } = new List<MarketingTierConfig>();
        public List<ProgressionTierConfig> ProgressionTiers { get; set; } = new List<ProgressionTierConfig>();
        public List<FurnitureItemDefinition> FurnitureCatalog { get; set; } = new List<FurnitureItemDefinition>();
        public List<DifficultyPresetConfig> DifficultyPresets { get; set; } = new List<DifficultyPresetConfig>();
        public ChallengeConfig Challenge { get; set; } = new ChallengeConfig();

        public static BalanceConfig CreateDefault()
        {
            return new BalanceConfig
            {
                RoomCategoryCosts = new List<RoomCategoryCostConfig>
                {
                    new RoomCategoryCostConfig { Category = RoomCategory.Corridor, MinWidth = 1, MinHeight = 1, CostPerTile = 60m, FixtureKitCost = 0m, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomCategoryCostConfig { Category = RoomCategory.Reception, MinWidth = 3, MinHeight = 3, CostPerTile = 120m, FixtureKitCost = 1200m, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomCategoryCostConfig { Category = RoomCategory.HousekeepingRoom, MinWidth = 2, MinHeight = 3, CostPerTile = 100m, FixtureKitCost = 800m, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomCategoryCostConfig { Category = RoomCategory.StaffRoom, MinWidth = 3, MinHeight = 3, CostPerTile = 100m, FixtureKitCost = 1000m, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomCategoryCostConfig { Category = RoomCategory.Restaurant, MinWidth = 4, MinHeight = 4, CostPerTile = 220m, FixtureKitCost = 6500m, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomCategoryCostConfig { Category = RoomCategory.Elevator, MinWidth = 2, MinHeight = 2, CostPerTile = 350m, FixtureKitCost = 4000m, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomCategoryCostConfig { Category = RoomCategory.Spa, MinWidth = 4, MinHeight = 4, CostPerTile = 260m, FixtureKitCost = 9000m, UnlockTier = ProgressionTier.Tier1Startup }
                },
                RoomArchetypes = new List<RoomArchetypeConfig>
                {
                    new RoomArchetypeConfig { Archetype = RoomArchetype.StandardSingle, MinWidth = 3, MinHeight = 4, CostPerTile = 180m, FixtureKitCost = 2040m, BaseNightlyPrice = 90m, MaxOccupancy = 1, BaseQuality = 50f, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomArchetypeConfig { Archetype = RoomArchetype.StandardDouble, MinWidth = 3, MinHeight = 4, CostPerTile = 200m, FixtureKitCost = 3000m, BaseNightlyPrice = 125m, MaxOccupancy = 2, BaseQuality = 58f, UnlockTier = ProgressionTier.Tier1Startup },
                    new RoomArchetypeConfig { Archetype = RoomArchetype.Family, MinWidth = 4, MinHeight = 4, CostPerTile = 220m, FixtureKitCost = 3800m, BaseNightlyPrice = 165m, MaxOccupancy = 4, BaseQuality = 68f, UnlockTier = ProgressionTier.Tier2Boutique },
                    new RoomArchetypeConfig { Archetype = RoomArchetype.Deluxe, MinWidth = 4, MinHeight = 4, CostPerTile = 260m, FixtureKitCost = 4040m, BaseNightlyPrice = 195m, MaxOccupancy = 2, BaseQuality = 78f, UnlockTier = ProgressionTier.Tier2Boutique },
                    new RoomArchetypeConfig { Archetype = RoomArchetype.Suite, MinWidth = 4, MinHeight = 6, CostPerTile = 350m, FixtureKitCost = 5100m, BaseNightlyPrice = 310m, MaxOccupancy = 4, BaseQuality = 92f, UnlockTier = ProgressionTier.Tier3CityHotel }
                },
                StaffRoles = new List<StaffRoleConfig>
                {
                    new StaffRoleConfig { Role = EmployeeRole.Receptionist, BaseMonthlySalary = 2400m },
                    new StaffRoleConfig { Role = EmployeeRole.Housekeeper, BaseMonthlySalary = 2100m },
                    new StaffRoleConfig { Role = EmployeeRole.MaintenanceTechnician, BaseMonthlySalary = 2610m }
                },
                GuestSegments = new List<GuestSegmentConfig>
                {
                    new GuestSegmentConfig { Segment = GuestSegment.Business, ShareWeight = 0.25f, MinPartySize = 1, MaxPartySize = 1, MinNights = 1, MaxNights = 2, PriceSensitivity = 0.35f, ServiceExpectation = 0.75f, FairPriceMultiplier = 1.05f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.StandardSingle, RoomArchetype.Deluxe } },
                    new GuestSegmentConfig { Segment = GuestSegment.Tourist, ShareWeight = 0.30f, MinPartySize = 1, MaxPartySize = 2, MinNights = 2, MaxNights = 3, PriceSensitivity = 0.55f, ServiceExpectation = 0.55f, FairPriceMultiplier = 1.00f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.StandardDouble } },
                    new GuestSegmentConfig { Segment = GuestSegment.Family, ShareWeight = 0.15f, MinPartySize = 3, MaxPartySize = 4, MinNights = 3, MaxNights = 5, PriceSensitivity = 0.70f, ServiceExpectation = 0.60f, FairPriceMultiplier = 0.95f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.Family, RoomArchetype.Suite } },
                    new GuestSegmentConfig { Segment = GuestSegment.EventVisitor, ShareWeight = 0.10f, MinPartySize = 1, MaxPartySize = 2, MinNights = 1, MaxNights = 3, PriceSensitivity = 0.25f, ServiceExpectation = 0.50f, FairPriceMultiplier = 1.15f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.StandardSingle, RoomArchetype.StandardDouble, RoomArchetype.Deluxe } },
                    new GuestSegmentConfig { Segment = GuestSegment.Luxury, ShareWeight = 0.05f, MinPartySize = 1, MaxPartySize = 2, MinNights = 2, MaxNights = 4, PriceSensitivity = 0.15f, ServiceExpectation = 0.90f, FairPriceMultiplier = 1.25f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.Deluxe, RoomArchetype.Suite } },
                    new GuestSegmentConfig { Segment = GuestSegment.Budget, ShareWeight = 0.10f, MinPartySize = 1, MaxPartySize = 2, MinNights = 1, MaxNights = 2, PriceSensitivity = 0.90f, ServiceExpectation = 0.35f, FairPriceMultiplier = 0.85f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.StandardSingle } },
                    new GuestSegmentConfig { Segment = GuestSegment.LongStay, ShareWeight = 0.05f, MinPartySize = 1, MaxPartySize = 1, MinNights = 7, MaxNights = 14, PriceSensitivity = 0.50f, ServiceExpectation = 0.50f, FairPriceMultiplier = 0.92f, PreferredArchetypes = new List<RoomArchetype> { RoomArchetype.StandardSingle, RoomArchetype.StandardDouble } }
                },
                LoanTiers = new List<LoanTierConfig>
                {
                    new LoanTierConfig { Tier = LoanTier.Starter, Principal = 25000m, MonthlyInterestRate = 0.01m, TermMonths = 30, MinReputation = 0f, MinProfitableMonths = 0, RequiredProgressionTier = ProgressionTier.Tier1Startup },
                    new LoanTierConfig { Tier = LoanTier.Growth, Principal = 75000m, MonthlyInterestRate = 0.0085m, TermMonths = 48, MinReputation = 55f, MinProfitableMonths = 1, RequiredProgressionTier = ProgressionTier.Tier2Boutique },
                    new LoanTierConfig { Tier = LoanTier.Expansion, Principal = 200000m, MonthlyInterestRate = 0.007m, TermMonths = 60, MinReputation = 70f, MinProfitableMonths = 3, RequiredProgressionTier = ProgressionTier.Tier3CityHotel }
                },
                MarketingTiers = new List<MarketingTierConfig>
                {
                    new MarketingTierConfig { Tier = MarketingTier.None, DailyCost = 0m, DemandMultiplier = 1.0f, MinReputation = 0f, RequiredProgressionTier = ProgressionTier.Tier1Startup },
                    new MarketingTierConfig { Tier = MarketingTier.LocalListings, DailyCost = 50m, DemandMultiplier = 1.15f, MinReputation = 0f, RequiredProgressionTier = ProgressionTier.Tier1Startup },
                    new MarketingTierConfig { Tier = MarketingTier.CityAds, DailyCost = 120m, DemandMultiplier = 1.35f, MinReputation = 45f, RequiredProgressionTier = ProgressionTier.Tier2Boutique },
                    new MarketingTierConfig { Tier = MarketingTier.TravelCampaigns, DailyCost = 300m, DemandMultiplier = 1.70f, MinReputation = 65f, RequiredProgressionTier = ProgressionTier.Tier3CityHotel }
                },
                ProgressionTiers = new List<ProgressionTierConfig>
                {
                    new ProgressionTierConfig { Tier = ProgressionTier.Tier1Startup, MinBookableRooms = 0, MinReputation = 0f, MinProfitableMonths = 0, MinCash = 0m },
                    new ProgressionTierConfig { Tier = ProgressionTier.Tier2Boutique, MinBookableRooms = 8, MinReputation = 55f, MinProfitableMonths = 1, MinCash = 0m },
                    new ProgressionTierConfig { Tier = ProgressionTier.Tier3CityHotel, MinBookableRooms = 14, MinReputation = 65f, MinProfitableMonths = 0, MinCash = 100000m }
                },
                FurnitureCatalog = new List<FurnitureItemDefinition>
                {
                    // Reception (4)
                    new FurnitureItemDefinition { Key = "reception_desk_oak", DisplayName = "Oak Reception Desk", Category = RoomCategory.Reception, CostEur = 900m, CheckInSpeedBonusPct = 12f, PrestigeBonus = 4f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "reception_desk_marble", DisplayName = "Marble Front Desk", Category = RoomCategory.Reception, CostEur = 2800m, CheckInSpeedBonusPct = 28f, ComfortBonus = 3f, PrestigeBonus = 12f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "reception_luggage_rack", DisplayName = "Brass Luggage Rack", Category = RoomCategory.Reception, CostEur = 650m, CheckInSpeedBonusPct = 8f, ComfortBonus = 4f, PrestigeBonus = 3f, MaxPerRoom = 2 },
                    new FurnitureItemDefinition { Key = "reception_key_cabinet", DisplayName = "Keycard Dispatch Cabinet", Category = RoomCategory.Reception, CostEur = 1100m, CheckInSpeedBonusPct = 15f, PrestigeBonus = 2f, MaxPerRoom = 1 },
                    // GuestRoom (4)
                    new FurnitureItemDefinition { Key = "guest_bed_single", DisplayName = "Comfort Single Bed", Category = RoomCategory.GuestRoom, CostEur = 700m, ComfortBonus = 8f, PrestigeBonus = 3f, RateBonusPct = 4f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "guest_bed_king", DisplayName = "Luxury King Bed", Category = RoomCategory.GuestRoom, CostEur = 1800m, ComfortBonus = 18f, PrestigeBonus = 10f, RateBonusPct = 10f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "guest_tv_55", DisplayName = "55\" Smart TV", Category = RoomCategory.GuestRoom, CostEur = 850m, ComfortBonus = 10f, PrestigeBonus = 5f, RateBonusPct = 5f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "guest_minibar", DisplayName = "Stocked Minibar", Category = RoomCategory.GuestRoom, CostEur = 650m, ComfortBonus = 8f, PrestigeBonus = 6f, RateBonusPct = 6f, MaxPerRoom = 1 },
                    // HousekeepingRoom (4)
                    new FurnitureItemDefinition { Key = "hk_cart_standard", DisplayName = "Standard Supply Cart", Category = RoomCategory.HousekeepingRoom, CostEur = 550m, CleanSpeedBonusPct = 12f, MaxPerRoom = 2 },
                    new FurnitureItemDefinition { Key = "hk_cart_deluxe", DisplayName = "Deluxe Housekeeping Cart", Category = RoomCategory.HousekeepingRoom, CostEur = 1400m, CleanSpeedBonusPct = 25f, PrestigeBonus = 2f, MaxPerRoom = 2 },
                    new FurnitureItemDefinition { Key = "hk_linen_shelf", DisplayName = "Organized Linen Rack", Category = RoomCategory.HousekeepingRoom, CostEur = 700m, CleanSpeedBonusPct = 10f, ComfortBonus = 2f, MaxPerRoom = 2 },
                    new FurnitureItemDefinition { Key = "hk_ironing_station", DisplayName = "Steam & Iron Station", Category = RoomCategory.HousekeepingRoom, CostEur = 950m, CleanSpeedBonusPct = 15f, ComfortBonus = 3f, MaxPerRoom = 1 },
                    // StaffRoom (4)
                    new FurnitureItemDefinition { Key = "staff_locker_basic", DisplayName = "Staff Lockers", Category = RoomCategory.StaffRoom, CostEur = 450m, MoraleRecoveryBonusPct = 10f, FatigueRecoveryBonusPct = 8f, MaxPerRoom = 2 },
                    new FurnitureItemDefinition { Key = "staff_coffee_machine", DisplayName = "Espresso Machine", Category = RoomCategory.StaffRoom, CostEur = 1100m, MoraleRecoveryBonusPct = 22f, FatigueRecoveryBonusPct = 20f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "staff_vending_snacks", DisplayName = "Snack Vending Machine", Category = RoomCategory.StaffRoom, CostEur = 1250m, MoraleRecoveryBonusPct = 18f, FatigueRecoveryBonusPct = 15f, MaxPerRoom = 1 },
                    new FurnitureItemDefinition { Key = "staff_tool_cabinet", DisplayName = "Pro Tool Cabinet", Category = RoomCategory.StaffRoom, CostEur = 1350m, RepairSpeedBonusPct = 25f, MoraleRecoveryBonusPct = 6f, MaxPerRoom = 1 }
                },
                DifficultyPresets = new List<DifficultyPresetConfig>
                {
                    new DifficultyPresetConfig
                    {
                        Preset = DifficultyPreset.Relaxed,
                        StartingCash = 120000m,
                        StartingDebt = 0m,
                        TaxRate = 0.10m,
                        StaffSalaryMultiplier = 0.85m,
                        CostOfGoodsMultiplier = 0.90m,
                        LoanInterestRateMultiplier = 0.70m,
                        RivalAggression = 0.0f,
                        DebuffsEnabled = false,
                        WearAndIncidentMultiplier = 0.60f
                    },
                    new DifficultyPresetConfig
                    {
                        Preset = DifficultyPreset.Normal,
                        StartingCash = 60000m,
                        StartingDebt = 0m,
                        TaxRate = 0.15m,
                        StaffSalaryMultiplier = 1.00m,
                        CostOfGoodsMultiplier = 1.00m,
                        LoanInterestRateMultiplier = 1.00m,
                        RivalAggression = 0.35f,
                        DebuffsEnabled = false,
                        WearAndIncidentMultiplier = 1.00f
                    },
                    new DifficultyPresetConfig
                    {
                        Preset = DifficultyPreset.Hard,
                        StartingCash = 40000m,
                        StartingDebt = 10000m,
                        TaxRate = 0.20m,
                        StaffSalaryMultiplier = 1.15m,
                        CostOfGoodsMultiplier = 1.12m,
                        LoanInterestRateMultiplier = 1.40m,
                        RivalAggression = 0.70f,
                        DebuffsEnabled = true,
                        WearAndIncidentMultiplier = 1.35f
                    },
                    new DifficultyPresetConfig
                    {
                        Preset = DifficultyPreset.Tycoon,
                        StartingCash = 28000m,
                        StartingDebt = 25000m,
                        TaxRate = 0.25m,
                        StaffSalaryMultiplier = 1.30m,
                        CostOfGoodsMultiplier = 1.25m,
                        LoanInterestRateMultiplier = 1.80m,
                        RivalAggression = 1.00f,
                        DebuffsEnabled = true,
                        WearAndIncidentMultiplier = 1.75f
                    }
                },
                Challenge = new ChallengeConfig()
            };
        }

        public DifficultyPresetConfig GetDifficultyPreset(DifficultyPreset preset)
        {
            if (DifficultyPresets != null)
            {
                for (int i = 0; i < DifficultyPresets.Count; i++)
                {
                    if (DifficultyPresets[i].Preset == preset)
                    {
                        return DifficultyPresets[i];
                    }
                }
            }

            // Fallback cleanly if loaded from an older balance.json without difficultyPresets.
            var def = CreateDefault();
            for (int i = 0; i < def.DifficultyPresets.Count; i++)
            {
                if (def.DifficultyPresets[i].Preset == preset)
                {
                    return def.DifficultyPresets[i];
                }
            }

            return def.DifficultyPresets[1]; // Normal
        }

        public decimal ResolveStartingCash(DifficultyPreset preset)
        {
            DifficultyPresetConfig pc = GetDifficultyPreset(preset);
            if (preset == DifficultyPreset.Normal && StartingCash != 60000m)
            {
                return StartingCash;
            }

            return pc.StartingCash;
        }

        public RoomArchetypeConfig GetArchetypeConfig(RoomArchetype archetype)
        {
            RoomArchetypeConfig? cfg = RoomArchetypes.FirstOrDefault(x => x.Archetype == archetype);
            if (cfg is null)
            {
                throw new InvalidOperationException($"Missing RoomArchetypeConfig for '{archetype}'.");
            }

            return cfg;
        }

        public RoomCategoryCostConfig GetCategoryCostConfig(RoomCategory category)
        {
            RoomCategoryCostConfig? cfg = RoomCategoryCosts.FirstOrDefault(x => x.Category == category);
            if (cfg is null)
            {
                switch (category)
                {
                    case RoomCategory.Elevator:
                        return new RoomCategoryCostConfig { Category = RoomCategory.Elevator, MinWidth = 2, MinHeight = 2, CostPerTile = 350m, FixtureKitCost = 4000m, UnlockTier = ProgressionTier.Tier1Startup };
                    case RoomCategory.Spa:
                        return new RoomCategoryCostConfig { Category = RoomCategory.Spa, MinWidth = 4, MinHeight = 4, CostPerTile = 260m, FixtureKitCost = 9000m, UnlockTier = ProgressionTier.Tier1Startup };
                    case RoomCategory.Restaurant:
                        return new RoomCategoryCostConfig { Category = RoomCategory.Restaurant, MinWidth = 4, MinHeight = 4, CostPerTile = 220m, FixtureKitCost = 6500m, UnlockTier = ProgressionTier.Tier1Startup };
                    default:
                        throw new InvalidOperationException($"Missing RoomCategoryCostConfig for '{category}'.");
                }
            }

            return cfg;
        }

        public StaffRoleConfig GetStaffRoleConfig(EmployeeRole role)
        {
            StaffRoleConfig? cfg = StaffRoles.FirstOrDefault(x => x.Role == role);
            if (cfg is null)
            {
                throw new InvalidOperationException($"Missing StaffRoleConfig for '{role}'.");
            }

            return cfg;
        }

        public LoanTierConfig GetLoanTierConfig(LoanTier tier)
        {
            LoanTierConfig? cfg = LoanTiers.FirstOrDefault(x => x.Tier == tier);
            if (cfg is null)
            {
                throw new InvalidOperationException($"Missing LoanTierConfig for '{tier}'.");
            }

            return cfg;
        }

        public MarketingTierConfig GetMarketingTierConfig(MarketingTier tier)
        {
            MarketingTierConfig? cfg = MarketingTiers.FirstOrDefault(x => x.Tier == tier);
            if (cfg is null)
            {
                throw new InvalidOperationException($"Missing MarketingTierConfig for '{tier}'.");
            }

            return cfg;
        }

        public FurnitureItemDefinition? GetFurnitureItem(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || FurnitureCatalog == null)
            {
                return null;
            }

            for (int i = 0; i < FurnitureCatalog.Count; i++)
            {
                FurnitureItemDefinition item = FurnitureCatalog[i];
                if (string.Equals(item.Key, key, StringComparison.Ordinal))
                {
                    return item;
                }
            }

            return null;
        }

        public DomainResult Validate()
        {
            if (DefaultGridWidth < 4 || DefaultGridHeight < 4)
            {
                return DomainResult.Fail("CONFIG_INVALID_GRID", "Default grid must be at least 4x4.");
            }

            if (DefaultEntranceX < 0 || DefaultEntranceX >= DefaultGridWidth ||
                DefaultEntranceY < 0 || DefaultEntranceY >= DefaultGridHeight)
            {
                return DomainResult.Fail("CONFIG_INVALID_ENTRANCE", "Default entrance tile must lie within grid bounds.");
            }

            if (OverdraftLimit > 0m)
            {
                return DomainResult.Fail("CONFIG_INVALID_OVERDRAFT", "OverdraftLimit must be <= 0.");
            }

            if (OverdraftGraceDays < 1)
            {
                return DomainResult.Fail("CONFIG_INVALID_GRACE", "OverdraftGraceDays must be >= 1.");
            }

            if (DemolishRefundRatio < 0m || DemolishRefundRatio > 1m)
            {
                return DomainResult.Fail("CONFIG_INVALID_REFUND", "DemolishRefundRatio must be in [0, 1].");
            }

            if (MinRateMultiplier <= 0m || MaxRateMultiplier < MinRateMultiplier)
            {
                return DomainResult.Fail("CONFIG_INVALID_RATE_BOUNDS", "Rate multipliers must satisfy 0 < Min <= Max.");
            }

            if (DayOfWeekDemandMultipliers == null || DayOfWeekDemandMultipliers.Length != 7)
            {
                return DomainResult.Fail("CONFIG_INVALID_DOW", "DayOfWeekDemandMultipliers must have exactly 7 entries.");
            }

            if (PayrollCycleDays < 1)
            {
                return DomainResult.Fail("CONFIG_INVALID_PAYROLL", "PayrollCycleDays must be >= 1.");
            }

            if (MaxConcurrentLoans < 0)
            {
                return DomainResult.Fail("CONFIG_INVALID_LOANS", "MaxConcurrentLoans cannot be negative.");
            }

            if (RoomArchetypes == null || RoomArchetypes.Count == 0)
            {
                return DomainResult.Fail("CONFIG_MISSING_ARCHETYPES", "RoomArchetypes must not be empty.");
            }

            if (GuestSegments == null || GuestSegments.Count == 0)
            {
                return DomainResult.Fail("CONFIG_MISSING_SEGMENTS", "GuestSegments must not be empty.");
            }

            if (FurnitureCatalog != null)
            {
                for (int i = 0; i < FurnitureCatalog.Count; i++)
                {
                    FurnitureItemDefinition f = FurnitureCatalog[i];
                    if (string.IsNullOrWhiteSpace(f.Key))
                    {
                        return DomainResult.Fail("CONFIG_INVALID_FURNITURE", "FurnitureCatalog item Key cannot be empty.");
                    }

                    if (f.CostEur < 0m)
                    {
                        return DomainResult.Fail("CONFIG_INVALID_FURNITURE", $"Furniture item '{f.Key}' CostEur cannot be negative.");
                    }

                    if (f.MaxPerRoom < 1)
                    {
                        return DomainResult.Fail("CONFIG_INVALID_FURNITURE", $"Furniture item '{f.Key}' MaxPerRoom must be >= 1.");
                    }
                }
            }

            return DomainResult.Ok();
        }
    }

    public sealed class SatisfactionWeightsConfig
    {
        public float Cleanliness { get; set; } = 0.30f;
        public float RoomQuality { get; set; } = 0.20f;
        public float CheckInService { get; set; } = 0.20f;
        public float ValueForMoney { get; set; } = 0.20f;
        public float Facilities { get; set; } = 0.10f;
    }

    public sealed class RoomCategoryCostConfig
    {
        public RoomCategory Category { get; set; }
        public int MinWidth { get; set; }
        public int MinHeight { get; set; }
        public decimal CostPerTile { get; set; }
        public decimal FixtureKitCost { get; set; }
        public ProgressionTier UnlockTier { get; set; } = ProgressionTier.Tier1Startup;
    }

    public sealed class RoomArchetypeConfig
    {
        public RoomArchetype Archetype { get; set; }
        public int MinWidth { get; set; }
        public int MinHeight { get; set; }
        public decimal CostPerTile { get; set; }
        public decimal FixtureKitCost { get; set; }
        public decimal BaseNightlyPrice { get; set; }
        public int MaxOccupancy { get; set; }
        public float BaseQuality { get; set; }
        public ProgressionTier UnlockTier { get; set; } = ProgressionTier.Tier1Startup;
    }

    public sealed class StaffRoleConfig
    {
        public EmployeeRole Role { get; set; }
        public decimal BaseMonthlySalary { get; set; }
    }

    public sealed class GuestSegmentConfig
    {
        public GuestSegment Segment { get; set; }
        public float ShareWeight { get; set; }
        public int MinPartySize { get; set; }
        public int MaxPartySize { get; set; }
        public int MinNights { get; set; }
        public int MaxNights { get; set; }
        public float PriceSensitivity { get; set; }
        public float ServiceExpectation { get; set; }
        public float FairPriceMultiplier { get; set; } = 1.0f;
        public List<RoomArchetype> PreferredArchetypes { get; set; } = new List<RoomArchetype>();
    }

    public sealed class LoanTierConfig
    {
        public LoanTier Tier { get; set; }
        public decimal Principal { get; set; }
        public decimal MonthlyInterestRate { get; set; }
        public int TermMonths { get; set; }
        public float MinReputation { get; set; }
        public int MinProfitableMonths { get; set; }
        public ProgressionTier RequiredProgressionTier { get; set; } = ProgressionTier.Tier1Startup;
    }

    public sealed class MarketingTierConfig
    {
        public MarketingTier Tier { get; set; }
        public decimal DailyCost { get; set; }
        public float DemandMultiplier { get; set; } = 1.0f;
        public float MinReputation { get; set; }
        public ProgressionTier RequiredProgressionTier { get; set; } = ProgressionTier.Tier1Startup;
    }

    public sealed class ProgressionTierConfig
    {
        public ProgressionTier Tier { get; set; }
        public int MinBookableRooms { get; set; }
        public float MinReputation { get; set; }
        public int MinProfitableMonths { get; set; }
        public decimal MinCash { get; set; }
    }

    public sealed class FurnitureItemDefinition
    {
        public string Key { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public RoomCategory Category { get; set; }
        public decimal CostEur { get; set; }
        public float CheckInSpeedBonusPct { get; set; }
        public float CleanSpeedBonusPct { get; set; }
        public float RepairSpeedBonusPct { get; set; }
        public float ComfortBonus { get; set; }
        public float PrestigeBonus { get; set; }
        public float RateBonusPct { get; set; }
        public float MoraleRecoveryBonusPct { get; set; }
        public float FatigueRecoveryBonusPct { get; set; }
        public int MaxPerRoom { get; set; } = 1;
    }

    public sealed class DifficultyPresetConfig
    {
        public DifficultyPreset Preset { get; set; } = DifficultyPreset.Normal;
        public decimal StartingCash { get; set; } = 60000m;
        public decimal StartingDebt { get; set; }
        public decimal TaxRate { get; set; } = 0.15m;
        public decimal StaffSalaryMultiplier { get; set; } = 1.00m;
        public decimal CostOfGoodsMultiplier { get; set; } = 1.00m;
        public decimal LoanInterestRateMultiplier { get; set; } = 1.00m;
        public float RivalAggression { get; set; } = 0.35f;
        public bool DebuffsEnabled { get; set; }
        public float WearAndIncidentMultiplier { get; set; } = 1.00f;
    }

    public sealed class ChallengeConfig
    {
        public decimal OverdraftDailyInterestRate { get; set; } = 0.01m;
        public int InsolvencyRecoveryDays { get; set; } = 15;
        public decimal BaseDailyRent { get; set; } = 8m;
        public decimal RentPerGridTile { get; set; } = 0.025m;
        public decimal RentAgeEscalationPer30Days { get; set; } = 0.05m;
        public decimal StarTierUtilityStep { get; set; } = 0.12m;
        public decimal StarPrestigeUpkeepBase { get; set; } = 3m;
        public int LoanCovenantLookbackDays { get; set; } = 90;
        public decimal LoanCovenantSurchargePerPriorLoan { get; set; } = 0.10m;

        public float PriceShareElasticity { get; set; } = -2.0f;
        public float QualityShareElasticity { get; set; } = 0.45f;
        public float MarketingShareElasticity { get; set; } = 0.35f;
        public float LoyalDemandReserve { get; set; } = 0.40f;
        public decimal CounterPromoCost { get; set; } = 600m;
        public int CounterPromoDurationDays { get; set; } = 6;
        public float CounterPromoShareBoost { get; set; } = 0.35f;
        public decimal RetentionBonusRate { get; set; } = 0.25m;
        public float RetentionBonusMoraleBoost { get; set; } = 25f;
        public int PoachWarningDays { get; set; } = 4;

        public int MacroMinWeeksInPhase { get; set; } = 4;
        public float MacroWeeklyTransitionChance { get; set; } = 0.12f;
        public float MacroDemandLagRate { get; set; } = 0.05f;

        public int FirstInspectionDay { get; set; } = 20;
        public int InspectionPassScore { get; set; } = 85;
        public int InspectionPassCadenceDays { get; set; } = 90;
        public int InspectionFailCadenceDays { get; set; } = 30;
        public decimal InspectionBaseDailyFine { get; set; } = 45m;
        public decimal InspectionRemediationBaseCost { get; set; } = 350m;
        public decimal InspectionRemediationPerRoomCost { get; set; } = 35m;
        public float InspectionPassReputationBonus { get; set; } = 2.5f;
        public float InspectionFailReputationPenalty { get; set; } = 4.0f;

        public decimal RenovationBaseCost { get; set; } = 320m;
        public decimal RenovationPerWearPointCost { get; set; } = 8m;
        public decimal RenovationAgeStepPer30Days { get; set; } = 0.05m;
        public int RenovationBoostDays { get; set; } = 14;
        public float RenovationQualityBonus { get; set; } = 10f;
        public int CrisisRecoveryDampingDays { get; set; } = 7;
    }
}

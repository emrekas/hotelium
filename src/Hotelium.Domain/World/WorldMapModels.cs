using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.World
{
    public sealed class CountryRivalTemplate
    {
        public string Id { get; }
        public string Name { get; }
        public RivalArchetype Archetype { get; }
        public decimal BaseRate { get; }
        public float QualityScore { get; }
        public float Aggression { get; }

        public CountryRivalTemplate(
            string id,
            string name,
            RivalArchetype archetype,
            decimal baseRate,
            float qualityScore,
            float aggression)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Archetype = archetype;
            BaseRate = baseRate;
            QualityScore = qualityScore;
            Aggression = aggression;
        }
    }

    public sealed class CountryDefinition
    {
        public string CountryCode { get; }
        public string CountryName { get; }
        public string CityName { get; }
        public string CurrencyCode { get; }
        public float MapX { get; }
        public float MapY { get; }
        public string? RequiredResearchId { get; }
        public decimal LandAcquisitionCost { get; }
        public float DemandMultiplier { get; }
        public float AdrMultiplier { get; }
        public float WageMultiplier { get; }
        public float BuildCostMultiplier { get; }
        public float CleanlinessWeightMultiplier { get; }
        public string ChallengeTitle { get; }
        public string ChallengeDescription { get; }
        public string PrimarySegmentsSummary { get; }
        public CountryRivalTemplate[] Rivals { get; }

        public CountryDefinition(
            string countryCode,
            string countryName,
            string cityName,
            string currencyCode,
            float mapX,
            float mapY,
            string? requiredResearchId,
            decimal landAcquisitionCost,
            float demandMultiplier,
            float adrMultiplier,
            float wageMultiplier,
            float buildCostMultiplier,
            float cleanlinessWeightMultiplier,
            string challengeTitle,
            string challengeDescription,
            string primarySegmentsSummary,
            CountryRivalTemplate[] rivals)
        {
            CountryCode = countryCode ?? throw new ArgumentNullException(nameof(countryCode));
            CountryName = countryName ?? throw new ArgumentNullException(nameof(countryName));
            CityName = cityName ?? throw new ArgumentNullException(nameof(cityName));
            CurrencyCode = currencyCode ?? "EUR";
            MapX = mapX;
            MapY = mapY;
            RequiredResearchId = requiredResearchId;
            LandAcquisitionCost = landAcquisitionCost;
            DemandMultiplier = demandMultiplier;
            AdrMultiplier = adrMultiplier;
            WageMultiplier = wageMultiplier;
            BuildCostMultiplier = buildCostMultiplier;
            CleanlinessWeightMultiplier = cleanlinessWeightMultiplier;
            ChallengeTitle = challengeTitle ?? string.Empty;
            ChallengeDescription = challengeDescription ?? string.Empty;
            PrimarySegmentsSummary = primarySegmentsSummary ?? string.Empty;
            Rivals = rivals ?? Array.Empty<CountryRivalTemplate>();
        }
    }

    public static class CountryMarketCatalog
    {
        private static readonly CountryDefinition[] Countries = new CountryDefinition[]
        {
            new CountryDefinition(
                "DE", "Germany", "Munich", "EUR", 0.525f, 0.255f, null,
                0m, 1.00f, 1.00f, 1.00f, 1.00f, 1.00f,
                "Balanced Home Market",
                "Predictable demand across trade fairs, business trips, and weekend city breaks.",
                "Business, Tourist, EventVisitor",
                new[]
                {
                    new CountryRivalTemplate("de_sparinn", "SparInn Express", RivalArchetype.BudgetUndercutter, 95m, 2.6f, 0.85f),
                    new CountryRivalTemplate("de_velvet", "Velvet Corner Boutique", RivalArchetype.BoutiqueQuality, 145m, 4.2f, 0.45f),
                    new CountryRivalTemplate("de_nordic", "NordicStay Group", RivalArchetype.CorporateChain, 120m, 3.5f, 0.65f)
                }),
            new CountryDefinition(
                "FR", "France", "Paris", "EUR", 0.495f, 0.270f, "global_eu_license",
                45000m, 1.25f, 1.28f, 1.15f, 1.18f, 1.10f,
                "Design & Gastronomy Capital",
                "Strong tourism year-round, but guests reward curated styling and top dining.",
                "Tourist, Luxury, Boutique",
                new[]
                {
                    new CountryRivalTemplate("fr_rive", "Hotel Rive Gauche", RivalArchetype.BoutiqueQuality, 195m, 4.4f, 0.55f),
                    new CountryRivalTemplate("fr_metro", "MetroStay Paris", RivalArchetype.BudgetUndercutter, 125m, 2.9f, 0.80f),
                    new CountryRivalTemplate("fr_lumiere", "Maison Lumiere", RivalArchetype.CorporateChain, 165m, 3.8f, 0.65f)
                }),
            new CountryDefinition(
                "IT", "Italy", "Amalfi Coast", "EUR", 0.535f, 0.315f, "global_eu_license",
                40000m, 1.18f, 1.22f, 0.92f, 1.10f, 1.05f,
                "Coastal Resort Flair",
                "Lower labor costs and high ADR from leisure travelers seeking scenic luxury.",
                "Tourist, Family, Luxury",
                new[]
                {
                    new CountryRivalTemplate("it_sole", "Villa del Sole", RivalArchetype.BoutiqueQuality, 185m, 4.3f, 0.50f),
                    new CountryRivalTemplate("it_costa", "Costa Breeze Inn", RivalArchetype.BudgetUndercutter, 115m, 3.0f, 0.70f),
                    new CountryRivalTemplate("it_aurora", "Aurora Mediterraneo", RivalArchetype.CorporateChain, 155m, 3.7f, 0.60f)
                }),
            new CountryDefinition(
                "UK", "United Kingdom", "London", "EUR", 0.475f, 0.225f, "global_eu_license",
                55000m, 1.30f, 1.32f, 1.22f, 1.22f, 1.05f,
                "Global Financial Hub",
                "High occupancy and premium corporate rates offset steeper wages and construction.",
                "Business, EventVisitor, Luxury",
                new[]
                {
                    new CountryRivalTemplate("uk_thames", "Thames Central", RivalArchetype.CorporateChain, 180m, 3.9f, 0.75f),
                    new CountryRivalTemplate("uk_soho", "Soho Velvet House", RivalArchetype.BoutiqueQuality, 215m, 4.5f, 0.55f),
                    new CountryRivalTemplate("uk_tube", "TubeSide Express", RivalArchetype.BudgetUndercutter, 130m, 2.7f, 0.90f)
                }),
            new CountryDefinition(
                "CH", "Switzerland", "Zermatt Alps", "EUR", 0.515f, 0.285f, "global_americas_alps",
                70000m, 1.10f, 1.55f, 1.45f, 1.35f, 1.25f,
                "Alpine Perfectionism",
                "Sky-high room rates demand spotless housekeeping and ultra-high staff skill.",
                "Luxury, Wellness, Tourist",
                new[]
                {
                    new CountryRivalTemplate("ch_glacier", "Glacier Crest Palace", RivalArchetype.BoutiqueQuality, 265m, 4.7f, 0.45f),
                    new CountryRivalTemplate("ch_alpine", "AlpinHaus Lodge", RivalArchetype.CorporateChain, 215m, 4.0f, 0.60f),
                    new CountryRivalTemplate("ch_trail", "TrailBase Chalet", RivalArchetype.BudgetUndercutter, 155m, 3.2f, 0.70f)
                }),
            new CountryDefinition(
                "US", "United States", "New York", "EUR", 0.255f, 0.305f, "global_americas_alps",
                85000m, 1.42f, 1.45f, 1.30f, 1.28f, 1.05f,
                "City That Never Sleeps",
                "Relentless demand from events and corporate accounts with fierce chain rivalry.",
                "Business, Tourist, EventVisitor",
                new[]
                {
                    new CountryRivalTemplate("us_empire", "Midtown Tower Suites", RivalArchetype.CorporateChain, 225m, 4.0f, 0.85f),
                    new CountryRivalTemplate("us_mercer", "Mercer Loft Boutique", RivalArchetype.BoutiqueQuality, 260m, 4.5f, 0.65f),
                    new CountryRivalTemplate("us_pods", "Hudson MicroStay", RivalArchetype.BudgetUndercutter, 145m, 2.9f, 0.95f)
                }),
            new CountryDefinition(
                "JP", "Japan", "Tokyo", "EUR", 0.865f, 0.335f, "global_asia_gulf",
                95000m, 1.35f, 1.38f, 1.18f, 1.30f, 1.35f,
                "Omotenashi Standard",
                "Guests expect immaculate cleanliness, quiet precision, and flawless service.",
                "Business, Tourist, Luxury",
                new[]
                {
                    new CountryRivalTemplate("jp_shinjuku", "Shinjuku Horizon", RivalArchetype.CorporateChain, 195m, 4.2f, 0.70f),
                    new CountryRivalTemplate("jp_kanso", "Kanso Ryokan Modern", RivalArchetype.BoutiqueQuality, 240m, 4.7f, 0.45f),
                    new CountryRivalTemplate("jp_capsule", "NeonCube Pods", RivalArchetype.BudgetUndercutter, 118m, 3.3f, 0.80f)
                }),
            new CountryDefinition(
                "AE", "United Arab Emirates", "Dubai", "EUR", 0.645f, 0.405f, "global_asia_gulf",
                120000m, 1.38f, 1.72f, 1.05f, 1.40f, 1.20f,
                "Ultra-Luxury Showcase",
                "Record ADR and affluent travelers who expect iconic flagship amenities.",
                "Luxury, Business, Family",
                new[]
                {
                    new CountryRivalTemplate("ae_palm", "Mirage Grand Palace", RivalArchetype.BoutiqueQuality, 320m, 4.8f, 0.60f),
                    new CountryRivalTemplate("ae_marina", "Marina Skyline Towers", RivalArchetype.CorporateChain, 245m, 4.2f, 0.75f),
                    new CountryRivalTemplate("ae_creek", "Creek Horizon Inn", RivalArchetype.BudgetUndercutter, 160m, 3.4f, 0.75f)
                })
        };

        private static readonly Dictionary<string, CountryDefinition> ByCode = BuildIndex();

        private static Dictionary<string, CountryDefinition> BuildIndex()
        {
            var dict = new Dictionary<string, CountryDefinition>(Countries.Length, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < Countries.Length; i++)
            {
                dict[Countries[i].CountryCode] = Countries[i];
            }
            return dict;
        }

        public static IReadOnlyList<CountryDefinition> All => Countries;

        public static CountryDefinition GetOrDefault(string? countryCode)
        {
            if (!string.IsNullOrWhiteSpace(countryCode) && ByCode.TryGetValue(countryCode!, out CountryDefinition? def))
            {
                return def;
            }
            return Countries[0];
        }

        public static CountryDefinition? GetByCode(string? countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
            {
                return null;
            }
            return ByCode.TryGetValue(countryCode!, out CountryDefinition? def) ? def : null;
        }
    }

    public sealed class HotelConceptDefinition
    {
        public HotelConceptType Concept { get; }
        public string DisplayName { get; }
        public string? RequiredResearchId { get; }
        public float DemandMultiplier { get; }
        public float AdrMultiplier { get; }
        public float BuildCostMultiplier { get; }
        public float UpkeepMultiplier { get; }
        public float SatisfactionBonus { get; }
        public string Summary { get; }

        public HotelConceptDefinition(
            HotelConceptType concept,
            string displayName,
            string? requiredResearchId,
            float demandMultiplier,
            float adrMultiplier,
            float buildCostMultiplier,
            float upkeepMultiplier,
            float satisfactionBonus,
            string summary)
        {
            Concept = concept;
            DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
            RequiredResearchId = requiredResearchId;
            DemandMultiplier = demandMultiplier;
            AdrMultiplier = adrMultiplier;
            BuildCostMultiplier = buildCostMultiplier;
            UpkeepMultiplier = upkeepMultiplier;
            SatisfactionBonus = satisfactionBonus;
            Summary = summary ?? string.Empty;
        }
    }

    public static class HotelConceptCatalog
    {
        private static readonly HotelConceptDefinition[] Concepts = new HotelConceptDefinition[]
        {
            new HotelConceptDefinition(
                HotelConceptType.StandardCity, "Standard City", null,
                1.00f, 1.00f, 1.00f, 1.00f, 0.0f,
                "Balanced baseline hospitality model for steady early growth."),
            new HotelConceptDefinition(
                HotelConceptType.BoutiqueArt, "Boutique Art", "concept_boutique",
                1.05f, 1.18f, 1.10f, 1.08f, 4.0f,
                "Curated aesthetics boost ADR and guest satisfaction."),
            new HotelConceptDefinition(
                HotelConceptType.BusinessHub, "Business Hub", "concept_business",
                1.18f, 1.12f, 1.05f, 1.05f, 2.0f,
                "Strong weekday corporate demand and reliable occupancy."),
            new HotelConceptDefinition(
                HotelConceptType.UrbanCapsule, "Urban Capsule", "concept_capsule",
                1.28f, 0.88f, 0.85f, 0.82f, 0.0f,
                "High-volume compact stays with low build and operating costs."),
            new HotelConceptDefinition(
                HotelConceptType.WellnessResort, "Wellness Resort", "concept_resort",
                1.08f, 1.32f, 1.20f, 1.18f, 6.0f,
                "High-margin sanctuary positioning paired with dining and spa."),
            new HotelConceptDefinition(
                HotelConceptType.GrandFlagship, "Grand Flagship", "concept_flagship",
                1.22f, 1.48f, 1.30f, 1.28f, 8.0f,
                "Iconic landmark status maximizing ADR, demand, and prestige.")
        };

        private static readonly Dictionary<HotelConceptType, HotelConceptDefinition> ByType = BuildIndex();

        private static Dictionary<HotelConceptType, HotelConceptDefinition> BuildIndex()
        {
            var dict = new Dictionary<HotelConceptType, HotelConceptDefinition>(Concepts.Length);
            for (int i = 0; i < Concepts.Length; i++)
            {
                dict[Concepts[i].Concept] = Concepts[i];
            }
            return dict;
        }

        public static IReadOnlyList<HotelConceptDefinition> All => Concepts;

        public static HotelConceptDefinition Get(HotelConceptType concept)
        {
            return ByType.TryGetValue(concept, out HotelConceptDefinition? def) ? def : Concepts[0];
        }
    }

    public sealed class OwnedHotelBranch
    {
        public string BranchId { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = "DE";
        public HotelConceptType Concept { get; set; } = HotelConceptType.StandardCity;
        public int Level { get; set; } = 1;
        public int RoomCount { get; set; }
        public int UnlockedFloors { get; set; } = 1;
        public float StarRating { get; set; } = 2.5f;
        public decimal EstimatedDailyRevenue { get; set; }
        public decimal EstimatedDailyProfit { get; set; }
        public float MarketSharePercent { get; set; } = 25f;
        public int LaunchedOnDay { get; set; }
        public string? SerializedPropertyStateJson { get; set; }

        public OwnedHotelBranch Clone()
        {
            return new OwnedHotelBranch
            {
                BranchId = BranchId,
                HotelName = HotelName,
                CountryCode = CountryCode,
                Concept = Concept,
                Level = Level,
                RoomCount = RoomCount,
                UnlockedFloors = UnlockedFloors,
                StarRating = StarRating,
                EstimatedDailyRevenue = EstimatedDailyRevenue,
                EstimatedDailyProfit = EstimatedDailyProfit,
                MarketSharePercent = MarketSharePercent,
                LaunchedOnDay = LaunchedOnDay,
                SerializedPropertyStateJson = SerializedPropertyStateJson
            };
        }
    }

    public sealed class EmpireState
    {
        public string ActiveBranchId { get; set; } = "branch_de_hq";
        public string ActiveCountryCode { get; set; } = "DE";
        public HotelConceptType ActiveConcept { get; set; } = HotelConceptType.StandardCity;
        public List<OwnedHotelBranch> Branches { get; set; } = new List<OwnedHotelBranch>();
        public decimal TotalEmpireDailyProfitLastDay { get; set; }

        public OwnedHotelBranch EnsureStarterBranch(string hotelName)
        {
            if (Branches.Count == 0)
            {
                var starter = new OwnedHotelBranch
                {
                    BranchId = "branch_de_hq",
                    HotelName = string.IsNullOrWhiteSpace(hotelName) ? "Hotelium Flagship" : hotelName,
                    CountryCode = "DE",
                    Concept = HotelConceptType.StandardCity,
                    Level = 1,
                    RoomCount = 0,
                    UnlockedFloors = 1,
                    StarRating = 2.5f,
                    EstimatedDailyRevenue = 0m,
                    EstimatedDailyProfit = 0m,
                    MarketSharePercent = 25f,
                    LaunchedOnDay = 0
                };
                Branches.Add(starter);
                ActiveBranchId = starter.BranchId;
                ActiveCountryCode = starter.CountryCode;
                ActiveConcept = starter.Concept;
                return starter;
            }

            OwnedHotelBranch? existing = GetBranch(ActiveBranchId);
            if (existing == null)
            {
                existing = Branches[0];
                ActiveBranchId = existing.BranchId;
                ActiveCountryCode = existing.CountryCode;
                ActiveConcept = existing.Concept;
            }
            return existing;
        }

        public OwnedHotelBranch? GetBranch(string? branchId)
        {
            if (string.IsNullOrWhiteSpace(branchId))
            {
                return null;
            }
            for (int i = 0; i < Branches.Count; i++)
            {
                if (string.Equals(Branches[i].BranchId, branchId, StringComparison.Ordinal))
                {
                    return Branches[i];
                }
            }
            return null;
        }

        public void AddBranch(OwnedHotelBranch branch)
        {
            if (branch is null) throw new ArgumentNullException(nameof(branch));
            OwnedHotelBranch? existing = GetBranch(branch.BranchId);
            if (existing != null)
            {
                int idx = Branches.IndexOf(existing);
                Branches[idx] = branch;
            }
            else
            {
                Branches.Add(branch);
            }
        }

        public bool SetActiveBranch(string branchId)
        {
            OwnedHotelBranch? branch = GetBranch(branchId);
            if (branch == null)
            {
                return false;
            }

            ActiveBranchId = branch.BranchId;
            ActiveCountryCode = branch.CountryCode;
            ActiveConcept = branch.Concept;
            return true;
        }

        public EmpireState Clone()
        {
            var copy = new EmpireState
            {
                ActiveBranchId = ActiveBranchId,
                ActiveCountryCode = ActiveCountryCode,
                ActiveConcept = ActiveConcept,
                TotalEmpireDailyProfitLastDay = TotalEmpireDailyProfitLastDay,
                Branches = new List<OwnedHotelBranch>(Branches.Count)
            };
            for (int i = 0; i < Branches.Count; i++)
            {
                copy.Branches.Add(Branches[i].Clone());
            }
            return copy;
        }
    }
}

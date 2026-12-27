using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Research
{
    public sealed class ResearchNodeDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public ResearchCategory Category { get; }
        public decimal Cost { get; }
        public int DaysRequired { get; }
        public string[] PrerequisiteIds { get; }
        public string UnlockSummary { get; }

        public ResearchNodeDefinition(
            string id,
            string name,
            string description,
            ResearchCategory category,
            decimal cost,
            int daysRequired,
            string[] prerequisiteIds,
            string unlockSummary)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Description = description ?? throw new ArgumentNullException(nameof(description));
            Category = category;
            Cost = cost;
            DaysRequired = daysRequired < 1 ? 1 : daysRequired;
            PrerequisiteIds = prerequisiteIds ?? Array.Empty<string>();
            UnlockSummary = unlockSummary ?? string.Empty;
        }
    }

    public static class ResearchCatalog
    {
        private static readonly string[] NoPrereqs = Array.Empty<string>();

        private static readonly ResearchNodeDefinition[] Nodes = new ResearchNodeDefinition[]
        {
            // Architecture (4)
            new ResearchNodeDefinition(
                "arch_floor_2",
                "Structural Core II",
                "Reinforce structural columns and lift shafts to support a second guest floor.",
                ResearchCategory.Architecture,
                12000m,
                5,
                NoPrereqs,
                "Unlocks Floor 2 & Elevator construction"),
            new ResearchNodeDefinition(
                "arch_floor_3",
                "Mid-Rise Framing",
                "Upgrade vertical bracing and utilities risers for a three-story hotel.",
                ResearchCategory.Architecture,
                28000m,
                8,
                new[] { "arch_floor_2" },
                "Unlocks Floor 3 construction"),
            new ResearchNodeDefinition(
                "arch_floor_4_5",
                "High-Rise Engineering",
                "Deep-pile foundations and pressurized water cores for 4-5 floor flagships.",
                ResearchCategory.Architecture,
                65000m,
                12,
                new[] { "arch_floor_3" },
                "Unlocks Floors 4 & 5 construction"),
            new ResearchNodeDefinition(
                "arch_modular_grid",
                "Modular Construction",
                "Prefabricated wall panels reduce build costs and open early lot expansion.",
                ResearchCategory.Architecture,
                15000m,
                6,
                NoPrereqs,
                "-15% room build cost & early grid expansion"),

            // HotelConcepts (5)
            new ResearchNodeDefinition(
                "concept_boutique",
                "Boutique Design Language",
                "Curated local art and signature styling that lifts average daily rates.",
                ResearchCategory.HotelConcepts,
                10000m,
                5,
                NoPrereqs,
                "Unlocks Boutique Art concept"),
            new ResearchNodeDefinition(
                "concept_capsule",
                "Compact Micro-Hospitality",
                "High-density urban pods designed for solo travelers and low upkeep.",
                ResearchCategory.HotelConcepts,
                14000m,
                6,
                NoPrereqs,
                "Unlocks Urban Capsule concept"),
            new ResearchNodeDefinition(
                "concept_business",
                "Executive Hub Standards",
                "Dedicated work lounges and reliable meeting tech for corporate travelers.",
                ResearchCategory.HotelConcepts,
                18000m,
                7,
                new[] { "concept_boutique" },
                "Unlocks Business Hub concept"),
            new ResearchNodeDefinition(
                "concept_resort",
                "Wellness & Resort Blueprint",
                "Holistic sanctuary layout attracting high-spend leisure guests.",
                ResearchCategory.HotelConcepts,
                35000m,
                10,
                new[] { "concept_boutique" },
                "Unlocks Wellness Resort concept"),
            new ResearchNodeDefinition(
                "concept_flagship",
                "Grand Flagship Charter",
                "Iconic landmark standards combining prestige architecture with luxury service.",
                ResearchCategory.HotelConcepts,
                75000m,
                14,
                new[] { "concept_resort", "arch_floor_3" },
                "Unlocks Grand Flagship concept"),

            // Amenities (3)
            new ResearchNodeDefinition(
                "amenity_restaurant",
                "Bistro Kitchen Standards",
                "Code-compliant commercial kitchen blueprints for in-house dining revenue.",
                ResearchCategory.Amenities,
                9000m,
                4,
                NoPrereqs,
                "Unlocks Restaurant room & F&B revenue"),
            new ResearchNodeDefinition(
                "amenity_spa",
                "Thermal Spa Engineering",
                "Steam rooms, filtration, and acoustic insulation for wellness suites.",
                ResearchCategory.Amenities,
                22000m,
                7,
                new[] { "amenity_restaurant" },
                "Unlocks Spa room & wellness revenue"),
            new ResearchNodeDefinition(
                "amenity_vip_concierge",
                "VIP Concierge Desk",
                "Dedicated itinerary curators who boost guest satisfaction across stays.",
                ResearchCategory.Amenities,
                25000m,
                8,
                new[] { "concept_boutique" },
                "+8 guest satisfaction & prestige bonus"),

            // Operations (3)
            new ResearchNodeDefinition(
                "ops_keyless",
                "Keyless Mobile Check-In",
                "Digital room keys shorten desk queues and reduce receptionist fatigue.",
                ResearchCategory.Operations,
                11000m,
                5,
                NoPrereqs,
                "-15% receptionist fatigue & faster check-in"),
            new ResearchNodeDefinition(
                "ops_green_hotel",
                "Green Efficiency Retrofit",
                "Smart HVAC, LED dimming, and heat recovery trim daily utility expenses.",
                ResearchCategory.Operations,
                16000m,
                6,
                NoPrereqs,
                "-25% daily utilities & upkeep costs"),
            new ResearchNodeDefinition(
                "ops_yield_ai",
                "Dynamic Yield Analytics",
                "Predictive occupancy pricing lifts booking conversion across all segments.",
                ResearchCategory.Operations,
                20000m,
                7,
                new[] { "ops_keyless" },
                "+8% booking conversion"),

            // GlobalExpansion (3)
            new ResearchNodeDefinition(
                "global_eu_license",
                "European Operating License",
                "Cross-border hospitality permits opening flagship markets across Europe.",
                ResearchCategory.GlobalExpansion,
                25000m,
                7,
                new[] { "concept_boutique" },
                "Unlocks France, Italy & UK expansion"),
            new ResearchNodeDefinition(
                "global_americas_alps",
                "Transatlantic & Alpine Charter",
                "High-altitude and North American compliance for luxury destination branches.",
                ResearchCategory.GlobalExpansion,
                55000m,
                10,
                new[] { "global_eu_license", "arch_floor_2" },
                "Unlocks Switzerland & USA expansion"),
            new ResearchNodeDefinition(
                "global_asia_gulf",
                "Global Sovereign Permits",
                "Ultra-luxury licensing to enter Tokyo and Dubai flagship markets.",
                ResearchCategory.GlobalExpansion,
                110000m,
                14,
                new[] { "global_americas_alps", "concept_resort" },
                "Unlocks Japan & UAE expansion")
        };

        private static readonly Dictionary<string, ResearchNodeDefinition> ById = BuildIndex();

        private static Dictionary<string, ResearchNodeDefinition> BuildIndex()
        {
            var dict = new Dictionary<string, ResearchNodeDefinition>(Nodes.Length, StringComparer.Ordinal);
            for (int i = 0; i < Nodes.Length; i++)
            {
                dict[Nodes[i].Id] = Nodes[i];
            }
            return dict;
        }

        public static IReadOnlyList<ResearchNodeDefinition> All => Nodes;

        public static ResearchNodeDefinition? GetById(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }
            return ById.TryGetValue(id!, out ResearchNodeDefinition? def) ? def : null;
        }

        public static IReadOnlyList<ResearchNodeDefinition> GetByCategory(ResearchCategory category)
        {
            var result = new List<ResearchNodeDefinition>();
            for (int i = 0; i < Nodes.Length; i++)
            {
                if (Nodes[i].Category == category)
                {
                    result.Add(Nodes[i]);
                }
            }
            return result;
        }
    }

    public sealed class ResearchState
    {
        public HashSet<string> CompletedNodeIds { get; set; } = new HashSet<string>(StringComparer.Ordinal);
        public string? ActiveNodeId { get; set; }
        public int ActiveDaysProgress { get; set; }
        public int ActiveDaysRequired { get; set; }

        public bool IsCompleted(string? nodeId)
        {
            if (string.IsNullOrEmpty(nodeId))
            {
                return false;
            }
            return CompletedNodeIds.Contains(nodeId!);
        }

        public bool CanStart(ResearchNodeDefinition definition)
        {
            if (definition is null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(ActiveNodeId))
            {
                return false;
            }
            if (IsCompleted(definition.Id))
            {
                return false;
            }

            string[] prereqs = definition.PrerequisiteIds;
            for (int i = 0; i < prereqs.Length; i++)
            {
                if (!IsCompleted(prereqs[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public bool Start(ResearchNodeDefinition definition)
        {
            if (!CanStart(definition))
            {
                return false;
            }

            ActiveNodeId = definition.Id;
            ActiveDaysProgress = 0;
            ActiveDaysRequired = Math.Max(1, definition.DaysRequired);
            return true;
        }

        public bool Cancel()
        {
            if (string.IsNullOrEmpty(ActiveNodeId))
            {
                return false;
            }

            ActiveNodeId = null;
            ActiveDaysProgress = 0;
            ActiveDaysRequired = 0;
            return true;
        }

        public string? AdvanceOneDay()
        {
            return AccelerateDays(1);
        }

        public string? AccelerateDays(int days)
        {
            if (days <= 0 || string.IsNullOrEmpty(ActiveNodeId))
            {
                return null;
            }

            ActiveDaysProgress += days;
            if (ActiveDaysRequired < 1)
            {
                ActiveDaysRequired = 1;
            }

            if (ActiveDaysProgress >= ActiveDaysRequired)
            {
                string completedId = ActiveNodeId!;
                CompletedNodeIds.Add(completedId);
                ActiveNodeId = null;
                ActiveDaysProgress = 0;
                ActiveDaysRequired = 0;
                return completedId;
            }

            return null;
        }

        public void Restore(IEnumerable<string>? completedNodeIds, string? activeNodeId, int activeDaysProgress, int activeDaysRequired)
        {
            CompletedNodeIds.Clear();
            if (completedNodeIds != null)
            {
                foreach (string id in completedNodeIds)
                {
                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        CompletedNodeIds.Add(id);
                    }
                }
            }

            ActiveNodeId = string.IsNullOrWhiteSpace(activeNodeId) ? null : activeNodeId;
            ActiveDaysProgress = Math.Max(0, activeDaysProgress);
            ActiveDaysRequired = string.IsNullOrEmpty(ActiveNodeId) ? 0 : Math.Max(1, activeDaysRequired);
        }

        public ResearchState Clone()
        {
            var copy = new ResearchState();
            copy.Restore(CompletedNodeIds, ActiveNodeId, ActiveDaysProgress, ActiveDaysRequired);
            return copy;
        }
    }
}

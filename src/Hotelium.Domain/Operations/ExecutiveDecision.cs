using System;
using System.Collections.Generic;

namespace Hotelium.Domain.Operations
{
    public sealed class ExecutiveDecisionOption
    {
        public int OptionIndex { get; set; }
        public string Label { get; set; } = string.Empty;
        public string EffectSummary { get; set; } = string.Empty;
        public decimal CashDelta { get; set; }
        public float ReputationDelta { get; set; }
        public int ResearchDaysDelta { get; set; }
        public int DemandBoostDays { get; set; }
        public float DemandBoostMultiplier { get; set; } = 1.0f;
        public float StaffSkillDelta { get; set; }
        public float StaffMoraleDelta { get; set; }
        public float RoomConditionDelta { get; set; }

        public ExecutiveDecisionOption Clone()
        {
            return new ExecutiveDecisionOption
            {
                OptionIndex = OptionIndex,
                Label = Label,
                EffectSummary = EffectSummary,
                CashDelta = CashDelta,
                ReputationDelta = ReputationDelta,
                ResearchDaysDelta = ResearchDaysDelta,
                DemandBoostDays = DemandBoostDays,
                DemandBoostMultiplier = DemandBoostMultiplier,
                StaffSkillDelta = StaffSkillDelta,
                StaffMoraleDelta = StaffMoraleDelta,
                RoomConditionDelta = RoomConditionDelta
            };
        }
    }

    public sealed class ExecutiveDecisionItem
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryTag { get; set; } = string.Empty;
        public int SpawnedOnDay { get; set; }
        public int ExpiresOnDay { get; set; }
        public List<ExecutiveDecisionOption> Options { get; set; } = new List<ExecutiveDecisionOption>();
        public bool IsResolved { get; set; }

        public ExecutiveDecisionItem Clone()
        {
            var copy = new ExecutiveDecisionItem
            {
                Id = Id,
                Title = Title,
                Description = Description,
                CategoryTag = CategoryTag,
                SpawnedOnDay = SpawnedOnDay,
                ExpiresOnDay = ExpiresOnDay,
                IsResolved = IsResolved,
                Options = new List<ExecutiveDecisionOption>(Options.Count)
            };
            for (int i = 0; i < Options.Count; i++)
            {
                copy.Options.Add(Options[i].Clone());
            }
            return copy;
        }
    }

    public sealed class ExecutiveDecisionTemplate
    {
        public string TemplateId { get; }
        public string Title { get; }
        public string Description { get; }
        public string CategoryTag { get; }
        public int LifetimeDays { get; }
        public ExecutiveDecisionOption[] Options { get; }

        public ExecutiveDecisionTemplate(
            string templateId,
            string title,
            string description,
            string categoryTag,
            int lifetimeDays,
            ExecutiveDecisionOption[] options)
        {
            TemplateId = templateId;
            Title = title;
            Description = description;
            CategoryTag = categoryTag;
            LifetimeDays = lifetimeDays;
            Options = options;
        }

        public ExecutiveDecisionItem Instantiate(string id, int currentDay)
        {
            var item = new ExecutiveDecisionItem
            {
                Id = id,
                Title = Title,
                Description = Description,
                CategoryTag = CategoryTag,
                SpawnedOnDay = currentDay,
                ExpiresOnDay = currentDay + Math.Max(2, LifetimeDays),
                IsResolved = false,
                Options = new List<ExecutiveDecisionOption>(Options.Length)
            };
            for (int i = 0; i < Options.Length; i++)
            {
                ExecutiveDecisionOption opt = Options[i].Clone();
                opt.OptionIndex = i;
                item.Options.Add(opt);
            }
            return item;
        }
    }

    public static class ExecutiveDecisionCatalog
    {
        private static readonly ExecutiveDecisionTemplate[] Templates = new ExecutiveDecisionTemplate[]
        {
            new ExecutiveDecisionTemplate(
                "corp_contract",
                "Corporate Group Contract",
                "A regional consulting firm requests a guaranteed room block and priority service.",
                "Commercial",
                5,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Sign Block Deal", EffectSummary = "+€3,200 cash, +15% demand (5d)", CashDelta = 3200m, DemandBoostDays = 5, DemandBoostMultiplier = 1.15f },
                    new ExecutiveDecisionOption { Label = "Premium Terms", EffectSummary = "+€1,800 cash, +2.5 rep", CashDelta = 1800m, ReputationDelta = 2.5f },
                    new ExecutiveDecisionOption { Label = "Decline Politely", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "travel_influencer",
                "Travel Influencer Visit",
                "A prominent hospitality creator offers to feature your hotel this week.",
                "Marketing",
                4,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Host VIP Stay", EffectSummary = "-€800, +35% demand (6d), +3 rep", CashDelta = -800m, DemandBoostDays = 6, DemandBoostMultiplier = 1.35f, ReputationDelta = 3.0f },
                    new ExecutiveDecisionOption { Label = "Standard Invite", EffectSummary = "+18% demand (4d)", DemandBoostDays = 4, DemandBoostMultiplier = 1.18f },
                    new ExecutiveDecisionOption { Label = "Pass Offer", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "linen_clearance",
                "Luxury Linen Clearance",
                "A five-star supplier is liquidating Egyptian cotton linens at steep discount.",
                "Procurement",
                5,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Bulk Purchase", EffectSummary = "-€1,400, +2.5 rep, +15 condition", CashDelta = -1400m, ReputationDelta = 2.5f, RoomConditionDelta = 15f },
                    new ExecutiveDecisionOption { Label = "Trial Order", EffectSummary = "-€500, +1.0 rep, +6 condition", CashDelta = -500m, ReputationDelta = 1.0f, RoomConditionDelta = 6f },
                    new ExecutiveDecisionOption { Label = "Keep Current", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "hospitality_academy",
                "Hospitality Academy Workshop",
                "Local culinary and service trainers propose an intensive team workshop.",
                "Staff",
                5,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Enroll All Staff", EffectSummary = "-€1,600, +6 skill, +12 morale", CashDelta = -1600m, StaffSkillDelta = 6f, StaffMoraleDelta = 12f },
                    new ExecutiveDecisionOption { Label = "Team Retreat", EffectSummary = "-€600, +10 morale", CashDelta = -600m, StaffMoraleDelta = 10f },
                    new ExecutiveDecisionOption { Label = "Skip Cohort", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "district_festival",
                "District Festival Sponsorship",
                "City organizers invite hotels to sponsor the upcoming cultural weekend.",
                "Events",
                4,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Headline Sponsor", EffectSummary = "-€2,200, +40% demand (7d), +3.5 rep", CashDelta = -2200m, DemandBoostDays = 7, DemandBoostMultiplier = 1.40f, ReputationDelta = 3.5f },
                    new ExecutiveDecisionOption { Label = "Booth Partner", EffectSummary = "-€750, +20% demand (4d)", CashDelta = -750m, DemandBoostDays = 4, DemandBoostMultiplier = 1.20f },
                    new ExecutiveDecisionOption { Label = "Opt Out", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "municipal_rd_grant",
                "Municipal R&D Grant",
                "An innovation agency offers co-funding for active hotel R&D programs.",
                "Research",
                6,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Accelerate Lab", EffectSummary = "+€2,500 cash, +3 research days", CashDelta = 2500m, ResearchDaysDelta = 3 },
                    new ExecutiveDecisionOption { Label = "Bank Stipend", EffectSummary = "+€3,800 cash", CashDelta = 3800m },
                    new ExecutiveDecisionOption { Label = "Deep Study", EffectSummary = "+5 research days", ResearchDaysDelta = 5 }
                }),
            new ExecutiveDecisionTemplate(
                "vip_delegation",
                "VIP Diplomatic Delegation",
                "Visiting officials request discreet accommodations and top-tier rooms.",
                "Prestige",
                4,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Full Protocol", EffectSummary = "+€4,500 cash, +4.0 rep", CashDelta = 4500m, ReputationDelta = 4.0f },
                    new ExecutiveDecisionOption { Label = "Standard Block", EffectSummary = "+€2,400 cash, +1.5 rep", CashDelta = 2400m, ReputationDelta = 1.5f },
                    new ExecutiveDecisionOption { Label = "Decline Request", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "eco_audit_grant",
                "Eco-Tourism Audit Grant",
                "Sustainability auditors offer green certification rebates and media coverage.",
                "Operations",
                5,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Fast-Track Audit", EffectSummary = "+€1,800 cash, +2 research days, +2 rep", CashDelta = 1800m, ResearchDaysDelta = 2, ReputationDelta = 2.0f },
                    new ExecutiveDecisionOption { Label = "Take Rebate", EffectSummary = "+€2,600 cash", CashDelta = 2600m },
                    new ExecutiveDecisionOption { Label = "Defer Audit", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "ota_featured",
                "OTA Featured Placement",
                "A major booking portal offers top-of-page visibility for a limited window.",
                "Marketing",
                4,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Front Page Slot", EffectSummary = "-€1,500, +38% demand (6d)", CashDelta = -1500m, DemandBoostDays = 6, DemandBoostMultiplier = 1.38f },
                    new ExecutiveDecisionOption { Label = "Weekend Boost", EffectSummary = "-€550, +18% demand (3d)", CashDelta = -550m, DemandBoostDays = 3, DemandBoostMultiplier = 1.18f },
                    new ExecutiveDecisionOption { Label = "Decline Offer", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "culinary_popup",
                "Culinary Pop-Up Night",
                "A guest chef wants to host a tasting event in your lobby and dining hall.",
                "Amenities",
                5,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Co-Host Gala", EffectSummary = "+€2,200 cash, +3 rep, +20% demand (3d)", CashDelta = 2200m, ReputationDelta = 3.0f, DemandBoostDays = 3, DemandBoostMultiplier = 1.20f },
                    new ExecutiveDecisionOption { Label = "Staff Tasting", EffectSummary = "-€400, +15 morale", CashDelta = -400m, StaffMoraleDelta = 15f },
                    new ExecutiveDecisionOption { Label = "Pass Event", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "headhunter_deal",
                "Executive Headhunter Deal",
                "A recruiting boutique offers rapid coaching for your existing front-line team.",
                "Staff",
                5,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Executive Sprint", EffectSummary = "-€1,800, +8 skill, +8 morale", CashDelta = -1800m, StaffSkillDelta = 8f, StaffMoraleDelta = 8f },
                    new ExecutiveDecisionOption { Label = "Morale Bonus", EffectSummary = "-€900, +18 morale", CashDelta = -900m, StaffMoraleDelta = 18f },
                    new ExecutiveDecisionOption { Label = "Decline", EffectSummary = "No impact" }
                }),
            new ExecutiveDecisionTemplate(
                "renovation_rebate",
                "Bulk Renovation Rebate",
                "A contractor syndicate offers discounted preventive refresh across all rooms.",
                "Maintenance",
                6,
                new[]
                {
                    new ExecutiveDecisionOption { Label = "Property Refresh", EffectSummary = "-€1,200, +25 condition, +1.5 rep", CashDelta = -1200m, RoomConditionDelta = 25f, ReputationDelta = 1.5f },
                    new ExecutiveDecisionOption { Label = "Light Touch-Up", EffectSummary = "-€400, +10 condition", CashDelta = -400m, RoomConditionDelta = 10f },
                    new ExecutiveDecisionOption { Label = "Defer Work", EffectSummary = "No impact" }
                })
        };

        public static IReadOnlyList<ExecutiveDecisionTemplate> All => Templates;
    }

    public sealed class ExecutiveDecisionState
    {
        public List<ExecutiveDecisionItem> ActiveDecisions { get; set; } = new List<ExecutiveDecisionItem>();
        public int NextDecisionDay { get; set; } = 2;
        public int DemandBoostUntilDay { get; set; }
        public float ActiveDemandBoostMultiplier { get; set; } = 1.0f;
        public int TotalResolvedCount { get; set; }

        public List<ExecutiveDecisionItem> GetPendingDecisions()
        {
            var result = new List<ExecutiveDecisionItem>();
            for (int i = 0; i < ActiveDecisions.Count; i++)
            {
                if (!ActiveDecisions[i].IsResolved)
                {
                    result.Add(ActiveDecisions[i]);
                }
            }
            return result;
        }

        public ExecutiveDecisionState Clone()
        {
            var copy = new ExecutiveDecisionState
            {
                NextDecisionDay = NextDecisionDay,
                DemandBoostUntilDay = DemandBoostUntilDay,
                ActiveDemandBoostMultiplier = ActiveDemandBoostMultiplier,
                TotalResolvedCount = TotalResolvedCount,
                ActiveDecisions = new List<ExecutiveDecisionItem>(ActiveDecisions.Count)
            };
            for (int i = 0; i < ActiveDecisions.Count; i++)
            {
                copy.ActiveDecisions.Add(ActiveDecisions[i].Clone());
            }
            return copy;
        }
    }
}

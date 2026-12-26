using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Operations
{
    public sealed class MentorMissionDefinition
    {
        public string Id { get; }
        public int Order { get; }
        public MentorMissionTier Tier { get; }
        public string Title { get; }
        public string MentorTip { get; }
        public MentorMissionMetric Metric { get; }
        public int TargetValue { get; }
        public decimal CashReward { get; }
        public int PrestigeReward { get; }
        public string ActionHint { get; }

        public MentorMissionDefinition(
            string id,
            int order,
            MentorMissionTier tier,
            string title,
            string mentorTip,
            MentorMissionMetric metric,
            int targetValue,
            decimal cashReward,
            int prestigeReward,
            string actionHint)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Mission id is required.", nameof(id));
            Id = id;
            Order = order;
            Tier = tier;
            Title = title ?? string.Empty;
            MentorTip = mentorTip ?? string.Empty;
            Metric = metric;
            TargetValue = targetValue < 1 ? 1 : targetValue;
            CashReward = cashReward < 0m ? 0m : cashReward;
            PrestigeReward = prestigeReward < 0 ? 0 : prestigeReward;
            ActionHint = actionHint ?? "None";
        }
    }

    public static class MentorMissionCatalog
    {
        public static readonly IReadOnlyList<MentorMissionDefinition> DefaultMissions = new[]
        {
            new MentorMissionDefinition(
                "M01_FIRST_ROOM",
                1,
                MentorMissionTier.Bronze,
                "Build Your First Guest Room",
                "Press [B] and drag a guest room next to the corridor with a door.",
                MentorMissionMetric.ConnectedGuestRooms,
                1,
                1500m,
                10,
                "Build"),
            new MentorMissionDefinition(
                "M02_THREE_ROOMS",
                2,
                MentorMissionTier.Bronze,
                "Expand to 3 Guest Rooms",
                "More rooms boost daily bookings and unlock steady cash flow.",
                MentorMissionMetric.ConnectedGuestRooms,
                3,
                2500m,
                15,
                "Build"),
            new MentorMissionDefinition(
                "M03_HIRE_STARTER_STAFF",
                3,
                MentorMissionTier.Bronze,
                "Hire Front Desk & Cleaning",
                "Open Staff [F4] and hire a Receptionist and a Housekeeper.",
                MentorMissionMetric.HiredEmployees,
                2,
                1200m,
                15,
                "Staff"),
            new MentorMissionDefinition(
                "M04_FIRST_CHECKIN",
                4,
                MentorMissionTier.Bronze,
                "Welcome Your First Guest",
                "Unpause and watch your first guest arrive and check in.",
                MentorMissionMetric.CompletedCheckIns,
                1,
                1000m,
                20,
                "None"),
            new MentorMissionDefinition(
                "M05_FURNISH_ROOMS",
                5,
                MentorMissionTier.Silver,
                "Upgrade Rooms (3 Props)",
                "Click a room and buy decor or equipment to raise comfort and fair rate.",
                MentorMissionMetric.InstalledFurnitureCount,
                3,
                2000m,
                20,
                "InspectRoom"),
            new MentorMissionDefinition(
                "M06_HOUSEKEEPING_ROOM",
                6,
                MentorMissionTier.Silver,
                "Build a Housekeeping Room",
                "Connect a Housekeeping Room so cleaners turn rooms faster.",
                MentorMissionMetric.HousekeepingRoomsBuilt,
                1,
                2500m,
                25,
                "Build"),
            new MentorMissionDefinition(
                "M07_STAFF_ROOM",
                7,
                MentorMissionTier.Silver,
                "Build a Staff Break Room",
                "Staff rest here between tasks to keep morale and speed high.",
                MentorMissionMetric.StaffRoomsBuilt,
                1,
                2500m,
                25,
                "Build"),
            new MentorMissionDefinition(
                "M08_FIVE_CHECKOUTS",
                8,
                MentorMissionTier.Silver,
                "Complete 5 Guest Stays",
                "Check Reviews [F5] to see why guests praise or penalize stays.",
                MentorMissionMetric.CompletedCheckOuts,
                5,
                4000m,
                35,
                "Reviews"),
            new MentorMissionDefinition(
                "M09_REPUTATION_65",
                9,
                MentorMissionTier.Gold,
                "Reach 65 Reputation",
                "Keep rooms spotless, price fairly, and respond quickly to incidents.",
                MentorMissionMetric.ReputationReached,
                65,
                6000m,
                50,
                "Reviews"),
            new MentorMissionDefinition(
                "M10_EIGHT_ROOMS",
                10,
                MentorMissionTier.Gold,
                "Scale to 8 Guest Rooms",
                "Grow your boutique hotel into an 8-room city operation.",
                MentorMissionMetric.ConnectedGuestRooms,
                8,
                10000m,
                75,
                "Build")
        };

        public static MentorMissionDefinition? FindById(string missionId)
        {
            if (string.IsNullOrWhiteSpace(missionId)) return null;
            for (int i = 0; i < DefaultMissions.Count; i++)
            {
                if (string.Equals(DefaultMissions[i].Id, missionId, StringComparison.Ordinal))
                {
                    return DefaultMissions[i];
                }
            }

            return null;
        }
    }

    public sealed class MentorMissionState
    {
        public List<string> CompletedMissionIds { get; } = new List<string>();
        public List<string> ClaimedMissionIds { get; } = new List<string>();
        public int TotalCheckIns { get; private set; }
        public int TotalCheckOuts { get; private set; }
        public int TotalIncidentsResolved { get; private set; }

        public void RecordCheckIn() => TotalCheckIns++;
        public void RecordCheckOut() => TotalCheckOuts++;
        public void RecordIncidentResolved() => TotalIncidentsResolved++;

        public bool IsCompleted(string missionId)
        {
            return ContainsId(CompletedMissionIds, missionId);
        }

        public bool IsClaimed(string missionId)
        {
            return ContainsId(ClaimedMissionIds, missionId);
        }

        public bool MarkCompleted(string missionId)
        {
            if (string.IsNullOrWhiteSpace(missionId) || IsCompleted(missionId))
            {
                return false;
            }

            CompletedMissionIds.Add(missionId);
            return true;
        }

        public bool MarkClaimed(string missionId)
        {
            if (string.IsNullOrWhiteSpace(missionId) || IsClaimed(missionId))
            {
                return false;
            }

            MarkCompleted(missionId);
            ClaimedMissionIds.Add(missionId);
            return true;
        }

        public MentorMissionDefinition? GetActiveMission()
        {
            var list = MentorMissionCatalog.DefaultMissions;
            for (int i = 0; i < list.Count; i++)
            {
                if (!IsClaimed(list[i].Id))
                {
                    return list[i];
                }
            }

            return null;
        }

        public void Restore(
            int totalCheckIns,
            int totalCheckOuts,
            int totalIncidentsResolved,
            IEnumerable<string>? completedMissionIds,
            IEnumerable<string>? claimedMissionIds)
        {
            TotalCheckIns = totalCheckIns < 0 ? 0 : totalCheckIns;
            TotalCheckOuts = totalCheckOuts < 0 ? 0 : totalCheckOuts;
            TotalIncidentsResolved = totalIncidentsResolved < 0 ? 0 : totalIncidentsResolved;

            CompletedMissionIds.Clear();
            if (completedMissionIds != null)
            {
                foreach (string id in completedMissionIds)
                {
                    if (!string.IsNullOrWhiteSpace(id) && !ContainsId(CompletedMissionIds, id))
                    {
                        CompletedMissionIds.Add(id);
                    }
                }
            }

            ClaimedMissionIds.Clear();
            if (claimedMissionIds != null)
            {
                foreach (string id in claimedMissionIds)
                {
                    if (!string.IsNullOrWhiteSpace(id) && !ContainsId(ClaimedMissionIds, id))
                    {
                        ClaimedMissionIds.Add(id);
                        MarkCompleted(id);
                    }
                }
            }
        }

        private static bool ContainsId(List<string> list, string id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], id, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

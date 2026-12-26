using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Hotelium.Application.Commands;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Persistence;
using Hotelium.Simulation.Clock;
using Hotelium.Tests.Application.Fixtures;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class WaveJMentorMissionTests
    {
        [Test]
        public async Task EmptyGridStart_InitializesFirstMentorMission_AndCompletesImmediatelyOnRoomPlace()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var start = harness.Facade.StartNewGameFromSnapshot(
                snap,
                seed: 808UL,
                PropertyStartMode.EmptyGridWithStarterStub,
                initialSpeed: SimulationSpeed.Paused);
            Assert.That(start.IsSuccess, Is.True, start.ErrorMessage);

            MentorMissionReadModel vm0 = harness.Facade.GetMentorMissionView();
            Assert.That(vm0.HasActiveMission, Is.True);
            Assert.That(vm0.IsAllComplete, Is.False);
            Assert.That(vm0.ActiveMissionId, Is.EqualTo("M01_FIRST_ROOM"));
            Assert.That(vm0.CurrentValue, Is.EqualTo(0));
            Assert.That(vm0.TargetValue, Is.EqualTo(1));
            Assert.That(vm0.IsReadyToClaim, Is.False);
            Assert.That(vm0.TotalCount, Is.EqualTo(10));

            // Place corridor and connected guest room while simulation clock remains paused.
            var corrRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(10, 3, 1, 6)));
            Assert.That(corrRes.IsSuccess, Is.True, corrRes.ErrorMessage);

            var rt = harness.Facade.GetRoomTypesView().First(x => x.IsUnlocked);
            var roomRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                new RoomRect(11, 4, rt.MinWidth, rt.MinHeight),
                new[] { new DoorPlacement(new GridCoord(11, 4), new GridCoord(10, 4)) },
                rt.Id));
            Assert.That(roomRes.IsSuccess, Is.True, roomRes.ErrorMessage);

            // Must flip ready-to-claim immediately even without advancing ticks.
            MentorMissionReadModel vm1 = harness.Facade.GetMentorMissionView();
            Assert.That(vm1.ActiveMissionId, Is.EqualTo("M01_FIRST_ROOM"));
            Assert.That(vm1.CurrentValue, Is.EqualTo(1));
            Assert.That(vm1.IsReadyToClaim, Is.True);

            decimal cashBefore = harness.Facade.GetKpiSummary().CashBalance;
            int prestigeBefore = harness.Facade.GetKpiSummary().PrestigePoints;

            var claimRes = harness.Facade.ClaimMentorMissionReward(new ClaimMentorMissionCommand("M01_FIRST_ROOM"));
            Assert.That(claimRes.IsSuccess, Is.True, claimRes.ErrorMessage);

            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashBefore + 1500m));
            Assert.That(harness.Facade.GetKpiSummary().PrestigePoints, Is.EqualTo(prestigeBefore + 10));

            MentorMissionReadModel vm2 = harness.Facade.GetMentorMissionView();
            Assert.That(vm2.ActiveMissionId, Is.EqualTo("M02_THREE_ROOMS"));
            Assert.That(vm2.ClaimedCount, Is.EqualTo(1));
            Assert.That(vm2.CurrentValue, Is.EqualTo(1));
            Assert.That(vm2.TargetValue, Is.EqualTo(3));
            Assert.That(vm2.IsReadyToClaim, Is.False);
        }

        [Test]
        public async Task ClaimMentorMission_RejectsUncompletedAndDoubleClaim()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            harness.Facade.StartNewGameFromSnapshot(snap, seed: 809UL, PropertyStartMode.EmptyGridWithStarterStub);

            decimal startingCash = harness.Facade.GetKpiSummary().CashBalance;
            var premature = harness.Facade.ClaimMentorMissionReward(new ClaimMentorMissionCommand("M01_FIRST_ROOM"));
            Assert.That(premature.IsSuccess, Is.False);
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(startingCash));

            // Complete M01
            Assert.That(harness.Facade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(10, 3, 1, 6))).IsSuccess, Is.True);
            var rt = harness.Facade.GetRoomTypesView().First(x => x.IsUnlocked);
            Assert.That(harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                new RoomRect(11, 4, rt.MinWidth, rt.MinHeight),
                new[] { new DoorPlacement(new GridCoord(11, 4), new GridCoord(10, 4)) },
                rt.Id)).IsSuccess, Is.True);

            var firstClaim = harness.Facade.ClaimMentorMissionReward(new ClaimMentorMissionCommand("M01_FIRST_ROOM"));
            Assert.That(firstClaim.IsSuccess, Is.True, firstClaim.ErrorMessage);
            decimal cashAfterFirst = harness.Facade.GetKpiSummary().CashBalance;

            var doubleClaim = harness.Facade.ClaimMentorMissionReward(new ClaimMentorMissionCommand("M01_FIRST_ROOM"));
            Assert.That(doubleClaim.IsSuccess, Is.False);
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashAfterFirst));
        }

        [Test]
        public async Task MentorMissionState_SurvivesSaveLoad_AndPreservesDeterministicHash()
        {
            using var hA = new TestHarness(enableAutosave: false);
            var snap = (await hA.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            hA.Facade.StartNewGameFromSnapshot(snap, seed: 810UL, PropertyStartMode.EmptyGridWithStarterStub);

            Assert.That(hA.Facade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(10, 3, 1, 6))).IsSuccess, Is.True);
            var rt = hA.Facade.GetRoomTypesView().First(x => x.IsUnlocked);
            Assert.That(hA.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                new RoomRect(11, 4, rt.MinWidth, rt.MinHeight),
                new[] { new DoorPlacement(new GridCoord(11, 4), new GridCoord(10, 4)) },
                rt.Id)).IsSuccess, Is.True);
            Assert.That(hA.Facade.ClaimMentorMissionReward(new ClaimMentorMissionCommand("M01_FIRST_ROOM")).IsSuccess, Is.True);

            hA.Facade.AdvanceTicks(25);
            Assert.That((await hA.Facade.SaveGameAsync("wave_j_save")).IsSuccess, Is.True);
            string hashBefore = hA.Facade.ComputeStateHash();

            hA.Facade.AdvanceTicks(40);
            string expectedHashAfter = hA.Facade.ComputeStateHash();

            var loadRes = await hA.Facade.LoadGameAsync("wave_j_save");
            Assert.That(loadRes.IsSuccess, Is.True, loadRes.ErrorMessage);
            Assert.That(hA.Facade.ComputeStateHash(), Is.EqualTo(hashBefore));
            Assert.That(hA.Facade.GetMentorMissionView().ClaimedCount, Is.EqualTo(1));
            Assert.That(hA.Facade.GetMentorMissionView().ActiveMissionId, Is.EqualTo("M02_THREE_ROOMS"));

            hA.Facade.AdvanceTicks(40);
            Assert.That(hA.Facade.ComputeStateHash(), Is.EqualTo(expectedHashAfter));
        }

        [Test]
        public async Task LegacySaveWithoutMentorMissions_LoadsCleanly()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            harness.Facade.StartNewGameFromSnapshot(snap, seed: 811UL, PropertyStartMode.EmptyGridWithStarterStub);

            Assert.That((await harness.Facade.SaveGameAsync("wave_j_legacy")).IsSuccess, Is.True);

            string path = harness.SaveRepository.GetSlotFilePath("wave_j_legacy");
            JObject root = JObject.Parse(File.ReadAllText(path));
            JObject payload = (JObject)root["payload"]!;
            payload.Remove("mentorMissions");

            JObject canonical = HoteliumJsonSettings.ToCanonicalPayloadObject(payload);
            root["payload"] = canonical;
            root["contentChecksumSha256"] = HoteliumJsonSettings.ComputeCanonicalSha256(canonical);
            File.WriteAllText(path, root.ToString());

            var legacyLoad = await harness.Facade.LoadGameAsync("wave_j_legacy");
            Assert.That(legacyLoad.IsSuccess, Is.True, legacyLoad.ErrorMessage);

            MentorMissionReadModel vm = harness.Facade.GetMentorMissionView();
            Assert.That(vm.HasActiveMission, Is.True);
            Assert.That(vm.ClaimedCount, Is.EqualTo(0));
            Assert.That(vm.ActiveMissionId, Is.EqualTo("M01_FIRST_ROOM"));
        }
    }
}

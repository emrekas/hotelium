using System;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Domain.Events;

namespace Hotelium.Application.Services
{
    /// <summary>
    /// Subscribes to night audit, monthly Day-30 cycle, and tier unlock events to trigger
    /// non-fatal autosaves on a configurable day cadence (03-application-architecture.md §8).
    /// </summary>
    public sealed class AutosaveCoordinator : IDisposable
    {
        public const string DailySlotId = "autosave_daily";
        public const string MonthlySlotId = "autosave_monthly";
        public const string TierUnlockSlotId = "autosave_tier";

        private readonly IGameEventBus _eventBus;
        private readonly Func<string, string, CancellationToken, Task<CommandResult>> _saveCallback;
        private readonly IDisposable _nightAuditSub;
        private readonly IDisposable _monthlySub;
        private readonly IDisposable _tierSub;
        private bool _disposed;

        public bool IsEnabled { get; set; }
        public int DayInterval { get; set; }
        public bool SaveOnMonthlyCycle { get; set; }
        public bool SaveOnTierUnlock { get; set; }

        public string? LastAutosaveSlotId { get; private set; }
        public string? LastAutosaveError { get; private set; }
        public Task? PendingAutosaveTask { get; private set; }
        public int AutosaveAttemptsCount { get; private set; }

        public AutosaveCoordinator(
            IGameEventBus eventBus,
            Func<string, string, CancellationToken, Task<CommandResult>> saveCallback,
            int dayInterval = 1,
            bool saveOnMonthlyCycle = true,
            bool saveOnTierUnlock = true,
            bool isEnabled = true)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _saveCallback = saveCallback ?? throw new ArgumentNullException(nameof(saveCallback));
            DayInterval = dayInterval < 1 ? 1 : dayInterval;
            SaveOnMonthlyCycle = saveOnMonthlyCycle;
            SaveOnTierUnlock = saveOnTierUnlock;
            IsEnabled = isEnabled;

            _nightAuditSub = _eventBus.Subscribe<NightAuditCompletedEvent>(OnNightAuditCompleted);
            _monthlySub = _eventBus.Subscribe<MonthlyCycleCompletedEvent>(OnMonthlyCycleCompleted);
            _tierSub = _eventBus.Subscribe<TierUnlockedEvent>(OnTierUnlocked);
        }

        private void OnNightAuditCompleted(NightAuditCompletedEvent evt)
        {
            if (!IsEnabled || _disposed) return;

            int dayNumber = evt.Day.DayNumber;
            if (DayInterval > 0 && (dayNumber % DayInterval == 0))
            {
                TriggerAutosave(DailySlotId, $"Autosave (Day {dayNumber})");
            }
        }

        private void OnMonthlyCycleCompleted(MonthlyCycleCompletedEvent evt)
        {
            if (!IsEnabled || _disposed || !SaveOnMonthlyCycle) return;

            TriggerAutosave(MonthlySlotId, $"Autosave (Month {evt.MonthIndex})");
        }

        private void OnTierUnlocked(TierUnlockedEvent evt)
        {
            if (!IsEnabled || _disposed || !SaveOnTierUnlock) return;

            TriggerAutosave(TierUnlockSlotId, $"Autosave ({evt.NewTier})");
        }

        private void TriggerAutosave(string slotId, string displayName)
        {
            AutosaveAttemptsCount++;
            LastAutosaveSlotId = slotId;

            Task runTask = ExecuteSaveSafeAsync(slotId, displayName);
            PendingAutosaveTask = runTask;
        }

        private async Task ExecuteSaveSafeAsync(string slotId, string displayName)
        {
            try
            {
                CommandResult result = await _saveCallback(slotId, displayName, CancellationToken.None).ConfigureAwait(false);
                if (!result.IsSuccess)
                {
                    LastAutosaveError = result.ErrorMessage ?? result.ErrorCode ?? "Autosave failed.";
                    _eventBus.Publish(new SaveFailedNotification(
                        slotId,
                        result.ErrorCode ?? "AUTOSAVE_FAILED",
                        LastAutosaveError,
                        isAutosave: true));
                }
                else
                {
                    LastAutosaveError = null;
                }
            }
            catch (Exception ex)
            {
                LastAutosaveError = ex.Message;
                _eventBus.Publish(new SaveFailedNotification(
                    slotId,
                    "AUTOSAVE_EXCEPTION",
                    ex.Message,
                    isAutosave: true));
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _nightAuditSub.Dispose();
            _monthlySub.Dispose();
            _tierSub.Dispose();
        }
    }
}

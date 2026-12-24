using System;
using System.Collections.Generic;

namespace Hotelium.Application.Common
{
    public sealed class CommandJournalEntry
    {
        public long SequenceId { get; }
        public long TotalGameMinutes { get; }
        public string CommandName { get; }
        public object CommandPayload { get; }
        public bool Succeeded { get; }
        public string? ErrorCode { get; }

        public CommandJournalEntry(
            long sequenceId,
            long totalGameMinutes,
            string commandName,
            object commandPayload,
            bool succeeded,
            string? errorCode)
        {
            SequenceId = sequenceId;
            TotalGameMinutes = totalGameMinutes;
            CommandName = commandName ?? string.Empty;
            CommandPayload = commandPayload ?? throw new ArgumentNullException(nameof(commandPayload));
            Succeeded = succeeded;
            ErrorCode = errorCode;
        }
    }

    /// <summary>
    /// Records player commands with exact game-minute timestamps for debugging and deterministic replay (NFR-002).
    /// </summary>
    public sealed class CommandJournal
    {
        private readonly List<CommandJournalEntry> _entries = new List<CommandJournalEntry>();
        private long _nextSequenceId = 1;

        public bool IsEnabled { get; set; }
        public IReadOnlyList<CommandJournalEntry> Entries => _entries;

        public CommandJournal(bool isEnabled = true)
        {
            IsEnabled = isEnabled;
        }

        public void Record(long totalGameMinutes, string commandName, object commandPayload, CommandResult result)
        {
            if (!IsEnabled)
            {
                return;
            }

            if (commandPayload is null) throw new ArgumentNullException(nameof(commandPayload));
            if (result is null) throw new ArgumentNullException(nameof(result));

            _entries.Add(new CommandJournalEntry(
                _nextSequenceId++,
                totalGameMinutes,
                commandName,
                commandPayload,
                result.IsSuccess,
                result.ErrorCode));
        }

        public void Clear()
        {
            _entries.Clear();
            _nextSequenceId = 1;
        }
    }
}

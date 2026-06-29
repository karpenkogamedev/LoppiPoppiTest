using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Code.ApplicationContracts;
using _Project.Code.BusinessLogic;
using _Project.Code.DataProviders.Interfaces;
using Cysharp.Threading.Tasks;

namespace _Project.Code.DataProviders.Storage
{
    // Normalizes persisted app state before it crosses the application boundary.
    public class StateService : IStateService
    {
        private const int MaxInputLength = CalculatorDomainLimits.MaxInputLength;
        private const int MaxHistoryEntries = CalculatorDomainLimits.MaxHistoryEntries;

        private readonly IDataStorage _storage;

        public StateService(IDataStorage storage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        public async UniTask<AppState> LoadAsync(CancellationToken cancellationToken = default)
        {
            var state = await _storage.LoadState(cancellationToken) ?? new AppState();
            return NormalizeState(state);
        }

        public async UniTask SaveAsync(AppState state, CancellationToken cancellationToken = default)
        {
            await _storage.SaveState(NormalizeState(state), cancellationToken);
        }

        public bool SaveImmediate(AppState state)
        {
            return _storage.SaveStateImmediate(NormalizeState(state));
        }

        private static AppState NormalizeState(AppState state)
        {
            state ??= new AppState();

            var normalized = new AppState
            {
                Input = NormalizeInput(state.Input),
                History = new List<AppHistoryEntry>()
            };

            if (state.History == null)
            {
                return normalized;
            }

            var startIndex = Math.Max(0, state.History.Count - MaxHistoryEntries);

            for (var i = startIndex; i < state.History.Count; i++)
            {
                var entry = state.History[i];
                if (entry == null)
                {
                    continue;
                }

                normalized.History.Add(new AppHistoryEntry
                {
                    Input = NormalizeInput(entry.Input),
                    Output = NormalizeOutput(entry.Output)
                });
            }

            return normalized;
        }

        private static string NormalizeInput(string value)
        {
            return NormalizePersistedText(value, MaxInputLength);
        }

        private static string NormalizeOutput(string value)
        {
            return value ?? string.Empty;
        }

        private static string NormalizePersistedText(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength);
        }
    }
}

using System.Collections.Generic;
using _Project.Code.ApplicationContracts;
using _Project.Code.ApplicationLogic.ViewModels;
using _Project.Code.BusinessLogic.Models;

namespace _Project.Code.ApplicationLogic.Mappers
{
    internal static class CalculatorStateMapper
    {
        public static HistoryEntry ToHistoryEntry(AppHistoryEntry entry)
        {
            if (entry == null)
            {
                return new HistoryEntry(string.Empty, string.Empty);
            }

            return new HistoryEntry(
                entry.Input ?? string.Empty,
                entry.Output ?? string.Empty);
        }

        public static AppHistoryEntry ToAppHistoryEntry(HistoryEntry entry)
        {
            return new AppHistoryEntry
            {
                Input = entry?.Input ?? string.Empty,
                Output = entry?.Output ?? string.Empty
            };
        }

        public static HistoryItemViewModel ToHistoryItemViewModel(HistoryEntry entry)
        {
            return new HistoryItemViewModel(
                entry?.Input ?? string.Empty,
                entry?.Output ?? string.Empty);
        }

        public static List<AppHistoryEntry> ToAppHistoryEntries(IEnumerable<HistoryEntry> entries)
        {
            var result = new List<AppHistoryEntry>();

            if (entries == null)
            {
                return result;
            }

            foreach (var entry in entries)
            {
                result.Add(ToAppHistoryEntry(entry));
            }

            return result;
        }

        public static List<HistoryItemViewModel> ToHistoryItemViewModels(IEnumerable<HistoryEntry> entries)
        {
            var result = new List<HistoryItemViewModel>();

            if (entries == null)
            {
                return result;
            }

            foreach (var entry in entries)
            {
                result.Add(ToHistoryItemViewModel(entry));
            }

            return result;
        }
    }
}

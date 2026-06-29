using System.Collections.Generic;

namespace _Project.Code.ApplicationContracts
{
    public class AppState
    {
        public string Input { get; set; } = string.Empty;
        public List<AppHistoryEntry> History { get; set; } = new();
    }
}

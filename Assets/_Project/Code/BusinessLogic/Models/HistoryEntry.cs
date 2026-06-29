namespace _Project.Code.BusinessLogic.Models
{
    public class HistoryEntry
    {
        public string Input { get; }
        public string Output { get; }

        public HistoryEntry(string input, string output)
        {
            Input = input ?? string.Empty;
            Output = output ?? string.Empty;
        }
    }
}

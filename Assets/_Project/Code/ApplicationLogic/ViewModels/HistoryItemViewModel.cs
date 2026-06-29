namespace _Project.Code.ApplicationLogic.ViewModels
{
    public readonly struct HistoryItemViewModel
    {
        public string Input { get; }
        public string Output { get; }
        public string DisplayText => $"{Input}={Output}";

        public HistoryItemViewModel(string input, string output)
        {
            Input = input ?? string.Empty;
            Output = output ?? string.Empty;
        }
    }
}

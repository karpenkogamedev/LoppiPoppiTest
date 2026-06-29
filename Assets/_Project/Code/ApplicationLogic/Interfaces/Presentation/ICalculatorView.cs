using System;
using System.Collections.Generic;
using _Project.Code.ApplicationLogic.ViewModels;

namespace _Project.Code.ApplicationLogic.Interfaces.Presentation
{
    public interface ICalculatorView
    {
        event Action<string> OnInputChanged;
        event Action OnResultClicked;

        bool IsAlive { get; }

        void SetInteractable(bool interactable);
        void SetInput(string text);
        void SetHistory(IReadOnlyList<HistoryItemViewModel> entries);
        void AppendHistory(HistoryItemViewModel entry);
        void ClearHistory();
    }
}

using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationLogic.Interfaces.Presentation
{
    public interface ICalculatorPresenter
    {
        bool IsInitialized { get; }
        bool HasUnsavedChanges { get; }

        UniTask InitAsync(CancellationToken cancellationToken = default);
        UniTask SaveCurrentStateAsync(CancellationToken cancellationToken = default);
        bool SaveCurrentStateImmediate();
        void Attach(ICalculatorView view);
        void Detach();
    }
}

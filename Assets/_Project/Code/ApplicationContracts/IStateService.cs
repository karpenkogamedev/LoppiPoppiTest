using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationContracts
{
    public interface IStateService
    {
        UniTask<AppState> LoadAsync(CancellationToken cancellationToken = default);
        UniTask SaveAsync(AppState state, CancellationToken cancellationToken = default);
        bool SaveImmediate(AppState state);
    }
}

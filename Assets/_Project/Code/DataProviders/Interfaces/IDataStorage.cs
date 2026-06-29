using System.Threading;
using _Project.Code.ApplicationContracts;
using Cysharp.Threading.Tasks;

namespace _Project.Code.DataProviders.Interfaces
{
    public interface IDataStorage
    {
        UniTask<AppState> LoadState(CancellationToken cancellationToken = default);
        UniTask SaveState(AppState state, CancellationToken cancellationToken = default);
        bool SaveStateImmediate(AppState state);
    }
}

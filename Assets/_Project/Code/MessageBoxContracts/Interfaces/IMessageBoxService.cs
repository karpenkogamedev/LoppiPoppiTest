using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Code.MessageBoxContracts.Interfaces
{
    public interface IMessageBoxService
    {
        UniTask ShowError(string message, CancellationToken cancellationToken = default);
    }
}

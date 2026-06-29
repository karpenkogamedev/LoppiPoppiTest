using System;
using System.Threading;
using _Project.Code.MessageBoxContracts.Interfaces;
using Cysharp.Threading.Tasks;

namespace _Project.Code.MessageBoxLogic.Implementation
{
    public class MessageBoxServiceUGUI : IMessageBoxService, IDisposable
    {
        private readonly MessageBoxView _view;
        private UniTaskCompletionSource _activeDialog;
        private CancellationTokenRegistration _cancellationRegistration;
        private Action _activeCloseHandler;
        private bool _isDisposed;

        public MessageBoxServiceUGUI(MessageBoxView view)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _view.Destroyed += CancelActiveDialog;
        }

        public async UniTask ShowError(string message, CancellationToken cancellationToken = default)
        {
            EnsureViewReady();
            CancelActiveDialog();

            var tcs = new UniTaskCompletionSource();
            _activeDialog = tcs;

            _activeCloseHandler = () => CompleteDialog(tcs);
            _view.Closed += _activeCloseHandler;

            if (cancellationToken.CanBeCanceled)
            {
                _cancellationRegistration = cancellationToken.Register(() => CancelDialogOnMainThread(tcs, cancellationToken));
            }

            _view.Show(string.Empty, message);
            await tcs.Task;
        }

        private void EnsureViewReady()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(MessageBoxServiceUGUI));
            }

            if (_view == null)
            {
                throw new InvalidOperationException("[MessageBoxServiceUGUI] MessageBoxView is not assigned");
            }

            if (!_view.IsReady)
            {
                throw new InvalidOperationException("[MessageBoxServiceUGUI] MessageBoxView is not ready");
            }
        }

        private void CompleteDialog(UniTaskCompletionSource dialog)
        {
            if (!ReferenceEquals(_activeDialog, dialog))
            {
                return;
            }

            CleanupActiveDialog();
            dialog.TrySetResult();
        }

        private void CancelActiveDialog()
        {
            if (_activeDialog == null)
            {
                return;
            }

            var dialog = _activeDialog;
            if (_view != null)
            {
                _view.Hide();
            }

            CleanupActiveDialog();
            dialog.TrySetCanceled();
        }

        private void CancelDialogOnMainThread(UniTaskCompletionSource dialog, CancellationToken cancellationToken)
        {
            UniTask.Void(async () =>
            {
                await UniTask.SwitchToMainThread();

                if (!ReferenceEquals(_activeDialog, dialog))
                {
                    return;
                }

                if (_view != null)
                {
                    _view.Hide();
                }

                CleanupActiveDialog();
                dialog.TrySetCanceled(cancellationToken);
            });
        }

        private void CleanupActiveDialog()
        {
            if (_activeCloseHandler != null)
            {
                if (_view != null)
                {
                    _view.Closed -= _activeCloseHandler;
                }

                _activeCloseHandler = null;
            }

            _cancellationRegistration.Dispose();
            _cancellationRegistration = default;
            _activeDialog = null;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_view != null)
            {
                _view.Destroyed -= CancelActiveDialog;
            }

            CancelActiveDialog();
            _cancellationRegistration.Dispose();
        }
    }
}

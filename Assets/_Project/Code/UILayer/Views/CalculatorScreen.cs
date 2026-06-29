using _Project.Code.ApplicationLogic.Interfaces.Presentation;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace _Project.Code.UILayer.Views
{
    public sealed class CalculatorScreen : MonoBehaviour
    {
        [SerializeField] private CalculatorView _calculatorView = default;
        [Inject] private ICalculatorPresenter _presenter = default;
        private bool _isSavingImmediate;

        private void Awake()
        {
            if (_calculatorView != null && _calculatorView.IsAlive)
            {
                _calculatorView.SetInteractable(false);
            }
        }

        private void Start()
        {
            StartAsync().Forget(ex => Debug.LogException(ex, this));
        }

        private async UniTask StartAsync()
        {
            if (_calculatorView == null)
            {
                Debug.LogError("[CalculatorScreen] CalculatorView is not assigned.", this);
                return;
            }

            if (!_calculatorView.IsAlive)
            {
                Debug.LogError("[CalculatorScreen] CalculatorView is not ready.", this);
                return;
            }

            if (_presenter == null)
            {
                Debug.LogError("[CalculatorScreen] Presenter is not injected.", this);
                return;
            }

            try
            {
                _presenter.Attach(_calculatorView);
                await _presenter.InitAsync(this.GetCancellationTokenOnDestroy());
            }
            catch (System.OperationCanceledException)
            {
                return;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[CalculatorScreen] Initialization failed: {ex}", this);
            }
        }

        private void OnDestroy()
        {
            TrySaveCurrentStateImmediate();
            _presenter?.Detach();
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                TrySaveCurrentStateImmediate();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                TrySaveCurrentStateImmediate();
            }
        }

        private void OnApplicationQuit()
        {
            TrySaveCurrentStateImmediate();
        }

        private void TrySaveCurrentStateImmediate()
        {
            if (_presenter == null ||
                !_presenter.IsInitialized ||
                !_presenter.HasUnsavedChanges ||
                _isSavingImmediate)
            {
                return;
            }

            try
            {
                _isSavingImmediate = true;

                var saved = _presenter.SaveCurrentStateImmediate();
                if (!saved)
                {
                    Debug.LogError("[CalculatorScreen] Immediate save failed. Dirty state was not marked as saved.", this);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[CalculatorScreen] Immediate save failed: {ex}", this);
            }
            finally
            {
                _isSavingImmediate = false;
            }
        }
    }
}

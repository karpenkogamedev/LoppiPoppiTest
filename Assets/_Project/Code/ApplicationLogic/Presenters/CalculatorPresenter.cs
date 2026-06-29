using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Code.ApplicationContracts;
using _Project.Code.ApplicationLogic.Interfaces;
using _Project.Code.ApplicationLogic.Interfaces.Presentation;
using _Project.Code.ApplicationLogic.Mappers;
using _Project.Code.ApplicationLogic.Presentation;
using _Project.Code.BusinessLogic;
using _Project.Code.BusinessLogic.Interfaces;
using _Project.Code.BusinessLogic.Models;
using _Project.Code.MessageBoxContracts.Interfaces;
using Cysharp.Threading.Tasks;

namespace _Project.Code.ApplicationLogic.Presenters
{
    public class CalculatorPresenter : ICalculatorPresenter
    {
        private readonly IExpressionEvaluator _expressionEvaluator;
        private readonly IStateService _stateService;
        private readonly IMessageBoxService _messageBox;
        private readonly IApplicationLogger _logger;
        private readonly List<HistoryEntry> _history = new();
        private ICalculatorView _view;
        private string _lastInput = string.Empty;
        private bool _isComputing;
        private bool _isInitialized;
        private bool _hasUnsavedChanges;
        private int _stateVersion;

        public CalculatorPresenter(
            IExpressionEvaluator expressionEvaluator,
            IStateService stateService,
            IMessageBoxService messageBox,
            IApplicationLogger logger)
        {
            _expressionEvaluator = expressionEvaluator ?? throw new ArgumentNullException(nameof(expressionEvaluator));
            _stateService = stateService ?? throw new ArgumentNullException(nameof(stateService));
            _messageBox = messageBox ?? throw new ArgumentNullException(nameof(messageBox));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool IsInitialized => _isInitialized;
        public bool HasUnsavedChanges => _hasUnsavedChanges;

        public async UniTask InitAsync(CancellationToken cancellationToken = default)
        {
            _isInitialized = false;
            _hasUnsavedChanges = false;
            _stateVersion = 0;
            var initializedSuccessfully = false;

            if (TryGetAliveView(out var view))
            {
                view.SetInteractable(false);
            }

            try
            {
                AppState state;
                try
                {
                    state = await _stateService.LoadAsync(cancellationToken) ?? new AppState();
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogException(ex);
                    state = new AppState();
                }

                cancellationToken.ThrowIfCancellationRequested();

                _lastInput = state.Input ?? string.Empty;

                _history.Clear();

                var history = state.History;
                if (history != null)
                {

                    foreach (var entry in history)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        if (entry == null)
                        {
                            continue;
                        }

                        AddHistoryEntry(CalculatorStateMapper.ToHistoryEntry(entry));
                    }
                }

                if (TryGetAliveView(out view))
                {
                    view.SetInput(_lastInput);
                    view.SetHistory(CalculatorStateMapper.ToHistoryItemViewModels(_history));
                }

                _hasUnsavedChanges = false;
                _stateVersion = 0;
                _isInitialized = true;
                initializedSuccessfully = true;
            }
            finally
            {
                if (TryGetAliveView(out view))
                {
                    view.SetInteractable(initializedSuccessfully);
                }
            }
        }

        public void Attach(ICalculatorView view)
        {
            if (view == null)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (ReferenceEquals(_view, view))
            {
                return;
            }

            Detach();

            _view = view;
            _view.OnResultClicked += OnResultClicked;
            _view.OnInputChanged += OnInputChanged;
        }

        public void Detach()
        {
            if (_view == null)
            {
                return;
            }

            _view.OnResultClicked -= OnResultClicked;
            _view.OnInputChanged -= OnInputChanged;
            _view = null;
        }

        public async UniTask SaveCurrentStateAsync(CancellationToken cancellationToken = default)
        {
            if (!_isInitialized || !_hasUnsavedChanges)
            {
                return;
            }

            var version = _stateVersion;
            var state = BuildCurrentState();

            await _stateService.SaveAsync(state, cancellationToken);

            if (_stateVersion == version)
            {
                _hasUnsavedChanges = false;
            }
        }

        public bool SaveCurrentStateImmediate()
        {
            if (!_isInitialized || !_hasUnsavedChanges)
            {
                return true;
            }

            var version = _stateVersion;
            var state = BuildCurrentState();

            var saved = _stateService.SaveImmediate(state);
            if (!saved)
            {
                return false;
            }

            if (_stateVersion == version)
            {
                _hasUnsavedChanges = false;
            }

            return true;
        }

        private void OnResultClicked()
        {
            OnResultClickedAsync().Forget(ex => _logger.LogException(ex));
        }

        private async UniTask OnResultClickedAsync()
        {
            if (!_isInitialized || !TryGetAliveView(out var view) || _isComputing)
            {
                return;
            }

            _isComputing = true;
            view.SetInteractable(false);

            try
            {
                var input = _lastInput ?? string.Empty;
                if (string.IsNullOrWhiteSpace(input))
                {
                    await HandleCalculationErrorAsync(input);
                    return;
                }

                if (!_expressionEvaluator.TryEvaluateSum(input, out var value))
                {
                    await HandleCalculationErrorAsync(input);
                    return;
                }

                var valueText = value.ToString();
                AddHistory(input, valueText);
                SetCurrentInput(string.Empty, true);

                await TrySaveCurrentStateAsync();
            }
            finally
            {
                _isComputing = false;

                if (TryGetAliveView(out var aliveView))
                {
                    aliveView.SetInteractable(true);
                }
            }
        }

        private async UniTask TryShowErrorDialogAsync()
        {
            try
            {
                await _messageBox.ShowError(CalculatorUiTexts.ErrorDialogMessage);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogException(ex);
            }
        }

        private async UniTask TrySaveCurrentStateAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await SaveCurrentStateAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogException(ex);
            }
        }

        private async UniTask HandleCalculationErrorAsync(string input)
        {
            AddHistory(input, CalculatorUiTexts.ErrorOutput);
            await TrySaveCurrentStateAsync();

            if (TryGetAliveView(out var view))
            {
                view.SetInput(string.Empty);
            }

            await TryShowErrorDialogAsync();

            if (TryGetAliveView(out view))
            {
                view.SetInput(input);
            }
        }

        private void OnInputChanged(string input)
        {
            SetCurrentInput(input, false);
        }

        private void MarkDirty()
        {
            if (!_isInitialized)
            {
                return;
            }

            _hasUnsavedChanges = true;

            unchecked
            {
                _stateVersion++;
            }
        }

        private void SetCurrentInput(string value, bool updateView)
        {
            value ??= string.Empty;

            if (_lastInput == value)
            {
                if (updateView && TryGetAliveView(out var sameView))
                {
                    sameView.SetInput(value);
                }

                return;
            }

            _lastInput = value;

            if (updateView && TryGetAliveView(out var view))
            {
                view.SetInput(value);
            }

            MarkDirty();
        }

        private void AddHistory(string input, string output)
        {
            var entry = new HistoryEntry(input, output);
            AddHistoryEntry(entry);

            if (TryGetAliveView(out var view))
            {
                view.AppendHistory(CalculatorStateMapper.ToHistoryItemViewModel(entry));
            }

            MarkDirty();
        }

        private void AddHistoryEntry(HistoryEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            _history.Add(entry);

            while (_history.Count > CalculatorDomainLimits.MaxHistoryEntries)
            {
                _history.RemoveAt(0);
            }
        }

        private bool TryGetAliveView(out ICalculatorView view)
        {
            view = _view;
            return view != null && view.IsAlive;
        }

        private AppState BuildCurrentState()
        {
            return new AppState
            {
                Input = _lastInput ?? string.Empty,
                History = CalculatorStateMapper.ToAppHistoryEntries(_history)
            };
        }
    }
}

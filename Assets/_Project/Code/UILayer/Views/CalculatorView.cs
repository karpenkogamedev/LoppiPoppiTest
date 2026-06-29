using System;
using System.Collections.Generic;
using _Project.Code.ApplicationLogic.Interfaces.Presentation;
using _Project.Code.ApplicationLogic.ViewModels;
using _Project.Code.BusinessLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace _Project.Code.UILayer.Views
{
    public sealed class CalculatorView : MonoBehaviour, ICalculatorView
    {
        [Header("UI Elements")]
        [SerializeField] private TMP_InputField _inputField = default;
        [SerializeField] private Button _resultButton = default;
        [FormerlySerializedAs("_historyContainer")]
        [SerializeField] private Transform _historyRoot = default;
        [FormerlySerializedAs("_resultItemPrefab")]
        [SerializeField] private HistoryItemView _historyItemPrefab = default;

        private readonly List<HistoryItemView> _historyItems = new();
        private bool _isReady;

        public event Action<string> OnInputChanged;
        public event Action OnResultClicked;
        public bool IsAlive => this != null && _isReady;

        private void Awake()
        {
            _isReady = ValidateReferences();
            if (!_isReady)
            {
                enabled = false;
                return;
            }

            _inputField.characterLimit = CalculatorDomainLimits.MaxInputLength;
            _inputField.onValueChanged.AddListener(HandleInputChanged);
            _resultButton.onClick.AddListener(HandleResultClicked);
        }

        private void OnDestroy()
        {
            if (_inputField != null)
            {
                _inputField.onValueChanged.RemoveListener(HandleInputChanged);
            }

            if (_resultButton != null)
            {
                _resultButton.onClick.RemoveListener(HandleResultClicked);
            }
        }

        public void SetInteractable(bool interactable)
        {
            if (!_isReady || _inputField == null || _resultButton == null)
            {
                return;
            }

            _inputField.interactable = interactable;
            _resultButton.interactable = interactable;
        }

        public void SetInput(string text)
        {
            if (!_isReady || _inputField == null)
            {
                return;
            }

            _inputField.SetTextWithoutNotify(text ?? string.Empty);
        }

        public void SetHistory(IReadOnlyList<HistoryItemViewModel> entries)
        {
            if (!_isReady)
            {
                return;
            }

            ClearHistory();

            if (entries == null || entries.Count == 0)
            {
                return;
            }

            for (var i = 0; i < entries.Count; i++)
            {
                AddHistoryItem(entries[i]);
            }
        }

        public void AppendHistory(HistoryItemViewModel entry)
        {
            if (!_isReady)
            {
                return;
            }

            AddHistoryItem(entry);
        }

        public void ClearHistory()
        {
            if (!_isReady)
            {
                return;
            }

            foreach (var item in _historyItems)
            {
                if (item != null)
                {
                    Destroy(item.gameObject);
                }
            }

            _historyItems.Clear();
        }

        private bool ValidateReferences()
        {
            if (_inputField != null &&
                _resultButton != null &&
                _historyRoot != null &&
                _historyItemPrefab != null)
            {
                return true;
            }

            Debug.LogError("[CalculatorView] Serialized references are not configured correctly.", this);
            return false;
        }

        private void AddHistoryItem(HistoryItemViewModel model)
        {
            if (!_isReady || _historyItemPrefab == null || _historyRoot == null)
            {
                return;
            }

            var item = Instantiate(_historyItemPrefab, _historyRoot);
            item.Bind(model);
            item.transform.SetAsFirstSibling();
            _historyItems.Add(item);

            TrimHistoryItems();
        }

        private void TrimHistoryItems()
        {
            while (_historyItems.Count > CalculatorDomainLimits.MaxHistoryEntries)
            {
                var item = _historyItems[0];
                _historyItems.RemoveAt(0);

                if (item != null)
                {
                    Destroy(item.gameObject);
                }
            }
        }

        private void HandleInputChanged(string value)
        {
            OnInputChanged?.Invoke(value);
        }

        private void HandleResultClicked()
        {
            OnResultClicked?.Invoke();
        }
    }
}

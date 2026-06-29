using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Code.MessageBoxLogic.Implementation
{
    public sealed class MessageBoxView : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private CanvasGroup _canvasGroup = default;
        [SerializeField] private TMP_Text _titleText = default;
        [SerializeField] private TMP_Text _messageText = default;
        [SerializeField] private Button _okButton = default;
        [SerializeField] private TMP_Text _okButtonText = default;
        [SerializeField] private string _okButtonLabel = "GOT IT";

        public event Action Closed;
        public event Action Destroyed;

        public bool IsReady =>
            _canvasGroup != null &&
            _messageText != null &&
            _okButton != null;

        private void Awake()
        {
            if (!IsReady)
            {
                Debug.LogError("[MessageBoxView] Serialized references are not configured correctly.", this);
                enabled = false;
                return;
            }

            if (_okButtonText != null)
            {
                _okButtonText.text = _okButtonLabel;
            }

            _okButton.onClick.AddListener(HandleOkClicked);
            Hide();
        }

        private void OnDestroy()
        {
            if (_okButton != null)
            {
                _okButton.onClick.RemoveListener(HandleOkClicked);
            }

            Destroyed?.Invoke();
        }

        public void Show(string title, string message)
        {
            if (_titleText != null)
            {
                _titleText.text = title ?? string.Empty;
            }

            _messageText.text = message ?? string.Empty;
            SetVisible(true);
        }

        public void Hide()
        {
            SetVisible(false);
        }

        private void SetVisible(bool visible)
        {
            _canvasGroup.alpha = visible ? 1f : 0f;
            _canvasGroup.blocksRaycasts = visible;
            _canvasGroup.interactable = visible;
        }

        private void HandleOkClicked()
        {
            Hide();
            Closed?.Invoke();
        }
    }
}

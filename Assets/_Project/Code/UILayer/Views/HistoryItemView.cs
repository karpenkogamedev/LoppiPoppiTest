using _Project.Code.ApplicationLogic.ViewModels;
using TMPro;
using UnityEngine;

namespace _Project.Code.UILayer.Views
{
    public sealed class HistoryItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text = default;

        public void Bind(HistoryItemViewModel entry)
        {
            if (_text == null)
            {
                Debug.LogError("[HistoryItemView] Text reference is not assigned", this);
                return;
            }

            _text.richText = false;
            _text.text = entry.DisplayText;
        }
    }
}

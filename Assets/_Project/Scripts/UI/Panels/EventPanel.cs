using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;
using Last90.Systems;

namespace Last90.UI.Panels
{
    public class EventPanel : UIPopup
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField] private Transform _choiceContainer;
        [SerializeField] private GameObject _choiceButtonPrefab;

        private EventData _currentEvent;
        private System.Action<int> _onChoiceSelected;

        public void ShowEvent(EventData eventData, System.Action<int> onChoiceSelected)
        {
            _currentEvent = eventData;
            _onChoiceSelected = onChoiceSelected;

            _titleText.text = eventData.title;
            _descriptionText.text = eventData.description;

            // Clear old choices
            foreach (Transform child in _choiceContainer)
                Destroy(child.gameObject);

            // Create choice buttons
            for (int i = 0; i < eventData.choices.Length; i++)
            {
                var choice = eventData.choices[i];
                var buttonObj = Instantiate(_choiceButtonPrefab, _choiceContainer);
                var button = buttonObj.GetComponent<Button>();
                var text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

                if (text != null) text.text = choice.text;

                int choiceIndex = i;
                button.onClick.AddListener(() => OnChoiceClicked(choiceIndex));
            }
        }

        private void OnChoiceClicked(int index)
        {
            _onChoiceSelected?.Invoke(index);
            UIManager.Instance.CloseCurrentPopup();
        }
    }
}
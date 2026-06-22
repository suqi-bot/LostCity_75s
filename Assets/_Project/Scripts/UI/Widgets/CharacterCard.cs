using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;

namespace Last90.UI.Widgets
{
    public class CharacterCard : MonoBehaviour
    {
        [SerializeField] private Image _portrait;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private StatusBars _statusBars;
        [SerializeField] private Image[] _statusIcons;

        public void Setup(CharacterData data)
        {
            if (_nameText != null) _nameText.text = data.characterName;
            if (_portrait != null && data.portrait != null) _portrait.sprite = data.portrait;
        }

        public void UpdateStatus(float hunger, float thirst, float health, float sanity, float radiation)
        {
            _statusBars?.UpdateBars(hunger, thirst, health, sanity, radiation);
            UpdateIcons(hunger, thirst, health, sanity, radiation);
        }

        private void UpdateIcons(float hunger, float thirst, float health, float sanity, float radiation)
        {
            if (_statusIcons == null) return;
            if (_statusIcons.Length > 0) _statusIcons[0].gameObject.SetActive(hunger < 30);
            if (_statusIcons.Length > 1) _statusIcons[1].gameObject.SetActive(thirst < 20);
            if (_statusIcons.Length > 2) _statusIcons[2].gameObject.SetActive(health < 50);
            if (_statusIcons.Length > 3) _statusIcons[3].gameObject.SetActive(sanity < 40);
            if (_statusIcons.Length > 4) _statusIcons[4].gameObject.SetActive(radiation > 30);
        }
    }
}
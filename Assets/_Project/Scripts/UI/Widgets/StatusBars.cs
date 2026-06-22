using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Last90.UI.Widgets
{
    public class StatusBars : MonoBehaviour
    {
        [SerializeField] private Slider _hungerBar;
        [SerializeField] private Slider _thirstBar;
        [SerializeField] private Slider _healthBar;
        [SerializeField] private Slider _sanityBar;
        [SerializeField] private Slider _radiationBar;

        [SerializeField] private TextMeshProUGUI _hungerText;
        [SerializeField] private TextMeshProUGUI _thirstText;
        [SerializeField] private TextMeshProUGUI _healthText;
        [SerializeField] private TextMeshProUGUI _sanityText;
        [SerializeField] private TextMeshProUGUI _radiationText;

        public void UpdateBars(float hunger, float thirst, float health, float sanity, float radiation)
        {
            SetBar(_hungerBar, _hungerText, hunger);
            SetBar(_thirstBar, _thirstText, thirst);
            SetBar(_healthBar, _healthText, health);
            SetBar(_sanityBar, _sanityText, sanity);
            SetBar(_radiationBar, _radiationText, radiation);
        }

        private void SetBar(Slider slider, TextMeshProUGUI text, float value)
        {
            if (slider != null) slider.value = value / 100f;
            if (text != null) text.text = $"{Mathf.RoundToInt(value)}";
        }
    }
}
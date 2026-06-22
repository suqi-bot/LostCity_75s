using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;

namespace Last90.UI.Widgets
{
    public class ResourceCounter : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _countText;

        public void Setup(Sprite icon)
        {
            if (_icon != null) _icon.sprite = icon;
        }

        public void UpdateCount(int count)
        {
            if (_countText != null) _countText.text = count.ToString();
        }
    }
}
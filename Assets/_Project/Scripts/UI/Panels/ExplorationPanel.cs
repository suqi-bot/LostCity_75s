using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;
using Last90.Systems;

namespace Last90.UI.Panels
{
    public class ExplorationPanel : UIPanel
    {
        [Header("Character Selection")]
        [SerializeField] private TMP_Dropdown _characterDropdown;

        [Header("Location Selection")]
        [SerializeField] private Transform _locationContainer;
        [SerializeField] private GameObject _locationButtonPrefab;

        [Header("Equipment")]
        [SerializeField] private Toggle _gasMaskToggle;
        [SerializeField] private Toggle _flashlightToggle;

        [Header("Info")]
        [SerializeField] private TextMeshProUGUI _dangerText;
        [SerializeField] private TextMeshProUGUI _descriptionText;

        [Header("Buttons")]
        [SerializeField] private Button _departButton;
        [SerializeField] private Button _cancelButton;

        private LocationData _selectedLocation;

        private void Start()
        {
            _departButton?.onClick.AddListener(OnDepart);
            _cancelButton?.onClick.AddListener(OnCancel);
        }

        public override void Show()
        {
            PopulateCharacterDropdown();
            PopulateLocations();
        }

        private void PopulateCharacterDropdown()
        {
            _characterDropdown?.ClearOptions();
            var characters = CharacterSystem.Instance.GetAliveCharacters();
            var options = new System.Collections.Generic.List<string>();
            foreach (var c in characters)
                options.Add(c.Data.characterName);
            _characterDropdown?.AddOptions(options);
        }

        private void PopulateLocations()
        {
            // Create location buttons dynamically
        }

        private void OnDepart()
        {
            // Start exploration
            UIManager.Instance.HidePanel("ExplorationPanel");
        }

        private void OnCancel()
        {
            UIManager.Instance.HidePanel("ExplorationPanel");
        }
    }
}
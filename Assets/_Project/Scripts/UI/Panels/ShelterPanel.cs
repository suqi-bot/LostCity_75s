using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;
using Last90.Systems;

namespace Last90.UI.Panels
{
    public class ShelterPanel : UIPanel
    {
        [Header("Top Bar")]
        [SerializeField] private TextMeshProUGUI _dayText;
        [SerializeField] private TextMeshProUGUI _aliveCountText;

        [Header("Character Cards")]
        [SerializeField] private Transform _characterCardContainer;
        [SerializeField] private GameObject _characterCardPrefab;

        [Header("Resource Display")]
        [SerializeField] private TextMeshProUGUI _foodText;
        [SerializeField] private TextMeshProUGUI _waterText;
        [SerializeField] private TextMeshProUGUI _medicalText;

        [Header("Action Buttons")]
        [SerializeField] private Button _allocateButton;
        [SerializeField] private Button _exploreButton;
        [SerializeField] private Button _nextDayButton;

        private void Start()
        {
            _allocateButton?.onClick.AddListener(OnAllocateClicked);
            _exploreButton?.onClick.AddListener(OnExploreClicked);
            _nextDayButton?.onClick.AddListener(OnNextDayClicked);
        }

        public override void Show()
        {
            UpdateDisplay();
        }

        public void UpdateDisplay()
        {
            var survival = SurvivalManager.Instance;
            var characterSystem = CharacterSystem.Instance;
            var inventory = InventorySystem.Instance;

            if (survival != null)
                _dayText.text = $"第{survival.CurrentDay}天";

            if (characterSystem != null)
            {
                int alive = characterSystem.GetAliveCharacters().Count;
                _aliveCountText.text = $"存活: {alive}人";
            }

            if (inventory != null)
            {
                _foodText.text = inventory.GetItemCount(ItemID.CannedFood).ToString();
                _waterText.text = inventory.GetItemCount(ItemID.BottledWater).ToString();
                _medicalText.text = inventory.GetItemCount(ItemID.MedicalKit).ToString();
            }
        }

        private void OnAllocateClicked()
        {
            UIManager.Instance.ShowPanel("AllocationPanel");
        }

        private void OnExploreClicked()
        {
            UIManager.Instance.ShowPanel("ExplorationPanel");
        }

        private void OnNextDayClicked()
        {
            SurvivalManager.Instance.EndDay();
            SurvivalManager.Instance.StartDay();
            UpdateDisplay();
        }
    }
}
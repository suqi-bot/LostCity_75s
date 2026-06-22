using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;
using Last90.Systems;

namespace Last90.UI.Panels
{
    public class AllocationPanel : UIPanel
    {
        [Header("Character List")]
        [SerializeField] private Transform _characterListContainer;
        [SerializeField] private GameObject _allocationRowPrefab;

        [Header("Resources")]
        [SerializeField] private TextMeshProUGUI _foodCountText;
        [SerializeField] private TextMeshProUGUI _waterCountText;
        [SerializeField] private TextMeshProUGUI _medicalCountText;

        [Header("Buttons")]
        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _autoAllocateButton;

        private void Start()
        {
            _confirmButton?.onClick.AddListener(OnConfirm);
            _cancelButton?.onClick.AddListener(OnCancel);
            _autoAllocateButton?.onClick.AddListener(OnAutoAllocate);
        }

        public override void Show()
        {
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            var inventory = InventorySystem.Instance;
            if (inventory != null)
            {
                _foodCountText.text = inventory.GetItemCount(ItemID.CannedFood).ToString();
                _waterCountText.text = inventory.GetItemCount(ItemID.BottledWater).ToString();
                _medicalCountText.text = inventory.GetItemCount(ItemID.MedicalKit).ToString();
            }
        }

        private void OnConfirm()
        {
            // Apply allocations
            UIManager.Instance.HidePanel("AllocationPanel");
        }

        private void OnCancel()
        {
            UIManager.Instance.HidePanel("AllocationPanel");
        }

        private void OnAutoAllocate()
        {
            // Auto-allocate resources to characters in need
            var characters = CharacterSystem.Instance.GetAliveCharacters();
            var inventory = InventorySystem.Instance;

            foreach (var character in characters)
            {
                if (character.Hunger < 30 && inventory.HasItem(ItemID.CannedFood))
                {
                    inventory.RemoveItem(ItemID.CannedFood);
                    character.ModifyAttribute(AttributeType.Hunger, 40);
                }
                if (character.Thirst < 20 && inventory.HasItem(ItemID.BottledWater))
                {
                    inventory.RemoveItem(ItemID.BottledWater);
                    character.ModifyAttribute(AttributeType.Thirst, 50);
                }
                if (character.Health < 50 && inventory.HasItem(ItemID.MedicalKit))
                {
                    inventory.RemoveItem(ItemID.MedicalKit);
                    character.ModifyAttribute(AttributeType.Health, 50);
                }
            }
            RefreshDisplay();
        }
    }
}
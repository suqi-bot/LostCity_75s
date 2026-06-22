using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Core;
using Last90.Data;
using Last90.Systems;
using Last90.Systems.Collection;
using Last90.UI;
using Last90.Systems.Events;
using Last90.Systems.Exploration;

namespace Last90.Test
{
    public class GameSetup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Canvas _mainCanvas;
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private TextMeshProUGUI _dayText;
        [SerializeField] private TextMeshProUGUI _statusText;
        [SerializeField] private TextMeshProUGUI _inventoryText;
        [SerializeField] private Button _nextDayButton;
        [SerializeField] private Button _allocateButton;
        [SerializeField] private Button _exploreButton;
        [SerializeField] private Button _newGameButton;

        private void Awake()
        {
            CreateManagers();
        }

        private void Start()
        {
            SetupUI();
            StartNewGame();
        }

        private void CreateManagers()
        {
            if (GameManager.Instance == null)
            {
                var go = new GameObject("GameManager");
                go.AddComponent<GameManager>();
                go.AddComponent<SaveManager>();
                go.AddComponent<TimeManager>();
                go.AddComponent<CharacterSystem>();
                go.AddComponent<InventorySystem>();
                go.AddComponent<SurvivalManager>();
                go.AddComponent<EventManager>();
                go.AddComponent<ExplorationManager>();
                go.AddComponent<CollectionManager>();
            }
        }

        private void SetupUI()
        {
            if (_newGameButton != null)
                _newGameButton.onClick.AddListener(StartNewGame);
            if (_nextDayButton != null)
                _nextDayButton.onClick.AddListener(NextDay);
            if (_allocateButton != null)
                _allocateButton.onClick.AddListener(AllocateResources);
            if (_exploreButton != null)
                _exploreButton.onClick.AddListener(Explore);
        }

        public void StartNewGame()
        {
            InventorySystem.Instance.Clear();
            CharacterSystem.Instance.InitializeCharacters();
            SurvivalManager.Instance.StartDay();

            AddStartingItems();
            UpdateUI();
            Log("游戏开始！第1天");
        }

        private void AddStartingItems()
        {
            InventorySystem.Instance.AddItem(ItemID.CannedFood, 3);
            InventorySystem.Instance.AddItem(ItemID.BottledWater, 3);
            InventorySystem.Instance.AddItem(ItemID.MedicalKit, 1);
            Log("获得初始物资：罐头x3、水x3、医疗包x1");
        }

        public void NextDay()
        {
            SurvivalManager.Instance.EndDay();
            SurvivalManager.Instance.StartDay();
            UpdateUI();
            Log($"进入第{SurvivalManager.Instance.CurrentDay}天");
            CheckCharacterStatus();
        }

        public void AllocateResources()
        {
            var characters = CharacterSystem.Instance.GetAliveCharacters();
            var inventory = InventorySystem.Instance;

            foreach (var character in characters)
            {
                if (character.Hunger < 50 && inventory.HasItem(ItemID.CannedFood))
                {
                    inventory.RemoveItem(ItemID.CannedFood);
                    character.ModifyAttribute(AttributeType.Hunger, 40);
                    Log($"给{character.Data.characterName}分配了罐头");
                }
                if (character.Thirst < 50 && inventory.HasItem(ItemID.BottledWater))
                {
                    inventory.RemoveItem(ItemID.BottledWater);
                    character.ModifyAttribute(AttributeType.Thirst, 50);
                    Log($"给{character.Data.characterName}分配了水");
                }
                if (character.Health < 50 && inventory.HasItem(ItemID.MedicalKit))
                {
                    inventory.RemoveItem(ItemID.MedicalKit);
                    character.ModifyAttribute(AttributeType.Health, 50);
                    Log($"给{character.Data.characterName}使用了医疗包");
                }
            }
            UpdateUI();
        }

        public void Explore()
        {
            var characters = CharacterSystem.Instance.GetAliveCharacters();
            if (characters.Count == 0) return;

            var explorer = characters[Random.Range(0, characters.Count)];
            Log($"{explorer.Data.characterName}外出探索...");

            bool success = Random.value > 0.3f;
            if (success)
            {
                int food = Random.Range(1, 4);
                int water = Random.Range(1, 3);
                InventorySystem.Instance.AddItem(ItemID.CannedFood, food);
                InventorySystem.Instance.AddItem(ItemID.BottledWater, water);
                Log($"探索成功！获得罐头x{food}、水x{water}");
            }
            else
            {
                explorer.ModifyAttribute(AttributeType.Health, -20);
                Log($"探索失败！{explorer.Data.characterName}受伤，健康-20");
            }
            UpdateUI();
        }

        private void CheckCharacterStatus()
        {
            var characters = CharacterSystem.Instance.GetAllCharacters();
            foreach (var character in characters)
            {
                if (!character.IsAlive)
                {
                    Log($"{character.Data.characterName}已死亡！");
                }
                else if (character.Hunger < 20)
                {
                    Log($"{character.Data.characterName}饥饿！当前饥饿值：{character.Hunger}");
                }
                else if (character.Thirst < 15)
                {
                    Log($"{character.Data.characterName}口渴！当前口渴值：{character.Thirst}");
                }
            }

            if (CharacterSystem.Instance.AreAllDead())
            {
                Log("全员阵亡！游戏结束！");
                GameManager.Instance.EndGame();
            }
        }

        private void UpdateUI()
        {
            if (_dayText != null)
                _dayText.text = $"第{SurvivalManager.Instance.CurrentDay}天";

            if (_timerText != null)
                _timerText.text = $"存活: {CharacterSystem.Instance.GetAliveCharacters().Count}人";

            if (_inventoryText != null)
            {
                var inv = InventorySystem.Instance;
                _inventoryText.text = $"罐头:{inv.GetItemCount(ItemID.CannedFood)} " +
                                      $"水:{inv.GetItemCount(ItemID.BottledWater)} " +
                                      $"医疗:{inv.GetItemCount(ItemID.MedicalKit)}";
            }

            if (_statusText != null)
            {
                string status = "";
                foreach (var character in CharacterSystem.Instance.GetAllCharacters())
                {
                    if (character.IsAlive)
                    {
                        status += $"{character.Data.characterName}: ";
                        status += $"饱{Mathf.RoundToInt(character.Hunger)} ";
                        status += $"渴{Mathf.RoundToInt(character.Thirst)} ";
                        status += $"血{Mathf.RoundToInt(character.Health)} ";
                        status += $"智{Mathf.RoundToInt(character.Sanity)}\n";
                    }
                }
                _statusText.text = status;
            }
        }

        private void Log(string message)
        {
            Debug.Log($"[GameTest] {message}");
        }
    }
}
using UnityEngine;
using Last90.Core;
using Last90.Data;
using Last90.Systems;
using Last90.Systems.Collection;

namespace Last90.Test
{
    public class QuickTest : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("===== 最后90秒 - 快速测试 =====");
            Debug.Log("按 1-5 测试不同功能");

            // 初始化系统
            if (GameManager.Instance == null)
            {
                var go = new GameObject("Systems");
                go.AddComponent<GameManager>();
                go.AddComponent<SaveManager>();
                go.AddComponent<TimeManager>();
                go.AddComponent<CharacterSystem>();
                go.AddComponent<InventorySystem>();
                go.AddComponent<SurvivalManager>();
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                TestCharacterSystem();

            if (Input.GetKeyDown(KeyCode.Alpha2))
                TestInventorySystem();

            if (Input.GetKeyDown(KeyCode.Alpha3))
                TestSurvivalSystem();

            if (Input.GetKeyDown(KeyCode.Alpha4))
                TestTimePressure();

            if (Input.GetKeyDown(KeyCode.Alpha5))
                TestFullGame();
        }

        private void TestCharacterSystem()
        {
            Debug.Log("--- 测试角色系统 ---");
            CharacterSystem.Instance.InitializeCharacters();

            var father = CharacterSystem.Instance.GetCharacter(CharacterID.Father);
            Debug.Log($"父亲: 饥饿={father.Hunger}, 口渴={father.Thirst}, 健康={father.Health}");
            Debug.Log($"特质: {father.ActiveTraits[0].traitName}, {father.ActiveTraits[1].traitName}");

            father.ModifyAttribute(AttributeType.Hunger, -30);
            Debug.Log($"饥饿-30后: {father.Hunger}");

            var alive = CharacterSystem.Instance.GetAliveCharacters();
            Debug.Log($"存活角色: {alive.Count}人");
        }

        private void TestInventorySystem()
        {
            Debug.Log("--- 测试背包系统 ---");
            InventorySystem.Instance.Clear();

            InventorySystem.Instance.AddItem(ItemID.CannedFood, 5);
            InventorySystem.Instance.AddItem(ItemID.BottledWater, 3);
            InventorySystem.Instance.AddItem(ItemID.MedicalKit, 2);

            Debug.Log($"罐头: {InventorySystem.Instance.GetItemCount(ItemID.CannedFood)}");
            Debug.Log($"水: {InventorySystem.Instance.GetItemCount(ItemID.BottledWater)}");
            Debug.Log($"医疗包: {InventorySystem.Instance.GetItemCount(ItemID.MedicalKit)}");

            InventorySystem.Instance.RemoveItem(ItemID.CannedFood, 2);
            Debug.Log($"使用2罐头后: {InventorySystem.Instance.GetItemCount(ItemID.CannedFood)}");
        }

        private void TestSurvivalSystem()
        {
            Debug.Log("--- 测试生存系统 ---");
            CharacterSystem.Instance.InitializeCharacters();
            SurvivalManager.Instance.StartDay();

            Debug.Log($"当前天数: {SurvivalManager.Instance.CurrentDay}");
            Debug.Log($"难度等级: {SurvivalManager.Instance.DifficultyLevel}");
            Debug.Log($"负面事件率: {SurvivalManager.Instance.GetNegativeEventRate()}");
            Debug.Log($"探索风险: {SurvivalManager.Instance.GetExplorationRisk()}");

            // 模拟消耗
            CharacterSystem.Instance.ApplyDailyConsumption();
            var father = CharacterSystem.Instance.GetCharacter(CharacterID.Father);
            Debug.Log($"消耗后 - 饥饿: {father.Hunger}, 口渴: {father.Thirst}");
        }

        private void TestTimePressure()
        {
            Debug.Log("--- 测试时间压力 ---");
            TimeManager.Instance.StartCollectionTimer();

            Debug.Log($"阶段0速度: {TimeManager.Instance.GetSpeedMultiplier()}");
            Debug.Log($"阶段0效率: {TimeManager.Instance.GetCollectionEfficiency()}");

            // 模拟时间流逝
            Debug.Log("模拟30秒后...");
            Debug.Log($"阶段1速度: 0.8, 效率: 0.8");
            Debug.Log("模拟60秒后...");
            Debug.Log($"阶段2速度: 0.5, 效率: 0.5");
        }

        private void TestFullGame()
        {
            Debug.Log("--- 测试完整游戏流程 ---");
            CharacterSystem.Instance.InitializeCharacters();
            InventorySystem.Instance.Clear();
            InventorySystem.Instance.AddItem(ItemID.CannedFood, 3);
            InventorySystem.Instance.AddItem(ItemID.BottledWater, 3);

            SurvivalManager.Instance.StartDay();

            // 模拟5天
            for (int day = 1; day <= 5; day++)
            {
                Debug.Log($"\n=== 第{day}天 ===");

                // 消耗
                CharacterSystem.Instance.ApplyDailyConsumption();

                // 自动分配
                var characters = CharacterSystem.Instance.GetAliveCharacters();
                foreach (var c in characters)
                {
                    if (c.Hunger < 50 && InventorySystem.Instance.HasItem(ItemID.CannedFood))
                    {
                        InventorySystem.Instance.RemoveItem(ItemID.CannedFood);
                        c.ModifyAttribute(AttributeType.Hunger, 40);
                    }
                }

                // 显示状态
                foreach (var c in characters)
                {
                    Debug.Log($"{c.Data.characterName}: 饥{Mathf.RoundToInt(c.Hunger)} 渴{Mathf.RoundToInt(c.Thirst)} 血{Mathf.RoundToInt(c.Health)}");
                }

                SurvivalManager.Instance.EndDay();
                SurvivalManager.Instance.StartDay();
            }

            Debug.Log("\n===== 测试完成 =====");
        }
    }
}
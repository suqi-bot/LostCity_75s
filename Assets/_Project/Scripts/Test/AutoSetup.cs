using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Last90.Test
{
    public class AutoSetup : MonoBehaviour
    {
        [Header("点击此按钮自动创建测试场景")]
        [SerializeField] private bool _createTestScene = false;

        private void OnValidate()
        {
            if (_createTestScene)
            {
                _createTestScene = false;
                CreateTestScene();
            }
        }

        [ContextMenu("创建测试场景")]
        public void CreateTestScene()
        {
            // 创建Canvas
            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // 标题
            CreateText(canvasObj.transform, "Title", "最后90秒 - 测试场景",
                new Vector2(0, 0.9f), new Vector2(1, 1), new Vector2(0, -30), 24);

            // 天数显示
            var dayText = CreateText(canvasObj.transform, "DayText", "第1天",
                new Vector2(0, 0.8f), new Vector2(0.3f, 0.85f), Vector2.zero, 20);

            // 存活人数
            var timerText = CreateText(canvasObj.transform, "AliveText", "存活: 5人",
                new Vector2(0.7f, 0.8f), new Vector2(1, 0.85f), Vector2.zero, 20);

            // 资源显示
            var inventoryText = CreateText(canvasObj.transform, "InventoryText", "罐头:3 水:3 医疗:1",
                new Vector2(0, 0.72f), new Vector2(1, 0.78f), Vector2.zero, 18);

            // 角色状态
            var statusText = CreateText(canvasObj.transform, "StatusText", "",
                new Vector2(0, 0.2f), new Vector2(0.5f, 0.7f), new Vector2(10, -10), 14);

            // 按钮容器
            var buttonContainer = new GameObject("ButtonContainer");
            buttonContainer.transform.SetParent(canvasObj.transform, false);
            var hlg = buttonContainer.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 20;
            hlg.childAlignment = TextAnchor.LowerCenter;
            var rt = buttonContainer.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.1f, 0.02f);
            rt.anchorMax = new Vector2(0.9f, 0.12f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            // 创建按钮
            var newGameBtn = CreateButton(buttonContainer.transform, "NewGameBtn", "新游戏");
            var allocateBtn = CreateButton(buttonContainer.transform, "AllocateBtn", "分配资源");
            var exploreBtn = CreateButton(buttonContainer.transform, "ExploreBtn", "外出探索");
            var nextDayBtn = CreateButton(buttonContainer.transform, "NextDayBtn", "下一天");

            // 日志区域
            var logText = CreateText(canvasObj.transform, "LogText", "",
                new Vector2(0.52f, 0.2f), new Vector2(1, 0.7f), new Vector2(-10, -10), 12);

            // 添加GameSetup
            var setupObj = new GameObject("GameSetup");
            var setup = setupObj.AddComponent<GameSetup>();

            // 绑定引用（通过反射设置SerializeField）
            // 注意：实际使用时需要在Inspector中手动绑定，或使用GetComponentInChildren
            Debug.Log("测试场景已创建！请在GameSetup组件的Inspector中绑定UI引用。");
            Debug.Log("或者直接将AutoSetup脚本挂载到场景物体上，点击'创建测试场景'按钮。");
        }

        private TextMeshProUGUI CreateText(Transform parent, string name, string text,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offset, float fontSize)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;

            var rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offset;
            rt.offsetMax = Vector2.zero;

            return tmp;
        }

        private Button CreateButton(Transform parent, string name, string text)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);

            var image = obj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.6f, 1f, 1f);

            var button = obj.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.6f, 1f, 1f);
            colors.highlightedColor = new Color(0.3f, 0.7f, 1f, 1f);
            button.colors = colors;

            var textObj = new GameObject("Text");
            textObj.transform.SetParent(obj.transform, false);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 16;
            tmp.alignment = TextAlignmentOptions.Center;

            var rt = obj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(120, 40);

            return button;
        }
    }
}
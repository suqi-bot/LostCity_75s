using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;

namespace Last90.UI.Panels
{
    public class EndingPanel : UIPanel
    {
        [SerializeField] private TextMeshProUGUI _endingTitleText;
        [SerializeField] private TextMeshProUGUI _endingDescriptionText;
        [SerializeField] private Image _endingCGImage;
        [SerializeField] private TextMeshProUGUI _statsText;
        [SerializeField] private TextMeshProUGUI _fragmentRewardText;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _mainMenuButton;

        private void Start()
        {
            _continueButton?.onClick.AddListener(OnContinue);
            _mainMenuButton?.onClick.AddListener(OnMainMenu);
        }

        public void ShowEnding(EndingData ending, int daysSurvived, int fragmentsEarned)
        {
            _endingTitleText.text = ending.endingName;
            _endingDescriptionText.text = ending.description;
            if (_endingCGImage != null && ending.endingCG != null)
                _endingCGImage.sprite = ending.endingCG;
            _statsText.text = $"存活天数: {daysSurvived}";
            _fragmentRewardText.text = $"获得记忆碎片: {fragmentsEarned}";
        }

        private void OnContinue()
        {
            // Start new game with inheritance
            Core.GameManager.Instance.StartNewGame();
        }

        private void OnMainMenu()
        {
            Core.GameManager.Instance.ChangeState(GameState.MainMenu);
        }
    }
}
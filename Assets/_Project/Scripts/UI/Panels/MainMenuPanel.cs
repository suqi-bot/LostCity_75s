using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Last90.Data;
using Last90.Systems;

namespace Last90.UI.Panels
{
    public class MainMenuPanel : UIPanel
    {
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        private void Start()
        {
            _newGameButton?.onClick.AddListener(OnNewGame);
            _continueButton?.onClick.AddListener(OnContinue);
            _settingsButton?.onClick.AddListener(OnSettings);
            _quitButton?.onClick.AddListener(OnQuit);

            if (_continueButton != null)
                _continueButton.interactable = Core.SaveManager.Instance?.HasSave("auto") ?? false;
        }

        private void OnNewGame()
        {
            Core.GameManager.Instance.StartNewGame();
        }

        private void OnContinue()
        {
            // Load saved game
            Core.GameManager.Instance.ChangeState(GameState.ShelterDayStart);
        }

        private void OnSettings()
        {
            UIManager.Instance.ShowPanel("SettingsPanel");
        }

        private void OnQuit()
        {
            Application.Quit();
        }
    }
}
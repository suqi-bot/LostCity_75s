using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Last90.UI.Panels
{
    public class SettingsPanel : UIPanel
    {
        [Header("Audio")]
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _sfxVolumeSlider;

        [Header("Graphics")]
        [SerializeField] private TMP_Dropdown _resolutionDropdown;
        [SerializeField] private Toggle _fullscreenToggle;

        [Header("Language")]
        [SerializeField] private TMP_Dropdown _languageDropdown;

        [Header("Buttons")]
        [SerializeField] private Button _backButton;

        private void Start()
        {
            _backButton?.onClick.AddListener(OnBack);
            _musicVolumeSlider?.onValueChanged.AddListener(OnMusicVolumeChanged);
            _sfxVolumeSlider?.onValueChanged.AddListener(OnSFXVolumeChanged);
            _fullscreenToggle?.onValueChanged.AddListener(OnFullscreenChanged);
        }

        public override void Show()
        {
            // Load current settings
            if (_musicVolumeSlider != null)
                _musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
            if (_sfxVolumeSlider != null)
                _sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        }

        private void OnMusicVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            // Apply to audio mixer
        }

        private void OnSFXVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("SFXVolume", value);
            // Apply to audio mixer
        }

        private void OnFullscreenChanged(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
        }

        private void OnBack()
        {
            UIManager.Instance.HidePanel("SettingsPanel");
        }
    }
}
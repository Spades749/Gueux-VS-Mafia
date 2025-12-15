using Audio;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI.Options.Controller;
using UI.Options.Model;

namespace UI.Options.View
{
    /// <summary>
    /// Vue du menu Options 
    /// </summary>
    public class OptionsMenuView : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Tabs")]
        [SerializeField] private Button videoTabButton;
        [SerializeField] private Button audioTabButton;
        [SerializeField] private GameObject videoPanel;
        [SerializeField] private GameObject audioPanel;
        
        [Header("Video Settings")]
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private TMP_Dropdown windowModeDropdown;
        [SerializeField] private TMP_Dropdown qualityDropdown;
        [SerializeField] private TMP_Dropdown fpsLimitDropdown;
        [SerializeField] private TMP_Dropdown antiAliasingDropdown;
        [SerializeField] private Toggle vSyncToggle;
        
        [Header("Audio Settings")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private TMP_Text masterVolumeText;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private TMP_Text sfxVolumeText;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private TMP_Text musicVolumeText;
        
        [Header("Buttons")]
        [SerializeField] private Button applyButton;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button closeButton;
        
        [Header("Controller")]
        [SerializeField] private OptionsMenuController controller;
        
        #endregion

        #region Unity Lifecycle
        
        private void Start()
        {
            InitializeUI();
            SetupListeners();
            ShowVideoTab();
            LoadCurrentSettings();
        }

        private void OnDestroy()
        {
            RemoveListeners();
        }
        
        #endregion

        #region Initialization
        
        private void InitializeUI()
        {
            // Resolution dropdown
            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(new System.Collections.Generic.List<string>(controller.Config.GetResolutionStrings()));
            
            // Window mode dropdown
            windowModeDropdown.ClearOptions();
            windowModeDropdown.AddOptions(new System.Collections.Generic.List<string> { "Fullscreen", "Borderless", "Windowed" });
            
            // Quality dropdown
            qualityDropdown.ClearOptions();
            qualityDropdown.AddOptions(new System.Collections.Generic.List<string> { "Low", "Medium", "High", "Ultra" });
            
            // FPS Limit dropdown
            fpsLimitDropdown.ClearOptions();
            fpsLimitDropdown.AddOptions(new System.Collections.Generic.List<string> { "60", "144", "240", "360", "Unlimited" });
            
            // Anti-aliasing dropdown
            antiAliasingDropdown.ClearOptions();
            antiAliasingDropdown.AddOptions(new System.Collections.Generic.List<string> { "Off", "2x", "4x", "8x" });
            
            // Sliders
            masterVolumeSlider.minValue = 0f;
            masterVolumeSlider.maxValue = 1f;
            sfxVolumeSlider.minValue = 0f;
            sfxVolumeSlider.maxValue = 1f;
            musicVolumeSlider.minValue = 0f;
            musicVolumeSlider.maxValue = 1f;
        }

        private void SetupListeners()
        {
            // Tabs
            videoTabButton.onClick.AddListener(ShowVideoTab);
            audioTabButton.onClick.AddListener(ShowAudioTab);
            
            // Video settings
            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
            windowModeDropdown.onValueChanged.AddListener(OnWindowModeChanged);
            qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            fpsLimitDropdown.onValueChanged.AddListener(OnFPSLimitChanged);
            antiAliasingDropdown.onValueChanged.AddListener(OnAntiAliasingChanged);
            vSyncToggle.onValueChanged.AddListener(OnVSyncChanged);
            
            // Audio settings
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            
            // Buttons
            applyButton.onClick.AddListener(OnApplyClicked);
            resetButton.onClick.AddListener(OnResetClicked);
            closeButton.onClick.AddListener(OnCloseClicked);
        }

        private void RemoveListeners()
        {
            videoTabButton.onClick.RemoveListener(ShowVideoTab);
            audioTabButton.onClick.RemoveListener(ShowAudioTab);
            
            resolutionDropdown.onValueChanged.RemoveListener(OnResolutionChanged);
            windowModeDropdown.onValueChanged.RemoveListener(OnWindowModeChanged);
            qualityDropdown.onValueChanged.RemoveListener(OnQualityChanged);
            fpsLimitDropdown.onValueChanged.RemoveListener(OnFPSLimitChanged);
            antiAliasingDropdown.onValueChanged.RemoveListener(OnAntiAliasingChanged);
            vSyncToggle.onValueChanged.RemoveListener(OnVSyncChanged);
            
            masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
            musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            
            applyButton.onClick.RemoveListener(OnApplyClicked);
            resetButton.onClick.RemoveListener(OnResetClicked);
            closeButton.onClick.RemoveListener(OnCloseClicked);
        }
        
        #endregion

        #region Tab Management
        
        private void ShowVideoTab()
        {
            AudioManager.Instance.PlayButtonClick();
            videoPanel.SetActive(true);
            audioPanel.SetActive(false);
            
            // Visual feedback
            UpdateTabVisuals(true);
        }

        private void ShowAudioTab()
        {
            AudioManager.Instance.PlayButtonClick();
            videoPanel.SetActive(false);
            audioPanel.SetActive(true);
            
            // Visual feedback
            UpdateTabVisuals(false);
        }

        private void UpdateTabVisuals(bool videoSelected)
        {
            Image videoImage = videoTabButton.GetComponent<Image>();
            Image audioImage = audioTabButton.GetComponent<Image>();
            
            if (videoSelected)
            {
                videoImage.color = controller.Config.selectedColor;
                audioImage.color = controller.Config.defaultColor;
            }
            else
            {
                videoImage.color = controller.Config.defaultColor;
                audioImage.color = controller.Config.selectedColor;
            }
        }
        
        #endregion

        #region Load Settings
        
        private void LoadCurrentSettings()
        {
            OptionsData data = controller.PendingData;
            
            // Video
            int resIndex = controller.Config.FindResolutionIndex(data.resolutionWidth, data.resolutionHeight);
            resolutionDropdown.value = resIndex;
            
            windowModeDropdown.value = (int)data.windowMode;
            qualityDropdown.value = data.qualityLevel;
            vSyncToggle.isOn = data.vSyncEnabled;
            
            // FPS Limit
            fpsLimitDropdown.value = data.fpsLimit == -1 ? 4 : 
                                     data.fpsLimit == 60 ? 0 :
                                     data.fpsLimit == 144 ? 1 :
                                     data.fpsLimit == 240 ? 2 : 3;
            
            // Anti-aliasing
            antiAliasingDropdown.value = data.antiAliasing == 0 ? 0 :
                                         data.antiAliasing == 2 ? 1 :
                                         data.antiAliasing == 4 ? 2 : 3;
            
            // Audio
            masterVolumeSlider.value = data.masterVolume;
            sfxVolumeSlider.value = data.sfxVolume;
            musicVolumeSlider.value = data.musicVolume;
            
            UpdateVolumeTexts();
        }
        
        #endregion

        #region Video Callbacks
        
        private void OnResolutionChanged(int index)
        {
            if (index < 0 || index >= controller.Config.availableResolutions.Length) return;
            
            Resolution res = controller.Config.availableResolutions[index];
            controller.PendingData.resolutionWidth = res.width;
            controller.PendingData.resolutionHeight = res.height;
        }

        private void OnWindowModeChanged(int index)
        {
            controller.PendingData.windowMode = (FullScreenMode)index;
        }

        private void OnQualityChanged(int index)
        {
            controller.PendingData.qualityLevel = index;
        }

        private void OnFPSLimitChanged(int index)
        {
            switch (index)
            {
                case 0: controller.PendingData.fpsLimit = 60; break;
                case 1: controller.PendingData.fpsLimit = 144; break;
                case 2: controller.PendingData.fpsLimit = 240; break;
                case 3: controller.PendingData.fpsLimit = 360; break;
                case 4: controller.PendingData.fpsLimit = -1; break;
            }
        }

        private void OnAntiAliasingChanged(int index)
        {
            switch (index)
            {
                case 0: controller.PendingData.antiAliasing = 0; break;
                case 1: controller.PendingData.antiAliasing = 2; break;
                case 2: controller.PendingData.antiAliasing = 4; break;
                case 3: controller.PendingData.antiAliasing = 8; break;
            }
        }

        private void OnVSyncChanged(bool value)
        {
            controller.PendingData.vSyncEnabled = value;
        }
        
        #endregion

        #region Audio Callbacks
        
        private void OnMasterVolumeChanged(float value)
        {
            controller.PendingData.masterVolume = value;
            UpdateVolumeTexts();
        }

        private void OnSFXVolumeChanged(float value)
        {
            controller.PendingData.sfxVolume = value;
            UpdateVolumeTexts();
        }

        private void OnMusicVolumeChanged(float value)
        {
            controller.PendingData.musicVolume = value;
            UpdateVolumeTexts();
        }

        private void UpdateVolumeTexts()
        {
            masterVolumeText.text = Mathf.RoundToInt(controller.PendingData.masterVolume * 100) + "%";
            sfxVolumeText.text = Mathf.RoundToInt(controller.PendingData.sfxVolume * 100) + "%";
            musicVolumeText.text = Mathf.RoundToInt(controller.PendingData.musicVolume * 100) + "%";
        }
        
        #endregion

        #region Button Callbacks
        
        private void OnApplyClicked()
        {
            AudioManager.Instance.PlayButtonClick();
            controller.ApplySettings();
        }

        private void OnResetClicked()
        {
            AudioManager.Instance.PlayButtonClick();
            controller.ResetToDefault();
            LoadCurrentSettings();
        }

        private void OnCloseClicked()
        {
            AudioManager.Instance.PlayButtonClick();
            controller.CancelChanges();
            
            Core.SceneLoader.Instance.UnloadScene("OptionsMenu");
        }
        
        #endregion
    }
}
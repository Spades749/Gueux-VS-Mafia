using UI.Options.Model;
using UnityEngine;
using UnityEngine.Audio;

namespace UI.Options.Controller
{
    /// <summary>
    /// Controleur du menu Options
    /// </summary>
    public class OptionsMenuController : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Configuration")]
        [SerializeField] private OptionsConfig config;
        [SerializeField] private AudioMixer audioMixer;
        
        #endregion

        #region Private Fields
        
        private OptionsData _currentData;
        private OptionsData _pendingData;
        
        #endregion

        #region Properties
        
        public OptionsData CurrentData => _currentData;
        public OptionsData PendingData => _pendingData;
        public OptionsConfig Config => config;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            _currentData = new OptionsData();
            _pendingData = new OptionsData();
            
            LoadSettings();
            ApplyAllSettings();
        }
        
        #endregion

        #region Settings Management
        
        public void LoadSettings()
        {
            _currentData.Load();
            CopyDataToPending();
        }

        public void ApplySettings()
        {
            CopyPendingToData();
            ApplyAllSettings();
            _currentData.Save();
        }

        public void ResetToDefault()
        {
            _pendingData.ResetToDefault();
        }

        public void CancelChanges()
        {
            CopyDataToPending();
        }
        
        #endregion

        #region Apply Settings
        
        private void ApplyAllSettings()
        {
            ApplyVideoSettings();
            ApplyAudioSettings();
        }

        private void ApplyVideoSettings()
        {
            // Resolution et mode fenetre
            Screen.SetResolution(
                _currentData.resolutionWidth,
                _currentData.resolutionHeight,
                _currentData.windowMode
            );
            
            // Qualite graphique
            QualitySettings.SetQualityLevel(_currentData.qualityLevel, true);
            
            // Anti-aliasing
            QualitySettings.antiAliasing = _currentData.antiAliasing;
            
            
            if (_currentData.vSyncEnabled)
            {
                QualitySettings.vSyncCount = 1;
                Application.targetFrameRate = -1;
            }
            else
            {
                // VSync OFF - utilise FPS limit manuel
                QualitySettings.vSyncCount = 0;
                
                if (_currentData.fpsLimit == -1)
                {
                    Application.targetFrameRate = -1; // Unlimited
                }
                else
                {
                    Application.targetFrameRate = _currentData.fpsLimit;
                }
            }
        }

        private void ApplyAudioSettings()
        {
            if (audioMixer == null) return;
            
            // Convertir 0-1 en decibels (-80 a 0)
            float masterDB = VolumeToDecibels(_currentData.masterVolume);
            float sfxDB = VolumeToDecibels(_currentData.sfxVolume);
            float musicDB = VolumeToDecibels(_currentData.musicVolume);
            
            audioMixer.SetFloat("MasterVolume", masterDB);
            audioMixer.SetFloat("SFXVolume", sfxDB);
            audioMixer.SetFloat("MusicVolume", musicDB);
        }

        private float VolumeToDecibels(float volume)
        {
            if (volume <= 0f) return -80f;
            return Mathf.Log10(volume) * 20f;
        }
        
        #endregion

        #region Pending Data Management
        
        private void CopyDataToPending()
        {
            _pendingData.resolutionWidth = _currentData.resolutionWidth;
            _pendingData.resolutionHeight = _currentData.resolutionHeight;
            _pendingData.windowMode = _currentData.windowMode;
            _pendingData.qualityLevel = _currentData.qualityLevel;
            _pendingData.vSyncEnabled = _currentData.vSyncEnabled;
            _pendingData.fpsLimit = _currentData.fpsLimit;
            _pendingData.antiAliasing = _currentData.antiAliasing;
            _pendingData.masterVolume = _currentData.masterVolume;
            _pendingData.sfxVolume = _currentData.sfxVolume;
            _pendingData.musicVolume = _currentData.musicVolume;
        }

        private void CopyPendingToData()
        {
            _currentData.resolutionWidth = _pendingData.resolutionWidth;
            _currentData.resolutionHeight = _pendingData.resolutionHeight;
            _currentData.windowMode = _pendingData.windowMode;
            _currentData.qualityLevel = _pendingData.qualityLevel;
            _currentData.vSyncEnabled = _pendingData.vSyncEnabled;
            _currentData.fpsLimit = _pendingData.fpsLimit;
            _currentData.antiAliasing = _pendingData.antiAliasing;
            _currentData.masterVolume = _pendingData.masterVolume;
            _currentData.sfxVolume = _pendingData.sfxVolume;
            _currentData.musicVolume = _pendingData.musicVolume;
        }
        
        #endregion

        #region Getters for UI
        
        public string GetQualityName(int level)
        {
            switch (level)
            {
                case 0: return "Low";
                case 1: return "Medium";
                case 2: return "High";
                case 3: return "Ultra";
                default: return "Unknown";
            }
        }

        public string GetWindowModeName(FullScreenMode mode)
        {
            switch (mode)
            {
                case FullScreenMode.ExclusiveFullScreen: return "Fullscreen";
                case FullScreenMode.FullScreenWindow: return "Borderless";
                case FullScreenMode.Windowed: return "Windowed";
                default: return "Unknown";
            }
        }

        public string GetFPSLimitName(int fps)
        {
            if (fps == -1) return "Unlimited";
            return fps.ToString();
        }

        public string GetAntiAliasingName(int aa)
        {
            if (aa == 0) return "Off";
            return $"{aa}x";
        }
        
        #endregion
    }
}
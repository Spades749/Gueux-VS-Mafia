using UnityEngine;

namespace UI.Options.Model
{
    /// <summary>
    /// Classe de donnees pour stocker les parametres du jeu
    /// </summary>
    [System.Serializable]
    public class OptionsData
    {
        #region Video Settings
        
        public int resolutionWidth = 1920;
        public int resolutionHeight = 1080;
        public FullScreenMode windowMode = FullScreenMode.FullScreenWindow;
        public int qualityLevel = 2; // 0=Low, 1=Medium, 2=High, 3=Ultra
        public bool vSyncEnabled = true;
        public int fpsLimit = -1; // -1=Unlimited, sinon 60/144/240/360
        public int antiAliasing = 2; // 0=Off, 2=2x, 4=4x, 8=8x
        
        #endregion

        #region Audio Settings
        
        public float masterVolume = 0.75f;
        public float sfxVolume = 1.0f;
        public float musicVolume = 0.1f;
        
        #endregion

        #region PlayerPrefs Keys
        
        private const string PREFIX = "Options_";
        private const string RESOLUTION_WIDTH = PREFIX + "ResolutionWidth";
        private const string RESOLUTION_HEIGHT = PREFIX + "ResolutionHeight";
        private const string WINDOW_MODE = PREFIX + "WindowMode";
        private const string QUALITY_LEVEL = PREFIX + "QualityLevel";
        private const string VSYNC = PREFIX + "VSync";
        private const string FPS_LIMIT = PREFIX + "FPSLimit";
        private const string ANTI_ALIASING = PREFIX + "AntiAliasing";
        private const string MASTER_VOLUME = PREFIX + "MasterVolume";
        private const string SFX_VOLUME = PREFIX + "SFXVolume";
        private const string MUSIC_VOLUME = PREFIX + "MusicVolume";
        private const string FIRST_LAUNCH = PREFIX + "FirstLaunch";
        
        #endregion

        #region Save/Load
        
        public void Save()
        {
            PlayerPrefs.SetInt(RESOLUTION_WIDTH, resolutionWidth);
            PlayerPrefs.SetInt(RESOLUTION_HEIGHT, resolutionHeight);
            PlayerPrefs.SetInt(WINDOW_MODE, (int)windowMode);
            PlayerPrefs.SetInt(QUALITY_LEVEL, qualityLevel);
            PlayerPrefs.SetInt(VSYNC, vSyncEnabled ? 1 : 0);
            PlayerPrefs.SetInt(FPS_LIMIT, fpsLimit);
            PlayerPrefs.SetInt(ANTI_ALIASING, antiAliasing);
            PlayerPrefs.SetFloat(MASTER_VOLUME, masterVolume);
            PlayerPrefs.SetFloat(SFX_VOLUME, sfxVolume);
            PlayerPrefs.SetFloat(MUSIC_VOLUME, musicVolume);
            PlayerPrefs.SetInt(FIRST_LAUNCH, 0); // Not first launch anymore
            PlayerPrefs.Save();
        }

        public void Load()
        {
            // Check if first launch
            bool isFirstLaunch = PlayerPrefs.GetInt(FIRST_LAUNCH, 1) == 1;
            
            if (isFirstLaunch)
            {
                // Detect native resolution on first launch
                DetectNativeResolution();
                resolutionWidth = PlayerPrefs.GetInt(RESOLUTION_WIDTH, resolutionWidth);
                resolutionHeight = PlayerPrefs.GetInt(RESOLUTION_HEIGHT, resolutionHeight);
            }
            else
            {
                // Load saved settings
                resolutionWidth = PlayerPrefs.GetInt(RESOLUTION_WIDTH, 1920);
                resolutionHeight = PlayerPrefs.GetInt(RESOLUTION_HEIGHT, 1080);
            }
            
            windowMode = (FullScreenMode)PlayerPrefs.GetInt(WINDOW_MODE, (int)FullScreenMode.FullScreenWindow);
            qualityLevel = PlayerPrefs.GetInt(QUALITY_LEVEL, 2);
            vSyncEnabled = PlayerPrefs.GetInt(VSYNC, 1) == 1;
            fpsLimit = PlayerPrefs.GetInt(FPS_LIMIT, -1);
            antiAliasing = PlayerPrefs.GetInt(ANTI_ALIASING, 2);
            masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME, 0.75f);
            sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME, 1.0f);
            musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME, 0.1f);
        }

        public void ResetToDefault()
        {
            // Detect native resolution for reset
            DetectNativeResolution();
            
            resolutionWidth = PlayerPrefs.GetInt(RESOLUTION_WIDTH, 1920);
            resolutionHeight = PlayerPrefs.GetInt(RESOLUTION_HEIGHT, 1080);
            windowMode = FullScreenMode.FullScreenWindow;
            qualityLevel = 2; // High
            vSyncEnabled = true;
            fpsLimit = -1; // Unlimited
            antiAliasing = 2;
            masterVolume = 0.75f;
            sfxVolume = 1.0f;
            musicVolume = 0.1f;
        }
        
        #endregion

        #region Native Resolution Detection
        
        private void DetectNativeResolution()
        {
            // Get current screen resolution
            Resolution currentResolution = Screen.currentResolution;
            
            resolutionWidth = currentResolution.width;
            resolutionHeight = currentResolution.height;
            
            // Save detected resolution for future use
            PlayerPrefs.SetInt(RESOLUTION_WIDTH, resolutionWidth);
            PlayerPrefs.SetInt(RESOLUTION_HEIGHT, resolutionHeight);
        }
        
        #endregion
    }
}
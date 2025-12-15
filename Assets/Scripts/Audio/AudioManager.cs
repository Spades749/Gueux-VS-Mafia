using UnityEngine;
using UnityEngine.Audio;

namespace Audio
{
    /// <summary>
    /// Gestionnaire singleton pour l'audio du jeu
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Configuration")]
        [SerializeField] private AudioConfig audioConfig;
        
        [Header("Audio Mixer")]
        [SerializeField] private AudioMixer audioMixer;
        
        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;
        
        #endregion

        #region Constants
        
        private const string MASTER_VOLUME = "MasterVolume";
        private const string SFX_VOLUME = "SFXVolume";
        private const string MUSIC_VOLUME = "MusicVolume";
        
        #endregion

        #region Singleton
        
        private static AudioManager instance;
        
        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<AudioManager>();
                    
                    if (instance == null)
                    {
                        GameObject go = new GameObject("AudioManager");
                        instance = go.AddComponent<AudioManager>();
                    }
                }
                return instance;
            }
        }
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeAudioSources();
        }
        
        #endregion

        #region Initialization
        
        private void InitializeAudioSources()
        {
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
                
                if (audioMixer != null)
                {
                    AudioMixerGroup[] groups = audioMixer.FindMatchingGroups("SFX");
                    if (groups.Length > 0)
                    {
                        sfxSource.outputAudioMixerGroup = groups[0];
                    }
                }
            }
            
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.playOnAwake = false;
                musicSource.loop = true;
                
                if (audioMixer != null)
                {
                    AudioMixerGroup[] groups = audioMixer.FindMatchingGroups("Music");
                    if (groups.Length > 0)
                    {
                        musicSource.outputAudioMixerGroup = groups[0];
                    }
                }
            }
        }
        
        #endregion

        #region UI Sound Methods
        
        public void PlayButtonHover()
        {
            if (audioConfig != null && audioConfig.ButtonHoverSound != null)
            {
                sfxSource.PlayOneShot(audioConfig.ButtonHoverSound);
            }
        }

        public void PlayButtonClick()
        {
            if (audioConfig != null && audioConfig.ButtonClickSound != null)
            {
                sfxSource.PlayOneShot(audioConfig.ButtonClickSound);
            }
        }
        
        #endregion

        #region Volume Control
        
        /// <summary>
        /// Definit le volume global (0 a 1)
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            audioMixer.SetFloat(MASTER_VOLUME, dbValue);
        }

        /// <summary>
        /// Definit le volume des effets sonores (0 a 1)
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            audioMixer.SetFloat(SFX_VOLUME, dbValue);
        }

        /// <summary>
        /// Definit le volume de la musique (0 a 1)
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            float dbValue = VolumeToDecibels(volume);
            audioMixer.SetFloat(MUSIC_VOLUME, dbValue);
        }

        /// <summary>
        /// Recupere le volume global (0 a 1)
        /// </summary>
        public float GetMasterVolume()
        {
            audioMixer.GetFloat(MASTER_VOLUME, out float value);
            return DecibelsToVolume(value);
        }

        /// <summary>
        /// Recupere le volume des effets sonores (0 a 1)
        /// </summary>
        public float GetSFXVolume()
        {
            audioMixer.GetFloat(SFX_VOLUME, out float value);
            return DecibelsToVolume(value);
        }

        /// <summary>
        /// Recupere le volume de la musique (0 a 1)
        /// </summary>
        public float GetMusicVolume()
        {
            audioMixer.GetFloat(MUSIC_VOLUME, out float value);
            return DecibelsToVolume(value);
        }
        
        #endregion

        #region Helper Methods
        
        private float VolumeToDecibels(float volume)
        {
            // Conversion de 0-1 vers -80dB a 0dB
            if (volume <= 0f)
                return -80f;
            
            return Mathf.Log10(volume) * 20f;
        }

        private float DecibelsToVolume(float db)
        {
            // Conversion de -80dB a 0dB vers 0-1
            return Mathf.Pow(10f, db / 20f);
        }
        
        #endregion
    }
}

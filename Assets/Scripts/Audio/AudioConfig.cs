using UnityEngine;

namespace Audio
{
    /// <summary>
    /// Configuration audio
    /// </summary>
    [CreateAssetMenu(fileName = "AudioConfig", menuName = "Gueux VS Mafia/Audio/Audio Config")]
    public class AudioConfig : ScriptableObject
    {
        #region UI Sounds
        
        [Header("UI Sounds")]
        [SerializeField] private AudioClip buttonHoverSound;
        [SerializeField] private AudioClip buttonClickSound;
        
        #endregion

        #region Properties
        
        public AudioClip ButtonHoverSound => buttonHoverSound;
        public AudioClip ButtonClickSound => buttonClickSound;
        
        #endregion
    }
}
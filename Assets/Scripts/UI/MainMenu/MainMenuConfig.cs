using UnityEngine;

namespace UI.MainMenu
{
    /// <summary>
    /// Configuration du menu principal contenant les parametres d'animation et de navigation
    /// </summary>
    [CreateAssetMenu(fileName = "MainMenuConfig", menuName = "Gueux VS Mafia/UI/Main Menu Config")]
    public class MainMenuConfig : ScriptableObject
    {
        #region Hover Particles
    
        [Header("Hover Particles")]
        [SerializeField] private Color particleColor = new Color(0.5f, 0f, 0.8f, 1f);
        [SerializeField] private int particleCount = 50;
        [SerializeField] private float particleSpeed = 1200f;
        [SerializeField] private float particleLifetime = 2f;
        [SerializeField] private float particleSize = 8f;
        [SerializeField] private Sprite particleSprite;
    
        [Header("Main Buttons Glow")]
        [SerializeField] private float textGlowIntensity = 3f;
    
        [Header("Bottom Buttons Border")]
        [SerializeField] private Color borderDefaultColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color borderHoverColor = new Color(0.5f, 0f, 0.8f, 1f);
        [SerializeField] private float borderWidth = 4f;
        [SerializeField] private float borderRadius = 8f;
        [SerializeField] private float borderFadeDuration = 0.15f;
        [SerializeField] private float borderGlowSize = 10f;
    
        #endregion

        #region Scene Names
    
        [Header("Scene Navigation")]
        [SerializeField] private string combatSceneName = "Combat";
        [SerializeField] private string collectionSceneName = "CardCollectionMenu";
        [SerializeField] private string achievementsSceneName = "AchievementsMenu";
        [SerializeField] private string optionsSceneName = "OptionsMenu";
    
        #endregion

        #region Background Video
    
        [Header("Background")]
        [SerializeField] private string backgroundVideoPath = "Videos/Background.mp4";
    
        #endregion

        #region Properties
    
        public Color ParticleColor => particleColor;
        public int ParticleCount => particleCount;
        public float ParticleSpeed => particleSpeed;
        public float ParticleLifetime => particleLifetime;
        public float ParticleSize => particleSize;
        public Sprite ParticleSprite => particleSprite;
        public float TextGlowIntensity => textGlowIntensity;
    
        public Color BorderDefaultColor => borderDefaultColor;
        public Color BorderHoverColor => borderHoverColor;
        public float BorderWidth => borderWidth;
        public float BorderRadius => borderRadius;
        public float BorderFadeDuration => borderFadeDuration;
        public float BorderGlowSize => borderGlowSize;
    
        public string CombatSceneName => combatSceneName;
        public string CollectionSceneName => collectionSceneName;
        public string AchievementsSceneName => achievementsSceneName;
        public string OptionsSceneName => optionsSceneName;
        public string BackgroundVideoPath => backgroundVideoPath;
    
        #endregion
    }
}
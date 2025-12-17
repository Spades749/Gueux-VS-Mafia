using System.Collections;
using UI.Achievements.Model;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace UI.Achievements.Components
{
    /// <summary>
    /// Component pour une carte de succes avec masque circulaire et overlay noir
    /// </summary>
    public class AchievementCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Serialized Fields
        
        [Header("UI References")]
        [SerializeField] private Image cardBackground;
        [SerializeField] private Image iconImage;
        [SerializeField] private Image lockOverlay;
        [SerializeField] private Image lockIcon;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        
        [Header("Configuration")]
        [SerializeField] private AchievementsConfig config;
        
        #endregion

        #region Private Fields
        
        private AchievementData achievementData;
        private Coroutine hoverCoroutine;
        private Vector3 originalScale;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            originalScale = transform.localScale;
        }
        
        #endregion

        #region Initialization
        
        /// <summary>
        /// Initialise la carte avec les donnees de succes
        /// </summary>
        public void Initialize(AchievementData data, AchievementsConfig config)
        {
            this.achievementData = data;
            this.config = config;
            
            UpdateDisplay();
        }
        
        #endregion

        #region Display
        
        /// <summary>
        /// Met a jour l'affichage de la carte
        /// </summary>
        private void UpdateDisplay()
        {
            if (achievementData == null || config == null)
            {
                return;
            }
            
            // Title
            if (titleText != null)
            {
                titleText.text = achievementData.title;
                titleText.color = achievementData.isUnlocked ? config.textColor : config.textLockedColor;
            }
            
            // Description
            if (descriptionText != null)
            {
                descriptionText.text = achievementData.description;
                descriptionText.color = achievementData.isUnlocked ? config.textColor : config.textLockedColor;
            }
            
            // Icon - assigner le sprite s'il existe
            if (iconImage != null)
            {
                if (achievementData.icon != null)
                {
                    iconImage.sprite = achievementData.icon;
                    iconImage.color = Color.white;
                }
                else
                {
                    // Cercle rouge par defaut si pas de sprite
                    iconImage.sprite = null;
                    iconImage.color = new Color(0.9f, 0.3f, 0.2f, 1f);
                }
            }
            
            // Overlay noir + cadenas pour les verrouillee
            if (lockOverlay != null)
            {
                lockOverlay.gameObject.SetActive(!achievementData.isUnlocked);
            }
        }
        
        #endregion

        #region Hover Events
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (config == null) return;
            
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            
            hoverCoroutine = StartCoroutine(AnimateScale(config.hoverScale));
            
            if (cardBackground != null)
            {
                cardBackground.color = Color.Lerp(config.cardBackgroundColor, config.violetPastel, 0.1f);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (config == null) return;
            
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            
            hoverCoroutine = StartCoroutine(AnimateScale(1f));
            
            if (cardBackground != null)
            {
                cardBackground.color = config.cardBackgroundColor;
            }
        }
        
        #endregion

        #region Animation
        
        /// <summary>
        /// Anime le scale de la carte
        /// </summary>
        private IEnumerator AnimateScale(float targetScale)
        {
            if (config == null) yield break;
            
            Vector3 startScale = transform.localScale;
            Vector3 endScale = originalScale * targetScale;
            
            float elapsed = 0f;
            
            while (elapsed < config.hoverDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / config.hoverDuration;
                
                transform.localScale = Vector3.Lerp(startScale, endScale, t);
                
                yield return null;
            }
            
            transform.localScale = endScale;
        }
        
        #endregion

        #region Public Methods
        
        /// <summary>
        /// Rafraichit l'affichage de la carte
        /// </summary>
        public void Refresh()
        {
            UpdateDisplay();
        }
        
        #endregion
    }
}
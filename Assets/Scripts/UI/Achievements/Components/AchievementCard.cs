using System.Collections;
using UI.Achievements.Model;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace UI.Achievements.Components
{
    /// <summary>
    /// Component pour une carte de succes avec animation hover et effet grayscale
    /// </summary>
    public class AchievementCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Serialized Fields
        
        [Header("UI References")]
        [SerializeField] private Image cardBackground;
        [SerializeField] private Image iconImage;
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
        private Material grayscaleMaterial;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            originalScale = transform.localScale;
            CreateGrayscaleMaterial();
        }
        
        #endregion

        #region Initialization
        
        public void Initialize(AchievementData data, AchievementsConfig config)
        {
            this.achievementData = data;
            this.config = config;
            
            Debug.Log($"[AchievementCard] Initializing: {data.title}, Unlocked: {data.isUnlocked}");
            
            UpdateDisplay();
        }

        private void CreateGrayscaleMaterial()
        {
            // Material avec shader Grayscale pour les succès verrouillés
            grayscaleMaterial = new Material(Shader.Find("UI/Default"));
            
            // On va appliquer le grayscale via le code dans UpdateDisplay
        }
        
        #endregion

        #region Display
        
        private void UpdateDisplay()
        {
            if (achievementData == null || config == null)
            {
                Debug.LogWarning("[AchievementCard] Data or config is NULL");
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
            
            // Icon
            if (iconImage != null)
            {
                // Assigner le sprite si disponible
                if (achievementData.icon != null)
                {
                    iconImage.sprite = achievementData.icon;
                }
                else
                {
                    Debug.LogWarning($"[AchievementCard] No icon assigned for: {achievementData.title}");
                }
                
                // Appliquer grayscale si verrouillé
                if (achievementData.isUnlocked)
                {
                    iconImage.material = null; // Material par défaut
                    iconImage.color = Color.white;
                }
                else
                {
                    // Grayscale via Color
                    iconImage.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                }
                
                // S'assurer que l'image est visible
                iconImage.enabled = true;
            }
            
            // Lock icon
            if (lockIcon != null)
            {
                lockIcon.gameObject.SetActive(!achievementData.isUnlocked);
            }
            
            // S'assurer que la carte elle-même est visible
            gameObject.SetActive(true);
        }
        
        #endregion

        #region Hover Events
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            
            hoverCoroutine = StartCoroutine(AnimateScale(config.hoverScale));
            
            // Highlight background
            if (cardBackground != null)
            {
                cardBackground.color = Color.Lerp(config.cardBackgroundColor, config.violetPastel, 0.1f);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            
            hoverCoroutine = StartCoroutine(AnimateScale(1f));
            
            // Reset background
            if (cardBackground != null)
            {
                cardBackground.color = config.cardBackgroundColor;
            }
        }
        
        #endregion

        #region Animation
        
        private IEnumerator AnimateScale(float targetScale)
        {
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
        
        public void Refresh()
        {
            UpdateDisplay();
        }
        
        #endregion
    }
}
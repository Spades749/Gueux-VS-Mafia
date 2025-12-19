using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Achievements.Components
{
    /// <summary>
    /// Notification de succes style Steam en HAUT a droite
    /// Slide depuis la droite, reste 5 secondes, repart vers la droite
    /// </summary>
    public class AchievementNotification : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("UI References")]
        [SerializeField] private RectTransform notificationPanel;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text achievementNameText;
        [SerializeField] private CanvasGroup canvasGroup;
        
        [Header("Animation Settings")]
        [SerializeField] private float displayDuration = 5f;
        [SerializeField] private float slideSpeed = 1200f;
        [SerializeField] private float fadeDuration = 0.3f;
        
        [Header("Audio")]
        [SerializeField] private AudioClip notificationSound;
        
        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;
        
        #endregion

        #region Private Fields
        
        private Vector2 hiddenPosition;
        private Vector2 visiblePosition;
        private Coroutine currentNotificationCoroutine;
        private bool isInitialized = false;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeComponent();
        }

        private void OnEnable()
        {
            // S'abonner a l'event de l'AchievementManager
            Core.AchievementManager.OnAchievementUnlocked += ShowNotification;
            
            if (showDebugLogs)
            {
                Debug.Log("[AchievementNotification] Subscribed to AchievementManager.OnAchievementUnlocked");
            }
        }

        private void OnDisable()
        {
            // Se desabonner
            Core.AchievementManager.OnAchievementUnlocked -= ShowNotification;
        }
        
        #endregion

        #region Initialization
        
        private void InitializeComponent()
        {
            // Auto-assign si necessaire
            if (notificationPanel == null)
            {
                notificationPanel = GetComponent<RectTransform>();
            }
            
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }
            
            // Calculer les positions
            CalculatePositions();
            
            // Cacher au depart
            canvasGroup.alpha = 0f;
            notificationPanel.anchoredPosition = hiddenPosition;
            
            isInitialized = true;
            
            if (showDebugLogs)
            {
                Debug.Log("[AchievementNotification] Initialized - Ready");
            }
        }

        private void CalculatePositions()
        {
            if (notificationPanel == null) return;
            
            // HAUT DROITE
            notificationPanel.anchorMin = new Vector2(1f, 1f); // Coin haut droite
            notificationPanel.anchorMax = new Vector2(1f, 1f);
            notificationPanel.pivot = new Vector2(1f, 1f);
            
            // Position visible : en haut a droite avec marge
            visiblePosition = new Vector2(-20f, -20f); // -20px du bord
            
            // Position cachee : hors ecran a droite
            float panelWidth = notificationPanel.rect.width;
            hiddenPosition = new Vector2(panelWidth + 50f, -20f);
            
            if (showDebugLogs)
            {
                Debug.Log($"[AchievementNotification] Positions calculated:");
                Debug.Log($"  Visible: {visiblePosition}");
                Debug.Log($"  Hidden: {hiddenPosition}");
            }
        }
        
        #endregion

        #region Show/Hide
        
        /// <summary>
        /// Affiche une notification
        /// </summary>
        public void ShowNotification(string achievementId, string achievementTitle, Sprite icon)
        {
            if (!isInitialized)
            {
                Debug.LogError("[AchievementNotification] Not initialized!");
                return;
            }
            
            if (showDebugLogs)
            {
                Debug.Log($"[AchievementNotification] ShowNotification: {achievementTitle}");
            }
            
            // Arreter l'ancienne notification
            if (currentNotificationCoroutine != null)
            {
                StopCoroutine(currentNotificationCoroutine);
            }
            
            // Demarrer la nouvelle
            currentNotificationCoroutine = StartCoroutine(ShowNotificationCoroutine(achievementId, achievementTitle, icon));
        }

        private IEnumerator ShowNotificationCoroutine(string achievementId, string achievementTitle, Sprite icon)
        {
            // Setup du contenu
            SetupContent(achievementTitle, icon);
            
            // Jouer le son
            PlaySound();
            
            // Position initiale (cachee)
            notificationPanel.anchoredPosition = hiddenPosition;
            canvasGroup.alpha = 1f;
            
            // SLIDE IN depuis la droite
            yield return StartCoroutine(SlideToPosition(visiblePosition));
            
            if (showDebugLogs)
            {
                Debug.Log("[AchievementNotification] Notification visible - waiting...");
            }
            
            // Attendre
            yield return new WaitForSeconds(displayDuration);
            
            // SLIDE OUT vers la droite
            yield return StartCoroutine(SlideAndFadeOut());
            
            // Reset
            canvasGroup.alpha = 0f;
            
            currentNotificationCoroutine = null;
        }

        private void SetupContent(string achievementTitle, Sprite icon)
        {
            // Titre
            if (titleText != null)
            {
                titleText.text = "Succès débloqué !";
            }
            
            // Nom du succes
            if (achievementNameText != null)
            {
                achievementNameText.text = achievementTitle;
            }
            
            // Icone
            if (iconImage != null)
            {
                if (icon != null)
                {
                    iconImage.sprite = icon;
                    iconImage.color = Color.white;
                }
                else
                {
                    // Couleur violette par defaut
                    iconImage.sprite = null;
                    iconImage.color = new Color(0.72f, 0.58f, 0.96f, 1f);
                }
            }
        }
        
        #endregion

        #region Animations
        
        private IEnumerator SlideToPosition(Vector2 targetPosition)
        {
            Vector2 startPosition = notificationPanel.anchoredPosition;
            float distance = Vector2.Distance(startPosition, targetPosition);
            float duration = distance / slideSpeed;
            
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Ease out cubic
                t = 1f - Mathf.Pow(1f - t, 3f);
                
                notificationPanel.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
                
                yield return null;
            }
            
            notificationPanel.anchoredPosition = targetPosition;
        }

        private IEnumerator SlideAndFadeOut()
        {
            Vector2 startPosition = notificationPanel.anchoredPosition;
            float startAlpha = canvasGroup.alpha;
            
            float elapsed = 0f;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeDuration;
                
                // Fade out
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
                
                // Slide vers la droite
                notificationPanel.anchoredPosition = Vector2.Lerp(startPosition, hiddenPosition, t);
                
                yield return null;
            }
            
            canvasGroup.alpha = 0f;
            notificationPanel.anchoredPosition = hiddenPosition;
        }
        
        #endregion

        #region Audio
        
        private void PlaySound()
        {
            if (notificationSound != null && Audio.AudioManager.Instance != null)
            {
                Audio.AudioManager.Instance.PlayButtonClick();
            }
        }
        
        #endregion

        #region Public API
        
        /// <summary>
        /// Test manuel de la notification
        /// </summary>
        [ContextMenu("Test Notification")]
        public void TestNotification()
        {
            ShowNotification("test", "Test Notification !", null);
        }
        
        #endregion
    }
}
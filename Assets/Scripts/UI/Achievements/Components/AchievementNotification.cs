using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UI.Achievements
{
    /// <summary>
    /// Notification de succes style Steam en bas a droite
    /// </summary>
    public class AchievementNotification : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("UI References")]
        [SerializeField] private RectTransform notificationPanel;
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text achievementNameText;
        [SerializeField] private CanvasGroup canvasGroup;
        
        [Header("Animation Settings")]
        [SerializeField] private float displayDuration = 5f;
        [SerializeField] private float slideSpeed = 1000f;
        [SerializeField] private float fadeDuration = 0.3f;
        
        [Header("Audio")]
        [SerializeField] private AudioClip notificationSound;
        
        #endregion

        #region Private Fields
        
        private Vector2 hiddenPosition;
        private Vector2 visiblePosition;
        private Coroutine currentNotificationCoroutine;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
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
            HideImmediate();
        }

        private void OnEnable()
        {
            Core.AchievementManager.OnAchievementUnlocked += ShowNotification;
        }

        private void OnDisable()
        {
            Core.AchievementManager.OnAchievementUnlocked -= ShowNotification;
        }
        
        #endregion

        #region Position Calculation
        
        private void CalculatePositions()
        {
            if (notificationPanel == null) return;
            
            // Position visible : en bas a droite
            visiblePosition = new Vector2(-20f, 20f); // 20px de marge
            
            // Position cachee : hors ecran a droite
            float panelWidth = notificationPanel.rect.width;
            hiddenPosition = new Vector2(panelWidth + 50f, 20f);
        }
        
        #endregion

        #region Show/Hide
        
        /// <summary>
        /// Affiche une notification
        /// </summary>
        public void ShowNotification(string achievementId, string achievementTitle, Sprite icon)
        {
            // Arreter l'ancienne notification si elle existe
            if (currentNotificationCoroutine != null)
            {
                StopCoroutine(currentNotificationCoroutine);
            }
            
            // Demarrer la nouvelle notification
            currentNotificationCoroutine = StartCoroutine(ShowNotificationCoroutine(achievementId, achievementTitle, icon));
        }

        private IEnumerator ShowNotificationCoroutine(string achievementId, string achievementTitle, Sprite icon)
        {
            // Setup du contenu
            SetupNotificationContent(achievementTitle, icon);
            
            // Jouer le son
            PlayNotificationSound();
            
            // Position initiale (cachee)
            notificationPanel.anchoredPosition = hiddenPosition;
            canvasGroup.alpha = 1f;
            gameObject.SetActive(true);
            
            // Slide depuis la droite
            yield return StartCoroutine(SlideToPosition(visiblePosition));
            
            // Attendre
            yield return new WaitForSeconds(displayDuration);
            
            // Fade out + slide vers la droite
            yield return StartCoroutine(FadeAndSlideOut());
            
            // Cacher
            gameObject.SetActive(false);
            
            currentNotificationCoroutine = null;
        }

        private void SetupNotificationContent(string achievementTitle, Sprite icon)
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
                    // Icone par defaut (cercle violet)
                    iconImage.sprite = null;
                    iconImage.color = new Color(0.72f, 0.58f, 0.96f, 1f);
                }
            }
        }

        private void HideImmediate()
        {
            if (notificationPanel != null)
            {
                notificationPanel.anchoredPosition = hiddenPosition;
            }
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
            
            gameObject.SetActive(false);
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
                
                // Ease out
                t = 1f - Mathf.Pow(1f - t, 3f);
                
                notificationPanel.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
                
                yield return null;
            }
            
            notificationPanel.anchoredPosition = targetPosition;
        }

        private IEnumerator FadeAndSlideOut()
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
        
        private void PlayNotificationSound()
        {
            if (notificationSound != null && Audio.AudioManager.Instance != null)
            {
                // Jouer le son via AudioManager
                Audio.AudioManager.Instance.PlayButtonClick(); // Utiliser le son de click pour l'instant
            }
        }
        
        #endregion

        #region Public API
        
        /// <summary>
        /// Force la fermeture de la notification
        /// </summary>
        public void ForceClose()
        {
            if (currentNotificationCoroutine != null)
            {
                StopCoroutine(currentNotificationCoroutine);
                currentNotificationCoroutine = null;
            }
            
            HideImmediate();
        }
        
        #endregion
    }
}

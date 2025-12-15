using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.MainMenu.Components
{
    /// <summary>
    /// BottomButton
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class BottomButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Serialized Fields
        
        [Header("References")]
        [SerializeField] private Image borderImage;
        
        [Header("Configuration")]
        [SerializeField] private MainMenuConfig config;
        
        #endregion

        #region Private Fields
        
        private Button button;
        private Coroutine fadeCoroutine;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            button = GetComponent<Button>();
            
            if (borderImage != null)
            {
                borderImage.color = new Color(1f, 1f, 1f, 0.3f);
            }
        }
        
        #endregion

        #region Pointer Events
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!button.interactable) return;
            
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            
            fadeCoroutine = StartCoroutine(AnimateBorder(true));
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            
            fadeCoroutine = StartCoroutine(AnimateBorder(false));
        }
        
        #endregion

        #region Animation
        
        private IEnumerator AnimateBorder(bool hover)
        {
            if (borderImage == null) yield break;
            
            float elapsed = 0f;
            float duration = 0.15f;
            
            Color startColor = borderImage.color;
            Color endColor = hover 
                ? new Color(config.BorderHoverColor.r, config.BorderHoverColor.g, config.BorderHoverColor.b, 1f) // Violet alpha 1.0
                : new Color(1f, 1f, 1f, 0.3f);
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                borderImage.color = Color.Lerp(startColor, endColor, t);
                
                yield return null;
            }
            
            borderImage.color = endColor;
        }
        
        #endregion
    }
}
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace UI.CardCollection.Components
{
    /// <summary>
    /// Component pour une carte dans la collection - utilise le prefab Carte 1
    /// </summary>
    public class CollectionCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        #region Events
        
        public static event Action<CardData> OnCardClicked;
        
        #endregion

        #region Serialized Fields
        
        [Header("Card Controller")]
        [SerializeField] private CardController cardController;
        
        [Header("Lock Overlay")]
        [SerializeField] private GameObject lockOverlay;
        
        [Header("Glow")]
        [SerializeField] private Outline glowOutline;
        
        [Header("Configuration")]
        [SerializeField] private CardCollectionConfig config;
        
        #endregion

        #region Private Fields
        
        private CardData cardData;
        private Coroutine hoverCoroutine;
        private Vector3 originalScale;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            originalScale = transform.localScale;
            
            // Si pas de CardController, essayer de le trouver
            if (cardController == null)
            {
                cardController = GetComponentInChildren<CardController>();
            }
        }
        
        #endregion

        #region Initialization
        
        /// <summary>
        /// Initialise la carte avec les donnees
        /// </summary>
        public void Initialize(CardData data, CardCollectionConfig config)
        {
            this.cardData = data;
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
            if (cardData == null || config == null) return;
            
            // Utiliser CardController pour afficher la carte (comme dans ton jeu)
            if (cardController != null && cardData.IsUnlocked)
            {
                cardController.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
            }
            
            // Lock overlay
            if (lockOverlay != null)
            {
                lockOverlay.SetActive(!cardData.IsUnlocked);
            }
            
            // Glow (desactive par defaut)
            if (glowOutline != null)
            {
                glowOutline.enabled = false;
            }
        }
        
        #endregion

        #region Hover Events
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (config == null) return;
            
            // Scale
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            hoverCoroutine = StartCoroutine(AnimateScale(config.HoverScale));
            
            // Glow violet
            if (glowOutline != null)
            {
                glowOutline.enabled = true;
                glowOutline.effectColor = config.GlowColor;
                glowOutline.effectDistance = config.GlowDistance;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (config == null) return;
            
            // Scale retour
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            hoverCoroutine = StartCoroutine(AnimateScale(1f));
            
            // Glow off
            if (glowOutline != null)
            {
                glowOutline.enabled = false;
            }
        }
        
        #endregion

        #region Click Event
        
        public void OnPointerClick(PointerEventData eventData)
        {
            if (cardData == null) return;
            
            // Seules les cartes debloquees sont cliquables
            if (cardData.IsUnlocked)
            {
                OnCardClicked?.Invoke(cardData);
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
            
            while (elapsed < config.HoverDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / config.HoverDuration;
                
                transform.localScale = Vector3.Lerp(startScale, endScale, t);
                
                yield return null;
            }
            
            transform.localScale = endScale;
        }
        
        #endregion

        #region Public Methods
        
        /// <summary>
        /// Rafraichit l'affichage
        /// </summary>
        public void Refresh()
        {
            UpdateDisplay();
        }
        
        #endregion
    }
}
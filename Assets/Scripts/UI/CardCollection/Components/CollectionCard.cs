using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace UI.CardCollection.Components
{
    /// <summary>
    /// Component pour une carte dans la collection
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
            
            // FORCE la desactivation de CardDrag et CardHover au runtime
            ForceDisableDragAndHover();
        }
        
        #endregion

        #region Initialization
        
        /// <summary>
        /// Initialise la carte avec les donnees
        /// </summary>
        public void Initialize(CardData data, CardCollectionConfig config)
        {
            // VALIDATION : Ignorer les CardData null ou invalides
            if (data == null)
            {
                Debug.LogWarning("[CollectionCard] CardData NULL - Carte ignoree");
                Destroy(gameObject);
                return;
            }
            
            if (string.IsNullOrEmpty(data.CardName))
            {
                Debug.LogWarning("[CollectionCard] CardData avec nom vide - Carte ignoree");
                Destroy(gameObject);
                return;
            }
            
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
            
            if (cardData.IsUnlocked)
            {
                // Carte debloquee : afficher normalement
                if (cardController != null)
                {
                    cardController.gameObject.SetActive(true);
                    cardController.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
                    
                    // CORRECTION : Scaler le CardController pour remplir EXACTEMENT 284x400
                    ScaleCardToFillParent();
                }
                
                if (lockOverlay != null)
                {
                    lockOverlay.SetActive(false);
                }
            }
            else
            {
                // Carte verrouillée : masquer le CardController, afficher l'overlay
                if (cardController != null)
                {
                    cardController.gameObject.SetActive(false);
                }
                
                if (lockOverlay != null)
                {
                    lockOverlay.SetActive(true);
                }
            }
            
            // Glow (desactive par defaut)
            if (glowOutline != null)
            {
                glowOutline.enabled = false;
            }
        }
        
        /// <summary>
        /// Scale le CardController pour remplir EXACTEMENT la taille du parent
        /// </summary>
        private void ScaleCardToFillParent()
        {
            if (cardController == null || config == null) return;
            
            RectTransform cardRect = cardController.GetComponent<RectTransform>();
            if (cardRect == null) return;
            
            // SOLUTION : Forcer la taille du RectTransform directement
            cardRect.anchorMin = Vector2.zero;
            cardRect.anchorMax = Vector2.one;
            cardRect.sizeDelta = Vector2.zero;
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.localScale = Vector3.one;
            
            Debug.Log($"[CollectionCard] CardController force a remplir le parent (284x400)");
        }
        
        /// <summary>
        /// Force la desactivation de CardDrag et CardHover
        /// </summary>
        private void ForceDisableDragAndHover()
        {
            if (cardController == null) return;
            
            // Desactiver CardDrag
            var cardDrag = cardController.GetComponent<CardDrag>();
            if (cardDrag != null)
            {
                cardDrag.enabled = false;
                Debug.Log("[CollectionCard] CardDrag force desactive");
            }
            
            // Desactiver CardHover
            var cardHover = cardController.GetComponent<Cartes.CardHover>();
            if (cardHover != null)
            {
                cardHover.enabled = false;
                Debug.Log("[CollectionCard] CardHover force desactive");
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
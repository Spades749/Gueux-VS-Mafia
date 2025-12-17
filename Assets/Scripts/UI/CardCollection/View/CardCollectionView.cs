using System.Collections.Generic;
using UI.CardCollection.Components;
using UI.CardCollection.Controller;
using UI.CardCollection.Model;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;
using UnityEngine.InputSystem;
using TMPro;

namespace UI.CardCollection.View
{
    /// <summary>
    /// Vue pour le menu Collection de Cartes
    /// </summary>
    public class CardCollectionView : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Controller")]
        [SerializeField] private CardCollectionController controller;
        
        [Header("Sprite Atlas")]
        [SerializeField] private SpriteAtlas atlasSprites;
        
        [Header("UI References")]
        [SerializeField] private Transform cardsContainer;
        [SerializeField] private CollectionCard cardPrefab;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private Image progressFillImage;
        [SerializeField] private Button closeButton;
        [SerializeField] private Scrollbar verticalScrollbar;
        
        [Header("Filter Buttons")]
        [SerializeField] private Button filterAllButton;
        [SerializeField] private Button filterUnlockedButton;
        [SerializeField] private Button filterLockedButton;
        
        [Header("Sort Buttons")]
        [SerializeField] private Button sortNameButton;
        [SerializeField] private Button sortDamageButton;
        [SerializeField] private Button sortUnlockButton;
        
        [Header("Card Detail Panel")]
        [SerializeField] private GameObject cardDetailPanel;
        [SerializeField] private GameObject cardPrefabInstance;
        [SerializeField] private TMP_Text detailDescription;
        [SerializeField] private Button closeDetailButton;
        
        [Header("Input")]
        [SerializeField] private InputActionReference escapeAction;
        
        #endregion

        #region Private Fields
        
        private List<CollectionCard> instantiatedCards = new List<CollectionCard>();
        
        #endregion

        #region Unity Lifecycle
        
        private void Start()
        {
            Debug.Log("[CardCollectionView] Start - Initialisation");
            SetupListeners();
            RefreshCollection();
            UpdateProgressBar();
        }

        private void OnEnable()
        {
            if (escapeAction != null && escapeAction.action != null)
            {
                escapeAction.action.Enable();
                escapeAction.action.performed += OnEscapePerformed;
            }
            
            if (controller != null && controller.Model != null)
            {
                controller.Model.OnCollectionChanged += OnCollectionChanged;
                controller.Model.OnProgressChanged += OnProgressChanged;
                Debug.Log("[CardCollectionView] Events connectes");
            }
            else
            {
                Debug.LogError("[CardCollectionView] Controller ou Model NULL dans OnEnable");
            }
            
            CollectionCard.OnCardClicked += OnCardClicked;
        }

        private void OnDisable()
        {
            if (escapeAction != null && escapeAction.action != null)
            {
                escapeAction.action.performed -= OnEscapePerformed;
                escapeAction.action.Disable();
            }
            
            if (controller != null && controller.Model != null)
            {
                controller.Model.OnCollectionChanged -= OnCollectionChanged;
                controller.Model.OnProgressChanged -= OnProgressChanged;
            }
            
            CollectionCard.OnCardClicked -= OnCardClicked;
        }

        private void OnDestroy()
        {
            RemoveListeners();
        }
        
        #endregion

        #region Listeners Setup
        
        /// <summary>
        /// Configure les listeners UI
        /// </summary>
        private void SetupListeners()
        {
            Debug.Log("[CardCollectionView] Setup listeners");
            
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnCloseClicked);
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] closeButton NULL");
            }
            
            if (filterAllButton != null)
            {
                filterAllButton.onClick.AddListener(() => OnFilterClicked(CardCollectionModel.FilterType.All));
                Debug.Log("[CardCollectionView] filterAllButton connecte");
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] filterAllButton NULL");
            }
            
            if (filterUnlockedButton != null)
            {
                filterUnlockedButton.onClick.AddListener(() => OnFilterClicked(CardCollectionModel.FilterType.Unlocked));
                Debug.Log("[CardCollectionView] filterUnlockedButton connecte");
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] filterUnlockedButton NULL");
            }
            
            if (filterLockedButton != null)
            {
                filterLockedButton.onClick.AddListener(() => OnFilterClicked(CardCollectionModel.FilterType.Locked));
                Debug.Log("[CardCollectionView] filterLockedButton connecte");
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] filterLockedButton NULL");
            }
            
            if (sortNameButton != null)
            {
                sortNameButton.onClick.AddListener(() => OnSortClicked(CardCollectionModel.SortType.Name));
            }
            
            if (sortDamageButton != null)
            {
                sortDamageButton.onClick.AddListener(() => OnSortClicked(CardCollectionModel.SortType.Damage));
            }
            
            if (sortUnlockButton != null)
            {
                sortUnlockButton.onClick.AddListener(() => OnSortClicked(CardCollectionModel.SortType.Unlock));
            }
            
            if (closeDetailButton != null)
            {
                closeDetailButton.onClick.AddListener(CloseCardDetail);
            }
        }

        /// <summary>
        /// Retire les listeners
        /// </summary>
        private void RemoveListeners()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(OnCloseClicked);
            }
            
            if (filterAllButton != null)
            {
                filterAllButton.onClick.RemoveAllListeners();
            }
            
            if (filterUnlockedButton != null)
            {
                filterUnlockedButton.onClick.RemoveAllListeners();
            }
            
            if (filterLockedButton != null)
            {
                filterLockedButton.onClick.RemoveAllListeners();
            }
            
            if (sortNameButton != null)
            {
                sortNameButton.onClick.RemoveAllListeners();
            }
            
            if (sortDamageButton != null)
            {
                sortDamageButton.onClick.RemoveAllListeners();
            }
            
            if (sortUnlockButton != null)
            {
                sortUnlockButton.onClick.RemoveAllListeners();
            }
            
            if (closeDetailButton != null)
            {
                closeDetailButton.onClick.RemoveListener(CloseCardDetail);
            }
        }
        
        #endregion

        #region Collection Display
        
        /// <summary>
        /// Rafraichit l'affichage de la collection
        /// </summary>
        private void RefreshCollection()
        {
            Debug.Log("[CardCollectionView] RefreshCollection START");
            
            if (controller == null || controller.Model == null)
            {
                Debug.LogError("[CardCollectionView] Controller ou Model NULL");
                return;
            }
            
            // Detruire les cartes existantes
            ClearCards();
            
            // Recuperer les cartes filtrees et triees
            List<CardData> cards = controller.Model.GetFilteredCards();
            Debug.Log($"[CardCollectionView] Cartes filtrees: {cards.Count}");
            
            // Instancier les cartes
            foreach (CardData cardData in cards)
            {
                if (cardPrefab != null && cardsContainer != null)
                {
                    CollectionCard card = Instantiate(cardPrefab, cardsContainer);
                    card.Initialize(cardData, controller.Config, atlasSprites);
                    instantiatedCards.Add(card);
                }
            }
            
            Debug.Log($"[CardCollectionView] {instantiatedCards.Count} cartes instanciees");
        }

        /// <summary>
        /// Detruit toutes les cartes instantiees
        /// </summary>
        private void ClearCards()
        {
            foreach (CollectionCard card in instantiatedCards)
            {
                if (card != null)
                {
                    Destroy(card.gameObject);
                }
            }
            
            instantiatedCards.Clear();
        }
        
        #endregion

        #region Progress Bar
        
        /// <summary>
        /// Met a jour la barre de progression
        /// </summary>
        private void UpdateProgressBar()
        {
            if (controller == null || controller.Model == null) return;
            
            int unlocked = controller.Model.GetUnlockedCount();
            int total = controller.Model.GetTotalCount();
            float percentage = controller.Model.GetProgressPercentage();
            
            if (progressText != null)
            {
                progressText.text = $"{unlocked} / {total} cartes";
            }
            
            if (progressFillImage != null)
            {
                progressFillImage.fillAmount = percentage;
            }
            
            Debug.Log($"[CardCollectionView] Progress: {unlocked}/{total} ({percentage * 100}%)");
        }
        
        #endregion

        #region Card Detail Panel
        
        /// <summary>
        /// Affiche les details d'une carte
        /// </summary>
        private void ShowCardDetail(CardData cardData)
        {
            if (cardDetailPanel == null)
            {
                Debug.LogWarning("[CardCollectionView] cardDetailPanel NULL");
                return;
            }
            
            Debug.Log($"[CardCollectionView] ShowCardDetail: {cardData.CardName}");
            
            cardDetailPanel.SetActive(true);
            
            // Mettre a jour la carte prefab instanciee (ton prefab "Carte 1")
            if (cardPrefabInstance != null)
            {
                CardController cardController = cardPrefabInstance.GetComponent<CardController>();
                if (cardController != null)
                {
                    cardController.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
                }
                else
                {
                    Debug.LogWarning("[CardCollectionView] CardController non trouve sur cardPrefabInstance");
                }
            }
            
            // Afficher la description
            if (detailDescription != null)
            {
                detailDescription.text = cardData.Description;
            }
        }

        /// <summary>
        /// Ferme le panneau de details
        /// </summary>
        private void CloseCardDetail()
        {
            if (cardDetailPanel != null)
            {
                cardDetailPanel.SetActive(false);
            }
        }
        
        #endregion

        #region Event Callbacks
        
        /// <summary>
        /// Callback quand la collection change
        /// </summary>
        private void OnCollectionChanged()
        {
            Debug.Log("[CardCollectionView] OnCollectionChanged - Refresh collection");
            RefreshCollection();
            UpdateProgressBar();
        }

        /// <summary>
        /// Callback quand la progression change
        /// </summary>
        private void OnProgressChanged(int unlocked, int total)
        {
            UpdateProgressBar();
        }

        /// <summary>
        /// Callback quand une carte est cliquee
        /// </summary>
        private void OnCardClicked(CardData cardData)
        {
            Debug.Log($"[CardCollectionView] OnCardClicked: {cardData.CardName}");
            ShowCardDetail(cardData);
        }

        /// <summary>
        /// Callback du bouton Retour
        /// </summary>
        private void OnCloseClicked()
        {
            CloseMenu();
        }

        /// <summary>
        /// Callback des boutons de filtre
        /// </summary>
        private void OnFilterClicked(CardCollectionModel.FilterType filter)
        {
            Debug.Log($"[CardCollectionView] OnFilterClicked: {filter}");
            
            if (controller != null && controller.Model != null)
            {
                controller.Model.SetFilter(filter);
                Debug.Log($"[CardCollectionView] Filtre applique: {filter}");
            }
            else
            {
                Debug.LogError("[CardCollectionView] Controller ou Model NULL lors du filtre");
            }
        }

        /// <summary>
        /// Callback des boutons de tri
        /// </summary>
        private void OnSortClicked(CardCollectionModel.SortType sort)
        {
            Debug.Log($"[CardCollectionView] OnSortClicked: {sort}");
            
            if (controller != null && controller.Model != null)
            {
                controller.Model.SetSort(sort);
                Debug.Log($"[CardCollectionView] Tri applique: {sort}");
            }
            else
            {
                Debug.LogError("[CardCollectionView] Controller ou Model NULL lors du tri");
            }
        }

        /// <summary>
        /// Callback de la touche Echap
        /// </summary>
        private void OnEscapePerformed(InputAction.CallbackContext context)
        {
            // Si detail ouvert, fermer le detail
            if (cardDetailPanel != null && cardDetailPanel.activeSelf)
            {
                CloseCardDetail();
            }
            else
            {
                CloseMenu();
            }
        }
        
        #endregion

        #region Close Menu
        
        /// <summary>
        /// Ferme le menu
        /// </summary>
        private void CloseMenu()
        {
            if (Core.SceneLoader.Instance != null)
            {
                Core.SceneLoader.Instance.UnloadScene("CardCollectionMenu");
            }
        }
        
        #endregion
    }
}
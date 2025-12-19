using System.Collections.Generic;
using Cartes;
using Cartes.Controller;
using Cartes.Vue;
using UI.CardCollection.Components;
using UI.CardCollection.Controller;
using UI.CardCollection.Model;
using UnityEngine;
using UnityEngine.UI;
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
        [SerializeField] private CardController cardDetailController;
        [SerializeField] private TMP_Text detailDescription;
        [SerializeField] private Button closeDetailButton;
        
        [Header("Input")]
        [SerializeField] private InputActionReference escapeAction;
        
        #endregion

        #region Private Fields
        
        private List<CollectionCard> instantiatedCards = new List<CollectionCard>();
        private float originalFontSizeCardName;
        private float originalFontSizeAtkName;
        private float originalFontSizeDamage;
        private bool fontsInitialized = false;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            // CORRECTION : Initialiser le Model dans Awake au lieu de Start
            if (controller != null)
            {
                // Le controller initialise le Model dans son Awake
                Debug.Log("[CardCollectionView] Awake - Controller pret");
            }
            
            // Configurer la description avec la bonne taille
            if (detailDescription != null)
            {
                detailDescription.fontSize = 28f;
                detailDescription.alignment = TextAlignmentOptions.MidlineLeft;
            }
        }
        
        private void Start()
        {
            Debug.Log("[CardCollectionView] Start - Initialisation");
            SetupListeners();
            RefreshCollection();
            UpdateProgressBar();
            
            if (Core.AchievementManager.Instance != null)
            {
                Core.AchievementManager.Instance.CheckRapacePrimeAchievement();
            }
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
                Debug.Log("[CardCollectionView] Events connectes au Model");
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] Controller ou Model NULL dans OnEnable - Normal si appele avant Awake");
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
            
            // FILTRES
            if (filterAllButton != null)
            {
                filterAllButton.onClick.AddListener(() => {
                    Debug.Log("[CardCollectionView] BOUTON FILTRE ALL CLIQUE");
                    OnFilterClicked(CardCollectionModel.FilterType.All);
                });
            }
            else
            {
                Debug.LogError("[CardCollectionView] filterAllButton NULL !");
            }
            
            if (filterUnlockedButton != null)
            {
                filterUnlockedButton.onClick.AddListener(() => {
                    Debug.Log("[CardCollectionView] BOUTON FILTRE UNLOCKED CLIQUE");
                    OnFilterClicked(CardCollectionModel.FilterType.Unlocked);
                });
            }
            else
            {
                Debug.LogError("[CardCollectionView] filterUnlockedButton NULL !");
            }
            
            if (filterLockedButton != null)
            {
                filterLockedButton.onClick.AddListener(() => {
                    Debug.Log("[CardCollectionView] BOUTON FILTRE LOCKED CLIQUE");
                    OnFilterClicked(CardCollectionModel.FilterType.Locked);
                });
            }
            else
            {
                Debug.LogError("[CardCollectionView] filterLockedButton NULL !");
            }
            
            // TRI
            if (sortNameButton != null)
            {
                sortNameButton.onClick.AddListener(() => {
                    Debug.Log("[CardCollectionView] BOUTON TRI NAME CLIQUE");
                    OnSortClicked(CardCollectionModel.SortType.Name);
                });
            }
            
            if (sortDamageButton != null)
            {
                sortDamageButton.onClick.AddListener(() => {
                    Debug.Log("[CardCollectionView] BOUTON TRI DAMAGE CLIQUE");
                    OnSortClicked(CardCollectionModel.SortType.Damage);
                });
            }
            
            if (sortUnlockButton != null)
            {
                sortUnlockButton.onClick.AddListener(() => {
                    Debug.Log("[CardCollectionView] BOUTON TRI UNLOCK CLIQUE");
                    OnSortClicked(CardCollectionModel.SortType.Unlock);
                });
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
                closeButton.onClick.RemoveAllListeners();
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
                closeDetailButton.onClick.RemoveAllListeners();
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
            
            if (controller == null)
            {
                Debug.LogError("[CardCollectionView] Controller NULL !");
                return;
            }
            
            if (controller.Model == null)
            {
                Debug.LogError("[CardCollectionView] Model NULL !");
                return;
            }
            
            // Detruire les cartes existantes
            ClearCards();
            
            // Recuperer les cartes filtrees et triees
            List<CardData> cards = controller.Model.GetFilteredCards();
            Debug.Log($"[CardCollectionView] Cartes filtrees: {cards.Count}");
            
            if (cardPrefab == null)
            {
                Debug.LogError("[CardCollectionView] cardPrefab NULL !");
                return;
            }
            
            if (cardsContainer == null)
            {
                Debug.LogError("[CardCollectionView] cardsContainer NULL !");
                return;
            }
            
            // Instancier les cartes (SEULEMENT les valides)
            foreach (CardData cardData in cards)
            {
                // VALIDATION : Ignorer les cartes null ou invalides
                if (cardData == null || string.IsNullOrEmpty(cardData.CardName))
                {
                    Debug.LogWarning("[CardCollectionView] CardData invalide ignore");
                    continue;
                }
                
                CollectionCard card = Instantiate(cardPrefab, cardsContainer);
                card.Initialize(cardData, controller.Config);
                instantiatedCards.Add(card);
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
            
            Debug.Log($"[CardCollectionView] Progress: {unlocked}/{total} ({percentage * 100:F0}%)");
        }
        
        #endregion

        #region Card Detail Panel
        
        /// <summary>
        /// Sauvegarde les tailles de police originales
        /// </summary>
        private void InitializeFontSizes()
        {
            if (fontsInitialized || cardDetailController == null) return;
            
            CardView cardView = cardDetailController.GetComponent<CardView>();
            if (cardView != null)
            {
                // Recuperer les TMP_Text via reflection ou serialized fields
                // Pour l'instant on utilise des valeurs par defaut
                originalFontSizeCardName = 24f;
                originalFontSizeAtkName = 18f;
                originalFontSizeDamage = 20f;
                
                fontsInitialized = true;
            }
        }
        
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
            
            // Initialiser les tailles originales si pas encore fait
            InitializeFontSizes();
            
            // Mettre a jour le CardController avec les donnees de la carte
            if (cardDetailController != null)
            {
                cardDetailController.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
                Debug.Log($"[CardCollectionView] CardController.Init appele");
                
                // Agrandir les textes proportionnellement
                if (controller != null && controller.Config != null)
                {
                    float scaleFactor = controller.Config.GetDetailScaleFactor();
                    ScaleCardTexts(scaleFactor);
                }
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] cardDetailController NULL");
            }
            
            // Afficher la description
            if (detailDescription != null)
            {
                detailDescription.text = cardData.Description;
            }
            else
            {
                Debug.LogWarning("[CardCollectionView] detailDescription NULL");
            }
        }

        /// <summary>
        /// Agrandi les textes de la carte proportionnellement
        /// </summary>
        private void ScaleCardTexts(float scaleFactor)
        {
            if (cardDetailController == null) return;
            
            CardView cardView = cardDetailController.GetComponent<CardView>();
            if (cardView == null) return;
            
            // Trouver tous les TMP_Text dans la carte
            TMP_Text[] texts = cardDetailController.GetComponentsInChildren<TMP_Text>();
            
            foreach (TMP_Text text in texts)
            {
                if (text.name.Contains("Name") || text.name.Contains("Nom"))
                {
                    text.fontSize = originalFontSizeCardName * scaleFactor;
                }
                else if (text.name.Contains("Atk"))
                {
                    text.fontSize = originalFontSizeAtkName * scaleFactor;
                }
                else if (text.name.Contains("Dmg") || text.name.Contains("Damage"))
                {
                    text.fontSize = originalFontSizeDamage * scaleFactor;
                }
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
            
            if (controller == null)
            {
                Debug.LogError("[CardCollectionView] Controller NULL lors du filtre !");
                return;
            }
            
            if (controller.Model == null)
            {
                Debug.LogError("[CardCollectionView] Model NULL lors du filtre !");
                return;
            }
            
            Debug.Log($"[CardCollectionView] Appel SetFilter({filter})");
            controller.Model.SetFilter(filter);
            
            // FORCE le refresh immediatement
            Debug.Log("[CardCollectionView] FORCE RefreshCollection");
            RefreshCollection();
            UpdateProgressBar();
        }

        /// <summary>
        /// Callback des boutons de tri
        /// </summary>
        private void OnSortClicked(CardCollectionModel.SortType sort)
        {
            Debug.Log($"[CardCollectionView] OnSortClicked: {sort}");
            
            if (controller == null)
            {
                Debug.LogError("[CardCollectionView] Controller NULL lors du tri !");
                return;
            }
            
            if (controller.Model == null)
            {
                Debug.LogError("[CardCollectionView] Model NULL lors du tri !");
                return;
            }
            
            Debug.Log($"[CardCollectionView] Appel SetSort({sort})");
            controller.Model.SetSort(sort);
            
            // FORCE le refresh immediatement
            Debug.Log("[CardCollectionView] FORCE RefreshCollection");
            RefreshCollection();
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
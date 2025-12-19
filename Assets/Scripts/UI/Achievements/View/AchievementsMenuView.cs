using Audio;
using UI.Achievements.Components;
using UI.Achievements.Controller;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

namespace UI.Achievements.View
{
    /// <summary>
    /// Vue du menu Succes avec ScrollView horizontal
    /// MODIFIE : Ajout du bouton Reset (BUILD-SAFE)
    /// </summary>
    public class AchievementsMenuView : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Controller")]
        [SerializeField] private AchievementsMenuController controller;
        
        [Header("UI References")]
        [SerializeField] private Transform cardsContainer;
        [SerializeField] private AchievementCard[] achievementCards;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private Image progressFillImage;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button resetButton; // NOUVEAU
        [SerializeField] private GameObject confirmationPanel; // NOUVEAU : Panel de confirmation
        [SerializeField] private Button confirmYesButton; // NOUVEAU
        [SerializeField] private Button confirmNoButton; // NOUVEAU
        [SerializeField] private Scrollbar horizontalScrollbar;
        
        [Header("Input")]
        [SerializeField] private InputActionReference escapeAction;
        
        #endregion

        #region Unity Lifecycle
        
        private void Start()
        {
            InitializeView();
            SetupListeners();
            UpdateProgressBar();
            
            // Cacher le panel de confirmation au depart
            if (confirmationPanel != null)
            {
                confirmationPanel.SetActive(false);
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
                controller.Model.OnProgressChanged += OnProgressChanged;
                controller.Model.OnAchievementUnlocked += OnAchievementUnlocked;
            }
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
                controller.Model.OnProgressChanged -= OnProgressChanged;
                controller.Model.OnAchievementUnlocked -= OnAchievementUnlocked;
            }
        }

        private void OnDestroy()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(OnCloseClicked);
            }
            
            if (resetButton != null)
            {
                resetButton.onClick.RemoveListener(OnResetClicked);
            }
            
            if (confirmYesButton != null)
            {
                confirmYesButton.onClick.RemoveListener(OnConfirmYes);
            }
            
            if (confirmNoButton != null)
            {
                confirmNoButton.onClick.RemoveListener(OnConfirmNo);
            }
        }
        
        #endregion

        #region Initialization
        
        /// <summary>
        /// Initialise la vue
        /// </summary>
        private void InitializeView()
        {
            if (controller == null || controller.Model == null)
            {
                Debug.LogError("[AchievementsMenuView] Controller ou Model NULL");
                return;
            }
            
            // Initialiser les cartes
            for (int i = 0; i < achievementCards.Length && i < controller.Model.Achievements.Count; i++)
            {
                if (achievementCards[i] != null)
                {
                    achievementCards[i].Initialize(controller.Model.Achievements[i], controller.Config);
                }
            }
        }

        /// <summary>
        /// Configure les listeners UI
        /// </summary>
        private void SetupListeners()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnCloseClicked);
            }
            
            // NOUVEAU : Bouton Reset
            if (resetButton != null)
            {
                resetButton.onClick.AddListener(OnResetClicked);
            }
            
            // NOUVEAU : Boutons de confirmation
            if (confirmYesButton != null)
            {
                confirmYesButton.onClick.AddListener(OnConfirmYes);
            }
            
            if (confirmNoButton != null)
            {
                confirmNoButton.onClick.AddListener(OnConfirmNo);
            }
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
                progressText.text = $"{unlocked} / {total} succès débloqués";
            }
            
            if (progressFillImage != null)
            {
                progressFillImage.fillAmount = percentage;
            }
        }
        
        #endregion

        #region Event Callbacks
        
        /// <summary>
        /// Callback quand la progression change
        /// </summary>
        private void OnProgressChanged(int unlocked, int total)
        {
            UpdateProgressBar();
        }

        /// <summary>
        /// Callback quand un succes est debloque
        /// </summary>
        private void OnAchievementUnlocked(UI.Achievements.Model.AchievementData achievement)
        {
            // Refresh toutes les cartes
            foreach (var card in achievementCards)
            {
                if (card != null)
                {
                    card.Refresh();
                }
            }
            
            // Son
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
        }

        /// <summary>
        /// Callback du bouton Retour
        /// </summary>
        private void OnCloseClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
            
            CloseMenu();
        }

        /// <summary>
        /// NOUVEAU : Callback du bouton Reset
        /// </summary>
        private void OnResetClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
            
            // Afficher le panel de confirmation
            if (confirmationPanel != null)
            {
                confirmationPanel.SetActive(true);
            }
            else
            {
                // Si pas de panel, reset direct (MODE DEBUG)
                Debug.LogWarning("[AchievementsMenuView] No confirmation panel - Resetting directly");
                ResetAllAchievements();
            }
        }

        /// <summary>
        /// NOUVEAU : Confirmation Oui
        /// </summary>
        private void OnConfirmYes()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
            
            // Cacher le panel
            if (confirmationPanel != null)
            {
                confirmationPanel.SetActive(false);
            }
            
            // Reset
            ResetAllAchievements();
        }

        /// <summary>
        /// NOUVEAU : Confirmation Non
        /// </summary>
        private void OnConfirmNo()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
            
            // Cacher le panel
            if (confirmationPanel != null)
            {
                confirmationPanel.SetActive(false);
            }
        }

        /// <summary>
        /// Callback de la touche Echap
        /// </summary>
        private void OnEscapePerformed(InputAction.CallbackContext context)
        {
            // Si panel confirmation ouvert, le fermer
            if (confirmationPanel != null && confirmationPanel.activeSelf)
            {
                confirmationPanel.SetActive(false);
            }
            else
            {
                CloseMenu();
            }
        }
        
        #endregion

        #region Reset Achievements
        
        /// <summary>
        /// Reset tous les succes
        /// </summary>
        private void ResetAllAchievements()
        {
            // Reset le controller
            if (controller != null)
            {
                controller.ResetAllAchievements();
            }
            
            // Reset les progress data
            global::UI.Achievements.AchievementProgressData.ResetAll();
            
            // Refresh toutes les cartes
            foreach (var card in achievementCards)
            {
                if (card != null)
                {
                    card.Refresh();
                }
            }
            
            // Mettre a jour la progress bar
            UpdateProgressBar();
            
            Debug.Log("[AchievementsMenuView] Tous les succès ont été reset !");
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
                Core.SceneLoader.Instance.UnloadScene("AchievementsMenu");
            }
        }
        
        #endregion
    }
}
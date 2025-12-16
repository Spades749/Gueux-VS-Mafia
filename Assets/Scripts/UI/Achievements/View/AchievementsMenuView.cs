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
        /// Callback de la touche Echap
        /// </summary>
        private void OnEscapePerformed(InputAction.CallbackContext context)
        {
            CloseMenu();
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
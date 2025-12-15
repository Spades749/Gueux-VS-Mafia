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
    /// Vue du menu Succes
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
        [SerializeField] private Scrollbar horizontalScrollbar;
        [SerializeField] private Button closeButton;
        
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
            if (escapeAction != null)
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
            if (escapeAction != null)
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
        
        private void InitializeView()
        {
            if (controller == null || controller.Model == null)
            {
                Debug.LogError("[AchievementsMenuView] Controller or Model is NULL!");
                return;
            }
            
            Debug.Log($"[AchievementsMenuView] Initializing with {controller.Model.Achievements.Count} achievements");
            
            // Initialize all cards
            for (int i = 0; i < achievementCards.Length && i < controller.Model.Achievements.Count; i++)
            {
                if (achievementCards[i] != null)
                {
                    achievementCards[i].Initialize(controller.Model.Achievements[i], controller.Config);
                    Debug.Log($"[AchievementsMenuView] Card {i} initialized: {controller.Model.Achievements[i].title}");
                }
                else
                {
                    Debug.LogError($"[AchievementsMenuView] Card {i} is NULL!");
                }
            }
            
            Debug.Log("[AchievementsMenuView] All cards initialized");
        }

        private void SetupListeners()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnCloseClicked);
            }
        }
        
        #endregion

        #region Progress Bar
        
        private void UpdateProgressBar()
        {
            if (controller == null || controller.Model == null) return;
            
            int unlocked = controller.Model.GetUnlockedCount();
            int total = controller.Model.GetTotalCount();
            float percentage = controller.Model.GetProgressPercentage();
            
            // Update text
            if (progressText != null)
            {
                progressText.text = $"{unlocked} / {total} succès débloqués";
            }
            
            // Update fill
            if (progressFillImage != null)
            {
                progressFillImage.fillAmount = percentage;
            }
        }
        
        #endregion

        #region Event Callbacks
        
        private void OnProgressChanged(int unlocked, int total)
        {
            UpdateProgressBar();
        }

        private void OnAchievementUnlocked(UI.Achievements.Model.AchievementData achievement)
        {
            // Refresh all cards to update visuals
            foreach (var card in achievementCards)
            {
                if (card != null)
                {
                    card.Refresh();
                }
            }
            
            // Play sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
        }

        private void OnCloseClicked()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
            
            CloseMenu();
        }

        private void OnEscapePerformed(InputAction.CallbackContext context)
        {
            CloseMenu();
        }
        
        #endregion

        #region Close Menu
        
        private void CloseMenu()
        {
            Core.SceneLoader.Instance.UnloadScene("AchievementsMenu");
        }
        
        #endregion

        #region Debug
        
        [ContextMenu("Unlock Random Achievement")]
        private void DebugUnlockRandom()
        {
            if (controller == null || controller.Model == null) return;
            
            var achievements = controller.Model.Achievements;
            foreach (var achievement in achievements)
            {
                if (!achievement.isUnlocked)
                {
                    controller.UnlockAchievement(achievement.id);
                    break;
                }
            }
        }

        [ContextMenu("Reset All Achievements")]
        private void DebugResetAll()
        {
            if (controller == null) return;
            controller.ResetAllAchievements();
            
            // Refresh all cards
            foreach (var card in achievementCards)
            {
                if (card != null)
                {
                    card.Refresh();
                }
            }
        }
        
        #endregion
    }
}
using Audio;
using UI.PauseMenu.Controller;
using UI.PauseMenu.Model;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI.PauseMenu.View
{
    /// <summary>
    /// Vue du menu pause
    /// FIX FINAL : Pas de double détection Escape
    /// </summary>
    public class PauseMenuView : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("UI References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;
        
        [Header("Background")]
        [SerializeField] private Image backgroundOverlay;
        
        [Header("Input")]
        [SerializeField] private InputActionReference escapeAction;
        
        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = false; // Désactivé par défaut
        
        #endregion

        #region Private Fields
        
        private PauseMenuModel model;
        private PauseMenuController controller;
        private InputAction cachedAction;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeMVC();
            SetupButtons();
            HideMenu();
        }

        private void Start()
        {
            EnableInput();
        }

        private void OnEnable()
        {
            EnableInput();
        }

        private void OnDisable()
        {
            DisableInput();
        }

        private void OnDestroy()
        {
            DisableInput();
            CleanupButtons();
            
            if (controller != null)
            {
                controller.UnsubscribeFromEvents();
            }
            
            if (model != null)
            {
                model.OnResumeRequested -= OnResumeRequested;
            }
        }
        
        #endregion

        #region Initialization
        
        private void InitializeMVC()
        {
            model = new PauseMenuModel();
            controller = new PauseMenuController(model);
            model.OnResumeRequested += OnResumeRequested;
        }

        private void SetupButtons()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(OnResumeClicked);
            }
            
            if (optionsButton != null)
            {
                optionsButton.onClick.AddListener(OnOptionsClicked);
            }
            
            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            }
            
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
            }
        }

        private void CleanupButtons()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveListener(OnResumeClicked);
            }
            
            if (optionsButton != null)
            {
                optionsButton.onClick.RemoveListener(OnOptionsClicked);
            }
            
            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
            }
            
            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(OnQuitClicked);
            }
        }
        
        #endregion

        #region Input Management
        
        private void EnableInput()
        {
            if (escapeAction == null)
            {
                Debug.LogError("[PauseMenuView] ❌ EscapeAction is NULL!");
                return;
            }
            
            if (cachedAction == null)
            {
                cachedAction = escapeAction.action;
            }
            
            if (cachedAction == null)
            {
                Debug.LogError("[PauseMenuView] ❌ escapeAction.action is NULL!");
                return;
            }
            
            cachedAction.performed -= OnEscapePerformed;
            cachedAction.Enable();
            cachedAction.performed += OnEscapePerformed;
        }

        private void DisableInput()
        {
            if (cachedAction != null)
            {
                cachedAction.performed -= OnEscapePerformed;
                cachedAction.Disable();
            }
        }
        
        #endregion

        #region Show/Hide
        
        private void ShowMenu()
        {
            if (canvasGroup == null)
            {
                Debug.LogError("[PauseMenuView] ❌ CanvasGroup is NULL!");
                return;
            }
            
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            
            model.Pause();
            
            if (showDebugLogs)
            {
                Debug.Log("[PauseMenuView] Menu SHOWN");
            }
        }

        private void HideMenu()
        {
            if (canvasGroup == null)
            {
                Debug.LogError("[PauseMenuView] ❌ CanvasGroup is NULL!");
                return;
            }
            
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            
            if (showDebugLogs)
            {
                Debug.Log("[PauseMenuView] Menu hidden");
            }
        }

        private void ToggleMenu()
        {
            if (model.IsPaused)
            {
                model.Resume();
            }
            else
            {
                ShowMenu();
            }
        }
        
        #endregion

        #region Button Callbacks
        
        private void OnResumeClicked()
        {
            PlayButtonSound();
            model.Resume();
        }

        private void OnOptionsClicked()
        {
            PlayButtonSound();
            model.RequestOptions();
        }

        private void OnMainMenuClicked()
        {
            PlayButtonSound();
            model.RequestMainMenu();
        }

        private void OnQuitClicked()
        {
            PlayButtonSound();
            model.RequestQuit();
        }
        
        #endregion

        #region Input Callbacks
        
        private void OnEscapePerformed(InputAction.CallbackContext context)
        {
            HandleEscapeInput();
        }

        private void HandleEscapeInput()
        {
            // Si Options ouvert, ignorer
            if (IsOptionsMenuOpen() || IsOptionsOperationInProgress())
            {
                return;
            }
            
            ToggleMenu();
        }

        private bool IsOptionsMenuOpen()
        {
            return Core.SceneLoader.Instance != null && 
                   Core.SceneLoader.Instance.IsSceneLoaded("OptionsMenu");
        }

        private bool IsOptionsOperationInProgress()
        {
            return Core.SceneLoader.Instance != null && 
                   Core.SceneLoader.Instance.IsOperationInProgress("OptionsMenu");
        }
        
        #endregion

        #region Model Event Handlers
        
        private void OnResumeRequested()
        {
            HideMenu();
        }
        
        #endregion

        #region Audio
        
        private void PlayButtonSound()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
        }
        
        #endregion

        #region Public API
        
        public void ToggleMenuFromButton()
        {
            ToggleMenu();
        }
        
        #endregion
    }
}
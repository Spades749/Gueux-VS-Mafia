using UI.MainMenu.Components;
using UI.MainMenu.Controller;
using UI.MainMenu.Model;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UI.MainMenu.View
{
    /// <summary>
    /// Vue du menu principal gerant l'affichage de l'interface utilisateur
    /// </summary>
    public class MainMenuView : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Configuration")]
        [SerializeField] private MainMenuConfig config;
        
        [Header("UI References")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button collectionButton;
        [SerializeField] private Button achievementsButton;
        [SerializeField] private Button escMenuButton;
        [SerializeField] private Button exitButton;
        
        [Header("Menu Buttons Components")]
        [SerializeField] private MenuButton playMenuButton;
        [SerializeField] private MenuButton collectionMenuButton;
        [SerializeField] private MenuButton achievementsMenuButton;
        
        [Header("Background")]
        [SerializeField] private VideoPlayer backgroundVideoPlayer;
        [SerializeField] private RawImage backgroundRawImage;
        
        [Header("Input")]
        [SerializeField] private InputActionReference escapeAction;
        
        #endregion

        #region Private Fields
        
        private MainMenuModel model;
        private MainMenuController controller;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeMVC();
            SetupButtons();
            SetupBackgroundVideo();
        }

        private void OnEnable()
        {
            if (escapeAction != null)
            {
                escapeAction.action.Enable();
                escapeAction.action.performed += OnEscapePerformed;
            }
            else
            {
                Debug.LogError("[MainMenuView] EscapeAction is NULL! Assign 'EscapeActionReference' in Inspector!");
            }
        }

        private void OnDisable()
        {
            if (escapeAction != null)
            {
                escapeAction.action.performed -= OnEscapePerformed;
                escapeAction.action.Disable();
            }
        }

        private void OnDestroy()
        {
            CleanupButtons();
            
            if (controller != null)
            {
                controller.UnsubscribeFromModelEvents();
                controller.Cleanup(); // NOUVEAU : cleanup du Konami Code
            }
        }
        
        #endregion

        #region Initialization
        
        private void InitializeMVC()
        {
            model = new MainMenuModel();
            controller = new MainMenuController(model, config, gameObject); // MODIFIÉ : passe le gameObject
        }

        private void SetupButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
            }
            
            if (collectionButton != null)
            {
                collectionButton.onClick.AddListener(OnCollectionClicked);
            }
            
            if (achievementsButton != null)
            {
                achievementsButton.onClick.AddListener(OnAchievementsClicked);
            }
            
            if (escMenuButton != null)
            {
                escMenuButton.onClick.AddListener(OnEscMenuClicked);
            }
            
            if (exitButton != null)
            {
                exitButton.onClick.AddListener(OnExitClicked);
            }
        }

        private void CleanupButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(OnPlayClicked);
            }
            
            if (collectionButton != null)
            {
                collectionButton.onClick.RemoveListener(OnCollectionClicked);
            }
            
            if (achievementsButton != null)
            {
                achievementsButton.onClick.RemoveListener(OnAchievementsClicked);
            }
            
            if (escMenuButton != null)
            {
                escMenuButton.onClick.RemoveListener(OnEscMenuClicked);
            }
            
            if (exitButton != null)
            {
                exitButton.onClick.RemoveListener(OnExitClicked);
            }
        }

        private void SetupBackgroundVideo()
        {
            if (backgroundVideoPlayer == null) return;
            
            // Configuration du VideoPlayer
            backgroundVideoPlayer.playOnAwake = true;
            backgroundVideoPlayer.isLooping = true;
            backgroundVideoPlayer.renderMode = VideoRenderMode.RenderTexture;
            
            // Configuration audio pour utiliser l'Audio Mixer
            backgroundVideoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            backgroundVideoPlayer.controlledAudioTrackCount = 1;
            
            // Creation d'une RenderTexture si necessaire
            if (backgroundVideoPlayer.targetTexture == null)
            {
                RenderTexture renderTexture = new RenderTexture(1920, 1080, 0);
                backgroundVideoPlayer.targetTexture = renderTexture;
                
                if (backgroundRawImage != null)
                {
                    backgroundRawImage.texture = renderTexture;
                }
            }
            
            // Chargement de la video
            string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, config.BackgroundVideoPath);
            backgroundVideoPlayer.url = videoPath;
            backgroundVideoPlayer.Prepare();
        }
        
        #endregion

        #region Button Callbacks
        
        private void OnPlayClicked()
        {
            playMenuButton?.PlayClickSound();
            model.RequestPlay();
        }

        private void OnCollectionClicked()
        {
            collectionMenuButton?.PlayClickSound();
            model.RequestCollection();
        }

        private void OnAchievementsClicked()
        {
            achievementsMenuButton?.PlayClickSound();
            model.RequestAchievements();
        }

        private void OnEscMenuClicked()
        {
            model.RequestOptions();
        }

        private void OnExitClicked()
        {
            model.RequestExit();
        }
        
        #endregion

        #region Input Callbacks
        
        private void OnEscapePerformed(InputAction.CallbackContext context)
        {
            model.RequestOptions();
        }
        
        #endregion
    }
}
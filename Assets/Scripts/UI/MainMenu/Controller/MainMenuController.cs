using Core;
using UI.MainMenu.Components;
using UI.MainMenu.Model;
using UnityEngine;

namespace UI.MainMenu.Controller
{
    /// <summary>
    /// Controleur du menu principal gerant la logique de navigation
    /// </summary>
    public class MainMenuController
    {
        #region Fields
        
        private readonly MainMenuModel model;
        private readonly MainMenuConfig config;
        private readonly GameObject rootObject;
        private KonamiCodeDetector konamiCodeDetector;
        
        private bool isOptionsMenuOpen = false;
        private bool isAchievementsMenuOpen = false;
        private bool iSCollectionMenuOpen = false;
        
        #endregion

        #region Constructor
        
        public MainMenuController(MainMenuModel model, MainMenuConfig config, GameObject rootObject)
        {
            this.model = model;
            this.config = config;
            this.rootObject = rootObject;
            
            SubscribeToModelEvents();
            SetupKonamiCode();
        }
        
        #endregion

        #region Event Subscription
        
        private void SubscribeToModelEvents()
        {
            model.OnPlayRequested += HandlePlayRequested;
            model.OnCollectionRequested += HandleCollectionRequested;
            model.OnAchievementsRequested += HandleAchievementsRequested;
            model.OnOptionsRequested += HandleOptionsRequested;
            model.OnExitRequested += HandleExitRequested;
        }

        public void UnsubscribeFromModelEvents()
        {
            model.OnPlayRequested -= HandlePlayRequested;
            model.OnCollectionRequested -= HandleCollectionRequested;
            model.OnAchievementsRequested -= HandleAchievementsRequested;
            model.OnOptionsRequested -= HandleOptionsRequested;
            model.OnExitRequested -= HandleExitRequested;
        }
        
        #endregion

        #region Konami Code Setup
        
        private void SetupKonamiCode()
        {
            // Créer le KonamiCodeDetector
            GameObject konamiGO = new GameObject("KonamiCodeDetector");
            konamiGO.transform.SetParent(rootObject.transform);
            konamiCodeDetector = konamiGO.AddComponent<KonamiCodeDetector>();
            
            // S'abonner à l'event
            KonamiCodeDetector.OnKonamiCodeDetected += HandleKonamiCodeDetected;
            
            Debug.Log("[MainMenuController] KonamiCodeDetector initialized");
        }

        private void HandleKonamiCodeDetected()
        {
            Debug.Log("🎉 [MainMenuController] Konami Code detected!");
            
            // Jouer un son (optionnel, si la méthode existe)
            if (Audio.AudioManager.Instance != null)
            {
                // Utilise un son existant comme le button click
                Audio.AudioManager.Instance.PlayButtonClick();
            }
        }

        public void Cleanup()
        {
            // Se désabonner du Konami Code
            KonamiCodeDetector.OnKonamiCodeDetected -= HandleKonamiCodeDetected;
        }
        
        #endregion

        #region Event Handlers
        
        private void HandlePlayRequested()
        {
            Debug.Log($"[MainMenuController] Loading Combat scene: {config.CombatSceneName}");
            SceneLoader.Instance.LoadScene(config.CombatSceneName);
        }

        private void HandleCollectionRequested()
        {
            if (SceneLoader.Instance == null)
            {
                return;
            }
            
            // Toggle Collection Menu (additive)
            if (iSCollectionMenuOpen)
            {
                SceneLoader.Instance.UnloadScene(config.CollectionSceneName);
                iSCollectionMenuOpen = false;
            }
            else
            {
                SceneLoader.Instance.LoadSceneAdditive(config.CollectionSceneName);
                iSCollectionMenuOpen = true;
            }
        }

        private void HandleAchievementsRequested()
        {
            if (SceneLoader.Instance == null)
            {
                return;
            }
            
            // Toggle Achievements Menu (additive)
            if (isAchievementsMenuOpen)
            {
                SceneLoader.Instance.UnloadScene(config.AchievementsSceneName);
                isAchievementsMenuOpen = false;
            }
            else
            {
                SceneLoader.Instance.LoadSceneAdditive(config.AchievementsSceneName);
                isAchievementsMenuOpen = true;
            }
        }

        private void HandleOptionsRequested()
        {
            if (SceneLoader.Instance == null)
            {
                return;
            }
            
            // Toggle Options Menu (additive)
            if (isOptionsMenuOpen)
            {
                SceneLoader.Instance.UnloadScene(config.OptionsSceneName);
                isOptionsMenuOpen = false;
            }
            else
            {
                SceneLoader.Instance.LoadSceneAdditive(config.OptionsSceneName);
                isOptionsMenuOpen = true;
            }
        }

        private void HandleExitRequested()
        {
            Debug.Log("[MainMenuController] Exiting game");
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        
        #endregion
    }
}
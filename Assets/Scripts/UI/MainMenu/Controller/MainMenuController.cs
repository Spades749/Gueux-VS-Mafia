using Core;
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
        private bool isOptionsMenuOpen = false;
        private bool isAchievementsMenuOpen = false;
        private bool iSCollectionMenuOpen = false;
        
        #endregion

        #region Constructor
        
        public MainMenuController(MainMenuModel model, MainMenuConfig config)
        {
            this.model = model;
            this.config = config;
            
            SubscribeToModelEvents();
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
            
            // Toggle Options Menu (additive)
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
            
            // Toggle Options Menu (additive)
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
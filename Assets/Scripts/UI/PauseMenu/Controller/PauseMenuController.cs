using UI.PauseMenu.Model;
using UnityEngine;

namespace UI.PauseMenu.Controller
{
    /// <summary>
    /// Controleur du menu pause
    /// VERSION CORRIGEE : Utilise ToggleSceneAdditive du nouveau SceneLoader
    /// </summary>
    public class PauseMenuController
    {
        #region Private Fields
        
        private PauseMenuModel model;
        
        #endregion

        #region Constructor
        
        public PauseMenuController(PauseMenuModel model)
        {
            this.model = model;
            SubscribeToEvents();
        }
        
        #endregion

        #region Event Subscription
        
        private void SubscribeToEvents()
        {
            model.OnResumeRequested += HandleResumeRequested;
            model.OnOptionsRequested += HandleOptionsRequested;
            model.OnMainMenuRequested += HandleMainMenuRequested;
            model.OnQuitRequested += HandleQuitRequested;
        }

        public void UnsubscribeFromEvents()
        {
            model.OnResumeRequested -= HandleResumeRequested;
            model.OnOptionsRequested -= HandleOptionsRequested;
            model.OnMainMenuRequested -= HandleMainMenuRequested;
            model.OnQuitRequested -= HandleQuitRequested;
        }
        
        #endregion

        #region Event Handlers
        
        private void HandleResumeRequested()
        {
            // Le resume est deja gere dans le model (Time.timeScale = 1)
            Debug.Log("[PauseMenuController] Resume handled");
        }

        private void HandleOptionsRequested()
        {
            Debug.Log("[PauseMenuController] Toggling Options menu");
            
            // Toggle le menu Options en additive
            if (Core.SceneLoader.Instance != null)
            {
                // ToggleSceneAdditive gere automatiquement le load/unload
                Core.SceneLoader.Instance.ToggleSceneAdditive("OptionsMenu", (isLoaded) =>
                {
                    if (isLoaded)
                    {
                        Debug.Log("[PauseMenuController] Options menu opened");
                    }
                    else
                    {
                        Debug.Log("[PauseMenuController] Options menu closed");
                    }
                });
            }
        }

        private void HandleMainMenuRequested()
        {
            Debug.Log("[PauseMenuController] Returning to Main Menu");
            
            // Reprendre le jeu avant de changer de scene
            model.Resume();
            
            // Charger le MainMenu
            if (Core.SceneLoader.Instance != null)
            {
                Core.SceneLoader.Instance.LoadScene("MainMenu");
            }
        }

        private void HandleQuitRequested()
        {
            Debug.Log("[PauseMenuController] Quitting game");
            
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        
        #endregion

        #region Public API
        
        public PauseMenuModel Model => model;
        
        #endregion
    }
}
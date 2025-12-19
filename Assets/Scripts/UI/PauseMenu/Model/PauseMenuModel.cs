using System;

namespace UI.PauseMenu.Model
{
    /// <summary>
    /// Model du menu pause
    /// Gere l'etat pause/resume et les actions
    /// </summary>
    public class PauseMenuModel
    {
        #region Events
        
        public event Action OnResumeRequested;
        public event Action OnOptionsRequested;
        public event Action OnMainMenuRequested;
        public event Action OnQuitRequested;
        
        #endregion

        #region Properties
        
        public bool IsPaused { get; private set; }
        
        #endregion

        #region Public Methods
        
        /// <summary>
        /// Met le jeu en pause
        /// </summary>
        public void Pause()
        {
            if (IsPaused) return;
            
            IsPaused = true;
            UnityEngine.Time.timeScale = 0f;
            UnityEngine.Debug.Log("[PauseMenuModel] Game paused");
        }

        /// <summary>
        /// Reprend le jeu
        /// </summary>
        public void Resume()
        {
            if (!IsPaused) return;
            
            IsPaused = false;
            UnityEngine.Time.timeScale = 1f;
            OnResumeRequested?.Invoke();
            UnityEngine.Debug.Log("[PauseMenuModel] Game resumed");
        }

        /// <summary>
        /// Toggle pause/resume
        /// </summary>
        public void TogglePause()
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        /// <summary>
        /// Demande d'ouvrir les options
        /// </summary>
        public void RequestOptions()
        {
            OnOptionsRequested?.Invoke();
        }

        /// <summary>
        /// Demande de retour au menu principal
        /// </summary>
        public void RequestMainMenu()
        {
            OnMainMenuRequested?.Invoke();
        }

        /// <summary>
        /// Demande de quitter le jeu
        /// </summary>
        public void RequestQuit()
        {
            OnQuitRequested?.Invoke();
        }
        
        #endregion
    }
}

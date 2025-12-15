using System;

namespace UI.MainMenu.Model
{
    /// <summary>
    /// Modele de donnees pour le menu principal
    /// </summary>
    public class MainMenuModel
    {
        #region Events
        
        public event Action OnPlayRequested;
        public event Action OnCollectionRequested;
        public event Action OnAchievementsRequested;
        public event Action OnOptionsRequested;
        public event Action OnExitRequested;
        
        #endregion

        #region Public Methods
        
        public void RequestPlay()
        {
            OnPlayRequested?.Invoke();
        }

        public void RequestCollection()
        {
            OnCollectionRequested?.Invoke();
        }

        public void RequestAchievements()
        {
            OnAchievementsRequested?.Invoke();
        }

        public void RequestOptions()
        {
            OnOptionsRequested?.Invoke();
        }

        public void RequestExit()
        {
            OnExitRequested?.Invoke();
        }
        
        #endregion
    }
}

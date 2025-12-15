using UI.Achievements.Model;
using UnityEngine;

namespace UI.Achievements.Controller
{
    /// <summary>
    /// Controleur du menu Succes
    /// </summary>
    public class AchievementsMenuController : MonoBehaviour
    {
        #region Serialized Fields

        [Header("Configuration")]
        [SerializeField] private AchievementsConfig config;

        #endregion

        #region Private Fields

        private AchievementsModel model;

        #endregion

        #region Properties

        public AchievementsModel Model => model;
        public AchievementsConfig Config => config;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            InitializeModel();
        }

        #endregion

        #region Initialization

        private void InitializeModel()
        {
            if (config == null)
            {
                Debug.LogError("[AchievementsMenuController] AchievementsConfig is NULL!");
                return;
            }

            model = new AchievementsModel(config.achievements);

            Debug.Log($"[AchievementsMenuController] Initialized with {model.GetTotalCount()} achievements");
            Debug.Log($"[AchievementsMenuController] Progress: {model.GetUnlockedCount()}/{model.GetTotalCount()} unlocked");
        }

        #endregion

        #region Public API

        public void UnlockAchievement(string id)
        {
            if (model == null)
            {
                Debug.LogError("[AchievementsMenuController] Model is NULL!");
                return;
            }

            model.UnlockAchievement(id);
        }

        public bool IsAchievementUnlocked(string id)
        {
            if (model == null) return false;
            return model.IsAchievementUnlocked(id);
        }

        public void ResetAllAchievements()
        {
            if (model == null)
            {
                Debug.LogError("[AchievementsMenuController] Model is NULL!");
                return;
            }

            model.ResetAll();
            Debug.Log("[AchievementsMenuController] All achievements reset");
        }

        #endregion
    }
}
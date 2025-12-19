using UnityEngine;
using UI.Achievements.Model;
using UI.Achievements;

namespace Core
{
    /// <summary>
    /// GameManager singleton pour gerer les succes et l'etat du jeu
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region Singleton
        
        private static GameManager instance;
        public static GameManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<GameManager>();
                    
                    if (instance == null)
                    {
                        GameObject go = new GameObject("GameManager");
                        instance = go.AddComponent<GameManager>();
                    }
                }
                return instance;
            }
        }
        
        #endregion

        #region Serialized Fields
        
        [Header("Configuration")]
        [SerializeField] private AchievementsConfig achievementsConfig;
        
        [Header("Debug")]
        [SerializeField] private bool debugShowLogs = true;
        
        #endregion

        #region Private Fields
        
        private AchievementsModel achievementsModel;
        public AchievementsModel AchievementsModel => achievementsModel;
        private bool isInitialized = false;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeAchievements();
        }
        
        #endregion

        #region Initialization
        
        private void InitializeAchievements()
        {
            if (achievementsConfig == null)
            {
                Debug.LogError("[GameManager] AchievementsConfig is NULL! Assign it in the Inspector.");
                return;
            }
            
            achievementsModel = new AchievementsModel(achievementsConfig.achievements);
            isInitialized = true;
            
            if (debugShowLogs)
            {
                Debug.Log($"[GameManager] Achievements initialized: {achievementsModel.GetUnlockedCount()}/{achievementsModel.GetTotalCount()} unlocked");
            }
        }
        
        #endregion

        #region Achievements API
        
        /// <summary>
        /// Debloquer un succes par son ID
        /// </summary>
        public void UnlockAchievement(string achievementId)
        {
            if (!isInitialized)
            {
                Debug.LogError("[GameManager] Achievements not initialized!");
                return;
            }
            
            bool wasUnlocked = achievementsModel.IsAchievementUnlocked(achievementId);
            
            if (!wasUnlocked)
            {
                achievementsModel.UnlockAchievement(achievementId);
                
                if (debugShowLogs)
                {
                    Debug.Log($"🏆 [GameManager] Achievement unlocked: {achievementId}");
                }
                
                ShowAchievementNotification(achievementId);
            }
            else
            {
                if (debugShowLogs)
                {
                    Debug.Log($"[GameManager] Achievement already unlocked: {achievementId}");
                }
            }
        }

        /// <summary>
        /// Verifier si un succes est deverrouille
        /// </summary>
        public bool IsAchievementUnlocked(string achievementId)
        {
            if (!isInitialized) return false;
            return achievementsModel.IsAchievementUnlocked(achievementId);
        }

        /// <summary>
        /// Obtenir le nombre de succes deverrouilles
        /// </summary>
        public int GetUnlockedCount()
        {
            if (!isInitialized) return 0;
            return achievementsModel.GetUnlockedCount();
        }

        /// <summary>
        /// Obtenir le nombre total de succes
        /// </summary>
        public int GetTotalCount()
        {
            if (!isInitialized) return 0;
            return achievementsModel.GetTotalCount();
        }

        /// <summary>
        /// Reset tous les succes (debug)
        /// </summary>
        [ContextMenu("Reset All Achievements")]
        public void ResetAllAchievements()
        {
            if (!isInitialized) return;
            achievementsModel.ResetAll();
            Debug.Log("[GameManager] All achievements reset");
        }
        
        #endregion

        #region Notification
        
        private void ShowAchievementNotification(string achievementId)
        {
            AchievementData achievement = achievementsModel.GetAchievementById(achievementId);
            if (achievement != null)
            {
                Debug.Log($"🎉 Succès débloqué: {achievement.title}");
                Debug.Log($"   {achievement.description}");
            }
        }
        
        #endregion

        #region Debug Helpers
        
        [ContextMenu("Log Achievement Status")]
        private void DebugLogStatus()
        {
            if (!isInitialized)
            {
                Debug.Log("[GameManager] Not initialized");
                return;
            }
            
            Debug.Log($"=== Achievement Status ===");
            Debug.Log($"Progress: {GetUnlockedCount()}/{GetTotalCount()}");
            
            foreach (var achievement in achievementsModel.Achievements)
            {
                string status = achievement.isUnlocked ? "✅ UNLOCKED" : "🔒 LOCKED";
                Debug.Log($"{status} - {achievement.id}: {achievement.title}");
            }
        }
        
        [ContextMenu("Debug - Unlock Ben")]
        private void DebugUnlockBen()
        {
            var collectionController = FindAnyObjectByType<UI.CardCollection.Controller.CardCollectionController>();
            if (collectionController != null && collectionController.Model != null)
            {
                collectionController.Model.UnlockCard("Ben le singe codeur");
                Debug.Log("✅ Ben unlocked!");
            }
            else
            {
                Debug.LogError("❌ CardCollectionController not found!");
            }
        }

        [ContextMenu("Debug - Unlock Paulyshkow")]
        private void DebugUnlockPaulyshkow()
        {
            var collectionController = FindAnyObjectByType<UI.CardCollection.Controller.CardCollectionController>();
            if (collectionController != null && collectionController.Model != null)
            {
                collectionController.Model.UnlockCard("Paulyshkow");
                Debug.Log("✅ Paulyshkow unlocked!");
            }
            else
            {
                Debug.LogError("❌ CardCollectionController not found!");
            }
        }

        [ContextMenu("Debug - Reset Unlocked Cards")]
        private void DebugResetUnlockedCards()
        {
            CardUnlockManager.ResetAll();
            Debug.Log("🔄 All unlocked cards reset! Reload scene to see changes.");
        }
        
        #endregion
    }
}
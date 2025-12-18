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
        [SerializeField] private bool debugUnlockFirstBossOnStart = true;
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
            
            // DEBUG: Débloquer automatiquement le premier succès
            if (debugUnlockFirstBossOnStart)
            {
                Debug.Log("🎮 [GameManager DEBUG] Auto-unlocking 'first_boss' achievement for testing");
                UnlockAchievement("first_boss");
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
                
                // Afficher une notification (optionnel)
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

        #region Gameplay Events - EXEMPLES D'UTILISATION
        
        /// <summary>
        /// Appeler quand un boss est vaincu
        /// </summary>
        public void OnBossDefeated(string bossName)
        {
            Debug.Log($"[GameManager] Boss defeated: {bossName}");
            UnlockAchievement("first_boss");
        }

        /// <summary>
        /// Appeler quand le joueur meurt
        /// </summary>
        public void OnPlayerDeath()
        {
            Debug.Log("[GameManager] Player died");
            UnlockAchievement("first_death");
        }

        /// <summary>
        /// Appeler quand un ennemi est tue en un coup
        /// </summary>
        public void OnOneTapKill()
        {
            Debug.Log("[GameManager] One tap kill!");
            UnlockAchievement("one_tap");
        }

        /// <summary>
        /// Appeler quand toutes les cartes sont collectees
        /// </summary>
        public void OnAllCardsCollected(int totalCards)
        {
            Debug.Log($"[GameManager] All cards collected: {totalCards}");
            UnlockAchievement("all_cards");
        }

        /// <summary>
        /// Verifier si toutes les cartes sont collectees (exemple)
        /// </summary>
        public void CheckCardCollection(int currentCards, int totalCards)
        {
            if (currentCards >= totalCards && !IsAchievementUnlocked("all_cards"))
            {
                OnAllCardsCollected(totalCards);
            }
        }
        
        #endregion

        #region Notification (Optionnel)
        
        private void ShowAchievementNotification(string achievementId)
        {
            // TODO: Afficher une notification visuelle
            // Pour l'instant, juste un log
            
            AchievementData achievement = achievementsModel.GetAchievementById(achievementId);
            if (achievement != null)
            {
                Debug.Log($"🎉 Succès débloqué: {achievement.title}");
                Debug.Log($"   {achievement.description}");
            }
        }
        
        #endregion

        #region Debug Helpers
        
        [ContextMenu("Unlock First Boss")]
        private void DebugUnlockFirstBoss()
        {
            UnlockAchievement("first_boss");
        }

        [ContextMenu("Unlock First Death")]
        private void DebugUnlockFirstDeath()
        {
            UnlockAchievement("first_death");
        }

        [ContextMenu("Unlock One Tap")]
        private void DebugUnlockOneTap()
        {
            UnlockAchievement("one_tap");
        }

        [ContextMenu("Unlock All Cards")]
        private void DebugUnlockAllCards()
        {
            UnlockAchievement("all_cards");
        }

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
        
        #endregion
    }
}
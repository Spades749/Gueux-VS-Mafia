using System;
using UnityEngine;
using Achievements;

namespace Core
{
    /// <summary>
    /// Manager central pour detecter et debloquer les succes
    /// </summary>
    public class AchievementManager : MonoBehaviour
    {
        #region Singleton
        
        private static AchievementManager instance;
        public static AchievementManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("AchievementManager");
                    instance = go.AddComponent<AchievementManager>();
                }
                return instance;
            }
        }
        
        #endregion

        #region Events
        
        public static event Action<string, string, Sprite> OnAchievementUnlocked; // id, title, icon
        
        #endregion

        #region Private Fields
        
        private bool hasPlayerDiedThisRun = false;
        private int totalCardsInGame = 25; // 23 de base + Benjamin + Polyshkow
        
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
            
            SubscribeToEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }
        
        #endregion

        #region Event Subscription
        
        private void SubscribeToEvents()
        {
            // Player
            PlayerController.EOnPlayerDeath += OnPlayerDeath;
            
            // Enemy
            EnemyController.OnDeath += OnEnemyDeath;
            
            // Wave
            WaveController.EOnPlayerVictory += OnPlayerVictory;
            
            // Cards
            CardFusionSystem.OnFusionComplete += OnCardFusion;
            
            Debug.Log("[AchievementManager] Subscribed to events");
        }

        private void UnsubscribeFromEvents()
        {
            PlayerController.EOnPlayerDeath -= OnPlayerDeath;
            EnemyController.OnDeath -= OnEnemyDeath;
            WaveController.EOnPlayerVictory -= OnPlayerVictory;
            CardFusionSystem.OnFusionComplete -= OnCardFusion;
        }
        
        #endregion

        #region Achievement Detection
        
        /// <summary>
        /// Joueur mort
        /// </summary>
        private void OnPlayerDeath()
        {
            hasPlayerDiedThisRun = true;
            
            AchievementProgressData.IncrementDeathCount();
            int deathCount = AchievementProgressData.DeathCount;
            
            Debug.Log($"[AchievementManager] Player died. Total deaths: {deathCount}");
            
            // Noob - Premiere mort
            if (deathCount == 1)
            {
                UnlockAchievement("noob");
            }
            
            // Iron IV - 5 morts
            if (deathCount == 5)
            {
                UnlockAchievement("iron_iv");
            }
        }

        /// <summary>
        /// Ennemi tue - Check pour one-shot boss
        /// </summary>
        private void OnEnemyDeath()
        {
            // La detection du one-shot est faite dans EnemyController
            // Ici on ecoute juste l'event
        }

        /// <summary>
        /// Boss one-shot
        /// </summary>
        public void OnBossOneShot()
        {
            if (!AchievementProgressData.BossOneShotAchieved)
            {
                AchievementProgressData.BossOneShotAchieved = true;
                UnlockAchievement("one_punch_gueux");
            }
        }

        /// <summary>
        /// Victoire parfaite (toutes les vagues sans mourir)
        /// </summary>
        private void OnPlayerVictory()
        {
            Debug.Log($"[AchievementManager] Player victory! Died this run: {hasPlayerDiedThisRun}");
            
            // Perfect run = victoire sans mort
            if (!hasPlayerDiedThisRun && !AchievementProgressData.PerfectRunAchieved)
            {
                AchievementProgressData.PerfectRunAchieved = true;
                
                // Debloquer Benjamin
                UnlockSpecialCard("Benjamin le singe codeur");
                AchievementProgressData.BenjaminUnlocked = true;
                
                // Debloquer le succes Ben
                UnlockAchievement("ben");
            }
            
            // Reset pour la prochaine run
            hasPlayerDiedThisRun = false;
        }

        /// <summary>
        /// Fusion de cartes
        /// </summary>
        private void OnCardFusion(string card1Name, string card2Name, string resultCardName)
        {
            Debug.Log($"[AchievementManager] Fusion: {card1Name} + {card2Name} = {resultCardName}");
            
            // Polish + Cow = Polyshkow
            bool isPolishCowFusion = 
                (card1Name == "Polish" && card2Name == "Cow") ||
                (card1Name == "Cow" && card2Name == "Polish") ||
                (card1Name == "Polosh" && card2Name == "Cow") ||
                (card1Name == "Cow" && card2Name == "Polosh");
            
            if (isPolishCowFusion && !AchievementProgressData.FirstFusionDone)
            {
                AchievementProgressData.FirstFusionDone = true;
                
                // Debloquer Polyshkow
                UnlockSpecialCard("Polyshkow");
                AchievementProgressData.PolyshkowUnlocked = true;
                
                // Debloquer le succes Fusion
                UnlockAchievement("fusion");
            }
        }

        /// <summary>
        /// Carte debloquee - Check pour Rapace Prime
        /// </summary>
        public void OnCardUnlocked(string cardName)
        {
            AchievementProgressData.CardsUnlocked++;
            int unlockedCount = AchievementProgressData.CardsUnlocked;
            
            Debug.Log($"[AchievementManager] Card unlocked: {cardName}. Total: {unlockedCount}/{totalCardsInGame}");
            
            // Rapace Prime - Toutes les cartes
            if (unlockedCount >= totalCardsInGame)
            {
                UnlockAchievement("rapace_prime");
            }
        }
        
        #endregion

        #region Achievement Unlock
        
        private void UnlockAchievement(string achievementId)
        {
            if (GameManager.Instance != null)
            {
                bool wasAlreadyUnlocked = GameManager.Instance.IsAchievementUnlocked(achievementId);
                
                if (!wasAlreadyUnlocked)
                {
                    GameManager.Instance.UnlockAchievement(achievementId);
                    
                    // Trigger notification
                    TriggerNotification(achievementId);
                }
            }
        }

        private void TriggerNotification(string achievementId)
        {
            // Recuperer les infos du succes depuis AchievementsConfig
            var achievementData = GetAchievementData(achievementId);
            
            if (achievementData != null)
            {
                OnAchievementUnlocked?.Invoke(achievementId, achievementData.title, achievementData.icon);
            }
        }

        private UI.Achievements.Model.AchievementData GetAchievementData(string id)
        {
            if (GameManager.Instance != null && GameManager.Instance.AchievementsModel != null)
            {
                var achievement = GameManager.Instance.AchievementsModel.GetAchievementById(id);

                if (achievement != null)
                {
                    Debug.Log($"[AchievementManager] Found achievement: {achievement.title}");
                    return achievement;
                }
                else
                {
                    Debug.LogWarning($"[AchievementManager] Achievement not found: {id}");
                }
            }
            
            Debug.LogWarning($"[AchievementManager] GameManager null, using fallback for: {id}");
            return new UI.Achievements.Model.AchievementData(id, GetFallbackTitle(id), "Achievement unlocked");
        }

        private string GetFallbackTitle(string id)
        {
            switch (id)
            {
                case "noob": return "Noob";
                case "iron_iv": return "Iron IV";
                case "one_punch_gueux": return "One Punch Gueux";
                case "rapace_prime": return "Rapace Prime";
                case "ben": return "Ben";
                case "fusion": return "Fuuuuuuuuuuusion !";
                default: return id;
            }
        }
        
        #endregion

        #region Special Cards
        
        private void UnlockSpecialCard(string cardName)
        {
            Debug.Log($"[AchievementManager] Special card unlocked: {cardName}");
            
            // TODO: Ajouter la carte dans la collection
            // Cela devrait etre fait via CardCollectionModel
            OnCardUnlocked(cardName);
        }
        
        #endregion

        #region Public API
        
        public void SetTotalCardsInGame(int total)
        {
            totalCardsInGame = total;
        }

        public void ResetRunProgress()
        {
            hasPlayerDiedThisRun = false;
        }
        
        #endregion

        #region Debug
        
        [ContextMenu("Debug - Show Progress")]
        private void DebugShowProgress()
        {
            Debug.Log("=== ACHIEVEMENT PROGRESS ===");
            Debug.Log($"Deaths: {AchievementProgressData.DeathCount}");
            Debug.Log($"Cards Unlocked: {AchievementProgressData.CardsUnlocked}/{totalCardsInGame}");
            Debug.Log($"Boss One Shot: {AchievementProgressData.BossOneShotAchieved}");
            Debug.Log($"Benjamin Unlocked: {AchievementProgressData.BenjaminUnlocked}");
            Debug.Log($"Polyshkow Unlocked: {AchievementProgressData.PolyshkowUnlocked}");
            Debug.Log($"First Fusion Done: {AchievementProgressData.FirstFusionDone}");
            Debug.Log($"Perfect Run: {AchievementProgressData.PerfectRunAchieved}");
        }

        [ContextMenu("Debug - Reset Progress")]
        private void DebugResetProgress()
        {
            AchievementProgressData.ResetAll();
            Debug.Log("[AchievementManager] Progress reset!");
        }
        
        #endregion
    }
}

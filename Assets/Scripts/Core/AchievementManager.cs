using System;
using System.Collections.Generic;
using Cartes;
using Enemy.Controller;
using Player.Controller;
using UI.Achievements;
using UnityEngine;
using Wave.Controller;
using UI.CardCollection.Controller;

namespace Core
{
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
        
        public static event Action<string, string, Sprite> OnAchievementUnlocked;
        
        #endregion

        #region Private Fields
        
        private bool hasPlayerDiedThisRun = false;
        private int totalCardsInGame = 26;
        
        #endregion

        #region Achievement -> Card Mapping
        
        private readonly Dictionary<string, List<string>> achievementToCardsMap = new Dictionary<string, List<string>>()
        {
            { "noob", new List<string> { "Master of puppets" } },
            { "developpeurs", new List<string> { "Farfadet Malicieux", "Mage Blanc" } }
        };
        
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
            
            Debug.Log("=== ACHIEVEMENT MANAGER INITIALIZED ===");
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }
        
        #endregion

        #region Event Subscription
        
        private void SubscribeToEvents()
        {
            PlayerController.EOnPlayerDeath += OnPlayerDeath;
            EnemyController.OnDeath += OnEnemyDeath;
            WaveController.EOnPlayerVictory += OnPlayerVictory;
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
        
        private void OnPlayerDeath()
        {
            hasPlayerDiedThisRun = true;
            
            AchievementProgressData.IncrementDeathCount();
            int deathCount = AchievementProgressData.DeathCount;
            
            Debug.Log($"[AchievementManager] Player died. Total deaths: {deathCount}");
            
            if (deathCount == 1)
            {
                UnlockAchievement("noob");
            }
            
            if (deathCount == 5)
            {
                UnlockAchievement("iron_iv");
            }
        }

        private void OnEnemyDeath()
        {
            // La detection du one-shot est faite dans EnemyController
        }

        public void OnBossOneShot()
        {
            if (!AchievementProgressData.BossOneShotAchieved)
            {
                AchievementProgressData.BossOneShotAchieved = true;
                UnlockAchievement("one_punch_gueux");
            }
        }

        private void OnPlayerVictory()
        {
            Debug.Log($"[AchievementManager] Player victory! Died this run: {hasPlayerDiedThisRun}");
            
            if (!hasPlayerDiedThisRun && !AchievementProgressData.PerfectRunAchieved)
            {
                AchievementProgressData.PerfectRunAchieved = true;
                UnlockSpecialCard("Ben le singe codeur");
                AchievementProgressData.BenjaminUnlocked = true;
                UnlockAchievement("ben");
            }
            
            hasPlayerDiedThisRun = false;
        }

        private void OnCardFusion(string card1Name, string card2Name, string resultCardName)
        {
            Debug.Log($"[AchievementManager] Fusion: {card1Name} + {card2Name} = {resultCardName}");
            
            bool isPolishCowFusion = 
                (card1Name == "Polish" && card2Name == "Cow") ||
                (card1Name == "Cow" && card2Name == "Polish") ||
                (card1Name == "Polosh" && card2Name == "Cow") ||
                (card1Name == "Cow" && card2Name == "Polosh");
            
            if (isPolishCowFusion && !AchievementProgressData.FirstFusionDone)
            {
                AchievementProgressData.FirstFusionDone = true;
                UnlockSpecialCard("Paulyshkow");
                AchievementProgressData.PolyshkowUnlocked = true;
                UnlockAchievement("fusion");
            }
        }

        public void OnCardUnlocked(string cardName)
        {
            // NOTE : Ce compteur n'est plus utilisé car il était incohérent
            // On vérifie maintenant directement le nombre de cartes débloquées
            // via CardUnlockManager ou CardCollectionModel
            
            Debug.Log($"[AchievementManager] Card unlocked callback: {cardName}");
            
            // Vérifier le nombre total de cartes débloquées
            CheckRapacePrimeAchievement();
        }
        
        /// <summary>
        /// Vérifie si toutes les cartes sont débloquées pour le succès Rapace Prime
        /// </summary>
        public void CheckRapacePrimeAchievement()
        {
            // Essayer de trouver le CardCollectionController
            var collectionController = UnityEngine.Object.FindAnyObjectByType<CardCollectionController>();
            
            if (collectionController != null && collectionController.Model != null)
            {
                int unlockedCount = collectionController.Model.GetUnlockedCount();
                int totalCount = collectionController.Model.GetTotalCount();
                
                Debug.Log($"[AchievementManager] Cards: {unlockedCount}/{totalCount} unlocked");
                
                if (unlockedCount >= totalCount)
                {
                    Debug.Log("[AchievementManager] 🎉 ALL CARDS UNLOCKED! Triggering Rapace Prime achievement");
                    UnlockAchievement("rapace_prime");
                }
            }
            else
            {
                // Fallback : utiliser CardUnlockManager
                List<string> unlockedCards = CardUnlockManager.LoadUnlockedCards();
                int unlockedCount = unlockedCards.Count;
                
                Debug.Log($"[AchievementManager] Cards (from PlayerPrefs): {unlockedCount}/{totalCardsInGame} unlocked");
                
                if (unlockedCount >= totalCardsInGame)
                {
                    Debug.Log("[AchievementManager] 🎉 ALL CARDS UNLOCKED! Triggering Rapace Prime achievement");
                    UnlockAchievement("rapace_prime");
                }
            }
        }
        
        #endregion

        #region Achievement Unlock
        
        private void UnlockAchievement(string achievementId)
        {
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log($"🎯 UNLOCK ACHIEVEMENT: {achievementId}");
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            
            if (GameManager.Instance == null)
            {
                Debug.LogError("[AchievementManager] ❌ GameManager.Instance is NULL!");
                return;
            }

            bool wasAlreadyUnlocked = GameManager.Instance.IsAchievementUnlocked(achievementId);
            
            if (wasAlreadyUnlocked)
            {
                Debug.Log($"[AchievementManager] ⚠️ Achievement '{achievementId}' already unlocked - SKIPPING");
                Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                return;
            }
            
            // 1. Débloquer le succès dans GameManager
            Debug.Log($"[AchievementManager] Step 1: Unlocking in GameManager...");
            GameManager.Instance.UnlockAchievement(achievementId);
            Debug.Log($"[AchievementManager] ✅ Unlocked in GameManager");
            
            // 2. Récupérer les données du succès
            Debug.Log($"[AchievementManager] Step 2: Getting achievement data...");
            var achievementData = GetAchievementData(achievementId);
            
            // 3. Déclencher l'event pour la notification
            if (achievementData != null)
            {
                Debug.Log($"[AchievementManager] Step 3: Triggering notification event...");
                Debug.Log($"[AchievementManager] Title: '{achievementData.title}'");
                Debug.Log($"[AchievementManager] Description: '{achievementData.description}'");
                Debug.Log($"[AchievementManager] Icon: {(achievementData.icon != null ? "YES" : "NULL")}");
                
                int subscriberCount = OnAchievementUnlocked != null ? OnAchievementUnlocked.GetInvocationList().Length : 0;
                Debug.Log($"[AchievementManager] Subscribers listening: {subscriberCount}");
                
                if (subscriberCount == 0)
                {
                    Debug.LogWarning("[AchievementManager] ⚠️ NO SUBSCRIBERS! Notification won't show!");
                }
                
                OnAchievementUnlocked?.Invoke(achievementId, achievementData.title, achievementData.icon);
                Debug.Log($"[AchievementManager] ✅ Notification event invoked");
            }
            else
            {
                Debug.LogError($"[AchievementManager] ❌ Could not get achievement data for: {achievementId}");
            }
            
            // 4. Débloquer les cartes associées
            Debug.Log($"[AchievementManager] Step 4: Checking for cards to unlock...");
            CheckAndUnlockCards(achievementId);
            
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log($"✅ ACHIEVEMENT UNLOCK COMPLETE: {achievementId}");
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        }

        private void CheckAndUnlockCards(string achievementId)
        {
            if (!achievementToCardsMap.ContainsKey(achievementId))
            {
                Debug.Log($"[AchievementManager] No cards mapped to achievement: {achievementId}");
                return;
            }
            
            List<string> cardsToUnlock = achievementToCardsMap[achievementId];
            Debug.Log($"[AchievementManager] 🎴 Found {cardsToUnlock.Count} card(s) to unlock:");
            
            foreach (string cardName in cardsToUnlock)
            {
                Debug.Log($"[AchievementManager]   → '{cardName}'");
            }
            
            // CORRECTION : Toujours utiliser CardUnlockManager pour la persistance
            // Le CardCollectionController les chargera au prochain affichage
            foreach (string cardName in cardsToUnlock)
            {
                Debug.Log($"[AchievementManager] Unlocking card: '{cardName}'");
                UnlockSpecialCard(cardName);
            }
        }

        private UI.Achievements.Model.AchievementData GetAchievementData(string id)
        {
            if (GameManager.Instance != null && GameManager.Instance.AchievementsModel != null)
            {
                var achievement = GameManager.Instance.AchievementsModel.GetAchievementById(id);

                if (achievement != null)
                {
                    Debug.Log($"[AchievementManager] Found achievement in model: {achievement.title}");
                    return achievement;
                }
                else
                {
                    Debug.LogWarning($"[AchievementManager] Achievement '{id}' not found in model");
                }
            }
            else
            {
                Debug.LogWarning("[AchievementManager] GameManager or AchievementsModel is NULL");
            }
            
            // Fallback
            Debug.Log($"[AchievementManager] Using fallback data for: {id}");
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
                case "developpeurs": return "Développeurs !";
                default: return id;
            }
        }
        
        #endregion

        #region Special Cards

        private void UnlockSpecialCard(string cardName)
        {
            Debug.Log($"[AchievementManager] === UNLOCK SPECIAL CARD: '{cardName}' ===");
            
            // STRATÉGIE DOUBLE :
            // 1. Sauvegarder dans PlayerPrefs (persistance garantie)
            // 2. Tenter de débloquer via CardCollectionController si disponible
            
            // ÉTAPE 1 : PlayerPrefs (TOUJOURS)
            Debug.Log($"[AchievementManager] Saving '{cardName}' to PlayerPrefs...");
            CardUnlockManager.UnlockCard(cardName);
            Debug.Log($"[AchievementManager] ✅ Saved to PlayerPrefs");
            
            // ÉTAPE 2 : CardCollectionController (si disponible)
            var collectionController = UnityEngine.Object.FindAnyObjectByType<CardCollectionController>();

            if (collectionController != null && collectionController.Model != null)
            {
                Debug.Log($"[AchievementManager] CardCollectionController found! Attempting immediate unlock...");
                
                // Vérifier si la carte existe
                var card = collectionController.Model.GetCard(cardName);
                
                if (card != null)
                {
                    Debug.Log($"[AchievementManager] Card '{cardName}' found in model");
                    
                    if (card.IsUnlocked)
                    {
                        Debug.Log($"[AchievementManager] ⚠️ Card '{cardName}' already unlocked in model");
                    }
                    else
                    {
                        Debug.Log($"[AchievementManager] Unlocking '{cardName}' in model...");
                        collectionController.Model.UnlockCard(cardName);
                        Debug.Log($"[AchievementManager] ✅ Card unlocked in model");
                    }
                }
                else
                {
                    Debug.LogError($"[AchievementManager] ❌ Card '{cardName}' NOT FOUND in CardCollectionModel!");
                    Debug.LogError($"[AchievementManager] Available cards in model:");
                    
                    foreach (var c in collectionController.Model.AllCards)
                    {
                        if (c != null)
                        {
                            Debug.LogError($"  - '{c.CardName}'");
                        }
                    }
                }
            }
            else
            {
                Debug.LogWarning($"[AchievementManager] CardCollectionController not found - card will unlock when collection loads");
            }
            
            Debug.Log($"[AchievementManager] === END UNLOCK SPECIAL CARD ===");
        }

        #endregion

        #region Public API
        
        /// <summary>
        /// Méthode publique pour débloquer le succès Konami Code
        /// Appelée par le KonamiCodeDetector
        /// </summary>
        public void UnlockKonamiCodeAchievement()
        {
            Debug.Log("[AchievementManager] 🎮 UnlockKonamiCodeAchievement called!");
            UnlockAchievement("developpeurs");
        }
        
        /// <summary>
        /// Méthode publique pour vérifier manuellement le succès Rapace Prime
        /// </summary>
        [ContextMenu("Check Rapace Prime Achievement")]
        public void ManualCheckRapacePrime()
        {
            Debug.Log("[AchievementManager] Manual check for Rapace Prime");
            CheckRapacePrimeAchievement();
        }
        
        public void SetTotalCardsInGame(int total)
        {
            totalCardsInGame = total;
        }

        public void ResetRunProgress()
        {
            hasPlayerDiedThisRun = false;
        }
        
        #endregion
    }
}
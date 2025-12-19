using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Gestionnaire de persistance pour les cartes débloquées
    /// Sauvegarde dans PlayerPrefs
    /// </summary>
    public static class CardUnlockManager
    {
        private const string PREFS_KEY = "UnlockedCards";
        private const char SEPARATOR = '|';
        
        #region Save/Load
        
        /// <summary>
        /// Sauvegarde les cartes débloquées dans PlayerPrefs
        /// </summary>
        public static void SaveUnlockedCards(List<string> unlockedCardNames)
        {
            string data = string.Join(SEPARATOR.ToString(), unlockedCardNames);
            PlayerPrefs.SetString(PREFS_KEY, data);
            PlayerPrefs.Save();
            
            Debug.Log($"[CardUnlockManager] Saved {unlockedCardNames.Count} unlocked cards: {data}");
        }
        
        /// <summary>
        /// Charge les cartes débloquées depuis PlayerPrefs
        /// </summary>
        public static List<string> LoadUnlockedCards()
        {
            List<string> unlockedCards = new List<string>();
            
            if (PlayerPrefs.HasKey(PREFS_KEY))
            {
                string data = PlayerPrefs.GetString(PREFS_KEY);
                
                if (!string.IsNullOrEmpty(data))
                {
                    string[] cards = data.Split(SEPARATOR);
                    unlockedCards.AddRange(cards);
                    
                    Debug.Log($"[CardUnlockManager] Loaded {unlockedCards.Count} unlocked cards: {data}");
                }
            }
            else
            {
                Debug.Log("[CardUnlockManager] No saved data found");
            }
            
            return unlockedCards;
        }
        
        #endregion
        
        #region Unlock Card
        
        /// <summary>
        /// Débloque une carte et sauvegarde
        /// </summary>
        public static void UnlockCard(string cardName)
        {
            List<string> unlockedCards = LoadUnlockedCards();
            
            if (!unlockedCards.Contains(cardName))
            {
                unlockedCards.Add(cardName);
                SaveUnlockedCards(unlockedCards);
                
                Debug.Log($"[CardUnlockManager] Card unlocked and saved: {cardName}");
            }
            else
            {
                Debug.Log($"[CardUnlockManager] Card already unlocked: {cardName}");
            }
        }
        
        /// <summary>
        /// Vérifie si une carte est débloquée
        /// </summary>
        public static bool IsCardUnlocked(string cardName)
        {
            List<string> unlockedCards = LoadUnlockedCards();
            return unlockedCards.Contains(cardName);
        }
        
        #endregion
        
        #region Reset
        
        /// <summary>
        /// Reset toutes les cartes débloquées (DEBUG)
        /// </summary>
        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(PREFS_KEY);
            PlayerPrefs.Save();
            Debug.Log("[CardUnlockManager] All unlocked cards reset");
        }
        
        #endregion
    }
}
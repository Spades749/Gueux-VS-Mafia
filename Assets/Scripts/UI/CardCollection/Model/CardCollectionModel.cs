using System;
using System.Collections.Generic;
using System.Linq;
using Cartes;
using Core;
using UnityEngine;

namespace UI.CardCollection.Model
{
    /// <summary>
    /// Model pour la collection de cartes
    /// MODIFIE : Ajout du tracking des cartes debloquees pour les succes
    /// </summary>
    public class CardCollectionModel
    {
        #region Events
        
        public event Action OnCollectionChanged;
        public event Action<int, int> OnProgressChanged;
        public event Action<string> OnCardUnlocked;
        
        #endregion

        #region Enums
        
        public enum FilterType
        {
            All,
            Unlocked,
            Locked
        }

        public enum SortType
        {
            Name,
            Damage,
            Unlock
        }
        
        #endregion

        #region Fields
        
        private List<CardData> allCards;
        private FilterType currentFilter;
        private SortType currentSort;
        
        #endregion

        #region Properties
        
        public List<CardData> AllCards => allCards;
        public FilterType CurrentFilter => currentFilter;
        public SortType CurrentSort => currentSort;
        
        #endregion

        #region Constructor

        public CardCollectionModel(List<CardData> cards)
        {
            allCards = new List<CardData>(cards);
            currentFilter = FilterType.All;
            currentSort = SortType.Name;
            
            LoadUnlockedCardsFromPrefs();
        }

        #endregion

        #region Persistence (NOUVEAU)

        /// <summary>
        /// Charge les cartes débloquées depuis PlayerPrefs et met à jour les CardData
        /// </summary>
        private void LoadUnlockedCardsFromPrefs()
        {
            List<string> unlockedCardNames = CardUnlockManager.LoadUnlockedCards();
    
            foreach (string cardName in unlockedCardNames)
            {
                CardData card = GetCard(cardName);
        
                if (card != null)
                {
                    // IMPORTANT : Modifier le ScriptableObject en runtime (valable uniquement en mémoire)
                    card.SetUnlocked(true);
                    Debug.Log($"[CardCollectionModel] Loaded unlocked card: {cardName}");
                }
            }
    
            Debug.Log($"[CardCollectionModel] Loaded {unlockedCardNames.Count} unlocked cards from PlayerPrefs");
        }

        #endregion

        #region Filtering
        
        /// <summary>
        /// Applique un filtre
        /// </summary>
        public void SetFilter(FilterType filter)
        {
            currentFilter = filter;
            OnCollectionChanged?.Invoke();
        }

        /// <summary>
        /// Recupere les cartes filtrees
        /// </summary>
        public List<CardData> GetFilteredCards()
        {
            List<CardData> filtered = new List<CardData>();

            switch (currentFilter)
            {
                case FilterType.All:
                    filtered = new List<CardData>(allCards);
                    break;

                case FilterType.Unlocked:
                    filtered = allCards.Where(c => c.IsUnlocked).ToList();
                    break;

                case FilterType.Locked:
                    filtered = allCards.Where(c => !c.IsUnlocked).ToList();
                    break;
            }

            return ApplySort(filtered);
        }
        
        #endregion

        #region Sorting
        
        /// <summary>
        /// Applique un tri
        /// </summary>
        public void SetSort(SortType sort)
        {
            currentSort = sort;
            OnCollectionChanged?.Invoke();
        }

        /// <summary>
        /// Trie une liste de cartes
        /// </summary>
        private List<CardData> ApplySort(List<CardData> cards)
        {
            switch (currentSort)
            {
                case SortType.Name:
                    return cards.OrderBy(c => c.CardName).ToList();

                case SortType.Damage:
                    return cards.OrderByDescending(c => c.Damage).ToList();

                case SortType.Unlock:
                    return cards.OrderByDescending(c => c.IsUnlocked).ToList();

                default:
                    return cards;
            }
        }
        
        #endregion

        #region Progress
        
        /// <summary>
        /// Compte les cartes debloquees
        /// </summary>
        public int GetUnlockedCount()
        {
            return allCards.Count(c => c.IsUnlocked);
        }

        /// <summary>
        /// Compte le total de cartes
        /// </summary>
        public int GetTotalCount()
        {
            return allCards.Count;
        }

        /// <summary>
        /// Calcule le pourcentage de progression
        /// </summary>
        public float GetProgressPercentage()
        {
            if (allCards.Count == 0) return 0f;
            return (float)GetUnlockedCount() / allCards.Count;
        }
        
        #endregion

        #region Card Access
        
        /// <summary>
        /// Recupere une carte par nom
        /// </summary>
        public CardData GetCard(string cardName)
        {
            return allCards.FirstOrDefault(c => c.CardName == cardName);
        }
        
        #endregion

        #region Card Unlock
        
        /// <summary>
        /// Débloquer une carte manuellement
        /// </summary>
        public void UnlockCard(string cardName)
        {
            CardData card = GetCard(cardName);
    
            if (card != null && !card.IsUnlocked)
            {
                // Modifier le ScriptableObject en mémoire
                card.SetUnlocked(true);
        
                // NOUVEAU : Sauvegarder dans PlayerPrefs
                CardUnlockManager.UnlockCard(cardName);
        
                Debug.Log($"[CardCollectionModel] Card unlocked: {cardName}");
        
                // Notifier
                OnCardUnlocked?.Invoke(cardName);
                OnCollectionChanged?.Invoke();
                OnProgressChanged?.Invoke(GetUnlockedCount(), GetTotalCount());
        
                // Notifier l'AchievementManager
                if (Core.AchievementManager.Instance != null)
                {
                    Core.AchievementManager.Instance.OnCardUnlocked(cardName);
                }
            }
        }

        /// <summary>
        /// Ajouter une nouvelle carte speciale (Benjamin, Polyshkow)
        /// </summary>
        public void AddSpecialCard(CardData newCard)
        {
            if (newCard == null) return;
            
            if (allCards.Any(c => c.CardName == newCard.CardName))
            {
                Debug.LogWarning($"[CardCollectionModel] Card {newCard.CardName} already exists!");
                return;
            }
            
            allCards.Add(newCard);
            
            Debug.Log($"[CardCollectionModel] Special card added: {newCard.CardName}");
            
            // Notifier
            OnCollectionChanged?.Invoke();
            OnProgressChanged?.Invoke(GetUnlockedCount(), GetTotalCount());
            
            if (newCard.IsUnlocked)
            {
                OnCardUnlocked?.Invoke(newCard.CardName);
                
                if (Core.AchievementManager.Instance != null)
                {
                    Core.AchievementManager.Instance.OnCardUnlocked(newCard.CardName);
                }
            }
        }
        
        #endregion
    }
}
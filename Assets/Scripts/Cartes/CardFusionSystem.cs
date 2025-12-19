using System;
using Cartes.Controller;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Cartes
{
    /// <summary>
    /// Systeme de fusion de cartes par drag & drop
    /// </summary>
    public class CardFusionSystem : MonoBehaviour, IDropHandler
    {
        #region Events
    
        public static event Action<string, string, string> OnFusionComplete; // card1, card2, result
    
        #endregion

        #region Serialized Fields
    
        [Header("Fusion Recipes")]
        [SerializeField] private CardController fusionResultPrefab;
    
        [Header("Audio")]
        [SerializeField] private AudioClip fusionSound;
    
        #endregion

        #region Drop Handler
    
        public void OnDrop(PointerEventData eventData)
        {
            GameObject droppedCard = eventData.pointerDrag;
        
            if (droppedCard == null) return;
        
            CardController droppedController = droppedCard.GetComponent<CardController>();
            CardController thisController = GetComponent<CardController>();
        
            if (droppedController == null || thisController == null) return;
        
            // Obtenir les noms des cartes
            string card1Name = droppedController.GetModel()?.Name;
            string card2Name = thisController.GetModel()?.Name;
        
            if (string.IsNullOrEmpty(card1Name) || string.IsNullOrEmpty(card2Name)) return;
        
            // Verifier si c'est une fusion valide
            string fusionResult = CheckFusion(card1Name, card2Name);
        
            if (!string.IsNullOrEmpty(fusionResult))
            {
                ExecuteFusion(droppedCard, gameObject, fusionResult, card1Name, card2Name);
            }
        }
    
        #endregion

        #region Fusion Logic
    
        /// <summary>
        /// Verifie si deux cartes peuvent fusionner
        /// </summary>
        private string CheckFusion(string card1, string card2)
        {
            // Polish + Cow = Polyshkow
            if ((card1 == "Polish" && card2 == "Cow") || (card1 == "Cow" && card2 == "Polish"))
            {
                return "Paulyshkow";
            }
        
            // Polosh (typo possible) + Cow = Polyshkow
            if ((card1 == "Polosh" && card2 == "Cow") || (card1 == "Cow" && card2 == "Polosh"))
            {
                return "Paulyshkow";
            }
        
            // Ajouter d'autres recettes ici
        
            return null;
        }

        /// <summary>
        /// Execute la fusion
        /// </summary>
        private void ExecuteFusion(GameObject card1, GameObject card2, string resultName, string card1Name, string card2Name)
        {
            Debug.Log($"[CardFusionSystem] Fusion: {card1Name} + {card2Name} = {resultName}");
        
            // Jouer le son
            PlayFusionSound();
        
            // Creer la carte resultante
            CreateFusionResult(card2.transform.parent, resultName);
        
            // Detruire les cartes fusionnees
            Destroy(card1);
            Destroy(card2);
        
            // Notifier l'achievement manager
            OnFusionComplete?.Invoke(card1Name, card2Name, resultName);
        }

        /// <summary>
        /// Cree la carte resultante de la fusion
        /// </summary>
        private void CreateFusionResult(Transform parent, string cardName)
        {
            if (fusionResultPrefab == null)
            {
                Debug.LogError("[CardFusionSystem] Fusion result prefab is NULL!");
                return;
            }
        
            CardController newCard = Instantiate(fusionResultPrefab, parent);
        
            // Obtenir les stats de la carte fusionnee
            CardFusionStats stats = GetFusionStats(cardName);
        
            // Initialiser la carte
            newCard.Init(stats.Name, stats.AttackName, stats.Damage, stats.SpriteName);
        
            Debug.Log($"[CardFusionSystem] Created fusion card: {cardName}");
        }

        /// <summary>
        /// Obtient les stats d'une carte fusionnee
        /// </summary>
        private CardFusionStats GetFusionStats(string cardName)
        {
            switch (cardName)
            {
                case "Paulyshkow":
                    return new CardFusionStats(
                        "Paulyshkow",
                        "Fusion Attack",
                        9999, // Degats combines
                        "Paulyshkow"
                    );
            
                default:
                    return new CardFusionStats(cardName, "Unknown Attack", 10, cardName);
            }
        }

        /// <summary>
        /// Joue le son de fusion
        /// </summary>
        private void PlayFusionSound()
        {
            if (fusionSound != null && Audio.AudioManager.Instance != null)
            {
                // Jouer le son via l'AudioManager
                // AudioManager.Instance.PlaySFX(fusionSound);
            }
        }
    
        #endregion

        #region Structs
    
        private struct CardFusionStats
        {
            public string Name;
            public string AttackName;
            public int Damage;
            public string SpriteName;

            public CardFusionStats(string name, string attackName, int damage, string spriteName)
            {
                Name = name;
                AttackName = attackName;
                Damage = damage;
                SpriteName = spriteName;
            }
        }
    
        #endregion
    }
}

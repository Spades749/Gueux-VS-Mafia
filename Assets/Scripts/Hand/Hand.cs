using Cartes;
using Cartes.Controller;
using Fight;
using UI.CardCollection;
using UnityEngine;

namespace Hand
{
    public class Main : MonoBehaviour
    {
        [SerializeField] private CardController _card;
        [SerializeField] private CardCollectionConfig _cards;
    
        void Start()
        {
            CardDropFight.EDropCard += NewCard;
            CardFusionSystem.OnFusionComplete += NewCard;

            for (int i = 0; i < 5; i++)
            {
                NewCard();
            }
        }

        private void OnDestroy()
        {
            CardDropFight.EDropCard -= NewCard;
        }

        void NewCard(string x, string y, string z)
        {
            NewCard();
        }

        private void NewCard()
        {
            int random = Random.Range(0, _cards.AllCards.Count);

            CardData cardData = _cards.AllCards[random];
        
            if (!cardData.IsUnlocked)
            { 
                NewCard();
                return;
            }

            CardController cardInstance = Instantiate(_card, transform);
            cardInstance.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
        }
    }
}
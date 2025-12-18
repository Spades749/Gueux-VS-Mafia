using UI.CardCollection;
using UnityEngine;

public class Main : MonoBehaviour
{
    [SerializeField] private CardController _card;
    [SerializeField] private CardCollectionConfig _cards;
    void Start()
    {
        CardDropFight.EDropCard += NewCard;

        for (int i = 0; i < 5; i++)
        {
            NewCard();
        }
    }

    private void OnDestroy()
    {
        CardDropFight.EDropCard -= NewCard;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void NewCard()
    {
        int random = Random.Range(0, _cards.AllCards.Count);

        CardData cardData = _cards.AllCards[random];
        if (cardData.CardName == "Paulyshkow"){
            NewCard();
            return;
        }

        CardController cardInstance = Instantiate(_card, transform);
        cardInstance.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
    }
}

using UnityEngine;

public class Main : MonoBehaviour
{
    [SerializeField] private CardController _card;
    [SerializeField] private CardData[] _cards;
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
        int random = Random.Range(0, _cards.Length);

        CardController cardInstance = Instantiate(_card, transform);

        CardData cardData = _cards[random];
        cardInstance.Init(cardData.CardName, cardData.AttackName, cardData.Damage, cardData.CardName);
    }
}

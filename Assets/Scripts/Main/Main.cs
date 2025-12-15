using UnityEngine;

public class Main : MonoBehaviour
{
    [SerializeField] private Card _card;

    void Start()
    {
        CardDropFight.EDropCard += NewCard;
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
        //GameObject card = Instantiate(_card, transform);
        //card.transform.SetAsLastSibling();

        Card cardInstance = Instantiate(_card, transform);
        cardInstance.Init("Le Maitre Canidé", "Spas 12", 12, "grokon");
    }
}

using UnityEngine;
using UnityEngine.UI;

public class PlayerSpriteChange : MonoBehaviour
{
    [SerializeField] private Image _sprite;

    void Start()
    {
        CardDropFight.EAttack += ChangeSprite;

    }

    private void OnDestroy()
    {
        CardDropFight.EAttack -= ChangeSprite;
    }

    private void ChangeSprite(CardController card)
    {
        _sprite.sprite = card.Sprite;
    }

}

using Cartes.Controller;
using Fight;
using UnityEngine;
using UnityEngine.UI;

namespace Player.Vue
{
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
}

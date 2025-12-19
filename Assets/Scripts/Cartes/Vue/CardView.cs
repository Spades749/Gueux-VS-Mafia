using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Cartes.Vue
{
    public class CardView : MonoBehaviour
    {
        [SerializeField] private SpriteAtlas _atlasSprites;
        [SerializeField] private TMP_Text _tName;
        [SerializeField] private TMP_Text _tAtkName;
        [SerializeField] private TMP_Text _tDamage;
        [SerializeField] private Image _sprite;

        public Sprite CurrentSprite => _sprite.sprite;

        public void UpdateDisplay(string name, string atkName, int damage, string spriteName)
        {
            _tName.text = name;
            _tAtkName.text = atkName;
            _tDamage.text = damage.ToString();
            _sprite.sprite = _atlasSprites.GetSprite(spriteName);
        }
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Cartes.Model
{
    public class Card : MonoBehaviour
    {
        private string _name;
        private string _atkName;
        private int _damage;

        [SerializeField] SpriteAtlas _atlasSprites;

        [SerializeField] TMP_Text _tName;
        [SerializeField] TMP_Text _tAtkName;
        [SerializeField] TMP_Text _tDamage;
        [SerializeField] Image _sprite;

        public int Damage { get { return _damage; } }

        public Sprite Sprite { get { return _sprite.sprite;  } }

        public void Init(string name, string atkName, int damage, string sprite)
        {
            _name = name;
            _atkName = atkName;
            _damage = damage;
            _sprite.sprite = _atlasSprites.GetSprite(sprite); ;

            _tName.text = _name;
            _tAtkName.text = _atkName;
            _tDamage.text = _damage.ToString();
        }

        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}

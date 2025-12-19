using Cartes.Model;
using Cartes.Vue;
using UnityEngine;

namespace Cartes.Controller
{
    public class CardController : MonoBehaviour
    {
        private CardModel _model;
        private CardView _view;

        public int Damage => _model?.Damage ?? 10;
        public Sprite Sprite => _view?.CurrentSprite;

        private void Awake()
        {
            _view = GetComponent<CardView>();
        }

        public void Init(string name, string atkName, int damage, string spriteName)
        {
            _model = new CardModel(name, atkName, damage, spriteName);
            _view.UpdateDisplay(_model.Name, _model.AtkName, _model.Damage, _model.SpriteName);
        }

        public CardModel GetModel()
        {
            return _model;
        }
    }
}
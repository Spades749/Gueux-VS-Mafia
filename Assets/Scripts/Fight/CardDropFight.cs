using System;
using AtK_Animation.Controller;
using Cartes.Controller;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Fight
{
    public class CardDropFight : MonoBehaviour, IDropHandler
    {
        public static event Action EDropCard;
        public static event Action<CardController> EAttack;

        [SerializeField] AnimationController _animationObject;

        public void OnDrop(PointerEventData eventData)
        {
            GameObject dropped = eventData.pointerDrag;
            CardController card = dropped.GetComponent<CardController>();

            EDropCard?.Invoke();
            EAttack?.Invoke(card);

            AnimationController anim = Instantiate(_animationObject, transform);
            anim.Initialized(card.Damage.ToString());


            Destroy(dropped);
        }
    }
}

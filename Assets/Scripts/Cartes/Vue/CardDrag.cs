using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Cartes.Vue
{
    public class CardDrag : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        private Transform _parentAfterDrag;
        [SerializeField] Image image;
        public Transform ParentAfterDrag
        {
            get { return _parentAfterDrag; }
            set { _parentAfterDrag = value; }
        }

        public static event Action<bool> IsDragged;

        public void OnBeginDrag(PointerEventData eventData)
        {
            _parentAfterDrag = transform.parent;
            transform.SetParent(transform.root);
            transform.SetAsLastSibling();
            image.raycastTarget = false;

            IsDragged?.Invoke(true);
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = Input.mousePosition;
            transform.localScale = new Vector3(.75f, .75f, .75f);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            transform.localScale = Vector3.one;
            transform.SetParent(_parentAfterDrag);
            image.raycastTarget = true;

            IsDragged?.Invoke(false);
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

namespace Cartes.Vue
{
    public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float hoverOffsetY = 50f;
        [SerializeField] private float moveSpeed = 10f;

        Vector3 basePos;
        Vector3 targetPos;

        bool _isDragged;

        void Awake()
        {
            basePos = transform.localPosition;
            targetPos = basePos;
            _isDragged = false;
            CardDrag.IsDragged += IsDragged;
        }

        private void OnDestroy()
        {
            CardDrag.IsDragged -= IsDragged;
        }

        private void IsDragged(bool value)
        {
            _isDragged = value;
        }

        void Update()
        {
            //int _bugOffset = 50;

            //if (_isDragged) return;

            //Vector3 newPosition = transform.localPosition;
            //newPosition.y = Mathf.Lerp(
            //    transform.localPosition.y,
            //    targetPos.y + _bugOffset,
            //    moveSpeed * Time.deltaTime
            //);
            //transform.localPosition = newPosition;

        }


        public void OnPointerEnter(PointerEventData eventData)
        {
            //targetPos = basePos + new Vector3(0f, hoverOffsetY, 0f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            //targetPos = basePos;
        }
    }
}
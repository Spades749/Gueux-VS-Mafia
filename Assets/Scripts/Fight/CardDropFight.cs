using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Fight
{
    public class CardDropFight : MonoBehaviour, IDropHandler
    {
        public static event Action EAttack;

        public void OnDrop(PointerEventData eventData)
        {
            Debug.Log("DROPPED");
            GameObject dropped = eventData.pointerDrag;
            EAttack?.Invoke();
            Destroy(dropped);
        }
    }
}

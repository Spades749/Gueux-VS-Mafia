using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardDropFight : MonoBehaviour, IDropHandler
{
    public static event Action EDropCard;
    public static event Action<int> EAttack;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        Card card = dropped.gameObject.GetComponent<Card>();
        EDropCard?.Invoke();
        EAttack?.Invoke(card.Damage);
        Destroy(dropped);
    }
}

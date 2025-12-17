using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardDropFight : MonoBehaviour, IDropHandler
{
    public static event Action EDropCard;
    public static event Action<CardController> EAttack;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        CardController card = dropped.GetComponent<CardController>();

        EDropCard?.Invoke();
        EAttack?.Invoke(card);

        Destroy(dropped);
    }
}

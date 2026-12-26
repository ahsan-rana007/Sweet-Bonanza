using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragAbleItem : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("yes");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("yes");
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("yes");
    }
}

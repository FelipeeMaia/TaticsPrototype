using UnityEngine.EventSystems;
using UnityEngine;
using System;

namespace Tactics.Menu
{
    public class MenuButton : MonoBehaviour, IPointerEnterHandler
    {
        public Action<Vector3> OnButtonSelected;

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnButtonSelected?.Invoke(transform.position);
        }
    }
}
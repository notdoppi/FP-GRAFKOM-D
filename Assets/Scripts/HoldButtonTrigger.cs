using UnityEngine;
using UnityEngine.EventSystems;
using System;

namespace Pinball3D
{
    /// <summary>
    /// Helper component for press-and-hold UI buttons (e.g., Launch Plunger, Flippers)
    /// to support full Mouse interaction in addition to Keyboard controls.
    /// </summary>
    public class HoldButtonTrigger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public Action<bool> OnHoldChanged;

        public void OnPointerDown(PointerEventData eventData)
        {
            OnHoldChanged?.Invoke(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            OnHoldChanged?.Invoke(false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnHoldChanged?.Invoke(false);
        }
    }
}

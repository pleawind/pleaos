using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// On a Slider: tells when the mouse button is let go after pressing it (the knob or the bar).
    /// The volume slider plays its test sound then, as in Windows.
    /// </summary>
    public class SliderRelease : MonoBehaviour, IPointerUpHandler
    {
        public event Action Released;

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Released?.Invoke();
        }
    }
}

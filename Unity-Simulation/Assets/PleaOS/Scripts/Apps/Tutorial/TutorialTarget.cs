using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// Put by the tutorial on each thing an arrow points at: says when it is pressed, so the
    /// arrow can go. It changes nothing about the press: where the thing has no press handler of its
    /// own, the press goes on up to its parents as it would have without this (a window's title
    /// bar still brings the window to the front).
    /// </summary>
    public class TutorialTarget : MonoBehaviour, IPointerDownHandler
    {
        public static event Action<GameObject> Pressed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Pressed = null;

        public void OnPointerDown(PointerEventData eventData)
        {
            Pressed?.Invoke(gameObject);

            foreach (var handler in GetComponents<IPointerDownHandler>())
            {
                if (!ReferenceEquals(handler, this)) return; // the thing's own handler took it, as before
            }
            if (transform.parent != null)
                ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.pointerDownHandler);
        }
    }
}

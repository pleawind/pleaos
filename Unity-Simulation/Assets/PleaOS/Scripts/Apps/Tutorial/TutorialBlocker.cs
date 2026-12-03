using System;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// A clear sheet over the desktop, the taskbar and the menus while the tutorial is open:
    /// what the tutorial is not talking about cannot be clicked. Where <see cref="Lets"/> says yes, a click goes through to what is
    /// under it: the tutorial itself, the open windows, and what the current topic points at.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class TutorialBlocker : MonoBehaviour, ICanvasRaycastFilter
    {
        /// <summary>Set by the tutorial: true where a click may go through (screen point, event camera).</summary>
        public Func<Vector2, Camera, bool> Lets;

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            // Valid = the sheet takes the click and nothing under it gets it.
            return Lets == null || !Lets(screenPoint, eventCamera);
        }
    }
}

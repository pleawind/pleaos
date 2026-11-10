using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// What the tray and start backdrops do with the press they catch: the menu is already closed,
    /// and the press goes on to whatever was under the backdrop as a whole click (down, up, click).
    /// The pointer's own release goes to the backdrop, which is gone by then, so without the up
    /// sent here a button under it thinks it is still held and keeps its pressed colour.
    /// </summary>
    public static class BackdropPassThrough
    {
        /// <param name="backdrop">The backdrop itself, skipped.</param>
        /// <param name="menu">The menu's own objects, skipped.</param>
        /// <param name="isOpener">The button that opens the menu: a click on it was only to close the menu, nothing is passed on.</param>
        public static void Forward(PointerEventData eventData, GameObject backdrop, Transform menu, Func<GameObject, bool> isOpener)
        {
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            foreach (var result in results)
            {
                var target = result.gameObject;
                if (target == backdrop) continue;
                if (menu != null && target.transform.IsChildOf(menu)) continue;
                if (isOpener != null && isOpener(target)) return;

                var pressed = ExecuteEvents.ExecuteHierarchy(target, eventData, ExecuteEvents.pointerDownHandler);
                if (pressed != null) ExecuteEvents.Execute(pressed, eventData, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.ExecuteHierarchy(target, eventData, ExecuteEvents.pointerClickHandler);
                return;
            }
        }
    }
}

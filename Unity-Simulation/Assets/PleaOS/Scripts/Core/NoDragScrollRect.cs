using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// A scroll area that does not move when it is dragged (2026-12-01, user: "no scrolling by holding the button, the
    /// wheel and the scrollbar are there"). Everything else is the ScrollRect's: the wheel, the scrollbar, the clamping.
    /// A blocker on the content (the shared NoDragScroll) misses every drag that starts on something that takes no
    /// clicks, the tutorial's text for one: the drag went through it to the ScrollRect. This one cannot be dragged at all.
    /// </summary>
    public class NoDragScrollRect : ScrollRect
    {
        public override void OnInitializePotentialDrag(PointerEventData eventData) { }

        public override void OnBeginDrag(PointerEventData eventData) { }

        public override void OnDrag(PointerEventData eventData) { }

        public override void OnEndDrag(PointerEventData eventData) { }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// The bottom-right corner a window is resized by. As in Windows: the cursor is a
    /// double arrow over it and while it is dragged; the window's left and top edges stay put and its
    /// corner follows the cursor (not the mouse's movement, so it stays under it whatever the canvas
    /// scale); its bottom edge stops at the taskbar and its right edge at the screen's, and the cursor
    /// is drawn no lower than the taskbar's top line meanwhile, so the window can always be grabbed again. The corner
    /// sits right on the cursor's tip: at the taskbar, the window's bottom edge, the cursor and the line meet.
    /// </summary>
    public class WindowResizer : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform windowRect;
        [SerializeField] private Vector2 minSize = new Vector2(300f, 200f);
        [SerializeField] private Vector2 maxSize = new Vector2(1920f, 1020f);

        public Vector2 MinSize
        {
            get => minSize;
            set => minSize = value;
        }

        public Vector2 MaxSize
        {
            get => maxSize;
            set => maxSize = value;
        }

        private Window windowComponent;
        private bool resizing;
        // The window's edges that stay put (window's parent's units).
        private float left, top;

        private bool CanResize => windowRect != null && (windowComponent == null || windowComponent.Resizable);

        private void Awake()
        {
            if (windowRect == null)
                windowRect = GetComponentInParent<RectTransform>();

            windowComponent = windowRect.GetComponent<Window>();
        }

        private void OnDisable()
        {
            OsCursor.Exit(this);
            StopResizing();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Bring the window to the front when clicked
            if (windowComponent != null)
            {
                windowComponent.RaiseByClick();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (CanResize) OsCursor.Enter(this, OsCursor.Shape.ResizeDiagonal, eventData);
        }

        public void OnPointerExit(PointerEventData eventData) => OsCursor.Exit(this);

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!CanResize || !Pointer(eventData, out _)) return;

            if (windowComponent != null)
            {
                // Still sliding from a maximise or restore: it starts from where that ends.
                windowComponent.FinishSizing();
                // A snapped window resized by hand comes free; the new size becomes its own size
                windowComponent.KeepCurrentSize();
            }

            var size = windowRect.rect.size;
            var pivot = windowRect.pivot;
            var at = windowRect.anchoredPosition;
            left = at.x - size.x * pivot.x;
            top = at.y + size.y * (1f - pivot.y);

            resizing = true;
            OsCursor.Held = OsCursor.Shape.ResizeDiagonal;
            // Drawn no lower than the taskbar's top line meanwhile, so it does not shake when pushed against it.
            if (windowRect.parent is RectTransform area) OsCursor.SetFloor(area, -Window.Desktop.y * 0.5f + Window.TaskbarHeight);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!resizing) return;
            if (!Pointer(eventData, out var point)) return;

            // The screen's right edge and the taskbar's top, in the window's parent's units (centred 1920 x 1080).
            float screenRight = Window.Desktop.x * 0.5f;
            float taskbarTop = -Window.Desktop.y * 0.5f + Window.TaskbarHeight;

            // The corner on the cursor's tip; the few pixels it was grabbed inside the corner are dropped.
            var corner = point;
            // Never smaller than its minimum, even where that means past an edge (it was there already).
            float widest = Mathf.Min(maxSize.x, Mathf.Max(minSize.x, screenRight - left));
            float tallest = Mathf.Min(maxSize.y, Mathf.Max(minSize.y, top - taskbarTop));
            var size = new Vector2(
                Mathf.Clamp(corner.x - left, minSize.x, widest),
                Mathf.Clamp(top - corner.y, minSize.y, tallest));

            var pivot = windowRect.pivot;
            windowRect.sizeDelta = size;
            windowRect.anchoredPosition = new Vector2(left + size.x * pivot.x, top - size.y * (1f - pivot.y));
        }

        public void OnEndDrag(PointerEventData eventData) => StopResizing();

        private void StopResizing()
        {
            if (!resizing) return;
            resizing = false;
            if (OsCursor.Held == OsCursor.Shape.ResizeDiagonal) OsCursor.Held = null;
            OsCursor.ClearFloor();
        }

        /// <summary>The cursor, in the window's anchoredPosition plane.</summary>
        private bool Pointer(PointerEventData eventData, out Vector2 point)
        {
            var area = windowRect.parent as RectTransform;
            point = default;
            return area != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, eventData.position, eventData.pressEventCamera, out point);
        }
    }
}

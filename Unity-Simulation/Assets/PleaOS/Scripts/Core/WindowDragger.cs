using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// Dragging by the title bar. As in Windows: if the cursor reaches the left/right edge
    /// the window snaps to that half, the top edge maximizes it; before release the target
    /// is shown as a translucent box. A snapped window dragged away returns to its own size.
    /// Double-clicking the title bar maximizes or restores a resizable window. Only two clicks that
    /// stood still count (dragging a window soon after a click must not maximize it): a click that
    /// ended a drag starts nothing, and the second click must land near the first.
    /// </summary>
    public class WindowDragger : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        [SerializeField] private RectTransform targetWindow;
        [SerializeField] private Window window;

        [Header("Snap")]
        [Tooltip("Snaps when the cursor gets this close to an edge (canvas units, desktop 1920×1080).")]
        [SerializeField] private float snapEdge = 8f;
        [SerializeField] private Color previewColor = new Color(1f, 1f, 1f, 0.18f);

        [Header("Keep On Screen")]
        [Tooltip("How much of the window stays on screen when it is pushed out sideways, as in Windows.")]
        [SerializeField] private float minVisible = 100f;

        [Header("Double Click")]
        [Tooltip("Seconds between the two clicks of a double click.")]
        [SerializeField] private float doubleClickSeconds = 0.3f;
        [Tooltip("How far apart the two clicks may land, in screen pixels.")]
        [SerializeField] private float doubleClickSlop = 6f;

        private Vector2 offset;
        private bool moving;
        // The frame a drag ended in: the click that comes with its release is no half of a double click.
        // (No pointer-down handler here: it would take the press from the Window, which brings it to the front.)
        private int dragEndedFrame = -1;
        // The last click that stood still; time below zero: none waiting for a second.
        private float lastClickTime = -1f;
        private Vector2 lastClickAt;
        private Window.Snap pending = Window.Snap.None;
        private RectTransform preview;

        private void Awake()
        {
            if (targetWindow == null)
                targetWindow = GetComponentInParent<RectTransform>();

            if (window == null && targetWindow != null)
                window = targetWindow.GetComponent<Window>();
        }

        private void OnDisable()
        {
            moving = false;
            pending = Window.Snap.None;
            ShowPreview(Window.Snap.None);
        }

        private void OnDestroy()
        {
            if (preview != null) Destroy(preview.gameObject);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            lastClickTime = -1f;
            moving = false;
            if (targetWindow == null || !Pointer(eventData, out var grab)) return;
            moving = true;

            // Still sliding from a maximise or restore: the drag starts from where it ends.
            if (window != null) window.FinishSizing();
            if (window != null && window.Snapped != Window.Snap.None) window.RestoreUnder(grab);

            offset = targetWindow.anchoredPosition - grab;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!moving || !Pointer(eventData, out var point)) return;

            // Follows the cursor itself rather than the delta: the window stays under it even when the canvas scales.
            targetWindow.anchoredPosition = KeepOnScreen(point + offset);

            pending = window != null && window.Resizable ? SnapAt(point) : Window.Snap.None;
            ShowPreview(pending);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            dragEndedFrame = Time.frameCount;
            if (!moving) return;
            moving = false;

            ShowPreview(Window.Snap.None);
            if (pending != Window.Snap.None) window.SnapTo(pending);
            pending = Window.Snap.None;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;

            // The release of a drag (the click may come just before or just after the drag's end):
            // neither the first nor the second click of a double click.
            if (eventData.dragging || moving || Time.frameCount == dragEndedFrame)
            {
                lastClickTime = -1f;
                return;
            }

            float now = Time.unscaledTime;
            bool second = lastClickTime >= 0f
                && now - lastClickTime <= doubleClickSeconds
                && (eventData.position - lastClickAt).sqrMagnitude <= doubleClickSlop * doubleClickSlop;
            if (!second)
            {
                lastClickTime = now;
                lastClickAt = eventData.position;
                return;
            }

            lastClickTime = -1f;
            // Fixed-size windows (the Error window) stay as they are, as with snapping.
            if (window != null && window.Resizable) window.ToggleMaximize();
        }

        /// <summary>
        /// As in Windows: a window can hang off the side of the screen, but never all of it, and its
        /// title bar stays between the top of the screen and the taskbar, so it can always be
        /// grabbed and pulled back. Windows are centre-pivoted on the 1920×1080 desktop.
        /// </summary>
        private Vector2 KeepOnScreen(Vector2 position)
        {
            var size = targetWindow.rect.size;
            float titleBar = ((RectTransform)transform).rect.height;

            float halfWidth = Window.Desktop.x * 0.5f;
            float top = Window.Desktop.y * 0.5f;
            float taskbarTop = -Window.Desktop.y * 0.5f + Window.TaskbarHeight;

            float visible = Mathf.Min(minVisible, size.x);
            position.x = Mathf.Clamp(position.x,
                -halfWidth + visible - size.x * 0.5f,
                halfWidth - visible + size.x * 0.5f);

            // Window top no higher than the screen's top; title bar's bottom no lower than the taskbar.
            position.y = Mathf.Clamp(position.y,
                taskbarTop + titleBar - size.y * 0.5f,
                top - size.y * 0.5f);

            return position;
        }

        /// <summary>The cursor, in the window's anchoredPosition plane.</summary>
        private bool Pointer(PointerEventData eventData, out Vector2 point)
        {
            var area = targetWindow.parent as RectTransform;
            point = default;
            return area != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, eventData.position, eventData.pressEventCamera, out point);
        }

        private Window.Snap SnapAt(Vector2 point)
        {
            if (point.y >= Window.Desktop.y * 0.5f - snapEdge) return Window.Snap.Maximized;
            if (point.x <= -Window.Desktop.x * 0.5f + snapEdge) return Window.Snap.Left;
            if (point.x >= Window.Desktop.x * 0.5f - snapEdge) return Window.Snap.Right;
            return Window.Snap.None;
        }

        private void ShowPreview(Window.Snap target)
        {
            if (target == Window.Snap.None)
            {
                if (preview != null) preview.gameObject.SetActive(false);
                return;
            }

            if (preview == null) BuildPreview();

            var area = Window.SnapRect(target);
            preview.sizeDelta = area.size;
            preview.anchoredPosition = area.center;

            if (!preview.gameObject.activeSelf)
            {
                preview.gameObject.SetActive(true);
                // Right under the dragged window: above the other windows, behind this one.
                preview.SetAsLastSibling();
                targetWindow.SetAsLastSibling();
            }
        }

        private void BuildPreview()
        {
            var go = new GameObject("Snap Preview", typeof(RectTransform), typeof(Image));
            preview = (RectTransform)go.transform;
            preview.SetParent(targetWindow.parent, false);
            preview.anchorMin = preview.anchorMax = preview.pivot = new Vector2(0.5f, 0.5f);

            var image = go.GetComponent<Image>();
            image.color = previewColor;
            image.raycastTarget = false;
        }
    }
}

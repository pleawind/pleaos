using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// PleaOS's own cursor, drawn inside the OS, so the OS decides how it looks and when it is
    /// gone. Keeps itself the last child of the OS canvas, so it is drawn over everything (the
    /// lock screen moves itself to the front too); takes no clicks.
    /// <para>A click on the screen takes the mouse (the real cursor hides and stays inside the
    /// window, this arrow follows it), Esc gives it back to the computer.</para>
    /// <para>Its shape changes as in Windows: a double arrow over a window's resize corner and for as
    /// long as that corner is dragged, an I-beam over a place to type (<see cref="CursorShape"/>).</para>
    /// </summary>
    public class OsCursor : MonoBehaviour
    {
        public enum Shape { Arrow, ResizeDiagonal, Text }

        [Tooltip("The arrow; its pivot is the tip. Its image takes the other shapes' pictures too.")]
        [SerializeField] private RectTransform arrow;

        [Header("Other shapes (their pivot is their middle)")]
        [Tooltip("Over a window's bottom-right resize corner, and while it is dragged.")]
        [SerializeField] private Sprite resizeDiagonal;
        [SerializeField] private Vector2 resizeDiagonalSize = new(32f, 32f);
        [Tooltip("Over a place to type (a text field).")]
        [SerializeField] private Sprite text;
        [SerializeField] private Vector2 textSize = new(16f, 32f);

        /// <summary>No cursor at all, e.g. while the computer is off or starting.</summary>
        public static bool Hidden { get; set; }

        /// <summary>The OS has the mouse (a click took it, Esc gives it back).</summary>
        public static bool Captured { get; private set; }

        /// <summary>A shape kept whatever is under the cursor, e.g. while a window is being resized. Null: none.</summary>
        public static Shape? Held { get; set; }

        // A line the drawn cursor does not go below (a window being resized stops at the taskbar): its height in
        // floorSpace's units.
        private static RectTransform floorSpace;
        private static float floorY;

        /// <summary>Until <see cref="ClearFloor"/>, the cursor is drawn no lower than <paramref name="y"/> in <paramref name="space"/>.</summary>
        public static void SetFloor(RectTransform space, float y)
        {
            floorSpace = space;
            floorY = y;
        }

        public static void ClearFloor() => floorSpace = null;

        // What the cursor is over, as the last pointer-enter told it.
        private static Component overOwner;
        private static Shape overShape;
        private static PointerEventData overData;

        private Image arrowImage;
        private Sprite arrowSprite;
        private Vector2 arrowSize, arrowPivot;
        private Shape shown = Shape.Arrow;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Hidden = false;
            Captured = false;
            Held = null;
            floorSpace = null;
            overOwner = null;
            overData = null;
        }

        /// <summary>The cursor came onto <paramref name="owner"/>, which wants <paramref name="shape"/>.</summary>
        public static void Enter(Component owner, Shape shape, PointerEventData data)
        {
            overOwner = owner;
            overShape = shape;
            overData = data;
        }

        /// <summary>The cursor left <paramref name="owner"/>. Something entered since keeps its shape.</summary>
        public static void Exit(Component owner)
        {
            if (overOwner == owner) overOwner = null;
        }

        private void Awake()
        {
            if (arrow == null) return;
            arrowImage = arrow.GetComponent<Image>();
            arrowSprite = arrowImage != null ? arrowImage.sprite : null;
            arrowSize = arrow.sizeDelta;
            arrowPivot = arrow.pivot;
        }

        /// <summary>The shape it should have now.</summary>
        private static Shape Wanted()
        {
            if (Held.HasValue) return Held.Value;
            if (overOwner == null) return Shape.Arrow;
            // Gone or hidden without a pointer-exit (its window closed under the cursor).
            if (!overOwner.gameObject.activeInHierarchy)
            {
                overOwner = null;
                return Shape.Arrow;
            }
            // Something on top of it under the cursor now (another window slid over it).
            var hit = overData != null ? overData.pointerCurrentRaycast.gameObject : null;
            if (hit != null && !hit.transform.IsChildOf(overOwner.transform)) return Shape.Arrow;
            return overShape;
        }

        private void Show(Shape shape)
        {
            if (shape == shown || arrowImage == null) return;
            Sprite sprite = shape switch
            {
                Shape.ResizeDiagonal => resizeDiagonal,
                Shape.Text => text,
                _ => arrowSprite
            };
            // A shape without a picture stays the arrow.
            if (sprite == null) shape = Shape.Arrow;
            shown = shape;
            if (shape == Shape.Arrow)
            {
                arrowImage.sprite = arrowSprite;
                arrow.sizeDelta = arrowSize;
                arrow.pivot = arrowPivot;
                return;
            }
            arrowImage.sprite = sprite;
            arrow.sizeDelta = shape == Shape.Text ? textSize : resizeDiagonalSize;
            arrow.pivot = new Vector2(0.5f, 0.5f);
        }

        private void OnDisable() => Release();

        private void OnApplicationFocus(bool focused)
        {
            // Alt-tab away: the computer gets its cursor back.
            if (!focused) Release();
        }

        private void LateUpdate()
        {
            if (arrow == null) return;
            if (transform.parent != null && transform.GetSiblingIndex() != transform.parent.childCount - 1) transform.SetAsLastSibling();

            Capture();
            // The real cursor shows only while the computer has the mouse, and never while it is hidden.
            bool real = !Captured && !Hidden;
            if (Cursor.visible != real) Cursor.visible = real;

            var area = (RectTransform)transform;
            Vector2 at = default;
            bool show = !Hidden && Captured && TryGetPoint(area, out at);
            if (arrow.gameObject.activeSelf != show) arrow.gameObject.SetActive(show);
            // The shape follows even while it is not drawn, so it is right the moment it shows.
            Show(Wanted());
            if (!show) return;
            if (floorSpace != null)
            {
                // The floor line, carried into this area's units from its bottom-left corner.
                var line = (Vector2)area.InverseTransformPoint(floorSpace.TransformPoint(new Vector2(0f, floorY))) - area.rect.min;
                if (at.y < line.y) at.y = line.y;
            }
            arrow.anchorMin = arrow.anchorMax = Vector2.zero;
            arrow.anchoredPosition = at;
        }

        /// <summary>
        /// Where the cursor's tip is inside <paramref name="area"/>, in its own units from its
        /// bottom-left corner: what an anchoredPosition with both anchors at (0, 0) wants.
        /// </summary>
        public static bool TryGetPoint(RectTransform area, out Vector2 local)
        {
            local = default;
            var mouse = Mouse.current;
            if (area == null || mouse == null) return false;
            var canvas = area.GetComponentInParent<Canvas>();
            if (canvas != null) canvas = canvas.rootCanvas;
            var camera = canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, mouse.position.ReadValue(), camera, out var point)) return false;
            local = point - area.rect.min;
            return true;
        }

        /// <summary>A click on the screen takes the mouse; Esc gives it back.</summary>
        private static void Capture()
        {
            var mouse = Mouse.current;
            var keyboard = Keyboard.current;
            if (Captured)
            {
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Release();
                return;
            }
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
            var p = mouse.position.ReadValue();
            if (p.x < 0f || p.y < 0f || p.x > Screen.width || p.y > Screen.height) return;
            Captured = true;
            Cursor.lockState = CursorLockMode.Confined;
        }

        private static void Release()
        {
            if (!Captured) return;
            Captured = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}

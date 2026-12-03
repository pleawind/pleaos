using UnityEngine;
using UnityEngine.InputSystem;

namespace PleaOS
{
    /// <summary>
    /// PleaOS's own cursor, drawn inside the OS, so the OS decides how it looks and when it is
    /// gone. Keeps itself the last child of the OS canvas, so it is drawn over everything (the
    /// lock screen moves itself to the front too); takes no clicks.
    /// <para>A click on the screen takes the mouse (the real cursor hides and stays inside the
    /// window, this arrow follows it), Esc gives it back to the computer.</para>
    /// </summary>
    public class OsCursor : MonoBehaviour
    {
        [Tooltip("The arrow; its pivot is the tip.")]
        [SerializeField] private RectTransform arrow;

        /// <summary>No cursor at all, e.g. while the computer is off or starting.</summary>
        public static bool Hidden { get; set; }

        /// <summary>The OS has the mouse (a click took it, Esc gives it back).</summary>
        public static bool Captured { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Hidden = false;
            Captured = false;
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
            if (!show) return;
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

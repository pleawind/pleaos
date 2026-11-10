using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// On a menu panel (Start, sound, network): each time it is shown it rises a little and
    /// fades in, as Windows XP's menus do. With <see cref="animateClose"/> it closes the other
    /// way round, sinking and fading out; without, hiding is instant. Controllers open and close
    /// the panel through <see cref="Show"/> and <see cref="Hide"/>; switching it on and off
    /// directly still animates the opening.
    /// </summary>
    public class MenuReveal : MonoBehaviour
    {
        [Tooltip("Seconds to appear, and to go when closing is animated. 0: no animation.")]
        [SerializeField] private float seconds = 0.12f;
        [Tooltip("How far below its place it starts, in units.")]
        [SerializeField] private float rise = 16f;
        [Tooltip("Closing runs the opening backwards. Off: the menu is gone at once.")]
        [SerializeField] private bool animateClose;

        private RectTransform rect;
        private CanvasGroup group;
        private Vector2 home;
        private Coroutine moving;
        // 0 hidden below its place, 1 shown on it.
        private float shown = 1f;

        /// <summary>On screen but going away: it counts as closed.</summary>
        public bool Closing { get; private set; }

        /// <summary>Shows the panel, through its MenuReveal when it has one.</summary>
        public static void Show(GameObject panel)
        {
            var reveal = panel.GetComponent<MenuReveal>();
            if (reveal != null) reveal.Open();
            else panel.SetActive(true);
        }

        /// <summary>Hides the panel, through its MenuReveal when it has one.</summary>
        public static void Hide(GameObject panel)
        {
            var reveal = panel.GetComponent<MenuReveal>();
            if (reveal != null) reveal.Close();
            else panel.SetActive(false);
        }

        /// <summary>Open, and not on its way out.</summary>
        public static bool IsShown(GameObject panel)
        {
            if (!panel.activeSelf) return false;
            var reveal = panel.GetComponent<MenuReveal>();
            return reveal == null || !reveal.Closing;
        }

        public void Open()
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true); // rises in OnEnable
            else if (Closing) Animate(1f);
        }

        public void Close()
        {
            if (!gameObject.activeSelf || Closing) return;
            if (!animateClose || seconds <= 0f || !isActiveAndEnabled)
            {
                gameObject.SetActive(false);
                return;
            }
            Animate(0f);
        }

        private void OnEnable()
        {
            if (seconds <= 0f) return;
            rect = (RectTransform)transform;
            group = UiTween.Group(gameObject);
            home = rect.anchoredPosition;
            shown = 0f;
            Apply();
            Animate(1f);
        }

        // Hidden while still moving: back on its place for next time.
        private void OnDisable()
        {
            if (moving != null) StopCoroutine(moving);
            moving = null;
            Closing = false;
            if (rect == null) return;
            shown = 1f;
            Apply();
        }

        /// <summary>From where it is now to shown (1) or hidden (0); hidden, it switches off at the end.</summary>
        private void Animate(float to)
        {
            if (moving != null) StopCoroutine(moving);
            Closing = to <= 0f;
            float from = shown;
            moving = StartCoroutine(UiTween.Run(seconds * Mathf.Abs(to - from), k =>
            {
                shown = Mathf.Lerp(from, to, k);
                Apply();
                if (k < 1f) return;
                moving = null;
                if (Closing) gameObject.SetActive(false); // back on its place in OnDisable
            }));
        }

        private void Apply()
        {
            rect.anchoredPosition = home + Vector2.down * (rise * (1f - shown));
            group.alpha = shown;
            // On its way out it takes no clicks.
            group.blocksRaycasts = !Closing;
        }
    }
}

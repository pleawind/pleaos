using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace PleaOS
{
    public class Window : MonoBehaviour, IPointerDownHandler
    {
        [Header("Window Info")]
        [SerializeField] private string windowTitle = "Window";
        [SerializeField] private Sprite windowIcon;

        [Header("Resize & Maximize Settings")]
        [SerializeField] private RectTransform rectTransform;

        [Tooltip("Open() opens maximized. Bringing it back from the taskbar keeps the user's size.")]
        [SerializeField] private bool openMaximized;

        [Tooltip("Every time it opens it is back where the scene put it, however far it was dragged before (a message box: the error window, the power note).")]
        [SerializeField] private bool openAtHome;
        private Vector2 home;
        private bool homeKnown;

        [Tooltip("When off the size never changes: no edge snapping, no maximize, no corner resize. It only moves (like the error window).")]
        [SerializeField] private bool resizable = true;

        public bool Resizable => resizable;

        [Tooltip("When off the window cannot be minimised, from the taskbar or its own button. Only moving it away gets rid of it.")]
        [SerializeField] private bool minimizable = true;

        public bool Minimizable { get => minimizable; set => minimizable = value; }

        [Tooltip("Runs when the window is closed (not minimised): the app inside starts over next time, e.g. resetting its state.")]
        [SerializeField] private UnityEvent closed = new UnityEvent();

        [Tooltip("System sound played when Open() brings the window up (not when it is already open), e.g. the error sound on the Error window. Empty = silent.")]
        [SerializeField] private AudioClip openSound;

        [Header("Animation")]
        [Tooltip("Seconds to shrink into its taskbar button when minimised, and to grow back out of it. 0: no animation.")]
        [SerializeField] private float minimizeSeconds = 0.15f;
        [Tooltip("Seconds to slide to its new size when maximised, restored or snapped to an edge. 0: no animation.")]
        [SerializeField] private float snapSeconds = 0.12f;
        [Tooltip("Seconds to fade in when opened and out when closed. 0: it appears and goes at once.")]
        [SerializeField] private float fadeSeconds = 0.12f;

        [Header("Maximize Button UI")]
        [SerializeField] private TextMeshProUGUI maximizeButtonText;
        [SerializeField] private string maximizeIcon = "\uD83D\uDDD6"; // 🗖 (Segoe UI Symbol Maximize)
        [SerializeField] private string restoreIcon = "\uD83D\uDDD7";  // 🗗 (Segoe UI Symbol Restore)
        [SerializeField] private TMP_FontAsset symbolFont;

        [Tooltip("Glyph image on the maximize button. When set it swaps between the two sprites below and the text is not used.")]
        [SerializeField] private UnityEngine.UI.Image maximizeButtonIcon;
        [SerializeField] private Sprite maximizeSprite;
        [SerializeField] private Sprite restoreSprite;

        public string MaximizeIcon
        {
            get => string.IsNullOrEmpty(maximizeIcon) ? "\uD83D\uDDD6" : maximizeIcon;
            set { maximizeIcon = value; UpdateMaximizeButtonIcon(); }
        }

        public string RestoreIcon
        {
            get => string.IsNullOrEmpty(restoreIcon) ? "\uD83D\uDDD7" : restoreIcon;
            set { restoreIcon = value; UpdateMaximizeButtonIcon(); }
        }

        /// <summary>Where the window is snapped. None = free, at its own size.</summary>
        public enum Snap { None, Left, Right, Maximized }

        // Desktop: 1920×1080 around the canvas centre, with a 60 unit taskbar at the bottom.
        // Windows are anchored and pivoted at the centre; positions are in that plane.
        public static readonly Vector2 Desktop = new Vector2(1920f, 1080f);
        public const float TaskbarHeight = 60f;

        private Snap snap = Snap.None;
        public Snap Snapped => snap;
        public bool IsMaximized => snap == Snap.Maximized; // For outside checks


        /// <summary>A new icon: on its taskbar button now, if it has one, and on every button it gets from here on.</summary>
        public void SetIcon(Sprite icon)
        {
            if (icon == null || icon == windowIcon) return;
            windowIcon = icon;
            var button = GetTaskbar()?.ButtonFor(this);
            if (button != null && button.TryGetComponent<TaskbarItem>(out var item)) item.SetIcon(icon);
        }

        private Vector2 normalSize;
        private Vector2 normalPosition;
        private Vector2 normalAnchorMin;
        private Vector2 normalAnchorMax;
        private TaskbarManager taskbarManager;

        // Sliding to a new size: where it ends, so it can be finished at once.
        private Coroutine sizing;
        private Vector2 sizingSize;
        private Vector2 sizingPosition;
        // Flying to or from the taskbar: its real place, given back when the flight ends.
        private Coroutine flying;
        private Vector2 flightHome;
        // Fading in after Open or out after Close; closing: hidden when the fade ends.
        private Coroutine fading;
        private bool closing;

        private void Awake()
        {
            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }

            GetTaskbar();
            home = rectTransform.anchoredPosition;
            homeKnown = true;
            SaveNormalState();
            UpdateMaximizeButtonIcon();
        }

        /// <summary>Its button on the taskbar, or null while it has none.</summary>
        public RectTransform TaskbarButton => GetTaskbar()?.ButtonFor(this);

        private TaskbarManager GetTaskbar()
        {
            if (taskbarManager == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    taskbarManager = canvas.GetComponentInChildren<TaskbarManager>(true);
                }
                if (taskbarManager == null)
                {
                    taskbarManager = TaskbarManager.Instance;
                }
            }
            return taskbarManager;
        }

        private void Start()
        {
            // If the window is open when the scene starts, add it to the taskbar
            var tb = GetTaskbar();
            if (gameObject.activeSelf && tb != null)
            {
                tb.RegisterWindow(this, GetTitle(), windowIcon);
            }
        }

        // Closed or minimised mid-animation: it comes back whole, where it belongs.
        private void OnDisable()
        {
            FinishSizing();
            Land();
            StopFade();
        }

        private void OnDestroy()
        {
            var tb = GetTaskbar();
            if (tb != null)
            {
                tb.UnregisterWindow(this);
            }
        }

        private void SaveNormalState()
        {
            normalSize = rectTransform.sizeDelta;
            normalPosition = rectTransform.anchoredPosition;
            normalAnchorMin = rectTransform.anchorMin;
            normalAnchorMax = rectTransform.anchorMax;
        }

        public string GetTitle()
        {
            return string.IsNullOrEmpty(windowTitle) ? gameObject.name : windowTitle;
        }

        /// <summary>Opens it and brings it to the front.</summary>
        public void Open() => OpenNow();

        /// <summary>Opens it at once.</summary>
        public void OpenNow()
        {
            bool appears = !gameObject.activeSelf;
            // Opened again while fading out: it fades back in from where it is.
            bool returning = closing;
            if (appears && openAtHome && homeKnown) rectTransform.anchoredPosition = home;
            float alpha = CurrentAlpha();
            StopFade();
            gameObject.SetActive(true);
            if ((appears || returning) && fadeSeconds > 0f && isActiveAndEnabled)
                fading = StartCoroutine(Fade(appears ? 0f : alpha, 1f));
            BringToFront();
            // Opening is instant, as in Windows: so is the maximised size it opens with.
            if (openMaximized && !IsMaximized) Place(Snap.Maximized, false);
            // Only when the window actually comes up: opening one that is already on screen stays silent.
            if (appears && openSound != null && SystemSoundManager.Instance != null) SystemSoundManager.Instance.PlaySound(openSound);

            // Register / add the button on the taskbar
            var tb = GetTaskbar();
            if (tb != null)
            {
                tb.RegisterWindow(this, GetTitle(), windowIcon);
            }
        }

        /// <summary>Closes it. The title bar's X.</summary>
        public void Close() => CloseNow();

        /// <summary>Closes it at once.</summary>
        public void CloseNow()
        {
            if (closing) return;

            // The window is fully closed, so remove its button from the taskbar
            var tb = GetTaskbar();
            if (tb != null)
            {
                tb.UnregisterWindow(this);
            }

            if (fadeSeconds <= 0f || !isActiveAndEnabled)
            {
                gameObject.SetActive(false);
                closed.Invoke();
                return;
            }

            FinishSizing();
            Land();
            float from = CurrentAlpha();
            StopFade();
            closing = true;
            fading = StartCoroutine(Fade(from, 0f));
        }

        /// <summary>Fades in or out; out, the window is hidden at the end and counts as closed.</summary>
        private System.Collections.IEnumerator Fade(float from, float to)
        {
            var group = UiTween.Group(gameObject);
            // Fading out it takes no clicks: they go to what is behind it.
            group.blocksRaycasts = to > 0f;
            yield return UiTween.Run(fadeSeconds, k => group.alpha = Mathf.Lerp(from, to, k));
            fading = null;
            if (!closing) yield break;

            closing = false;
            gameObject.SetActive(false);
            closed.Invoke();
        }

        /// <summary>Ends a fade where it should end: opaque, taking clicks.</summary>
        private void StopFade()
        {
            if (fading != null) StopCoroutine(fading);
            fading = null;
            closing = false;
            var group = GetComponent<CanvasGroup>();
            if (group != null)
            {
                group.alpha = 1f;
                group.blocksRaycasts = true;
            }
        }

        private float CurrentAlpha()
        {
            var group = GetComponent<CanvasGroup>();
            return group != null ? group.alpha : 1f;
        }

        /// <summary>Shrinks into its taskbar button and hides; the button brings it back with <see cref="ShowFromTaskbar"/>.</summary>
        public void Minimize() => MinimizeNow();

        /// <summary>Minimises it at once.</summary>
        public void MinimizeNow()
        {
            if (!minimizable || !gameObject.activeSelf) return;
            if (flying != null || closing) return;
            FinishSizing();
            StopFade();
            if (!isActiveAndEnabled || minimizeSeconds <= 0f || !TaskbarPoint(out var button))
            {
                gameObject.SetActive(false);
                return;
            }
            flying = StartCoroutine(Fly(button, true));
        }

        /// <summary>Its taskbar button was clicked while minimised: it grows back out of the button.</summary>
        public void ShowFromTaskbar()
        {
            gameObject.SetActive(true);
            BringToFront();
            if (!isActiveAndEnabled || minimizeSeconds <= 0f || !TaskbarPoint(out var button)) return;
            flying = StartCoroutine(Fly(button, false));
        }

        private System.Collections.IEnumerator Fly(Vector2 button, bool away)
        {
            flightHome = rectTransform.anchoredPosition;
            var group = UiTween.Group(gameObject);
            group.blocksRaycasts = false;
            yield return UiTween.Run(minimizeSeconds, k =>
            {
                float f = away ? k : 1f - k;
                rectTransform.anchoredPosition = Vector2.Lerp(flightHome, button, f);
                rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 0.1f, f);
                group.alpha = 1f - f;
            });
            if (away) gameObject.SetActive(false); // lands in OnDisable
            else Land();
        }

        /// <summary>Ends a flight to or from the taskbar: full size, opaque, on its own place.</summary>
        private void Land()
        {
            if (flying == null) return;
            StopCoroutine(flying);
            flying = null;
            rectTransform.anchoredPosition = flightHome;
            rectTransform.localScale = Vector3.one;
            var group = GetComponent<CanvasGroup>();
            if (group != null)
            {
                group.alpha = 1f;
                group.blocksRaycasts = true;
            }
        }

        /// <summary>The middle of its taskbar button, in the plane of its anchoredPosition.</summary>
        private bool TaskbarPoint(out Vector2 point)
        {
            point = default;
            var tb = GetTaskbar();
            var button = tb != null ? tb.ButtonFor(this) : null;
            var parent = rectTransform.parent as RectTransform;
            if (button == null || parent == null) return false;

            Vector2 local = parent.InverseTransformPoint(button.TransformPoint(button.rect.center));
            var anchor = parent.rect.min + Vector2.Scale(parent.rect.size, rectTransform.anchorMin);
            point = local - anchor;
            return true;
        }

        /// <summary>Maximises or restores it. The title bar's □.</summary>
        public void ToggleMaximize() => ToggleMaximizeNow();

        /// <summary>Maximises or restores it at once.</summary>
        public void ToggleMaximizeNow()
        {
            if (IsMaximized) Restore();
            else SnapTo(Snap.Maximized);
        }

        /// <summary>The area a snap target covers on the desktop, taskbar excluded.</summary>
        public static Rect SnapRect(Snap target)
        {
            float left = -Desktop.x * 0.5f;
            float right = Desktop.x * 0.5f;
            float bottom = -Desktop.y * 0.5f + TaskbarHeight;
            float top = Desktop.y * 0.5f;

            switch (target)
            {
                case Snap.Left: return Rect.MinMaxRect(left, bottom, 0f, top);
                case Snap.Right: return Rect.MinMaxRect(0f, bottom, right, top);
                case Snap.Maximized: return Rect.MinMaxRect(left, bottom, right, top);
                default: return Rect.zero;
            }
        }

        public void SnapTo(Snap target) => Place(target, true);

        /// <summary>Goes back to the size and place it had before snapping.</summary>
        public void Restore() => Place(Snap.None, true);

        /// <summary>Snaps, or with <see cref="Snap.None"/> restores; <paramref name="animate"/> slides there.</summary>
        private void Place(Snap target, bool animate)
        {
            // Still growing out of the taskbar: on its place first, so that place is what it leaves.
            Land();
            if (target == Snap.None)
            {
                if (snap == Snap.None) return;
                FinishSizing();
                Resize(normalSize, normalPosition, animate);
            }
            else
            {
                if (!resizable) return;
                FinishSizing();

                // Going from left to right must not overwrite its own size: save only while free.
                if (snap == Snap.None) SaveNormalState();

                var area = SnapRect(target);
                Resize(area.size, area.center, animate);
            }

            snap = target;
            UpdateMaximizeButtonIcon();
            BringToFront();
        }

        private void Resize(Vector2 size, Vector2 position, bool animate)
        {
            if (!animate || snapSeconds <= 0f || !isActiveAndEnabled)
            {
                rectTransform.sizeDelta = size;
                rectTransform.anchoredPosition = position;
                return;
            }

            var fromSize = rectTransform.sizeDelta;
            var fromPosition = rectTransform.anchoredPosition;
            sizingSize = size;
            sizingPosition = position;
            sizing = StartCoroutine(UiTween.Run(snapSeconds, k =>
            {
                rectTransform.sizeDelta = Vector2.Lerp(fromSize, size, k);
                rectTransform.anchoredPosition = Vector2.Lerp(fromPosition, position, k);
                if (k >= 1f) sizing = null;
            }));
        }

        /// <summary>A slide still running jumps to its end: dragging, resizing or minimising starts from the real size.</summary>
        public void FinishSizing()
        {
            if (sizing == null) return;
            StopCoroutine(sizing);
            sizing = null;
            rectTransform.sizeDelta = sizingSize;
            rectTransform.anchoredPosition = sizingPosition;
        }

        /// <summary>
        /// A snapped window dragged by its title bar: it goes back to its own size and the
        /// cursor stays where it grabbed the bar (as in Windows). <paramref name="grab"/> is
        /// the cursor position, in the anchoredPosition plane.
        /// </summary>
        public void RestoreUnder(Vector2 grab)
        {
            var size = rectTransform.sizeDelta;
            var centre = rectTransform.anchoredPosition;
            float along = Mathf.InverseLerp(centre.x - size.x * 0.5f, centre.x + size.x * 0.5f, grab.x);
            float fromTop = centre.y + size.y * 0.5f - grab.y;

            // At once: the drag carries it from here.
            Place(Snap.None, false);

            var own = rectTransform.sizeDelta;
            rectTransform.anchoredPosition = new Vector2(
                grab.x + (0.5f - along) * own.x,
                grab.y + fromTop - own.y * 0.5f);
        }

        /// <summary>Resized by hand while snapped: the current size is now the window's own size.</summary>
        public void KeepCurrentSize()
        {
            FinishSizing();
            if (snap == Snap.None) return;

            snap = Snap.None;
            UpdateMaximizeButtonIcon();
        }

        private bool IsValidFontAsset(TMP_FontAsset fontAsset)
        {
            if (fontAsset == null) return false;
            try
            {
                if (fontAsset.atlasTextures == null || fontAsset.atlasTextures.Length == 0) return false;
                if (fontAsset.atlasTextures[0] == null) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void UpdateMaximizeButtonIcon()
        {
            if (maximizeButtonIcon != null && maximizeSprite != null && restoreSprite != null)
            {
                maximizeButtonIcon.sprite = IsMaximized ? restoreSprite : maximizeSprite;
                return;
            }

            if (maximizeButtonText != null)
            {
                if (symbolFont == null)
                {
                    var loaded = Resources.Load<TMP_FontAsset>("Fonts & Materials/SegoeUISymbol SDF");
                    if (IsValidFontAsset(loaded))
                    {
                        symbolFont = loaded;
                    }
                }

                if (IsValidFontAsset(symbolFont))
                {
                    if (maximizeButtonText.font != symbolFont)
                    {
                        maximizeButtonText.font = symbolFont;
                    }
                    maximizeButtonText.text = IsMaximized ? RestoreIcon : MaximizeIcon;
                }
                else
                {
                    // Fallback to standard square characters supported by default font
                    maximizeButtonText.text = IsMaximized ? "\u25A0" : "\u25A1";
                }

                maximizeButtonText.ForceMeshUpdate();
            }
        }

        public void Toggle()
        {
            if (gameObject.activeSelf)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            RaiseByClick();
        }

        /// <summary>
        /// Clicked into it: it comes to the front and takes the keys. The click itself still reaches
        /// what is under the cursor.
        /// </summary>
        public void RaiseByClick() => BringToFront();

        public void BringToFront()
        {
            transform.SetAsLastSibling();
            Focus();
        }

        /// <summary>
        /// Keyboard focus, as in Windows: the window becomes the selected object, so apps inside
        /// it (the dino game) take keys until something outside is clicked. Something already
        /// selected inside the window (the notepad's text) keeps the focus.
        /// </summary>
        private void Focus()
        {
            var events = EventSystem.current;
            if (events == null || events.alreadySelecting) return;
            var selected = events.currentSelectedGameObject;
            if (selected != null && selected.transform.IsChildOf(transform)) return;
            events.SetSelectedGameObject(gameObject);
        }

        public bool IsFrontmost()
        {
            if (transform.parent == null) return true;

            // Check whether it is on top among the active sibling windows only
            int myIndex = transform.GetSiblingIndex();
            for (int i = myIndex + 1; i < transform.parent.childCount; i++)
            {
                Transform sibling = transform.parent.GetChild(i);
                if (sibling.gameObject.activeSelf)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
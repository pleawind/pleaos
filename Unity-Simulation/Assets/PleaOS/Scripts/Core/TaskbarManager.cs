using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    public class TaskbarManager : MonoBehaviour, IPointerDownHandler
    {
        public static TaskbarManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private Transform runningAppsContainer; // Where the buttons are laid out
        [SerializeField] private GameObject taskbarItemPrefab;     // Button prefab
        [Tooltip("The taskbar's own picture: the focused window's title bar takes its sprite and colour (TitleBarLook).")]
        [SerializeField] private UnityEngine.UI.Image taskbarImage;
        [Tooltip("The focused title bar is a tone of the taskbar's colour, not the same: this much brighter (0 = the same) ...")]
        [SerializeField, Range(-0.3f, 0.3f)] private float titleBrighter = 0.1f;
        [Tooltip("... and this much less saturated.")]
        [SerializeField, Range(-0.3f, 0.3f)] private float titlePaler = 0.1f;
        [Tooltip("Seconds for a title bar to fade into or out of the focused look.")]
        [SerializeField] private float focusFade = 0.15f;

        private readonly Dictionary<Window, GameObject> activeButtons = new Dictionary<Window, GameObject>();

        private GameObject lastSelected;
        private Window selectedWindow;
        private Window shownFocus;

        // Each registered window's title bar look, and windows already warned about for having none.
        private readonly Dictionary<Window, TitleBarLook> titleLooks = new Dictionary<Window, TitleBarLook>();
        private readonly HashSet<Window> warnedNoLook = new HashSet<Window>();
        private readonly List<Window> goneWindows = new List<Window>();

        /// <summary>
        /// The window with the keyboard focus: the one holding the selected object. None after
        /// clicking the desktop, the taskbar or the start menu, as in Windows.
        /// </summary>
        public Window Focused => selectedWindow != null && selectedWindow.isActiveAndEnabled ? selectedWindow : null;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            // Clear buttons left over from the editor or from scene start
            if (runningAppsContainer != null)
            {
                for (int i = runningAppsContainer.childCount - 1; i >= 0; i--)
                {
                    var child = runningAppsContainer.GetChild(i).gameObject;
                    if (Application.isPlaying) Destroy(child);
                    else DestroyImmediate(child);
                }
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            var events = EventSystem.current;
            var selected = events != null ? events.currentSelectedGameObject : null;
            if (selected != lastSelected)
            {
                lastSelected = selected;
                selectedWindow = selected != null ? selected.GetComponentInParent<Window>() : null;

                // A control inside a window (button, scrollbar, slider, toggle) hands the focus back
                // to the window, so keys keep reaching its app. Text fields keep it: they are typed
                // into. Anything else selected keeps it too: an app may select
                // itself to take the keys.
                var control = selected != null ? selected.GetComponent<UnityEngine.UI.Selectable>() : null;
                if (selectedWindow != null && control != null
                    && !(control is TMP_InputField) && !(control is UnityEngine.UI.InputField)
                    && !events.alreadySelecting)
                {
                    events.SetSelectedGameObject(selectedWindow.gameObject);
                    lastSelected = selectedWindow.gameObject;
                }
            }

            var focused = Focused;
            if (focused != shownFocus)
            {
                shownFocus = focused;
                foreach (var pair in activeButtons)
                {
                    var item = pair.Value != null ? pair.Value.GetComponent<TaskbarItem>() : null;
                    if (item != null) item.SetFocused(pair.Key == focused);
                    ShowTitleFocus(pair.Key, pair.Key == focused);
                }
            }

            FadeFocusFills();
        }

        /// <summary>
        /// The menus sit behind the taskbar (they slide out from under it), so their backdrops do
        /// not cover it: a press on the taskbar closes them here instead. Its buttons close them
        /// themselves, each keeping the menu it opens.
        /// </summary>
        public void OnPointerDown(PointerEventData eventData) => CloseMenus();

        /// <summary>Closes the Start, sound and network menus, except <paramref name="keep"/>.</summary>
        public static void CloseMenus(MonoBehaviour keep = null)
        {
            foreach (var menu in FindObjectsByType<TrayMenu>())
                if (menu != keep && menu.IsOpen) menu.CloseMenu();
        }

        public void RegisterWindow(Window window, string title, Sprite icon = null)
        {
            if (activeButtons.ContainsKey(window)) return;

            if (taskbarItemPrefab != null && runningAppsContainer != null)
            {
                GameObject itemObj = Instantiate(taskbarItemPrefab, runningAppsContainer);
                TaskbarItem item = itemObj.GetComponent<TaskbarItem>();
                if (item != null)
                {
                    item.Setup(window, title, icon);
                    item.SetFocused(window == Focused);
                }
                ShowTitleFocus(window, window == Focused);

                activeButtons.Add(window, itemObj);
            }
        }

        /// <summary>The window's button on the taskbar, or null when it has none.</summary>
        public RectTransform ButtonFor(Window window)
        {
            return activeButtons.TryGetValue(window, out GameObject itemObj) && itemObj != null
                ? (RectTransform)itemObj.transform
                : null;
        }

        public void UnregisterWindow(Window window)
        {
            ShowTitleFocus(window, false);
            if (activeButtons.TryGetValue(window, out GameObject itemObj))
            {
                if (itemObj != null)
                {
                    if (Application.isPlaying) Destroy(itemObj);
                    else DestroyImmediate(itemObj);
                }
                activeButtons.Remove(window);
            }
        }

        /// <summary>
        /// The focused window's title bar wears the taskbar's look, the others their own (<see cref="TitleBarLook"/>).
        /// A window without one is told about once in the Console.
        /// </summary>
        private void ShowTitleFocus(Window window, bool focused)
        {
            if (window == null) return;
            if (!titleLooks.TryGetValue(window, out var look))
            {
                look = window.GetComponentInChildren<TitleBarLook>(true);
                if (look == null)
                {
                    if (warnedNoLook.Add(window))
                        Debug.LogWarning($"[PleaOS] {window.name} has no TitleBarLook on its title bar, so it does not show when it has the focus.", window);
                    return;
                }
                look.TakeTaskbarLook(taskbarImage, TitleTone(taskbarImage != null ? taskbarImage.color : Color.white));
                titleLooks[window] = look;
            }
            look.SetFocused(focused);
        }

        /// <summary>The focused title bar's colour: the taskbar's, a little brighter and paler (2026-12-14).</summary>
        public Color TitleTone(Color bar)
        {
            Color.RGBToHSV(bar, out float h, out float s, out float v);
            var tone = Color.HSVToRGB(h, Mathf.Clamp01(s * (1f - titlePaler)), Mathf.Clamp01(v * (1f + titleBrighter)));
            tone.a = bar.a;
            return tone;
        }

        private void FadeFocusFills()
        {
            float step = focusFade > 0f ? Time.unscaledDeltaTime / focusFade : 1f;
            goneWindows.Clear();
            foreach (var pair in titleLooks)
            {
                if (pair.Key == null || pair.Value == null) { goneWindows.Add(pair.Key); continue; }
                pair.Value.Fade(step);
            }
            foreach (var window in goneWindows) titleLooks.Remove(window);
        }
    }
}

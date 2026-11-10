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

        private readonly Dictionary<Window, GameObject> activeButtons = new Dictionary<Window, GameObject>();

        private GameObject lastSelected;
        private Window selectedWindow;
        private Window shownFocus;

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
                // into. Anything else selected keeps it too: a site's app (the confess box) selects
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
                }
            }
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
            var start = FindAnyObjectByType<StartMenuController>();
            if (start != null && start != keep && start.IsOpen) start.CloseMenu();
            var sound = FindAnyObjectByType<SoundMenuController>();
            if (sound != null && sound != keep && sound.IsOpen) sound.CloseMenu();
            var network = FindAnyObjectByType<NetworkMenuController>();
            if (network != null && network != keep && network.IsOpen) network.CloseMenu();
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
    }
}

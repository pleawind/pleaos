using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PleaOS
{
    public class StartMenuController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject startMenuPanel;
        [SerializeField] private GameObject backdrop;
        [SerializeField] private Button startButton;

        [Tooltip("Start button colour while the menu is open (darker, pressed in, as in Windows XP).")]
        [SerializeField] private Color startButtonOpenColor = new Color32(0x1A, 0x6E, 0x1A, 0xFF);

        private Image startButtonImage;
        private Color startButtonColor;

        private bool isOpening = false;
        private int lastActionFrame = -1;

        public bool IsOpen => MenuReveal.IsShown(Panel);

        private GameObject Panel => startMenuPanel != null ? startMenuPanel : gameObject;

        private void Awake()
        {
            if (startMenuPanel == null)
            {
                startMenuPanel = gameObject;
            }

            if (startButton != null)
            {
                startButtonImage = startButton.targetGraphic as Image;
                if (startButtonImage != null) startButtonColor = startButtonImage.color;

                // Keep the button from staying focused and dark after it is clicked
                Navigation nav = startButton.navigation;
                nav.mode = Navigation.Mode.None;
                startButton.navigation = nav;

                // If no persistent listener was added in the Inspector, add one at runtime
                bool hasPersistent = false;
                for (int i = 0; i < startButton.onClick.GetPersistentEventCount(); i++)
                {
                    if (startButton.onClick.GetPersistentMethodName(i) == nameof(ToggleMenu))
                    {
                        hasPersistent = true;
                        break;
                    }
                }

                startButton.onClick.RemoveListener(ToggleMenu);
                if (!hasPersistent)
                {
                    startButton.onClick.AddListener(ToggleMenu);
                }
            }

            // If Awake was not triggered by OpenMenu() and the menu is open at scene start, close it
            if (!isOpening)
            {
                CloseMenu();
            }
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && OsInput.Allowed && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseMenu();
            }
#endif
        }

        public void OpenMenu()
        {
            lastActionFrame = Time.frameCount;
            isOpening = true;
            try
            {
                // One menu at a time: the tray popups close.
                TaskbarManager.CloseMenus(this);
                MenuReveal.Show(Panel);

                if (backdrop != null) backdrop.SetActive(true);
                ShowStartButton(true);
            }
            finally
            {
                isOpening = false;
            }
        }

        /// <summary>
        /// Opens it without the sheet that closes it on a click elsewhere: the tutorial shows
        /// the programs in it while the player clicks Next. Closes as usual.
        /// </summary>
        public void OpenForTutorial()
        {
            lastActionFrame = Time.frameCount;
            // Opened for the first time, the menu's Awake runs now: it must not close it again.
            isOpening = true;
            try
            {
                TaskbarManager.CloseMenus(this);
                MenuReveal.Show(Panel);
                ShowStartButton(true);
            }
            finally
            {
                isOpening = false;
            }
        }

        public void CloseMenu()
        {
            lastActionFrame = Time.frameCount;
            MenuReveal.Hide(Panel);

            if (backdrop != null) backdrop.SetActive(false);
            ShowStartButton(false);
        }

        private void ShowStartButton(bool open)
        {
            if (startButtonImage != null) startButtonImage.color = open ? startButtonOpenColor : startButtonColor;
        }

        /// <summary>The button's click: opens or closes it.</summary>
        public void ToggleMenu()
        {
            if (Time.frameCount == lastActionFrame) return;
            if (IsOpen) CloseMenu();
            else OpenMenu();
        }

        /// <summary>A click beside it (its backdrop): closes it.</summary>
        public void CloseMenuSlow() { if (IsOpen) CloseMenu(); }

        public bool IsStartButton(GameObject go)
        {
            if (startButton == null || go == null) return false;
            return go == startButton.gameObject || go.transform.IsChildOf(startButton.transform);
        }

        // Aliases for compatibility
        public void Toggle() => ToggleMenu();
        public void Open() => OpenMenu();
        public void Close() => CloseMenu();
    }
}
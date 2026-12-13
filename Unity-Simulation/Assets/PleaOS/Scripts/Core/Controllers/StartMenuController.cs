using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    public class StartMenuController : TrayMenu
    {
        [Header("References")]
        [SerializeField] private GameObject startMenuPanel;
        [SerializeField] private Button startButton;

        [Tooltip("Start button colour while the menu is open (darker, pressed in, as in Windows XP).")]
        [SerializeField] private Color startButtonOpenColor = new Color32(0x1A, 0x6E, 0x1A, 0xFF);

        private Image startButtonImage;
        private Color startButtonColor;

        protected override GameObject Panel => startMenuPanel != null ? startMenuPanel : gameObject;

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

        /// <summary>
        /// Opens it without the sheet that closes it on a click elsewhere: the tutorial shows
        /// the programs in it while the player clicks Next. Closes as usual.
        /// </summary>
        public void OpenForTutorial() => Show(false);

        protected override void OnOpened() => ShowStartButton(true);
        protected override void OnClosed() => ShowStartButton(false);

        private void ShowStartButton(bool open)
        {
            if (startButtonImage != null) startButtonImage.color = open ? startButtonOpenColor : startButtonColor;
        }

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
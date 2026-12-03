using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    public class TaskbarItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image iconImage;
        [SerializeField] private Button button;

        [Tooltip("Button colour while its window has the focus: darker, pressed in, as in Windows.")]
        [SerializeField] private Color focusedColor = new Color32(0x17, 0x47, 0x93, 0xFF);

        private Window linkedWindow;
        // The window's title in English: shown in PleaOS's language, again whenever that changes.
        private string title;
        private Color normalColor;
        private bool colorsRead;

        public void SetFocused(bool focused)
        {
            if (button == null) return;
            var colors = button.colors;
            if (!colorsRead)
            {
                normalColor = colors.normalColor;
                colorsRead = true;
            }
            colors.normalColor = focused ? focusedColor : normalColor;
            // Clicking the item selects it; selected should not look focused.
            colors.selectedColor = colors.normalColor;
            button.colors = colors;
        }

        /// <summary>A new icon on the button, e.g. an app showing a different state.</summary>
        private void OnEnable() => Lang.Changed += ShowTitle;

        private void OnDisable() => Lang.Changed -= ShowTitle;

        private void ShowTitle()
        {
            if (titleText != null && title != null) titleText.text = Lang.T(title);
        }

        public void SetIcon(Sprite icon)
        {
            if (iconImage == null || icon == null) return;
            iconImage.sprite = icon;
            iconImage.gameObject.SetActive(true);
        }

        public void Setup(Window window, string title, Sprite icon = null)
        {
            linkedWindow = window;
            this.title = title;
            ShowTitle();

            if (iconImage != null)
            {
                if (icon != null)
                {
                    iconImage.sprite = icon;
                    iconImage.gameObject.SetActive(true);
                }
                else
                {
                    iconImage.gameObject.SetActive(false);
                }
            }

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnItemClicked);
            }
        }

        private void OnItemClicked()
        {
            if (linkedWindow == null) return;
            TaskbarManager.CloseMenus();
            var window = linkedWindow;
            // Case 1: the window is minimized (inactive), reopen it and bring it to the front
            if (!window.gameObject.activeSelf) window.ShowFromTaskbar();
            // Case 2: the window is open but behind others, bring it to the front
            else if (!window.IsFrontmost()) window.BringToFront();
            // Case 3: the window is already in front, so pressing again minimizes it
            else window.MinimizeNow();
        }
    }
}
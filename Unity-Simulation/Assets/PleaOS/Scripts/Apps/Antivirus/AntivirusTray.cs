using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// PleaGuard's icon in the system tray, next to the network's: opens the antivirus when clicked.
    /// Like the network, its news comes as balloons pointing at this icon (<see cref="Pop"/>), each
    /// replacing the one before; they do not go to the bell.
    /// </summary>
    public class AntivirusTray : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Sprite safeSprite;
        [SerializeField] private NotificationBalloon balloon;
        [SerializeField] private Window antivirusWindow;
        [SerializeField] private Button button;

        private Notification shown;

        private void OnEnable()
        {
            if (icon == null) icon = GetComponent<Image>();
            if (button == null) button = GetComponent<Button>();
            if (button != null) button.onClick.AddListener(Open);
            if (icon != null && safeSprite != null) icon.sprite = safeSprite;
        }

        private void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(Open);
        }

        private void Open()
        {
            TaskbarManager.CloseMenus();
            if (antivirusWindow != null) antivirusWindow.Open();
        }

        /// <summary>Takes back the balloon it last put up.</summary>
        public void Withdraw()
        {
            if (balloon != null && shown != null) balloon.Dismiss(shown);
            shown = null;
        }

        /// <summary>A balloon over this icon, replacing the last one; clicking it opens the antivirus.</summary>
        public void Pop(string title, string message, Sprite sprite, bool warning)
        {
            if (balloon != null) balloon.Dismiss(shown);
            System.Action open = antivirusWindow != null ? antivirusWindow.Open : null;
            shown = new Notification(title, message, sprite, open, (RectTransform)transform, warning);
            if (balloon != null) balloon.Show(shown);
        }
    }
}

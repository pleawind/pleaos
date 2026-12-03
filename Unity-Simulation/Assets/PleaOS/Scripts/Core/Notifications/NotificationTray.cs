using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The bell in the system tray. Every notification posted pops the balloon and plays the
    /// notification sound; the badge counts the ones not looked at yet. Clicking the bell shows
    /// the unread ones again, stacked (or the last one if all were seen), and clears the count;
    /// with none yet it shows the empty notice, which fades out like any balloon.
    /// </summary>
    public class NotificationTray : MonoBehaviour
    {
        [SerializeField] private Button bell;
        [SerializeField] private NotificationBalloon balloon;
        [Tooltip("Shown while something is unread.")]
        [SerializeField] private GameObject badge;
        [SerializeField] private TextMeshProUGUI badgeCount;

        [Header("No notifications")]
        [SerializeField] private string emptyTitle = "Notifications";
        [SerializeField] private string emptyMessage = "You have no new notifications.";
        [SerializeField] private Sprite emptyIcon;

        private Notification emptyNotice;

        private void OnEnable()
        {
            Notifications.Posted += HandlePosted;
            Notifications.Removed += HandleRemoved;
            Notifications.UnreadChanged += ShowCount;
            if (bell != null) bell.onClick.AddListener(ShowLast);
            ShowCount();
        }

        private void OnDisable()
        {
            Notifications.Posted -= HandlePosted;
            Notifications.Removed -= HandleRemoved;
            Notifications.UnreadChanged -= ShowCount;
            if (bell != null) bell.onClick.RemoveListener(ShowLast);
        }

        private void HandlePosted(Notification notification)
        {
            if (balloon != null && !notification.Quiet) balloon.Show(notification);
        }

        private void HandleRemoved(Notification notification)
        {
            if (balloon != null) balloon.Dismiss(notification);
        }

        private void ShowLast()
        {
            TaskbarManager.CloseMenus();
            var recent = Notifications.Recent;
            if (balloon != null)
            {
                if (recent.Count > 0)
                {
                    // Every unread one at once, oldest at the bottom; not again the ones already up.
                    int count = Mathf.Clamp(Notifications.Unread, 1, recent.Count);
                    for (int i = recent.Count - count; i < recent.Count; i++)
                        if (!balloon.IsShowing(recent[i])) balloon.Show(recent[i], silent: true);
                }
                else if (!balloon.IsShowing(emptyNotice))
                {
                    emptyNotice ??= new Notification(emptyTitle, emptyMessage, emptyIcon);
                    balloon.Show(emptyNotice, silent: true);
                }
            }
            Notifications.MarkAllRead();
        }

        private void ShowCount()
        {
            int unread = Notifications.Unread;
            if (badge != null) badge.SetActive(unread > 0);
            if (badgeCount != null) badgeCount.text = unread > 9 ? "9+" : unread.ToString();
        }
    }
}

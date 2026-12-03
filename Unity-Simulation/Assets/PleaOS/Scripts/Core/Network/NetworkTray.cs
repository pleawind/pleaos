using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The wireless icon in the system tray: the signal bars, crossed out while there is no
    /// connection. Its balloons point at this icon, each replacing the one before, and go by the
    /// bars, not by the connection: 0 is "Connection Lost", reaching 2 or 3 from below is
    /// "Connection Established", reaching 1 is "Weak Signal". Every balloon is one of those
    /// moments, with no timer of its own.
    /// The first report is the starting state: only 0 or 1 bars get a balloon then.
    /// They are not bell notifications: they do not count as unread. Clicking the icon opens the
    /// network menu.
    /// </summary>
    public class NetworkTray : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [Tooltip("0, 1, 2 and 3 bars. Offline shows the first.")]
        [SerializeField] private Sprite[] bars = new Sprite[4];
        [SerializeField] private NotificationBalloon balloon;
        [Tooltip("Opened and closed by clicking the icon.")]
        [SerializeField] private NetworkMenuController menu;

        [Header("Connection Lost")]
        [SerializeField] private string lostTitle = "Connection Lost";
        [SerializeField] private string lostMessage = "The wireless connection was lost.";
        [SerializeField] private Sprite lostIcon;

        [Header("Connection Back")]
        [SerializeField] private string backTitle = "Connection Established";
        [SerializeField] private string backMessage = "The wireless connection has been established.";
        [SerializeField] private Sprite backIcon;

        [Header("Weak Signal")]
        [SerializeField] private string weakTitle = "Weak Signal";
        [SerializeField] private string weakMessage = "The wireless signal is weak. The connection may keep dropping.";
        [SerializeField] private Sprite weakIcon;

        private int lastBars;
        // The bars have been reported once: from then on every change is news.
        private bool known;
        // The network balloon on screen or waiting: the next one replaces it.
        private Notification shown;
        private Button button;

        private void OnEnable()
        {
            lastBars = Signal.Bars;
            known = false;
            Signal.Changed += Show;
            Show();

            button = GetComponent<Button>();
            if (button != null) button.onClick.AddListener(ToggleMenu);
        }

        private void OnDisable()
        {
            Pretend(false);
            Signal.Changed -= Show;
            if (button != null) button.onClick.RemoveListener(ToggleMenu);
        }

        private void ToggleMenu()
        {
            if (menu != null) menu.ToggleMenu();
        }

        // The tutorial is showing what a lost connection looks like: the icon stays crossed out.
        private bool pretending;
        private Notification pretendBalloon;

        /// <summary>
        /// For show only (the tutorial's signal page): the icon crossed out and the Connection Lost
        /// balloon, while the real connection is left alone. Off: the icon shows the real bars again.
        /// </summary>
        public void Pretend(bool on)
        {
            if (on == pretending) return;
            pretending = on;
            // The menu says the same as the icon.
            if (menu != null) menu.Pretend(on);
            if (on)
            {
                if (icon != null && bars.Length > 0 && bars[0] != null) icon.sprite = bars[0];
                if (balloon != null) balloon.Dismiss(shown);
                pretendBalloon = new Notification(lostTitle, lostMessage, lostIcon, null, (RectTransform)transform, true);
                shown = pretendBalloon;
                if (balloon != null) balloon.Show(pretendBalloon);
                return;
            }
            if (balloon != null && pretendBalloon != null) balloon.Dismiss(pretendBalloon);
            if (shown == pretendBalloon) shown = null;
            pretendBalloon = null;
            ShowIcon();
        }

        private void ShowIcon()
        {
            if (pretending) return;
            bool online = Signal.Online;
            int count = online ? Signal.Bars : 0;
            if (icon != null && count < bars.Length && bars[count] != null) icon.sprite = bars[count];
        }

        private void Show()
        {
            ShowIcon();

            int level = Signal.Bars;
            if (!known)
            {
                // Before the first report, the bars are only Signal's default. That report is the
                // starting state, not a change: only a bad start is worth a balloon.
                if (Signal.Reported)
                {
                    known = true;
                    if (level == 0) Pop(lostTitle, lostMessage, lostIcon, true);
                    else if (level == 1) Pop(weakTitle, weakMessage, weakIcon, true);
                }
            }
            else if (level != lastBars)
            {
                if (level == 0) Pop(lostTitle, lostMessage, lostIcon, true);
                else if (level == 1) Pop(weakTitle, weakMessage, weakIcon, true);
                else if (lastBars < 2) Pop(backTitle, backMessage, backIcon);
            }
            lastBars = level;
        }

        /// <summary>The balloon over this icon; bad news plays the warning sound when it comes up. Not while the network menu is open: it already says so.</summary>
        private void Pop(string title, string message, Sprite sprite, bool warning = false)
        {
            if (balloon != null) balloon.Dismiss(shown);
            shown = null;
            if (menu != null && menu.IsOpen) return;

            shown = new Notification(title, message, sprite, null, (RectTransform)transform, warning);
            if (balloon != null) balloon.Show(shown);
        }
    }
}

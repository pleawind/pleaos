using System;
using System.Collections.Generic;
using UnityEngine;

namespace PleaOS
{
    /// <summary>One message for the player: a balloon over the tray, and a count on the bell.</summary>
    public sealed class Notification
    {
        public readonly string Title;
        public readonly string Message;
        public readonly Sprite Icon;

        /// <summary>What clicking the balloon does, e.g. open the window it is about. May be null.</summary>
        public readonly Action OnClick;

        /// <summary>The tray icon the balloon's tail points at (the network icon for a lost connection). Null: the bell.</summary>
        public readonly RectTransform Anchor;

        /// <summary>Bad news (connection lost, weak signal): the balloon plays the warning sound instead of the notification sound.</summary>
        public readonly bool Warning;

        /// <summary>No balloon when it comes: only the count on the bell goes up; clicking the bell shows it (the tutorial's sample).</summary>
        public readonly bool Quiet;

        public Notification(string title, string message, Sprite icon = null, Action onClick = null, RectTransform anchor = null, bool warning = false, bool quiet = false)
        {
            Quiet = quiet;
            Title = title;
            Message = message;
            Icon = icon;
            OnClick = onClick;
            Anchor = anchor;
            Warning = warning;
        }
    }

    /// <summary>
    /// Where anything in the OS posts a notification. The tray shows them; whoever posts does
    /// not need to know it exists.
    /// </summary>
    public static class Notifications
    {
        /// <summary>Most recent last. Older ones go past this.</summary>
        public const int Limit = 32;

        private static readonly List<Notification> recent = new();

        public static IReadOnlyList<Notification> Recent => recent;

        /// <summary>Posted since the player last looked at the bell.</summary>
        public static int Unread { get; private set; }

        public static event Action<Notification> Posted;

        /// <summary>A notification was taken back (e.g. an older message one, replaced by the newest).</summary>
        public static event Action<Notification> Removed;
        public static event Action UnreadChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            recent.Clear();
            Unread = 0;
            Posted = null;
            Removed = null;
            UnreadChanged = null;
        }

        public static void Post(Notification notification)
        {
            if (notification == null) return;

            recent.Add(notification);
            if (recent.Count > Limit) recent.RemoveAt(0);

            Unread++;
            UnreadChanged?.Invoke();
            Posted?.Invoke(notification);
        }

        /// <summary>Takes one back: out of the list, off the count if it was unread, its balloon gone.</summary>
        public static void Remove(Notification notification)
        {
            int index = notification == null ? -1 : recent.IndexOf(notification);
            if (index < 0) return;
            bool unread = index >= recent.Count - Unread;
            recent.RemoveAt(index);
            if (unread && Unread > 0)
            {
                Unread--;
                UnreadChanged?.Invoke();
            }
            Removed?.Invoke(notification);
        }

        /// <summary>Everything gone: a fresh start of the OS.</summary>
        public static void Clear()
        {
            recent.Clear();
            Unread = 0;
            UnreadChanged?.Invoke();
        }

        public static void MarkAllRead()
        {
            if (Unread == 0) return;
            Unread = 0;
            UnreadChanged?.Invoke();
        }
    }
}

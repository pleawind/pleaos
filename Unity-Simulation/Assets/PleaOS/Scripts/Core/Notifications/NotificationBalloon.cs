using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The XP style balloon over the tray. Its look and place are set in the scene; this fills
    /// it in, fades it in and out, and shows notifications one after another, each with its
    /// sound as it comes up (not when it is posted, while it may still be waiting). Clicking the
    /// balloon does what the notification says, the X just closes it.
    /// Its depth is the scene's: after the windows and the taskbar, before the start, sound and
    /// network menus, so an open menu stays on top.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class NotificationBalloon : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI message;
        [Tooltip("Hidden when the notification has no icon.")]
        [SerializeField] private Image icon;
        [Tooltip("Clicking the balloon body: runs the notification's action, then closes.")]
        [SerializeField] private Button body;
        [SerializeField] private Button closeButton;
        [Tooltip("The pointed tail. A notification with an anchor slides the balloon sideways until this sits over it.")]
        [SerializeField] private RectTransform tail;
        [Tooltip("An empty point on the tail's sharp end. Aimed with this when set; the tail's centre otherwise, which is off by half its width.")]
        [SerializeField] private RectTransform tailTip;

        [Header("Size")]
        [Tooltip("Grow or shrink the balloon to its text every time, keeping the width set in the scene. " +
                 "Off: the height set in the scene stays.")]
        [SerializeField] private bool fitHeight = true;
        [Tooltip("Space under the lowest of the icon and the message.")]
        [SerializeField] private float bottomPadding = 12f;

        [Header("Timing")]
        [Tooltip("Seconds a balloon stays before it fades out by itself.")]
        [SerializeField] private float visibleSeconds = 6f;
        [SerializeField] private float fadeSeconds = 0.2f;
        [Tooltip("Pause between two queued balloons.")]
        [SerializeField] private float gapSeconds = 0.3f;

        private struct Entry
        {
            public Notification Notification;
            public bool Silent;
        }

        private readonly Queue<Entry> queue = new();
        private CanvasGroup group;
        private Notification current;
        private Coroutine running;
        private Vector2 home;
        private bool homeRead;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            if (body != null) body.onClick.AddListener(Click);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            // Hidden with the OS (minimised, powered off): nothing half-faded comes back later.
            running = null;
            current = null;
        }

        /// <summary>It is on screen or waiting in the queue.</summary>
        public bool IsShowing(Notification notification) =>
            notification != null && (current == notification || Waiting(notification));

        private bool Waiting(Notification notification)
        {
            foreach (var entry in queue)
                if (entry.Notification == notification) return true;
            return false;
        }

        /// <summary>Takes it off: fades out if on screen, leaves the queue if waiting.</summary>
        public void Dismiss(Notification notification)
        {
            if (notification == null) return;
            if (current == notification) Close();
            else if (Waiting(notification))
            {
                var keep = queue.ToArray();
                queue.Clear();
                foreach (var waiting in keep)
                    if (waiting.Notification != notification) queue.Enqueue(waiting);
            }
        }

        /// <summary>Shows it now, or after the ones already waiting. Silent: no sound, e.g. the bell showing an old one again.</summary>
        public void Show(Notification notification, bool silent = false)
        {
            if (notification == null) return;

            queue.Enqueue(new Entry { Notification = notification, Silent = silent });
            gameObject.SetActive(true);
            if (running == null) running = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            while (queue.Count > 0)
            {
                var entry = queue.Dequeue();
                current = entry.Notification;
                Fill(current);
                if (!entry.Silent) PlaySound(current);

                yield return Fade(0f, 1f);

                float until = Time.unscaledTime + visibleSeconds;
                while (current != null && Time.unscaledTime < until) yield return null;

                yield return Fade(group.alpha, 0f);
                current = null;

                if (queue.Count > 0) yield return new WaitForSecondsRealtime(gapSeconds);
            }

            running = null;
            gameObject.SetActive(false);
        }

        private static void PlaySound(Notification notification)
        {
            var sound = SystemSoundManager.Instance;
            if (sound == null) return;
            if (notification.Warning) sound.PlayWarning();
            else sound.PlayNotification();
        }

        private void Fill(Notification notification)
        {
            if (title != null) title.text = notification.Title;
            if (message != null) message.text = notification.Message;
            if (icon != null)
            {
                icon.sprite = notification.Icon;
                icon.gameObject.SetActive(notification.Icon != null);
            }

            if (fitHeight) FitHeight();
            Aim(notification.Anchor);
        }

        /// <summary>
        /// Back to where the scene put it (over the bell), then, for an anchored notification,
        /// sideways until the tail's tip is over the anchor's centre.
        /// </summary>
        private void Aim(RectTransform anchor)
        {
            var root = (RectTransform)transform;
            if (!homeRead)
            {
                home = root.anchoredPosition;
                homeRead = true;
            }
            root.anchoredPosition = home;
            if (anchor == null || tail == null || root.parent == null) return;

            var parent = root.parent;
            float target = parent.InverseTransformPoint(anchor.TransformPoint(anchor.rect.center)).x;
            var point = tailTip != null ? tailTip : tail;
            float tip = parent.InverseTransformPoint(point.TransformPoint(point.rect.center)).x;
            root.anchoredPosition += new Vector2(target - tip, 0f);
        }

        /// <summary>
        /// As tall as what is in it: the message's top edge and its wrapped text, or the icon,
        /// whichever goes lower, plus the bottom padding. The pivot is at the bottom, so it grows
        /// upwards and the tail stays on the tray.
        /// </summary>
        private void FitHeight()
        {
            var root = (RectTransform)transform;
            float needed = 0f;

            if (message != null)
            {
                var rect = message.rectTransform;
                // The message is stretched: its top sits this far under the balloon's top edge.
                float top = -rect.offsetMax.y;
                float width = root.rect.width - rect.offsetMin.x + rect.offsetMax.x;
                needed = top + message.GetPreferredValues(message.text, width, 0f).y;
            }

            if (icon != null && icon.gameObject.activeSelf)
            {
                var rect = icon.rectTransform;
                needed = Mathf.Max(needed, -rect.anchoredPosition.y + rect.rect.height);
            }

            root.sizeDelta = new Vector2(root.sizeDelta.x, Mathf.Ceil(needed + bottomPadding));
        }

        private IEnumerator Fade(float from, float to)
        {
            group.blocksRaycasts = to > 0f;
            for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, t / fadeSeconds);
                yield return null;
            }
            group.alpha = to;
        }

        private void Click()
        {
            var clicked = current;
            Close();
            clicked?.OnClick?.Invoke();
        }

        /// <summary>Ends the one showing; the next in the queue follows.</summary>
        private void Close() => current = null;
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The XP style balloon over the tray. Its look and place are set in the scene; this fills
    /// it in and fades it in and out. Several notifications show at once, stacked upwards from
    /// the tray: the scene's balloon is the bottom one and copies of it the rest,
    /// up to <see cref="maxShown"/>; more wait for a place. When one goes, the ones above slide
    /// down. Each plays its sound as it comes up. Clicking a balloon does what its notification
    /// says, its X just closes it. Only the bottom one keeps its tail, aimed at the tray icon.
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
        [Tooltip("What a notification without an icon of its own points at: the bell.")]
        [SerializeField] private RectTransform bell;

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

        [Header("Stack")]
        [Tooltip("Balloons on screen at once, stacked upwards. More wait for one to go.")]
        [SerializeField] private int maxShown = 4;
        [Tooltip("Space between two stacked balloons.")]
        [SerializeField] private float stackGap = 8f;
        [Tooltip("Seconds a balloon takes to slide into its place when the stack changes.")]
        [SerializeField] private float slideSeconds = 0.15f;

        private struct Entry
        {
            public Notification Notification;
            public bool Silent;
        }

        // Shared by the scene's balloon and its copies.
        private sealed class Stack
        {
            public NotificationBalloon original;
            public readonly List<NotificationBalloon> all = new();
            // Bottom first.
            public readonly List<NotificationBalloon> shown = new();
            public readonly Queue<Entry> queue = new();
            public Vector2 home;
        }

        private enum Phase { Idle, In, Shown, Out }

        // Every balloon in every stack, for "is the pointer on a balloon".
        private static readonly List<NotificationBalloon> everyBalloon = new();

        private Stack stack;
        private CanvasGroup group;
        private Notification current;
        // The tray icon it points at, kept after it is closed: fading out it stays where it is.
        private RectTransform anchor;
        private Phase phase;
        private float alpha;
        private float until;
        private bool placed;
        // Its own column, over its own icon (the bell for the bell's): it only ever slides up or down,
        // never sideways, and when it reaches the bottom its tail is already over its icon.
        private float columnX;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            everyBalloon.Clear();
            listening = false;
        }

        // Hooked on first use, after the lock screen has cleared its own statics.
        private static bool listening;

        /// <summary>Logged in: what came while the computer was starting or locked comes up a moment later.</summary>
        private static void ReleaseWaiting()
        {
            // The sound manager is always on; the balloons themselves may all be hidden now.
            var host = SystemSoundManager.Instance;
            if (host != null) host.StartCoroutine(AfterSettling());
            else ReleaseNow();
        }

        private static System.Collections.IEnumerator AfterSettling()
        {
            yield return new WaitForSecondsRealtime(OsState.SettleSeconds + 0.05f);
            ReleaseNow();
        }

        private static void ReleaseNow()
        {
            var stacks = new HashSet<Stack>();
            foreach (var balloon in everyBalloon) if (balloon != null && balloon.stack != null) stacks.Add(balloon.stack);
            foreach (var stack in stacks) Pump(stack);
        }

        private void Awake()
        {
            if (body != null) body.onClick.AddListener(Click);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (!everyBalloon.Contains(this)) everyBalloon.Add(this);
            Ensure();
        }

        // The scene's balloon is inactive until its first notification, so asked before its Awake:
        // it starts the stack here. A copy is given its original's stack right after it is made.
        private void Ensure()
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            // The scene's balloon is asked before its Awake: listed here too, so the login finds its stack.
            if (!everyBalloon.Contains(this)) everyBalloon.Add(this);
            if (!listening)
            {
                LoginScreenController.LoggedIn += ReleaseWaiting;
                listening = true;
            }
            if (stack != null) return;
            stack = new Stack { original = this, home = ((RectTransform)transform).anchoredPosition };
            stack.all.Add(this);
        }

        private void OnDestroy() => everyBalloon.Remove(this);

        private void OnDisable()
        {
            // Hidden with the OS (powered off): nothing half-faded comes back later.
            if (phase == Phase.Idle) return;
            phase = Phase.Idle;
            current = null;
            stack?.shown.Remove(this);
        }

        /// <summary>The point is on a balloon on screen (the tutorial lets clicks on them through).</summary>
        public static bool Under(Vector2 screenPoint, Camera eye)
        {
            foreach (var balloon in everyBalloon)
            {
                if (balloon == null || !balloon.isActiveAndEnabled || balloon.phase == Phase.Idle) continue;
                if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)balloon.transform, screenPoint, eye)) return true;
            }
            return false;
        }

        /// <summary>The balloon showing this notification now (coming up or up, not fading out); null if none.</summary>
        public static RectTransform ShowingNow(Notification notification)
        {
            if (notification == null) return null;
            foreach (var balloon in everyBalloon)
                if (balloon != null && balloon.isActiveAndEnabled && balloon.current == notification
                    && (balloon.phase == Phase.In || balloon.phase == Phase.Shown))
                    return (RectTransform)balloon.transform;
            return null;
        }

        /// <summary>It is on screen or waiting.</summary>
        public bool IsShowing(Notification notification)
        {
            Ensure();
            if (notification == null) return false;
            foreach (var balloon in stack.all)
                if (balloon != null && balloon.current == notification) return true;
            foreach (var entry in stack.queue)
                if (entry.Notification == notification) return true;
            return false;
        }

        /// <summary>Takes it off: fades out if on screen, leaves the waiting line otherwise.</summary>
        public void Dismiss(Notification notification)
        {
            Ensure();
            if (notification == null) return;
            foreach (var balloon in stack.all)
                if (balloon != null && balloon.current == notification) balloon.Close();
            if (stack.queue.Count == 0) return;
            var keep = stack.queue.ToArray();
            stack.queue.Clear();
            foreach (var waiting in keep)
                if (waiting.Notification != notification) stack.queue.Enqueue(waiting);
        }

        /// <summary>Shows it now, above the ones already up, or when there is room. Silent: no sound, e.g. the bell showing an old one again.</summary>
        public void Show(Notification notification, bool silent = false)
        {
            Ensure();
            if (notification == null) return;
            stack.queue.Enqueue(new Entry { Notification = notification, Silent = silent });
            Pump(stack);
        }

        /// <summary>As many waiting ones up as there is room for, each in a free balloon (a new copy if none is free).</summary>
        private static void Pump(Stack stack)
        {
            stack.all.RemoveAll(b => b == null);
            stack.shown.RemoveAll(b => b == null);
            if (stack.original == null) return;
            // Not while the computer starts or sits at the lock screen: they wait for the login.
            if (!OsState.Awake) return;
            int room = Mathf.Max(1, stack.original.maxShown);
            while (stack.shown.Count < room && stack.queue.Count > 0)
            {
                var free = stack.all.Find(b => b.phase == Phase.Idle && !stack.shown.Contains(b));
                if (free == null) free = Copy(stack);
                free.Begin(stack.queue.Dequeue());
            }
        }

        private static NotificationBalloon Copy(Stack stack)
        {
            var original = stack.original;
            var go = Instantiate(original.gameObject, original.transform.parent, false);
            go.name = original.name + " " + (stack.all.Count + 1);
            go.transform.SetSiblingIndex(original.transform.GetSiblingIndex() + 1);
            var copy = go.GetComponent<NotificationBalloon>();
            copy.stack = stack;
            copy.group = go.GetComponent<CanvasGroup>();
            copy.phase = Phase.Idle;
            copy.current = null;
            stack.all.Add(copy);
            go.SetActive(false);
            return copy;
        }

        private void Begin(Entry entry)
        {
            current = entry.Notification;
            anchor = current.Anchor;
            phase = Phase.In;
            alpha = 0f;
            placed = false;
            gameObject.SetActive(true);
            stack.shown.Add(this);
            Fill(current);
            group.alpha = 0f;
            if (!entry.Silent) PlaySound(current);
        }

        private void Update()
        {
            if (phase == Phase.Idle) return;
            float step = fadeSeconds > 0f ? Time.unscaledDeltaTime / fadeSeconds : 1f;
            switch (phase)
            {
                case Phase.In:
                    if (current == null) { phase = Phase.Out; break; }
                    alpha = Mathf.Min(1f, alpha + step);
                    if (alpha >= 1f)
                    {
                        phase = Phase.Shown;
                        until = Time.unscaledTime + visibleSeconds;
                    }
                    break;
                case Phase.Shown:
                    if (current == null || Time.unscaledTime >= until) phase = Phase.Out;
                    break;
                case Phase.Out:
                    alpha = Mathf.Max(0f, alpha - step);
                    if (alpha <= 0f)
                    {
                        Finish();
                        return;
                    }
                    break;
            }
            group.alpha = alpha;
            group.blocksRaycasts = phase == Phase.In || phase == Phase.Shown;
            // Going away it fades where it is; only the ones staying move into their places.
            if (phase != Phase.Out) Slide();
        }

        // Faded out: off the stack, the next waiting one up, the ones above slide down.
        private void Finish()
        {
            phase = Phase.Idle;
            current = null;
            group.alpha = 0f;
            stack.shown.Remove(this);
            gameObject.SetActive(false);
            Pump(stack);
        }

        /// <summary>
        /// To its place in the stack: the bottom one over the tray (aimed at its notification's
        /// icon, tail showing), each next one above the one under it, each in its own icon's column.
        /// </summary>
        private void Slide()
        {
            if (!stack.shown.Contains(this)) return;
            // Ones fading out keep no place: a new balloon comes up where it will stay, not above a
            // closing one only to drop down once that one is gone.
            int index = 0;
            float y = stack.home.y;
            foreach (var below in stack.shown)
            {
                if (below == this) break;
                if (below == null || below.phase == Phase.Out) continue;
                y += ((RectTransform)below.transform).rect.height + stackGap;
                index++;
            }
            var root = (RectTransform)transform;
            // A drawn tail leans to its icon, so every balloon stays in the scene's column; an old
            // picture tail cannot, so its balloon stands over its own icon instead.
            var drawn = tail != null ? tail.GetComponent<BalloonTail>() : null;
            if (!placed) columnX = drawn != null ? stack.home.x : AimedX();
            bool showTail = index == 0;
            if (tail != null && tail.gameObject.activeSelf != showTail) tail.gameObject.SetActive(showTail);
            if (drawn != null && showTail) AimTail(drawn);

            var target = new Vector2(columnX, y);
            if (!placed || slideSeconds <= 0f)
            {
                root.anchoredPosition = target;
                placed = true;
                return;
            }
            float k = 1f - Mathf.Exp(-Time.unscaledDeltaTime / Mathf.Max(0.01f, slideSeconds) * 3f);
            root.anchoredPosition = Vector2.Lerp(root.anchoredPosition, target, k);
        }

        /// <summary>
        /// Where the scene put it (over the bell), moved sideways for an anchored notification until
        /// the tail's tip is over the anchor's centre.
        /// </summary>
        /// <summary>The drawn tail's tip over the notification's icon, or over the bell without one.</summary>
        private void AimTail(BalloonTail drawn)
        {
            var at = anchor != null ? anchor : bell;
            if (at == null) return;
            var space = (RectTransform)drawn.transform;
            drawn.Aim(space.InverseTransformPoint(at.TransformPoint(at.rect.center)).x);
        }

        private float AimedX()
        {
            float x = stack.home.x;
            var root = (RectTransform)transform;
            if (anchor == null || tail == null || root.parent == null) return x;
            var parent = root.parent;
            float target = parent.InverseTransformPoint(anchor.TransformPoint(anchor.rect.center)).x;
            var point = tailTip != null ? tailTip : tail;
            float tip = parent.InverseTransformPoint(point.TransformPoint(point.rect.center)).x;
            // The tip sits this far from where the balloon is now; move the balloon by the difference.
            return x + (target - tip) + (root.anchoredPosition.x - x);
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
            // In PleaOS's language: fixed words are looked up here, ones with names in them come translated already.
            if (title != null) title.text = Lang.T(notification.Title);
            if (message != null) message.text = Lang.T(notification.Message);
            if (icon != null)
            {
                icon.sprite = notification.Icon;
                icon.gameObject.SetActive(notification.Icon != null);
            }
            if (fitHeight) FitHeight();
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

        private void Click()
        {
            var clicked = current;
            Close();
            // Seen and dealt with: off the bell's list and its count (2026-11-27). The X only closes
            // the balloon; that one stays on the bell. Tray balloons (network, PleaGuard) are not on it.
            if (clicked != null) Notifications.Remove(clicked);
            clicked?.OnClick?.Invoke();
        }

        /// <summary>Ends this one; the ones above slide down, a waiting one takes the free place.</summary>
        private void Close() => current = null;
    }
}

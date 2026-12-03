using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The tutorial: a walk-through of how to use PleaOS. It opens by itself after the first
    /// login of a session; after that, from the Start menu.
    /// Topics are listed on the left and can be picked in any order, or walked through with Back
    /// and Next. A topic about things on the screen has a bobbing arrow at each of them; pressing
    /// the thing sends its arrow away (back when the topic is shown again). A topic about programs
    /// opens the Start menu to point at them. While the tutorial is open, a clear sheet keeps clicks
    /// off what the topic is not about (<see cref="TutorialBlocker"/>); open windows stay usable.
    /// The buttons, labels, text area, one arrow and the sheet are scene objects (more arrows are
    /// copies of the one); each topic's title, text and targets are set here in the inspector.
    /// Minimising keeps the page; closing starts it over (the window's Closed calls <see cref="Restart"/>).
    /// The first walk-through, the one that opens by itself, is a sandbox: closing it (X skips it)
    /// undoes everything done during it
    /// (<see cref="OsReset"/>). Opened again later from the Start menu it is only a tutorial.
    /// </summary>
    public class Tutorial : MonoBehaviour
    {
        [Serializable]
        public class Pointer
        {
            [Tooltip("What the arrow points at.")]
            public RectTransform target;
            [Tooltip("The way the arrow points, on the screen (0,-1: from above, pointing down). Zero: from the middle of the screen out towards the target.")]
            public Vector2 pointing;
            [Tooltip("Measured from this one's edge instead of the target's, so arrows at things in a row line up (the taskbar, the Start menu). Empty: the target's own edge.")]
            public RectTransform alignTo;
            [Tooltip("Arrows with the same group (above 0) go together: pressing one of their targets sends them all away.")]
            public int group;
            [Tooltip("No arrow at this one: pressing it only sends its group's arrows away.")]
            public bool noArrow;
            [Tooltip("Right up against the target, bobbing a little: for icons in a tight row, where the usual gap leaves the tip over the neighbour.")]
            public bool tight;
        }

        // The numbers are what the scene stores.
        public enum Demo
        {
            None = 0,
            /// <summary>A quiet notification: no balloon, the bell counts 1; clicking the bell shows it.</summary>
            Notice = 3,
            /// <summary>For show only: the network icon crossed out and the Connection Lost balloon; the real connection is untouched.</summary>
            Signal = 4,
        }

        [Serializable]
        public class Topic
        {
            public Button button;
            public string title;
            [TextArea(4, 20)] public string body;
            [Tooltip("Added at the end only in the first walk-through, the one undone when it is closed.")]
            [TextArea(2, 6)] public string firstRunNote;
            [Tooltip("An arrow at each of these while this topic shows. Empty: no arrow.")]
            public Pointer[] pointers;
            [Tooltip("Opens the Start menu while this topic shows (its programs are what it talks about).")]
            public bool openStart;
            [Tooltip("More places that can be clicked while this topic shows, besides the tutorial, the open windows and the targets.")]
            public RectTransform[] allow;
            [Tooltip("Something put on the computer to try while this topic shows, gone when it is left.")]
            public Demo demo;
            [Tooltip("The window's minimise button comes in while this topic shows (the tutorial cannot be minimised otherwise).")]
            public bool showMinimize;
        }

        [SerializeField] private Topic[] topics;
        [Tooltip("Shows the chosen topic's title.")]
        [SerializeField] private TMP_Text heading;
        [Tooltip("Shows the chosen topic's text.")]
        [SerializeField] private TMP_Text text;
        [Tooltip("Scrolls the text; back to the top on every topic.")]
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private Button back;
        [Tooltip("On the last topic it reads Close and closes the tutorial.")]
        [SerializeField] private Button next;
        [SerializeField] private string nextLabel = "Next  >";
        [SerializeField] private string closeLabel = "Close";
        [Tooltip("The arrow on Next, hidden when it reads Close.")]
        [SerializeField] private GameObject nextArrow;
        [Tooltip("Shows where in the tutorial this topic is: 3 / 14.")]
        [SerializeField] private TMP_Text counter;
        [SerializeField] private Color buttonColour = new(1f, 1f, 1f, 0f);
        [SerializeField] private Color chosenColour = new(0.80f, 0.88f, 1f, 1f);
        [Tooltip("The title bar's minimise button, hidden except on topics with Show Minimize.")]
        [SerializeField] private RectTransform minimizeButton;
        [Tooltip("Seconds the minimise button takes to come in or go.")]
        [SerializeField] private float minimizeSeconds = 0.2f;
        private Coroutine minimizeFade;

        [Header("Arrows")]
        [Tooltip("The pointer: an image pointing right, its pivot at the tip, on the screen above everything. Copied when a topic needs more than one.")]
        [SerializeField] private RectTransform arrow;
        [Tooltip("Gap between the tip and the edge of what it points at.")]
        [SerializeField] private float arrowGap = 10f;
        [Tooltip("How far it bobs towards the target and back.")]
        [SerializeField] private float bob = 14f;
        [Tooltip("Bobs per second.")]
        [SerializeField] private float bobSpeed = 1.6f;
        [Tooltip("Seconds it takes to come in when the topic changes, and to go when its target is pressed.")]
        [SerializeField] private float arrowIn = 0.25f;

        [Header("Clicks")]
        [Tooltip("The clear sheet over the screen while the tutorial is open.")]
        [SerializeField] private TutorialBlocker blocker;
        [Tooltip("Where the windows are: open windows stay usable under the sheet.")]
        [SerializeField] private RectTransform windows;
        [SerializeField] private StartMenuController startMenu;
        [Tooltip("Clickable on every page: the notification balloon and the bell.")]
        [SerializeField] private RectTransform[] alwaysAllow;
        [Tooltip("The taskbar's window buttons: only the buttons themselves let clicks through, not the whole strip (it reaches under the tray icons).")]
        [SerializeField] private RectTransform runningApps;
        [Tooltip("Pointed at (and clickable) when a topic opened the Start menu and the player closed it: the way back in.")]
        [SerializeField] private RectTransform startButton;
        [Tooltip("The taskbar: the Start button's arrow lines up with the other taskbar arrows.")]
        [SerializeField] private RectTransform taskbar;

        [Header("Tries")]
        [SerializeField] private string noticeTitle = "Tutorial";
        [TextArea(2, 4)]
        [SerializeField] private string noticeText = "This is a notification. News and warnings come like this.";
        [SerializeField] private Sprite noticeIcon;
        [Tooltip("The tray's network icon: shows a lost connection on the Signal topic.")]
        [SerializeField] private NetworkTray networkTray;
        private Notification notice;

        private int shown = -1;
        private float shownAt;
        private bool fresh = true;
        private bool openedStart;
        // Back from the taskbar: the text stays where it was scrolled to.
        private bool keepScroll;
        private readonly List<RectTransform> arrows = new();
        // Target pressed -> when: its arrow fades away.
        private readonly Dictionary<GameObject, float> gone = new();
        // Arrows the topic does not list but needs now: the way back into the Start menu.
        private readonly List<Pointer> extra = new();
        private Demo running;
        // The Next label's margins as the scene has them (room for the arrow).
        private Vector4? nextMargin;
        private static bool openedThisSession;
        // The tutorial of the first walk-through, until it is closed. Gone with the OS scene too.
        private static Tutorial firstRun;

        private void Awake()
        {
            for (int i = 0; i < topics.Length; i++)
            {
                int index = i;
                if (topics[i].button != null) topics[i].button.onClick.AddListener(() => Show(index));
            }
            if (back != null) back.onClick.AddListener(() => Show(shown - 1));
            if (next != null) next.onClick.AddListener(Next);
            if (arrow != null)
            {
                UiTween.Group(arrow.gameObject);
                arrows.Add(arrow);
            }
            // Every target says when it is pressed.
            foreach (var topic in topics)
            {
                if (topic.pointers == null) continue;
                foreach (var pointer in topic.pointers)
                    if (pointer?.target != null && pointer.target.GetComponent<TutorialTarget>() == null)
                        pointer.target.gameObject.AddComponent<TutorialTarget>();
            }
            if (blocker != null) blocker.Lets = Lets;
        }

        // Opened after a close: the first page. Back from the taskbar: the page it was on.
        private void OnEnable()
        {
            TutorialTarget.Pressed += TargetPressed;
            Lang.Changed += Redraw;
            if (blocker != null) blocker.gameObject.SetActive(true);
            int page = fresh || shown < 0 ? 0 : shown;
            keepScroll = !fresh && shown >= 0;
            shown = -1;
            Show(page);
            fresh = false;
            keepScroll = false;
        }

        private void OnDisable()
        {
            TutorialTarget.Pressed -= TargetPressed;
            Lang.Changed -= Redraw;
            foreach (var a in arrows) if (a != null) a.gameObject.SetActive(false);
            // Minimised, the sheet stays: only the tutorial's taskbar button brings it back (see Lets).
            // Closed, Restart takes the sheet away.
            CloseStart();
            EndDemo();
            // A fade cut short: straight to where it was going.
            if (minimizeFade != null) ShowMinimize(shown >= 0 && topics[shown].showMinimize, false);
        }

        /// <summary>The minimise button comes in (grows and fades in) or goes; the window follows it.</summary>
        private void ShowMinimize(bool on, bool animate)
        {
            var window = GetComponent<Window>();
            if (window != null) window.Minimizable = on;
            if (minimizeButton == null) return;
            var go = minimizeButton.gameObject;
            var group = UiTween.Group(go);
            if (minimizeFade != null)
            {
                StopCoroutine(minimizeFade);
                minimizeFade = null;
            }
            group.interactable = group.blocksRaycasts = on;
            if (!on && !go.activeSelf) return;
            if (!animate || !isActiveAndEnabled || minimizeSeconds <= 0f)
            {
                go.SetActive(on);
                group.alpha = 1f;
                minimizeButton.localScale = Vector3.one;
                return;
            }
            if (on && !go.activeSelf)
            {
                go.SetActive(true);
                group.alpha = 0f;
                minimizeButton.localScale = Vector3.one * 0.6f;
            }
            float fromAlpha = group.alpha;
            float fromScale = minimizeButton.localScale.x;
            minimizeFade = StartCoroutine(UiTween.Run(minimizeSeconds, t =>
            {
                group.alpha = Mathf.Lerp(fromAlpha, on ? 1f : 0f, t);
                minimizeButton.localScale = Vector3.one * Mathf.Lerp(fromScale, on ? 1f : 0.6f, t);
                if (t < 1f) return;
                minimizeFade = null;
                if (on) return;
                go.SetActive(false);
                group.alpha = 1f;
                minimizeButton.localScale = Vector3.one;
            }));
        }

        /// <summary>Next topic; on the last one ("Tutorial completed") the tutorial closes.</summary>
        private void Next()
        {
            if (shown < topics.Length - 1)
            {
                Show(shown + 1);
                return;
            }
            var window = GetComponent<Window>();
            if (window != null) window.Close();
            else gameObject.SetActive(false);
        }

        /// <summary>
        /// The window was closed (not minimised): next time it opens on the first page. Closing the
        /// first walk-through also undoes what was done during it.
        /// </summary>
        public void Restart()
        {
            fresh = true;
            ShowMinimize(false, false);
            if (blocker != null) blocker.gameObject.SetActive(false);
            if (firstRun != this) return;
            firstRun = null;
            OsReset.Forget(windows, windows != null ? windows.parent : null);
        }

        /// <summary>Shows a topic and marks its button.</summary>
        public void Show(int index)
        {
            if (topics == null || topics.Length == 0) return;
            int was = shown;
            shown = Mathf.Clamp(index, 0, topics.Length - 1);
            var topic = topics[shown];
            // A new topic: every arrow comes in again, the pressed ones too.
            if (shown != was)
            {
                shownAt = Time.unscaledTime;
                gone.Clear();
                if (topic.openStart) OpenStart();
                else CloseStart();
                if (topic.demo != running)
                {
                    EndDemo();
                    StartDemo(topic.demo);
                }
                if (scroll != null && !keepScroll) scroll.verticalNormalizedPosition = 1f;
                ShowMinimize(topic.showMinimize, true);
            }
            if (heading != null) heading.text = Lang.T(topic.title);
            if (text != null) text.text = Body(topic);
            if (counter != null) counter.text = $"{shown + 1} / {topics.Length}";
            if (back != null) back.interactable = shown > 0;
            if (next != null)
            {
                var label = next.GetComponentInChildren<TMP_Text>();
                bool last = shown >= topics.Length - 1;
                if (label != null)
                {
                    label.text = Lang.T(last ? closeLabel : nextLabel);
                    // The room kept for the arrow goes with it: "Close" sits in the middle (2026-12-02, it leaned left).
                    if (nextMargin == null) nextMargin = label.margin;
                    label.margin = last ? Vector4.zero : nextMargin.Value;
                }
                if (nextArrow != null) nextArrow.SetActive(!last);
            }
            for (int i = 0; i < topics.Length; i++)
            {
                var graphic = topics[i].button != null ? topics[i].button.targetGraphic : null;
                if (graphic != null) graphic.color = i == shown ? chosenColour : buttonColour;
            }
            Point();
        }

        private string Body(Topic topic)
        {
            // In the chosen language: the inspector's English is the key in Resources/Lang/<code>/pleaos.txt.
            string body = Lang.T(topic.body ?? "");
            if (firstRun == this && !string.IsNullOrEmpty(topic.firstRunNote)) body += "\n\n" + Lang.T(topic.firstRunNote);
            return body;
        }

        /// <summary>The language changed with the tutorial open: the same page, in the new words.</summary>
        private void Redraw()
        {
            if (shown >= 0) Show(shown);
        }

        private void OpenStart()
        {
            if (startMenu == null || startMenu.IsOpen) return;
            startMenu.OpenForTutorial();
            openedStart = true;
        }

        // Only the menu the tutorial opened; one the player opened stays.
        private void CloseStart()
        {
            if (openedStart && startMenu != null && startMenu.IsOpen) startMenu.CloseMenu();
            openedStart = false;
        }

        private void TargetPressed(GameObject pressed)
        {
            if (shown < 0) return;
            int group = -1;
            foreach (var pointer in Pointers())
            {
                if (pointer?.target == null || pointer.target.gameObject != pressed) continue;
                if (!gone.ContainsKey(pressed)) gone[pressed] = Time.unscaledTime;
                if (pointer.group > 0) group = pointer.group;
            }
            // Its group goes with it.
            if (group > 0)
                foreach (var pointer in Pointers())
                    if (pointer?.target != null && pointer.group == group && !gone.ContainsKey(pointer.target.gameObject))
                        gone[pointer.target.gameObject] = Time.unscaledTime;
            // The player took the menu over (opened one of its programs, closed it): it is theirs now.
            if (startMenu != null && pressed.transform.IsChildOf(startMenu.transform)) openedStart = false;
        }

        private void Update()
        {
            KeepOnTop();
            Point();
        }

        /// <summary>The sheet over everything on the screen, the arrows over the sheet.</summary>
        private void KeepOnTop()
        {
            if (blocker == null) return;
            var sheet = blocker.transform;
            var parent = sheet.parent;
            int top = -1;
            for (int i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child == sheet || arrows.Contains(child as RectTransform)) continue;
                top = i;
            }
            if (sheet.GetSiblingIndex() < top) sheet.SetAsLastSibling();
        }

        /// <summary>Where a click may go through the sheet: the tutorial, the open windows, the topic's targets and extras.</summary>
        private bool Lets(Vector2 point, Camera eye)
        {
            // Minimised: nothing but its own taskbar button, which brings it back.
            if (!isActiveAndEnabled)
            {
                var window = GetComponent<Window>();
                return window != null && Inside(window.TaskbarButton, point, eye);
            }
            if (Inside(transform as RectTransform, point, eye)) return true;
            if (windows != null)
            {
                foreach (Transform child in windows)
                    if (child.gameObject.activeInHierarchy && child.GetComponent<Window>() != null && Inside(child as RectTransform, point, eye)) return true;
            }
            // Every balloon of the stack, not only the scene's one.
            if (NotificationBalloon.Under(point, eye)) return true;
            if (runningApps != null && runningApps.gameObject.activeInHierarchy)
                foreach (Transform button in runningApps)
                    if (button.gameObject.activeInHierarchy && Inside(button as RectTransform, point, eye)) return true;
            if (alwaysAllow != null)
                foreach (var area in alwaysAllow)
                    if (area != null && area.gameObject.activeInHierarchy && Inside(area, point, eye)) return true;
            if (shown < 0) return false;
            var topic = topics[shown];
            foreach (var pointer in Pointers())
                if (pointer?.target != null && pointer.target.gameObject.activeInHierarchy && Inside(pointer.target, point, eye)) return true;
            if (topic.allow != null)
                foreach (var area in topic.allow)
                    if (area != null && area.gameObject.activeInHierarchy && Inside(area, point, eye)) return true;
            return false;
        }

        private static bool Inside(RectTransform rect, Vector2 point, Camera eye) =>
            rect != null && RectTransformUtility.RectangleContainsScreenPoint(rect, point, eye);

        /// <summary>
        /// An arrow beside each of the topic's targets, pointing at it and bobbing towards it; none
        /// for a target not on screen (a closed menu). A pressed target's arrow fades away.
        /// </summary>
        private void Point()
        {
            if (arrow == null || shown < 0) return;
            Extras();
            var space = arrow.parent as RectTransform;
            float now = Time.unscaledTime;
            float wave = (1f - Mathf.Cos(now * bobSpeed * Mathf.PI * 2f)) * 0.5f;
            float span = Mathf.Max(0.01f, arrowIn);
            float k = Ease(Mathf.Clamp01((now - shownAt) / span));
            int used = 0;
            foreach (var pointer in Pointers())
            {
                var target = pointer?.target;
                if (target == null || space == null || pointer.noArrow || !target.gameObject.activeInHierarchy) continue;
                float shown01 = k;
                if (gone.TryGetValue(target.gameObject, out float at))
                {
                    float left = 1f - Mathf.Clamp01((now - at) / span);
                    if (left <= 0f) continue;
                    shown01 = Mathf.Min(shown01, Ease(left));
                }
                Place(Arrow(used++), pointer, space, wave, shown01);
            }
            for (int i = used; i < arrows.Count; i++)
                if (arrows[i] != null && arrows[i].gameObject.activeSelf) arrows[i].gameObject.SetActive(false);
        }

        private static float Ease(float t) => 1f - (1f - t) * (1f - t);

        /// <summary>The shown topic's arrows, then the ones it needs right now.</summary>
        private IEnumerable<Pointer> Pointers()
        {
            if (shown < 0) yield break;
            var listed = topics[shown].pointers;
            if (listed != null)
                foreach (var pointer in listed) yield return pointer;
            foreach (var pointer in extra) yield return pointer;
        }

        /// <summary>
        /// Arrows that come and go with what is on the screen: the Start button when the topic opened
        /// the Start menu and it was closed (else the player could not get back in).
        /// </summary>
        private void Extras()
        {
            extra.Clear();
            if (shown < 0) return;
            var topic = topics[shown];
            if (topic.openStart && startButton != null && startMenu != null && !startMenu.IsOpen && !UsedStart(topic))
                extra.Add(new Pointer { target = startButton, pointing = Vector2.down, alignTo = taskbar });
        }

        /// <summary>
        /// One of the topic's Start menu programs was pressed: the menu closed because the program
        /// opened, not to be found again; no arrow sends the player back to Start.
        /// </summary>
        private bool UsedStart(Topic topic)
        {
            if (topic.pointers == null || startMenu == null) return false;
            foreach (var pointer in topic.pointers)
                if (pointer?.target != null && pointer.target.IsChildOf(startMenu.transform) && gone.ContainsKey(pointer.target.gameObject)) return true;
            return false;
        }

        private void StartDemo(Demo demo)
        {
            running = demo;
            switch (demo)
            {
                case Demo.Notice:
                    notice = new Notification(Lang.T(noticeTitle), Lang.T(noticeText), noticeIcon, quiet: true);
                    Notifications.Post(notice);
                    break;
                case Demo.Signal:
                    if (networkTray != null) networkTray.Pretend(true);
                    else running = Demo.None;
                    break;
            }
        }

        // Back to normal at once.
        private void EndDemo()
        {
            switch (running)
            {
                case Demo.Notice:
                    if (notice != null) Notifications.Remove(notice);
                    notice = null;
                    break;
                case Demo.Signal:
                    if (networkTray != null) networkTray.Pretend(false);
                    break;
            }
            running = Demo.None;
        }

        /// <summary>The n-th arrow, a copy of the first when there are not enough; shown and on top.</summary>
        private RectTransform Arrow(int n)
        {
            while (arrows.Count <= n)
            {
                var copy = Instantiate(arrow, arrow.parent);
                copy.name = arrow.name + " " + (arrows.Count + 1);
                arrows.Add(copy);
            }
            var a = arrows[n];
            if (!a.gameObject.activeSelf) a.gameObject.SetActive(true);
            if (a.GetSiblingIndex() != a.parent.childCount - 1) a.SetAsLastSibling();
            return a;
        }

        private static void Box(RectTransform rect, RectTransform space, out Vector2 centre, out Vector2 half)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Vector2 min = space.InverseTransformPoint(corners[0]), max = min;
            for (int i = 1; i < 4; i++)
            {
                Vector2 c = space.InverseTransformPoint(corners[i]);
                min = Vector2.Min(min, c);
                max = Vector2.Max(max, c);
            }
            centre = (min + max) * 0.5f;
            half = (max - min) * 0.5f;
        }

        private void Place(RectTransform a, Pointer pointer, RectTransform space, float wave, float k)
        {
            Box(pointer.target, space, out var centre, out var half);

            Vector2 dir = pointer.pointing;
            if (dir.sqrMagnitude < 0.0001f) dir = centre - space.rect.center;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector2.down;
            dir.Normalize();

            // From the target's middle out to its edge along the line (or to the row's edge, so a row
            // of arrows lines up), then the gap and the bob.
            float toEdge = Edge(dir, half);
            if (pointer.alignTo != null)
            {
                Box(pointer.alignTo, space, out var rowCentre, out var rowHalf);
                // How far the row's edge is from the target's middle, along the line.
                toEdge = Vector2.Dot(rowCentre - centre, -dir) + Edge(dir, rowHalf);
            }
            float back = toEdge + (pointer.tight ? 2f : arrowGap) + wave * (pointer.tight ? bob * 0.35f : bob) + (1f - k) * 60f;
            a.localPosition = centre - dir * back;
            a.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            var g = a.GetComponent<CanvasGroup>();
            if (g != null) g.alpha = k;
        }

        private static float Edge(Vector2 dir, Vector2 half) => Mathf.Min(
            Mathf.Abs(dir.x) > 0.0001f ? half.x / Mathf.Abs(dir.x) : float.MaxValue,
            Mathf.Abs(dir.y) > 0.0001f ? half.y / Mathf.Abs(dir.y) : float.MaxValue);

        // The first login of a session opens the tutorial; later logins (after a lock) do not.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Listen()
        {
            openedThisSession = false;
            firstRun = null;
            LoginScreenController.LoggedIn += OpenFirstTime;
        }

        private static void OpenFirstTime()
        {
            if (openedThisSession) return;
            var tutorials = FindObjectsByType<Tutorial>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (tutorials.Length == 0) return;
            openedThisSession = true;
            firstRun = tutorials[0];
            var window = tutorials[0].GetComponent<Window>();
            if (window != null) window.Open();
            else tutorials[0].gameObject.SetActive(true);
        }
    }
}

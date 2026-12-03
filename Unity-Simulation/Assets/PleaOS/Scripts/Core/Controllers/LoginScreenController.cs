using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace PleaOS
{
    public class LoginScreenController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject loginPanel;
        [SerializeField] private Button loginButton;
        [SerializeField] private Button exitScreenButton;
        [SerializeField] private TextMeshProUGUI errorText;
        [SerializeField] private StartMenuController startMenuController;

        [Header("Configuration")]
        [Tooltip("Seconds for the lock screen to slide in from the right when locking, and back out to the right when logging in. 0: at once.")]
        [SerializeField] private float slideSeconds = 0.3f;

        [Header("Events")]
        [SerializeField] private UnityEvent onLoginSuccess;
        [SerializeField] private UnityEvent onExitScreen;

        public bool IsActive => loginPanel != null ? loginPanel.activeSelf : gameObject.activeSelf;

        /// <summary>Someone logged in (the tutorial opens itself after the first one).</summary>
        public static event System.Action LoggedIn;

        private static readonly System.Collections.Generic.List<LoginScreenController> all = new();

        /// <summary>When the last login happened (unscaled time); balloons wait a moment after it.</summary>
        public static float LoggedInAt { get; private set; } = float.NegativeInfinity;

        /// <summary>A lock screen is up and not on its way out: nobody is logged in (<see cref="OsState"/>).</summary>
        public static bool Showing
        {
            get
            {
                foreach (var login in all) if (login != null && login.IsActive && !login.leaving) return true;
                return false;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            LoggedIn = null;
            all.Clear();
            LoggedInAt = float.NegativeInfinity;
        }

        private RectTransform panelRect;
        private Vector2 home;
        private Coroutine sliding;
        // Dropping away after a login: still on screen, but no longer taking keys.
        private bool leaving;

        private void Awake()
        {
            if (!all.Contains(this)) all.Add(this);
            if (loginPanel == null)
            {
                loginPanel = gameObject;
            }
            panelRect = loginPanel.transform as RectTransform;
            if (panelRect != null) home = panelRect.anchoredPosition;

            // Always ensure the login screen starts active and on top
            EnsureFirstOnScreen();

            // Wired here only: a call in the button's On Click too made every click log in twice
            // (two login sounds, LoggedIn twice; 2026-11-27).
            if (loginButton != null)
            {
                loginButton.onClick.RemoveListener(Login);
                loginButton.onClick.AddListener(Login);
            }

            if (exitScreenButton != null)
            {
                exitScreenButton.onClick.RemoveListener(ExitScreen);
                exitScreenButton.onClick.AddListener(ExitScreen);
            }
        }

        private void Start()
        {
            EnsureFirstOnScreen();
        }

        private void OnEnable()
        {
            EnsureFirstOnScreen();
        }

        public void EnsureFirstOnScreen()
        {
            if (loginPanel != null)
            {
                loginPanel.SetActive(true);
            }
            transform.SetAsLastSibling();

            if (errorText != null)
            {
                errorText.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsActive || leaving) return;
            // Only while the OS takes input (a host can hold the keys back).
            if (!OsInput.Allowed) return;

            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                {
                    Login();
                }
                else if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    ExitScreen();
                }
            }
        }

        public void Login()
        {
            // Not while the computer is off or starting: the screen is dark, nobody can see this screen
            // to log in on it, and logging in blind would skip the lock screen when the power comes back.
            if (OsState.Starting) return;

            if (errorText != null)
            {
                errorText.gameObject.SetActive(false);
            }

            if (loginPanel != null && !leaving)
            {
                Slide(false);
            }

            if (SystemSoundManager.Instance != null) SystemSoundManager.Instance.PlayLogin();
            LoggedInAt = Time.unscaledTime;
            onLoginSuccess?.Invoke();
            LoggedIn?.Invoke();
        }

        public void LogOut()
        {
            if (startMenuController != null && startMenuController.IsOpen)
            {
                startMenuController.CloseMenu();
            }

            EnsureFirstOnScreen();
            Slide(true);
            if (SystemSoundManager.Instance != null) SystemSoundManager.Instance.PlayLock();
        }

        /// <summary>
        /// The lock screen at once, in place, with no slide and no sound: when the power
        /// goes, and the lock screen is simply there when it comes back.
        /// </summary>
        public void LockSilently()
        {
            if (startMenuController != null && startMenuController.IsOpen) startMenuController.CloseMenu();
            if (sliding != null) StopCoroutine(sliding);
            sliding = null;
            leaving = false;
            EnsureFirstOnScreen();
            if (panelRect != null) panelRect.anchoredPosition = home;
        }

        /// <summary>
        /// Cover: the lock screen slides in from the right edge of the screen, right to left, to
        /// cover it. Otherwise it slides back out to the right, left to right, and hides. From wherever it is, so one can turn the
        /// other round halfway.
        /// </summary>
        private void Slide(bool cover)
        {
            if (sliding != null) StopCoroutine(sliding);
            sliding = null;
            leaving = !cover;

            var aside = home + Vector2.right * (panelRect != null && panelRect.rect.width > 0f ? panelRect.rect.width : Window.Desktop.x);
            if (panelRect == null || slideSeconds <= 0f || !isActiveAndEnabled)
            {
                if (panelRect != null) panelRect.anchoredPosition = home;
                if (!cover) Hide();
                return;
            }

            var from = cover && panelRect.anchoredPosition == home ? aside : panelRect.anchoredPosition;
            var to = cover ? home : aside;
            sliding = StartCoroutine(UiTween.Run(slideSeconds, k =>
            {
                panelRect.anchoredPosition = Vector2.Lerp(from, to, k);
                if (k < 1f) return;
                sliding = null;
                if (!cover) Hide();
            }));
        }

        private void Hide()
        {
            leaving = false;
            loginPanel.SetActive(false);
            if (panelRect != null) panelRect.anchoredPosition = home;
        }

        public void ExitScreen()
        {
            Debug.Log("[PleaOS] Exit screen requested.");

            EnsureFirstOnScreen();

            onExitScreen?.Invoke();
        }
    }
}

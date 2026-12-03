using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The note after a power cut: when the power came back and the player logs in
    /// again, a small window in front of everything says the cut was noticed and the unsaved windows
    /// were kept. Only for a cut while someone was logged in. It is silent (a sound would clash
    /// with the balloons' that come up after the login). OK and the window's X close it, and it closes
    /// by itself <see cref="closeAfter"/> seconds after it opened (at the login).
    /// </summary>
    [RequireComponent(typeof(Window))]
    public class PowerNotice : MonoBehaviour
    {
        [SerializeField] private Button ok;
        [SerializeField] private Button close;
        [Tooltip("Seconds after it opens before it closes by itself. 0: it stays until closed.")]
        [SerializeField] private float closeAfter = 5f;

        private static bool pending;
        private static PowerNotice instance;
        private bool wired;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            pending = false;
            instance = null;
        }

        /// <summary>The scene loaded again: a cut before it is not news.</summary>
        internal static void Forget() => pending = false;

        /// <summary>The power went while someone was using the computer (<see cref="OsPower"/> decides).</summary>
        public static void PowerCut() => pending = true;

        /// <summary>Called by <see cref="OsPower"/> once, so the window can be found while it is closed.</summary>
        public void Register()
        {
            instance = this;
            LoginScreenController.LoggedIn -= ShowIfPending;
            LoginScreenController.LoggedIn += ShowIfPending;
        }

        private static void ShowIfPending()
        {
            if (!pending || instance == null) return;
            pending = false;
            instance.ShowNow();
        }

        private void ShowNow()
        {
            Wire();
            var window = GetComponent<Window>();
            window.OpenNow();
            // In front of every window the cut kept.
            transform.SetAsLastSibling();
            if (closeAfter > 0f) StartCoroutine(CloseLater(window));
        }

        private System.Collections.IEnumerator CloseLater(Window window)
        {
            yield return new WaitForSecondsRealtime(closeAfter);
            if (window != null && window.gameObject.activeSelf) window.Close();
        }

        // Wired here only: the buttons' On Click stay empty in the scene.
        private void Wire()
        {
            if (wired) return;
            wired = true;
            var window = GetComponent<Window>();
            if (ok != null) ok.onClick.AddListener(window.Close);
            if (close != null) close.onClick.AddListener(window.Close);
        }
    }
}

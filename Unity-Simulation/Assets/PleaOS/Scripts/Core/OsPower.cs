using System;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The computer's power. With no power the screen goes black and every sound in this OS is
    /// silenced; when it comes back the OS shows its start screen and then the lock screen, like a
    /// computer switched back on. The desktop is kept as it was, windows and all. The tray timer
    /// waits meanwhile (the lock screen holds it). A host cuts and restores it with <see cref="Cut"/>;
    /// in PleaOS's own scene the power is always on unless the test menu cuts it.
    /// </summary>
    public class OsPower : MonoBehaviour
    {
        [SerializeField] private LoginScreenController login;
        [Tooltip("Seconds between two checks for sounds started while off.")]
        [SerializeField] private float muteCheckSeconds = 0.25f;
        [Tooltip("Shown when the power comes back, while the computer starts (the restart screen, the ring and the name).")]
        [SerializeField] private RebootScreen bootScreen;
        [Tooltip("The note shown after the login that follows a power cut.")]
        [SerializeField] private PowerNotice notice;
        [Tooltip("Seconds the computer takes to start when the power comes back.")]
        [SerializeField] private float bootSeconds = 10f;
        [Tooltip("Black, over everything, while the computer is off.")]
        [SerializeField] private GameObject offCover;

        /// <summary>This OS has power.</summary>
        public static bool On { get; private set; } = true;

        public static event Action<bool> Changed;

        /// <summary>
        /// The power is cut. Set by a host, or by hand from Tools > PleaOS > Test > Power. Cleared on every play.
        /// </summary>
        public static bool Cut;

        private float nextMuteCheck;
        private bool wasQuiet;
        // Someone has logged in since the scene loaded: only then is a cut worth a note after the next login.
        private bool used;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            On = true;
            Cut = false;
            Changed = null;
        }

        private void Awake()
        {
            On = true;
            PowerNotice.Forget();
        }

        private void OnEnable()
        {
            if (notice != null) notice.Register();
            // Anything that runs on its own holds still while the computer is not in use.
            OsInput.Asleep = () => !OsState.Usable;
        }

        private void OnDisable() => SetMuted(false);

        private void Update()
        {
            bool powered = !Cut;
            if (OsState.Usable) used = true;
            if (offCover != null && offCover.activeSelf != Cut)
            {
                offCover.SetActive(Cut);
                OsCursor.Hidden = Cut;
            }
            // Over the lock screen too (it puts itself on top when the computer goes off). Only when
            // under it: the cursor keeps itself last, and the two would swap every frame.
            if (offCover != null && offCover.activeSelf && login != null && login.transform.parent == offCover.transform.parent
                && offCover.transform.GetSiblingIndex() < login.transform.GetSiblingIndex())
                offCover.transform.SetAsLastSibling();
            if (powered != On)
            {
                On = powered;
                if (!powered) PowerOff();
                else PowerOn();
                Changed?.Invoke(powered);
            }

            // Silent while off and while starting: the apps' sounds too.
            bool quiet = OsState.Starting;
            if (quiet && Time.unscaledTime >= nextMuteCheck)
            {
                nextMuteCheck = Time.unscaledTime + muteCheckSeconds;
                SetMuted(true);
            }
            if (wasQuiet && !quiet) SetMuted(false);
            wasQuiet = quiet;
        }

        private void PowerOff()
        {
            SetMuted(true);
            if (used) PowerNotice.PowerCut();
            // The open windows stay where they are; only the menus, which close on any click, go.
            TaskbarManager.CloseMenus();
            if (bootScreen != null) bootScreen.Cancel();
            // The lock screen is what a switched-on computer shows; it is already there under the black.
            if (login != null) login.LockSilently();
        }

        // Back on: the computer starts (a few seconds of the start screen), then the lock screen.
        private void PowerOn()
        {
            // Unmuted once the start screen is over (Update), not now.
            if (bootScreen != null) bootScreen.Show(null, bootSeconds);
        }

        /// <summary>Every sound in this OS's scene, silent or back.</summary>
        private void SetMuted(bool muted)
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var source in root.GetComponentsInChildren<AudioSource>(true))
                {
                    if (source.mute != muted) source.mute = muted;
                    if (muted && source.isPlaying) source.Stop();
                }
            }
        }
    }
}

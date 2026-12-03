using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// Manages volume and playback for PleaOS system/UI sounds.
    /// Kept apart from the apps' own audio and the global AudioListener.
    /// </summary>
    public class SystemSoundManager : MonoBehaviour
    {
        private static SystemSoundManager instance;
        public static SystemSoundManager Instance
        {
            get
            {
                if (instance == null)
                {
#if UNITY_2023_1_OR_NEWER
                    instance = Object.FindAnyObjectByType<SystemSoundManager>();
#else
                    instance = Object.FindObjectOfType<SystemSoundManager>();
#endif
                }
                return instance;
            }
            private set => instance = value;
        }

        private const string PREFS_VOLUME = "PleaOS_SystemVolume";
        private const string PREFS_MUTE = "PleaOS_SystemMute";

        [Header("Audio Source")]
        [SerializeField] private AudioSource audioSource;

        [Header("System Audio Clips (Optional Defaults)")]
        [SerializeField] private AudioClip notificationSound;
        [Tooltip("Connection lost and weak signal balloons.")]
        [SerializeField] private AudioClip warningSound;
        [Tooltip("Login button on the login screen.")]
        [SerializeField] private AudioClip loginSound;
        [Tooltip("Lock button in the Start menu.")]
        [SerializeField] private AudioClip lockSound;
        [Tooltip("Letting go of the volume slider: a sample at the new volume.")]
        [SerializeField] private AudioClip volumeTestSound;

        [Header("Current State")]
        [Range(0f, 1f)]
        [SerializeField] private float volume = 1f;
        [SerializeField] private bool isMuted = false;

        public float Volume => volume;
        public bool IsMuted => isMuted;
        public float EffectiveVolume => isMuted ? 0f : volume;

        public event System.Action<float, bool> OnVolumeChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                }
            }

            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 2D sound

            LoadPreferences();
            UpdateAudioSource();
        }

        private void LoadPreferences()
        {
            volume = PlayerPrefs.GetFloat(PREFS_VOLUME, 1f);
            isMuted = PlayerPrefs.GetInt(PREFS_MUTE, 0) == 1;
        }

        private void SavePreferences()
        {
            PlayerPrefs.SetFloat(PREFS_VOLUME, volume);
            PlayerPrefs.SetInt(PREFS_MUTE, isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            SavePreferences();
            UpdateAudioSource();
            OnVolumeChanged?.Invoke(volume, isMuted);
        }

        public void SetMute(bool mute)
        {
            isMuted = mute;
            SavePreferences();
            UpdateAudioSource();
            OnVolumeChanged?.Invoke(volume, isMuted);
        }

        public void ToggleMute()
        {
            SetMute(!isMuted);
        }

        private void UpdateAudioSource()
        {
            if (audioSource != null)
            {
                audioSource.volume = EffectiveVolume;
                // No power, no sound (OsPower mutes every source; this must not unmute it each frame).
                audioSource.mute = isMuted || OsState.Starting;
            }
        }

        // A host may change the loudness at any time: followed every frame.
        private void Update() => UpdateAudioSource();

        /// <summary>
        /// Plays a system audio clip at the current system volume level.
        /// </summary>
        public void PlaySound(AudioClip clip, float volumeScale = 1.0f)
        {
            if (clip == null || EffectiveVolume <= 0f) return;
            // Still starting (off, start screen): not a sound until the lock screen.
            if (OsState.Starting) return;

            if (audioSource != null)
            {
                // The source's own volume is already the system volume; scaling by it again would square it.
                audioSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
            }
        }

        public void PlayNotification() => PlaySound(notificationSound);
        public void PlayWarning() => PlaySound(warningSound);
        public void PlayLogin() => PlaySound(loginSound);
        public void PlayLock() => PlaySound(lockSound);
        public void PlayVolumeTest() => PlaySound(volumeTestSound);
    }
}

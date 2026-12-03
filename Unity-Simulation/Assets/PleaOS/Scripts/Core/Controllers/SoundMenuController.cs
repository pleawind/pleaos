using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PleaOS
{
    public class SoundMenuController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject soundMenuPanel;
        [SerializeField] private GameObject backdrop;
        [SerializeField] private Button soundButton;

        [Header("Volume Controls")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TextMeshProUGUI volumeText;
        [SerializeField] private Button muteButton;
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Image muteIcon;
        [SerializeField] private TextMeshProUGUI muteText;

        [Header("Slider Visuals (Line and Bar)")]
        [SerializeField] private Image sliderBackground;
        [SerializeField] private Image sliderFill;
        [SerializeField] private Image sliderHandle;
        [Tooltip("Muted, each part keeps its own scene colour multiplied by this: dimmer and grey.")]
        [SerializeField] private Color mutedTint = new Color(0.6f, 0.6f, 0.6f, 1f);

        [Header("Icons / Sprites (Optional)")]
        [SerializeField] private Sprite normalSoundSprite;
        [SerializeField] private Sprite mutedSoundSprite;

        private bool isOpening = false;
        private int lastActionFrame = -1;
        private bool isUpdatingUI = false;

        // The slider parts' own colours from the scene, so the design lives there.
        private Color backgroundColor = Color.white, fillColor = Color.white, handleColor = Color.white;
        private bool colorsRead;

        public bool IsOpen => MenuReveal.IsShown(Panel);

        private GameObject Panel => soundMenuPanel != null ? soundMenuPanel : gameObject;

        private void Awake()
        {
            if (soundMenuPanel == null)
            {
                soundMenuPanel = gameObject;
            }

            if (soundButton != null)
            {
                Navigation nav = soundButton.navigation;
                nav.mode = Navigation.Mode.None;
                soundButton.navigation = nav;

                soundButton.onClick.RemoveListener(ToggleMenu);
                soundButton.onClick.AddListener(ToggleMenu);
            }

            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 1f;
                volumeSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
                volumeSlider.onValueChanged.AddListener(OnSliderValueChanged);
                ResolveSliderVisuals();

                // Letting go of the slider plays a sample at the new volume.
                var release = volumeSlider.GetComponent<SliderRelease>();
                if (release == null) release = volumeSlider.gameObject.AddComponent<SliderRelease>();
                release.Released -= PlayVolumeTest;
                release.Released += PlayVolumeTest;
            }

            if (muteButton != null)
            {
                muteButton.onClick.RemoveListener(ToggleMute);
                muteButton.onClick.AddListener(ToggleMute);
            }

            if (muteToggle != null)
            {
                muteToggle.onValueChanged.RemoveListener(OnMuteToggleChanged);
                muteToggle.onValueChanged.AddListener(OnMuteToggleChanged);
            }

            if (!isOpening)
            {
                CloseMenu();
            }
        }

        private void Start()
        {
            SyncWithSoundManager();
        }

        private void OnEnable()
        {
            if (SystemSoundManager.Instance != null)
            {
                SystemSoundManager.Instance.OnVolumeChanged += OnSystemVolumeChanged;
            }
            SyncWithSoundManager();
        }

        private void OnDisable()
        {
            if (SystemSoundManager.Instance != null)
            {
                SystemSoundManager.Instance.OnVolumeChanged -= OnSystemVolumeChanged;
            }
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && OsInput.Allowed && Keyboard.current.escapeKey.wasPressedThisFrame && IsOpen)
            {
                CloseMenu();
            }
#else
            if (Input.GetKeyDown(KeyCode.Escape) && IsOpen)
            {
                CloseMenu();
            }
#endif
        }

        public void OpenMenu()
        {
            lastActionFrame = Time.frameCount;
            isOpening = true;
            try
            {
#if UNITY_2023_1_OR_NEWER
                var startMenu = FindAnyObjectByType<StartMenuController>();
#else
                var startMenu = FindObjectOfType<StartMenuController>();
#endif
                if (startMenu != null && startMenu.IsOpen)
                {
                    startMenu.CloseMenu();
                }

                var networkMenu = FindAnyObjectByType<NetworkMenuController>();
                if (networkMenu != null && networkMenu.IsOpen) networkMenu.CloseMenu();

                MenuReveal.Show(Panel);

                if (backdrop != null) backdrop.SetActive(true);

                SyncWithSoundManager();
            }
            finally
            {
                isOpening = false;
            }
        }

        public void CloseMenu()
        {
            lastActionFrame = Time.frameCount;
            MenuReveal.Hide(Panel);

            if (backdrop != null) backdrop.SetActive(false);
        }

        /// <summary>The button's click: opens or closes it.</summary>
        public void ToggleMenu()
        {
            if (Time.frameCount == lastActionFrame) return;
            if (IsOpen) CloseMenu();
            else OpenMenu();
        }

        /// <summary>A click beside it (its backdrop): closes it.</summary>
        public void CloseMenuSlow() { if (IsOpen) CloseMenu(); }

        private void PlayVolumeTest()
        {
            if (SystemSoundManager.Instance != null) SystemSoundManager.Instance.PlayVolumeTest();
        }

        public void OnSliderValueChanged(float value)
        {
            if (isUpdatingUI) return;

            if (SystemSoundManager.Instance != null)
            {
                if (SystemSoundManager.Instance.IsMuted && value > 0f)
                {
                    SystemSoundManager.Instance.SetMute(false);
                }
                SystemSoundManager.Instance.SetVolume(value);
            }

            bool currentMute = SystemSoundManager.Instance != null ? SystemSoundManager.Instance.IsMuted : (muteToggle != null ? muteToggle.isOn : false);
            UpdateDisplay(value, currentMute);
        }

        public void ToggleMute()
        {
            bool currentMute = SystemSoundManager.Instance != null ? SystemSoundManager.Instance.IsMuted : (muteToggle != null && muteToggle.isOn);
            bool newMute = !currentMute;

            if (SystemSoundManager.Instance != null)
            {
                SystemSoundManager.Instance.SetMute(newMute);
            }
            if (muteToggle != null)
            {
                muteToggle.SetIsOnWithoutNotify(newMute);
            }

            float currentVol = SystemSoundManager.Instance != null ? SystemSoundManager.Instance.Volume : (volumeSlider != null ? volumeSlider.value : 1f);
            UpdateDisplay(currentVol, newMute);
        }

        public void OnMuteToggleChanged(bool isMuted)
        {
            if (isUpdatingUI) return;

            if (SystemSoundManager.Instance != null)
            {
                SystemSoundManager.Instance.SetMute(isMuted);
            }

            float currentVol = SystemSoundManager.Instance != null ? SystemSoundManager.Instance.Volume : (volumeSlider != null ? volumeSlider.value : 1f);
            UpdateDisplay(currentVol, isMuted);
        }

        private void OnSystemVolumeChanged(float vol, bool muted)
        {
            SyncWithSoundManager();
        }

        private void SyncWithSoundManager()
        {
            float currentVol = SystemSoundManager.Instance != null ? SystemSoundManager.Instance.Volume : (volumeSlider != null ? volumeSlider.value : 1f);
            bool currentMute = SystemSoundManager.Instance != null && SystemSoundManager.Instance.IsMuted;

            isUpdatingUI = true;
            try
            {
                if (volumeSlider != null)
                {
                    volumeSlider.value = currentVol;
                }
                UpdateDisplay(currentVol, currentMute);
            }
            finally
            {
                isUpdatingUI = false;
            }
        }

        private void UpdateDisplay(float vol, bool muted)
        {
            int percent = Mathf.RoundToInt(vol * 100f);
            if (volumeText != null)
            {
                volumeText.text = muted ? $"{percent}% (Muted)" : $"{percent}%";
            }

            if (muteToggle != null)
            {
                muteToggle.SetIsOnWithoutNotify(muted);
            }

            if (muteText != null)
            {
                muteText.text = Lang.T(muted ? "Unmute" : "Mute");
            }

            if (muteIcon != null)
            {
                // Silent either way: muted, or the volume down at 0%.
                bool silent = muted || percent == 0;
                if (silent && mutedSoundSprite != null)
                {
                    muteIcon.sprite = mutedSoundSprite;
                }
                else if (!silent && normalSoundSprite != null)
                {
                    muteIcon.sprite = normalSoundSprite;
                }
                // A muted sprite shows the state itself; without one the icon turns red.
                muteIcon.color = silent && mutedSoundSprite == null ? new Color(1f, 0.4f, 0.4f, 1f) : Color.white;
            }

            // Slider parts keep their own colours; muted dims all of them.
            ResolveSliderVisuals();
            Color tint = muted ? mutedTint : Color.white;

            if (sliderBackground != null) sliderBackground.color = backgroundColor * tint;
            if (sliderFill != null) sliderFill.color = fillColor * tint;
            if (sliderHandle != null) sliderHandle.color = handleColor * tint;
        }

        private void ResolveSliderVisuals()
        {
            if (volumeSlider == null) return;

            if (sliderHandle == null && volumeSlider.handleRect != null)
            {
                sliderHandle = volumeSlider.handleRect.GetComponent<Image>();
            }

            if (sliderFill == null && volumeSlider.fillRect != null)
            {
                sliderFill = volumeSlider.fillRect.GetComponent<Image>();
            }

            if (sliderBackground == null)
            {
                var bg = volumeSlider.transform.Find("Background");
                if (bg != null) sliderBackground = bg.GetComponent<Image>();
            }

            if (!colorsRead)
            {
                colorsRead = true;
                if (sliderBackground != null) backgroundColor = sliderBackground.color;
                if (sliderFill != null) fillColor = sliderFill.color;
                if (sliderHandle != null) handleColor = sliderHandle.color;
            }
        }

        public bool IsSoundButton(GameObject go)
        {
            if (soundButton == null || go == null) return false;
            return go == soundButton.gameObject || go.transform.IsChildOf(soundButton.transform);
        }

        // Aliases for compatibility
        public void Toggle() => ToggleMenu();
        public void Open() => OpenMenu();
        public void Close() => CloseMenu();
    }
}

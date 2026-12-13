using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The popup over the wireless icon, like the sound menu: connected or not, and how strong
    /// the signal is. It follows <see cref="Signal"/> while open. The tray icon
    /// (<see cref="NetworkTray"/>) opens and closes it; the backdrop closes it on a click outside.
    /// </summary>
    public class NetworkMenuController : TrayMenu
    {
        [Header("References")]
        [Tooltip("The tray icon. A click on it while the menu is open only closes the menu.")]
        [SerializeField] private Button networkButton;

        [Header("Status")]
        [SerializeField] private Image signalIcon;
        [Tooltip("0, 1, 2 and 3 bars, drawn for the menu's light background. Offline shows the first.")]
        [SerializeField] private Sprite[] bars = new Sprite[4];
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI signalText;
        [SerializeField] private string connectedText = "Connected";
        [SerializeField] private string offlineText = "No connection";
        [SerializeField] private Color connectedColor = new Color32(0x1E, 0x8E, 0x3E, 0xFF);
        [SerializeField] private Color offlineColor = new Color32(0xC6, 0x28, 0x28, 0xFF);
        [Tooltip("Signal strength by bars, 0 to 3. {0} is the name, {1} the bars.")]
        [SerializeField] private string signalFormat = "Signal: {0} ({1}/3)";
        [SerializeField] private string[] strengthNames = { "None", "Weak", "Good", "Strong" };

        private void OnEnable()
        {
            Signal.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            Signal.Changed -= Refresh;
        }

        protected override void OnOpened() => Refresh();

        public bool IsNetworkButton(GameObject go)
        {
            if (networkButton == null || go == null) return false;
            return go == networkButton.gameObject || go.transform.IsChildOf(networkButton.transform);
        }

        private bool pretending;

        /// <summary>For show only (the tutorial's signal page): reads No connection, 0 bars, while the real connection is left alone.</summary>
        public void Pretend(bool on)
        {
            pretending = on;
            Refresh();
        }

        private void Refresh()
        {
            bool online = Signal.Online && !pretending;
            int count = pretending ? 0 : Signal.Bars;
            int shown = online ? count : 0;

            if (signalIcon != null && shown < bars.Length && bars[shown] != null) signalIcon.sprite = bars[shown];
            if (statusText != null)
            {
                statusText.text = Lang.T(online ? connectedText : offlineText);
                statusText.color = online ? connectedColor : offlineColor;
            }
            if (signalText != null)
            {
                string name = count < strengthNames.Length ? strengthNames[count] : count.ToString();
                signalText.text = Lang.F(signalFormat, Lang.T(name), count);
            }
        }
    }
}

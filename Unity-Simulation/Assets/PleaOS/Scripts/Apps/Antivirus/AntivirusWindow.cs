using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The antivirus window (PleaGuard). Shows that the computer is protected and nothing was found.
    /// The remove button and the progress bar stay hidden: there is nothing to remove.
    /// </summary>
    public class AntivirusWindow : MonoBehaviour
    {
        [SerializeField] private Image shield;
        [SerializeField] private Sprite safeSprite;
        [SerializeField] private TMP_Text status;
        [SerializeField] private TMP_Text detail;
        [SerializeField] private Button button;
        [SerializeField] private GameObject progressBar;

        [Header("Colours")]
        [SerializeField] private Color safeColor = new(0.18f, 0.55f, 0.18f);

        private void OnEnable()
        {
            Refresh();
            Lang.Changed += Refresh;
        }

        private void OnDisable() => Lang.Changed -= Refresh;

        private void Refresh()
        {
            if (shield != null && safeSprite != null) shield.sprite = safeSprite;
            if (status != null)
            {
                status.text = Lang.T("Your computer is protected.");
                status.color = safeColor;
            }
            if (detail != null) detail.text = Lang.T("Real-time protection is on. No threats found.");
            if (button != null) button.gameObject.SetActive(false);
            if (progressBar != null) progressBar.SetActive(false);
        }
    }
}

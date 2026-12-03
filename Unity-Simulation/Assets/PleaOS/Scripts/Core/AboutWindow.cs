using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// About PleaOS, like Windows. winver: the logo on a blue band, the version,
    /// the copyright and who it is licensed to, and OK. The words are scene text, so they read in the chosen language
    /// (OsTranslator). Opened by the terminal's <c>pleaver</c>. OK and the window's X close it; wired here only.
    /// </summary>
    [RequireComponent(typeof(Window))]
    public class AboutWindow : MonoBehaviour
    {
        [SerializeField] private Button ok;
        [SerializeField] private Button close;

        private void Awake()
        {
            var window = GetComponent<Window>();
            if (ok != null) ok.onClick.AddListener(window.Close);
            if (close != null) close.onClick.AddListener(window.Close);
        }
    }
}

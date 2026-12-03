using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// PleaOS in the chosen language. The words
    /// written into the scene (labels, buttons, titles) are English, and each is looked up in the
    /// <see cref="Lang"/> tables (Turkish: Resources/Lang/tr/pleaos.txt) once the OS is up, and again
    /// whenever the language changes. A text that code has written since is taken as its new English; code that writes
    /// words of its own asks <see cref="Lang.T"/> itself (notifications, the tutorial's pages, the antivirus...).
    /// Sits on the PleaOS root in the scene; looks after its own scene only.
    /// </summary>
    public class OsTranslator : MonoBehaviour
    {
        private class Entry
        {
            public string English;
            public string Shown;
        }

        private readonly Dictionary<TMP_Text, Entry> texts = new();

        private void Start()
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
                {
                    // Typed by the player (a text box's own text): not ours to translate.
                    if (text.GetComponentInParent<TMP_InputField>(true) is { } field && field.textComponent == text) continue;
                    texts[text] = new Entry { English = text.text, Shown = text.text };
                }
            }
            Apply();
            Lang.Changed += Apply;
        }

        private void OnDestroy() => Lang.Changed -= Apply;

        private void Apply()
        {
            foreach (var pair in texts)
            {
                var text = pair.Key;
                if (text == null) continue;
                var entry = pair.Value;
                // Written by code since: that is its English now.
                if (text.text != entry.Shown) entry.English = text.text;
                var shown = Lang.T(entry.English);
                if (text.text != shown) text.text = shown;
                entry.Shown = shown;
            }
        }
    }
}

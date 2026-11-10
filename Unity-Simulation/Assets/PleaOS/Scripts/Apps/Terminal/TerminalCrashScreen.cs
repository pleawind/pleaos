using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PleaOS
{
    /// <summary>
    /// The fake crash screen the Terminal throws, old DOS blue-screen style. Its look and text live
    /// in the scene; this blinks the cursor marks in the text and closes on one key, back to the
    /// desktop. Every few other keys pressed one after another add a warning under the last bullet
    /// of the text, angrier each time the player keeps at it.
    /// </summary>
    public class TerminalCrashScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [Tooltip("The only key that closes it.")]
        [SerializeField] private Key closeKey = Key.Y;
        [Tooltip("Every occurrence of this in the text blinks, like a DOS cursor.")]
        [SerializeField] private string blinkMark = "_";
        [Tooltip("Seconds the mark is shown, then the same hidden.")]
        [SerializeField] private float blinkSeconds = 0.5f;

        [Header("Warnings")]
        [Tooltip("How the bullets in the text start. The warning goes in as one more, under the last.")]
        [SerializeField] private string bullet = "* ";
        [Tooltip("One per Presses Per Warning keys pressed in a row, in order; the last one stays. {count} is how many keys have been pressed.")]
        [SerializeField] private string[] warnings =
        {
            "Seriously, stop pressing. It’s embarrassing.",
            "Still going?",
            "...",
            "ALERT ALERT ALERT! STOP PRESSING ALERT!",
            "You successfully broke the game.",
            "Total keys pressed: {count} keys.",
        };
        [Tooltip("Keys pressed in a row for the next warning.")]
        [SerializeField] private int pressesPerWarning = 5;
        [Tooltip("Seconds between two key presses for them to count as one after another. A longer pause starts the count again.")]
        [SerializeField] private float repeatSeconds = 1f;

        private string written;
        private string current;
        private string hidden;
        private bool shown = true;
        private float nextBlink;

        private int streak;
        private float lastPress;
        private int level;
        private int presses;

        /// <summary>Opens it over everything. What the Terminal button calls.</summary>
        public void Show()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }

        private void OnEnable()
        {
            if (text == null) text = GetComponentInChildren<TMP_Text>(true);
            if (text == null) return;

            written = text.text;
            streak = 0;
            level = 0;
            presses = 0;
            Compose();
        }

        private void OnDisable()
        {
            // Back to the text as written, so the scene keeps what was typed into it.
            if (text != null && written != null) text.text = written;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard[closeKey].wasPressedThisFrame)
                {
                    gameObject.SetActive(false);
                    return;
                }

                if (AnyOtherKeyPressed(keyboard)) Pressed();
            }

            if (text == null || Time.unscaledTime < nextBlink) return;

            shown = !shown;
            text.text = shown ? current : hidden;
            nextBlink = Time.unscaledTime + blinkSeconds;
        }

        private bool AnyOtherKeyPressed(Keyboard keyboard)
        {
            foreach (KeyControl control in keyboard.allKeys)
            {
                if (control != null && control.keyCode != closeKey && control.wasPressedThisFrame) return true;
            }
            return false;
        }

        private void Pressed()
        {
            presses++;

            // On the last warning there is nothing left to step to: every key updates it, so a
            // {count} in it ticks up one by one.
            if (warnings != null && warnings.Length > 0 && level >= warnings.Length)
            {
                Compose();
                return;
            }

            bool inRow = streak > 0 && Time.unscaledTime - lastPress <= repeatSeconds;
            streak = inRow ? streak + 1 : 1;
            lastPress = Time.unscaledTime;
            if (streak < Mathf.Max(1, pressesPerWarning)) return;

            streak = 0;
            level++;
            Compose();
        }

        /// <summary>The text as shown now: the warning added under the last bullet, and the blink reset.</summary>
        private void Compose()
        {
            current = written;
            if (level > 0 && warnings != null && warnings.Length > 0)
            {
                var warning = warnings[Mathf.Min(level - 1, warnings.Length - 1)].Replace("{count}", presses.ToString());
                current = WithWarning(written, bullet + warning);
            }

            // Hidden, the mark keeps its width, so nothing after it jumps.
            hidden = string.IsNullOrEmpty(blinkMark) ? current : current.Replace(blinkMark, $"<alpha=#00>{blinkMark}<alpha=#FF>");
            shown = true;
            text.text = current;
            nextBlink = Time.unscaledTime + blinkSeconds;
        }

        /// <summary>The line put under the last bullet; with no bullets, at the end.</summary>
        private string WithWarning(string source, string line)
        {
            var lines = source.Split('\n');
            int last = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (!string.IsNullOrEmpty(bullet) && lines[i].StartsWith(bullet)) last = i;
            }

            if (last < 0) return source + "\n" + line;

            var list = new System.Collections.Generic.List<string>(lines);
            list.Insert(last + 1, line);
            return string.Join("\n", list);
        }
    }
}

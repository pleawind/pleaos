using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The terminal: a console the player types commands into. Everything shows in one text,
    /// output and the line being typed, with even letter widths; an invisible input field
    /// underneath takes the keys. Enter runs the line. Old lines go off the top once the window
    /// is full, whatever its size.
    /// Commands are registered by name through <see cref="Register"/>.
    /// </summary>
    public class Terminal : MonoBehaviour
    {
        [SerializeField] private TMP_Text screen;
        [Tooltip("Invisible; only takes the keys.")]
        [SerializeField] private TMP_InputField input;
        [SerializeField] private string prompt = "C:\\> ";
        [Tooltip("Put before the text: even letter widths, like a console, without a font of its own.")]
        [SerializeField] private string monospace = "<mspace=0.6em>";
        [SerializeField] private float blinkSeconds = 0.5f;
        [Tooltip("Letter size at the window's first size; it grows and shrinks with the window.")]
        [SerializeField] private float baseFontSize = 18f;
        [Tooltip("Lines kept in memory; only as many as fit are shown.")]
        [SerializeField] private int keepLines = 200;
        [Tooltip("Opened by pleaver, as winver opens Windows' About box.")]
        [SerializeField] private Window aboutWindow;
        [TextArea]
        [SerializeField] private string greeting = "PleaOS [Version 1.0]\n© PleaOS. All rights reserved.\n\nType \"help\" for a list of commands.\n";

        /// <summary>Runs a command. Gets what was typed after the name; writes with <see cref="Print"/>.</summary>
        public delegate void Command(Terminal terminal, string args);

        private static readonly Dictionary<string, (Command run, string help)> commands = new(StringComparer.OrdinalIgnoreCase);

        private readonly List<string> lines = new();
        private readonly List<string> history = new();
        private readonly StringBuilder builder = new();
        private int historyIndex;
        private bool cursorShown = true;
        private float nextBlink;
        private string withCursor = "";
        private string withoutCursor = "";
        private Vector2 drawnSize;
        private Vector2 baseSize;

        /// <summary>Adds a command every terminal knows. A name already there is replaced.</summary>
        public static void Register(string name, string help, Command run) => commands[name] = (run, help);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            commands.Clear();
            Register("help", "Lists the commands.", (t, a) =>
            {
                var names = new List<string>(commands.Keys);
                names.Sort(StringComparer.OrdinalIgnoreCase);
                foreach (var n in names) t.Print($"  {n,-8} {Lang.T(commands[n].help)}");
            });
            Register("cls", "Clears the screen.", (t, a) => t.Clear(false));
            Register("echo", "Writes what follows it.", (t, a) => t.Print(a));
            Register("ver", "Shows the PleaOS version.", (t, a) => t.Print("PleaOS [Version 1.0]"));
            // As winver on Windows (2026-12-01): the About box, in a window of its own.
            Register("pleaver", "Opens the About PleaOS window.", (t, a) =>
            {
                if (t.aboutWindow != null) t.aboutWindow.Open();
                else t.Print("PleaOS [Version 1.0]");
            });
            Register("time", "Shows the time.", (t, a) => t.Print(Lang.F("The time is {0}.", TrayClock.Now)));
            Register("exit", "Closes the terminal.", (t, a) => { var w = t.GetComponent<Window>(); if (w != null) w.Close(); });
        }

        private void OnEnable()
        {
            if (input != null)
            {
                input.onSubmit.AddListener(Submit);
                input.onValueChanged.AddListener(Typed);
                input.lineType = TMP_InputField.LineType.SingleLine;
                input.text = "";
                input.ActivateInputField();
            }
            if (!greeted) Clear();
            Draw();
        }

        private void OnDisable()
        {
            if (input == null) return;
            input.onSubmit.RemoveListener(Submit);
            input.onValueChanged.RemoveListener(Typed);
        }

        private void Update()
        {
            if (input != null)
            {
                // Clicking anywhere in the window keeps typing going into the console.
                if (!input.isFocused && GetComponent<Window>() is { } w && w.IsFrontmost()) input.ActivateInputField();
                HistoryKeys();
            }
            // The window was resized: as many lines as fit now.
            if (screen != null && ((RectTransform)screen.transform).rect.size != drawnSize) Draw();
            if (Time.unscaledTime < nextBlink || screen == null) return;
            cursorShown = !cursorShown;
            nextBlink = Time.unscaledTime + blinkSeconds;
            Blink();
        }

        /// <summary>Writes a line (or several, split on new lines).</summary>
        public void Print(string text)
        {
            foreach (var line in (text ?? "").Split('\n')) lines.Add(line);
            if (lines.Count > keepLines) lines.RemoveRange(0, lines.Count - keepLines);
        }

        /// <summary>
        /// Back to how it first opens: empty screen, greeting, nothing typed, no history. The
        /// window's Closed event calls it (closing, EXIT); minimising keeps everything.
        /// </summary>
        public void Restart()
        {
            history.Clear();
            historyIndex = 0;
            if (input != null) input.SetTextWithoutNotify("");
            Clear();
            Draw();
        }

        private bool greeted;

        /// <summary>
        /// Empties the screen. Greets again only when asked (a fresh terminal); CLS leaves just
        /// the prompt, as in Windows, and minimising and coming back does not bring the greeting back.
        /// </summary>
        public void Clear(bool greet = true)
        {
            lines.Clear();
            greeted = true;
            if (greet && !string.IsNullOrEmpty(greeting)) Print(Lang.T(greeting).TrimEnd('\n') + "\n");
        }

        private void Typed(string _)
        {
            cursorShown = true;
            nextBlink = Time.unscaledTime + blinkSeconds;
            Draw();
        }

        private void Submit(string typed)
        {
            Print(prompt + typed);
            Run(typed.Trim());
            if (!string.IsNullOrWhiteSpace(typed)) history.Add(typed);
            historyIndex = history.Count;
            input.text = "";
            input.ActivateInputField();
            Draw();
        }

        private void Run(string line)
        {
            if (line.Length == 0) return;
            int space = line.IndexOf(' ');
            string name = space < 0 ? line : line.Substring(0, space);
            string args = space < 0 ? "" : line.Substring(space + 1).Trim();
            if (commands.TryGetValue(name, out var command))
            {
                try { command.run(this, args); }
                catch (Exception e) { Print(Lang.F("Error: {0}", e.Message)); }
            }
            else Print(Lang.F("'{0}' is not recognized as a command.", name));
            // A blank line after the output, as in Windows; none after CLS, the prompt stays on the top line.
            if (lines.Count > 0) Print("");
        }

        /// <summary>Up and down walk through what was typed before.</summary>
        private void HistoryKeys()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null || !input.isFocused || history.Count == 0 || !OsInput.Allowed) return;
            int step = keyboard.upArrowKey.wasPressedThisFrame ? -1 : keyboard.downArrowKey.wasPressedThisFrame ? 1 : 0;
            if (step == 0) return;
            historyIndex = Mathf.Clamp(historyIndex + step, 0, history.Count);
            input.text = historyIndex < history.Count ? history[historyIndex] : "";
            input.caretPosition = input.text.Length;
        }

        /// <summary>
        /// The lines that fit, then the line being typed with its cursor. The first line shown is
        /// the earliest that still lets everything fit, found by halving. Only on a change; the
        /// cursor blink swaps between two ready texts.
        /// </summary>
        private void Draw()
        {
            if (screen == null) return;
            screen.fontSize = ConsoleScale.FontSize(screen, baseFontSize, ref baseSize);
            string typed = input != null ? Escape(input.text) : "";
            int low = 0, high = lines.Count;
            while (low < high)
            {
                int mid = (low + high) / 2;
                if (Fits(mid, typed)) high = mid;
                else low = mid + 1;
            }
            withCursor = Compose(low, typed, "_");
            withoutCursor = Compose(low, typed, "<alpha=#00>_<alpha=#FF>");
            Blink();
            drawnSize = ((RectTransform)screen.transform).rect.size;
        }

        private bool Fits(int first, string typed)
        {
            screen.text = Compose(first, typed, "_");
            screen.ForceMeshUpdate();
            return !screen.isTextOverflowing;
        }

        private void Blink() => screen.text = cursorShown ? withCursor : withoutCursor;

        private string Compose(int first, string typed, string cursor)
        {
            builder.Clear();
            builder.Append(monospace);
            for (int i = first; i < lines.Count; i++) builder.Append(Escape(lines[i])).Append('\n');
            builder.Append(Escape(prompt)).Append(typed).Append(cursor);
            return builder.ToString();
        }

        /// <summary>What the player typed shows as typed, not as a tag.</summary>
        private static string Escape(string s) => string.IsNullOrEmpty(s) ? s : s.Replace("<", "<noparse><</noparse>");
    }
}

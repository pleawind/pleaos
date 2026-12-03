using System;
using System.Collections.Generic;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The language PleaOS shows. One per machine, kept between sessions. English is the source: code writes its English text
    /// and asks <see cref="T"/> for it, and a language is a set of files that map English lines to its own,
    /// <c>Resources/Lang/&lt;code&gt;/*.txt</c>, one line each:
    /// <code>Main menu => Ana menü</code>
    /// A line starting with # is a comment; <c>\n</c> is a line break. A line with no translation reads in English, so a
    /// missing one shows up rather than breaking. A new language is a new folder and a row in <see cref="Available"/>.
    /// </summary>
    public static class Lang
    {
        private const string PrefKey = "pleaos.language";

        /// <summary>Every language there is, the code and its own name for itself.</summary>
        public static readonly IReadOnlyList<(string Code, string Name)> Available = new[]
        {
            ("en", "English"),
            ("tr", "Türkçe")
        };

        /// <summary>"en", "tr"...</summary>
        public static string Code { get; private set; } = "en";

        public static bool IsEnglish => Code == "en";

        /// <summary>The current language's name for itself: "English", "Türkçe".</summary>
        public static string Name
        {
            get
            {
                foreach (var (code, name) in Available) if (code == Code) return name;
                return Code;
            }
        }

        /// <summary>After <see cref="Set"/> changed it: whatever drew text in the old one draws again.</summary>
        public static event Action Changed;

        private static Dictionary<string, string> table;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            Changed = null;
            table = null;

            // First time on this machine: Turkish if the system is, English otherwise.
            var fallback = Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en";
            Code = Known(PlayerPrefs.GetString(PrefKey, fallback)) ? PlayerPrefs.GetString(PrefKey, fallback) : "en";
        }

        public static void Set(string code)
        {
            if (!Known(code) || code == Code) return;
            Code = code;
            table = null;
            PlayerPrefs.SetString(PrefKey, code);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>The next language in <see cref="Available"/>, round: what a menu row's click does.</summary>
        public static void Next()
        {
            for (var i = 0; i < Available.Count; i++)
                if (Available[i].Code == Code) { Set(Available[(i + 1) % Available.Count].Code); return; }
        }

        /// <summary>The English text in the current language; the English itself when there is no translation.</summary>
        public static string T(string english)
        {
            if (string.IsNullOrEmpty(english) || IsEnglish) return english;
            table ??= Read(Code);
            return table.TryGetValue(english, out var translated) ? translated : english;
        }

        /// <summary><see cref="T"/>, then string.Format with the arguments: "Join {0}" => "{0} oyununa katıl".</summary>
        public static string F(string english, params object[] args) => string.Format(T(english), args);

        private static bool Known(string code)
        {
            foreach (var (c, _) in Available) if (c == code) return true;
            return false;
        }

        private static Dictionary<string, string> Read(string code)
        {
            var map = new Dictionary<string, string>();
            foreach (var file in Resources.LoadAll<TextAsset>("Lang/" + code))
            {
                foreach (var raw in file.text.Split('\n'))
                {
                    var line = raw.TrimEnd('\r');
                    if (line.Length == 0 || line.StartsWith("#")) continue;

                    var at = line.IndexOf(" => ", StringComparison.Ordinal);
                    if (at <= 0) continue;

                    var from = Unescape(line.Substring(0, at));
                    var to = Unescape(line.Substring(at + 4));
                    if (to.Length > 0) map[from] = to;
                }
            }
            return map;
        }

        private static string Unescape(string s) => s.Replace("\\n", "\n");
    }
}

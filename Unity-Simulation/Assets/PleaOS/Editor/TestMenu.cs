using UnityEditor;
using UnityEngine;

namespace PleaOS.Editor
{
    /// <summary>
    /// Tools > PleaOS > Test: events a host would send, without a host. Only in play mode.
    /// Tools > PleaOS > Language works outside play mode too.
    /// </summary>
    static class TestMenu
    {
        const string Root = "Tools/PleaOS/Test/";
        const string Network = Root + "Network/";
        const string Notes = Root + "Notifications/";
        const string Power = Root + "Power/";

        // The language, kept on this machine. In play mode the OS changes at once; outside it, the
        // next play starts in it. The tick shows the current one.
        const string Language = "Tools/PleaOS/Language/";
        [MenuItem(Language + "English")] static void English() => Lang.Set("en");
        [MenuItem(Language + "Türkçe")] static void Turkish() => Lang.Set("tr");
        [MenuItem(Language + "English", true)] static bool EnglishTick() { Menu.SetChecked(Language + "English", Current() == "en"); return true; }
        [MenuItem(Language + "Türkçe", true)] static bool TurkishTick() { Menu.SetChecked(Language + "Türkçe", Current() == "tr"); return true; }
        // Out of play the language is only read when play starts: the saved one is what counts (Lang's own key).
        static string Current() => Application.isPlaying ? Lang.Code : PlayerPrefs.GetString("pleaos.language", Lang.Code);

        [MenuItem(Network + "3 bars")] static void Bars3() => Signal.Set(3, true);
        [MenuItem(Network + "2 bars")] static void Bars2() => Signal.Set(2, true);
        [MenuItem(Network + "1 bar")] static void Bars1() => Signal.Set(1, true);
        [MenuItem(Network + "No connection")] static void Bars0() => Signal.Set(0, false);

        // The power cut by hand: black screen, silence, then the start screen and the lock screen.
        [MenuItem(Power + "Cut")] static void PowerCut() => OsPower.Cut = true;
        [MenuItem(Power + "Restore")] static void PowerRestore() => OsPower.Cut = false;

        [MenuItem(Notes + "Notification")]
        static void Note() => Notifications.Post(new Notification("Test", "A test notification."));

        [MenuItem(Notes + "Warning")]
        static void Warn() => Notifications.Post(new Notification("Test", "A test warning.", null, null, null, true));

        [MenuItem(Network + "3 bars", true)]
        [MenuItem(Network + "2 bars", true)]
        [MenuItem(Network + "1 bar", true)]
        [MenuItem(Network + "No connection", true)]
        [MenuItem(Power + "Cut", true)]
        [MenuItem(Power + "Restore", true)]
        [MenuItem(Notes + "Notification", true)]
        [MenuItem(Notes + "Warning", true)]
        static bool Playing() => Application.isPlaying;
    }
}

using UnityEditor;
using UnityEngine;

namespace PleaOS.Editor
{
    /// <summary>
    /// Tools > PleaOS > Test: test events without anything hosting PleaOS. Only in play mode.
    /// </summary>
    static class TestMenu
    {
        const string Root = "Tools/PleaOS/Test/";

        [MenuItem(Root + "Signal: 3 bars")] static void Bars3() => Signal.Set(3, true);
        [MenuItem(Root + "Signal: 2 bars")] static void Bars2() => Signal.Set(2, true);
        [MenuItem(Root + "Signal: 1 bar")] static void Bars1() => Signal.Set(1, true);
        [MenuItem(Root + "Signal: no connection")] static void Bars0() => Signal.Set(0, false);

        [MenuItem(Root + "Notification")]
        static void Note() => Notifications.Post(new Notification("Test", "A test notification."));

        [MenuItem(Root + "Warning Notification")]
        static void Warn() => Notifications.Post(new Notification("Test", "A test warning.", null, null, null, true));

        [MenuItem(Root + "Timer: 1 minute")] static void Timer1() => TrayTimer.StartTimer(60f);
        [MenuItem(Root + "Timer: stop")] static void TimerStop() => TrayTimer.StopTimer();
        [MenuItem(Root + "Signal: 3 bars", true)]
        [MenuItem(Root + "Signal: 2 bars", true)]
        [MenuItem(Root + "Signal: 1 bar", true)]
        [MenuItem(Root + "Signal: no connection", true)]
        [MenuItem(Root + "Notification", true)]
        [MenuItem(Root + "Warning Notification", true)]
        [MenuItem(Root + "Timer: 1 minute", true)]
        [MenuItem(Root + "Timer: stop", true)]
        static bool Playing() => Application.isPlaying;
    }
}

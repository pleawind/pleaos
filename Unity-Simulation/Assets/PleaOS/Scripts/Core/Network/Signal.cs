using System;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The PC's wireless connection: signal bars (0–3) and whether it is online. Whatever hosts
    /// PleaOS sets it; the tray and the network menu show it. Nothing sets it in PleaOS's own
    /// scene, so there it stays full and online (Tools > PleaOS > Test changes it).
    /// </summary>
    public static class Signal
    {
        public static int Bars { get; private set; } = 3;
        public static bool Online { get; private set; } = true;

        /// <summary>The connection has been set at least once; before that it is only the default.</summary>
        public static bool Reported { get; private set; }

        /// <summary>Bars or connection changed, or the connection was set for the first time.</summary>
        public static event Action Changed;

        public static void Set(int bars, bool online)
        {
            bars = Mathf.Clamp(bars, 0, 3);
            bool first = !Reported;
            Reported = true;
            if (!first && bars == Bars && online == Online) return;
            Bars = bars;
            Online = online;
            Changed?.Invoke();
        }

        // Play mode may start without a domain reload: every session starts full.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Bars = 3;
            Online = true;
            Reported = false;
            Changed = null;
        }
    }
}

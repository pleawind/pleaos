using System;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// Hooks for whatever hosts PleaOS on a screen. Each is optional: unset (PleaOS's own scene),
    /// the keyboard is always the OS's and it plays at full volume.
    /// </summary>
    public static class OsInput
    {
        /// <summary>True while the player is at this screen. Set by the host; null means always.</summary>
        public static Func<bool> Here;

        /// <summary>The keyboard is the OS's this frame. Everything in the OS that reads keys asks this first.</summary>
        public static bool Allowed => Here == null || Here();

        /// <summary>How loud the OS is where the player is, 0-1 (e.g. the screen is across the room).</summary>
        public static Func<float> Loudness;

        /// <summary>1 without a host: full volume.</summary>
        public static float Volume => Loudness == null ? 1f : Mathf.Clamp01(Loudness());

        /// <summary>True while the computer is off, starting or at its lock screen.</summary>
        public static Func<bool> Asleep;

        /// <summary>Nobody is at the desktop: anything that runs on its own holds still.</summary>
        public static bool Paused => Asleep != null && Asleep();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Here = null;
            Loudness = null;
            Asleep = null;
        }
    }
}

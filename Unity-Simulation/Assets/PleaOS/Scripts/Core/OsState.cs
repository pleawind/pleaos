namespace PleaOS
{
    /// <summary>
    /// Whether the computer is up for the player yet. While it is off or on its start screen (when
    /// the power comes back), nothing in it makes a sound and no balloon comes up: it is still
    /// starting. Balloons wait for the login, since the lock screen would cover them while their
    /// time ran out.
    /// </summary>
    public static class OsState
    {
        /// <summary>Off or starting: silent.</summary>
        public static bool Starting => !OsPower.On || RebootScreen.Showing;

        /// <summary>Started and logged in, from the moment Log In is pressed: games and their clocks run.</summary>
        public static bool Usable => !Starting && !LoginScreenController.Showing;

        /// <summary>Seconds after a login before the first balloon: the computer settles in first.</summary>
        public const float SettleSeconds = 1f;

        /// <summary>Started, logged in, and a moment past the login: balloons may come up.</summary>
        public static bool Awake => !Starting && !LoginScreenController.Showing
                                    && UnityEngine.Time.unscaledTime >= LoginScreenController.LoggedInAt + SettleSeconds;
    }
}

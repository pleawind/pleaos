namespace PleaOS
{
    /// <summary>
    /// Something the computer forgets when it starts over: a drawing, a game in progress.
    /// <see cref="OsReset"/> calls <see cref="ResetOnRestart"/> on every one in the OS, open or not.
    /// </summary>
    public interface IRestartReset
    {
        void ResetOnRestart();
    }
}

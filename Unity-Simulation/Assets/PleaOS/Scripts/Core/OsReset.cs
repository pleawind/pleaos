using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The computer forgets what was done on it: every window closes, minimised ones too (so the
    /// taskbar is empty), typed text goes (Notepad, the terminal), and
    /// every <see cref="IRestartReset"/> starts over (Paint's drawing, Minesweeper). The terminal
    /// forgets its history when its window closes.
    /// </summary>
    public static class OsReset
    {
        public static void Forget(Transform windows, Transform screenRoot)
        {
            TaskbarManager.CloseMenus();
            if (windows != null)
            {
                foreach (var window in windows.GetComponentsInChildren<Window>(true)) window.CloseNow();
                foreach (var field in windows.GetComponentsInChildren<TMPro.TMP_InputField>(true)) field.SetTextWithoutNotify("");
            }
            if (screenRoot != null)
            {
                foreach (var app in screenRoot.GetComponentsInChildren<IRestartReset>(true)) app.ResetOnRestart();
            }
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace PleaOS
{
    /// <summary>
    /// What the Start, sound and network menus share (2026-12-14, gathered from three copies): open and close with the
    /// reveal and the backdrop, one menu at a time, Esc closes.
    /// Each menu adds only its own part in <see cref="OnOpened"/> and <see cref="OnClosed"/>.
    /// </summary>
    public abstract class TrayMenu : MonoBehaviour
    {
        [Tooltip("The sheet behind the menu: a click on it closes the menu.")]
        [SerializeField] protected GameObject backdrop;

        // The frame of the last open or close: a click that lands the same frame does not toggle it straight back.
        protected int lastActionFrame = -1;
        // Opened for the first time, the menu's Awake runs inside OpenMenu: it must not close it again.
        protected bool isOpening;

        /// <summary>What shows and hides: the menu's panel.</summary>
        protected virtual GameObject Panel => gameObject;

        public bool IsOpen => MenuReveal.IsShown(Panel);

        protected virtual void Update()
        {
            if (IsOpen && Keyboard.current != null && OsInput.Allowed
                && Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseMenu();
        }

        public void OpenMenu() => Show(true);

        /// <summary>Shows it; <paramref name="withBackdrop"/> false leaves out the sheet that closes it on a click elsewhere.</summary>
        protected void Show(bool withBackdrop)
        {
            lastActionFrame = Time.frameCount;
            isOpening = true;
            try
            {
                TaskbarManager.CloseMenus(this);
                MenuReveal.Show(Panel);
                if (withBackdrop && backdrop != null) backdrop.SetActive(true);
                OnOpened();
            }
            finally
            {
                isOpening = false;
            }
        }

        public void CloseMenu()
        {
            lastActionFrame = Time.frameCount;
            MenuReveal.Hide(Panel);
            if (backdrop != null) backdrop.SetActive(false);
            OnClosed();
        }

        /// <summary>The button's click: opens or closes it.</summary>
        public void ToggleMenu()
        {
            if (Time.frameCount == lastActionFrame) return;
            if (IsOpen) CloseMenu();
            else OpenMenu();
        }

        /// <summary>A click beside it (its backdrop): closes it.</summary>
        public void CloseMenuSlow() { if (IsOpen) CloseMenu(); }

        protected virtual void OnOpened() { }
        protected virtual void OnClosed() { }
    }
}

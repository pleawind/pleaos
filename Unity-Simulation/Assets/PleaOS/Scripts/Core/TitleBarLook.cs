using System;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The focused look of one title bar (2026-12-13): a layer over the bar in the taskbar's sprite and colour, and one over
    /// each title button in a brighter blue or a truer red. The layers are real objects in the scene, each its parent's
    /// first child (over its picture, under its text and glyphs), see-through until the window takes the focus.
    /// <see cref="TaskbarManager"/> says which window has the focus and fades them. Nothing is found by name or sprite:
    /// a new window needs this on its title bar (PleaOS's setup menu adds it), or the taskbar warns once in the Console.
    /// </summary>
    public class TitleBarLook : MonoBehaviour
    {
        [Serializable]
        public class ButtonFill
        {
            [Tooltip("The layer over the button, in its focused sprite.")]
            public Image fill;
            [Tooltip("The button's own picture: the layer takes its hover and press tint.")]
            public Graphic follow;
        }

        [Tooltip("The layer over the bar; it takes the taskbar's sprite and a tone of its colour when the game starts.")]
        [SerializeField] private Image barFill;
        [SerializeField] private ButtonFill[] buttons = Array.Empty<ButtonFill>();

        private float alpha;
        private float target;
        private Color barColor = Color.white;

        public void TakeTaskbarLook(Image taskbar, Color color)
        {
            if (taskbar == null || barFill == null) return;
            barFill.sprite = taskbar.sprite;
            barColor = color;
            Show();
        }

        public void SetFocused(bool focused) => target = focused ? 1f : 0f;

        /// <summary>One step of the fade; <paramref name="step"/> is the share of the whole fade this frame.</summary>
        public void Fade(float step)
        {
            if (alpha == target && !Following()) return;
            alpha = Mathf.MoveTowards(alpha, target, step);
            Show();
        }

        // A button being hovered or pressed changes its tint; the layer over it follows while it is shown.
        private bool Following() => alpha > 0f;

        private void Show()
        {
            if (barFill != null) barFill.color = new Color(barColor.r, barColor.g, barColor.b, barColor.a * alpha);
            foreach (var button in buttons)
            {
                if (button?.fill == null) continue;
                var color = button.follow != null ? button.follow.canvasRenderer.GetColor() : Color.white;
                color.a *= alpha;
                button.fill.color = color;
            }
        }

        private void OnDisable()
        {
            // A closed or hidden window comes back unfocused.
            alpha = target = 0f;
            Show();
        }
    }
}

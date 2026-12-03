using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The PleaOS logo on the Start button (2026-12-01). While the Start menu is open it spins like
    /// the restart screen's ring, clockwise: speeds up, keeps turning at full speed for as long as the
    /// menu stays open, and once it closes slows down evenly to a stop exactly upright, as it was.
    /// Opened again while it is still slowing down, it speeds up from there.
    /// With no menu (About PleaOS, 2026-12-01: "spin like the Start menu's, never stop") it spins for as long as it is
    /// shown, at the same speed.
    /// </summary>
    public class StartLogo : MonoBehaviour
    {
        [Tooltip("The logo that turns. Its pivot is its centre.")]
        [SerializeField] private RectTransform logo;
        [Tooltip("Spins while this menu is open. Empty: spins for as long as it is shown.")]
        [SerializeField] private StartMenuController menu;
        [Tooltip("Degrees a second at full speed while the menu is open.")]
        [SerializeField] private float fullSpeed = 180f;
        [Tooltip("Seconds to reach full speed from standing still, and to stop from it.")]
        [SerializeField] private float rampSeconds = 0.75f;

        // Turned clockwise so far, in degrees (the logo's z is minus this).
        private float turned;
        // Degrees a second, clockwise.
        private float speed;
        private bool spinning;
        // Slowing down to stop exactly at this many degrees turned (a whole number of turns: upright).
        private bool stopping;
        private float stopAt;

        private float Accel => fullSpeed / Mathf.Max(0.01f, rampSeconds);

        private void OnDisable()
        {
            spinning = stopping = false;
            speed = 0f;
            turned = 0f;
            Apply();
        }

        private void Update() => Step(Time.unscaledDeltaTime);

        private void Step(float dt)
        {
            bool open = menu == null || menu.IsOpen;
            if (open && !spinning)
            {
                spinning = true;
                stopping = false;
            }
            else if (!open && spinning)
            {
                spinning = false;
                BeginStop();
            }

            if (spinning)
            {
                speed = Mathf.MoveTowards(speed, fullSpeed, Accel * dt);
                turned += speed * dt;
            }
            else if (stopping)
            {
                // As fast as it can go while still able to stop on the mark, slowing no harder than it sped up.
                float left = stopAt - turned;
                float want = Mathf.Sqrt(2f * Accel * Mathf.Max(0f, left));
                speed = Mathf.MoveTowards(speed, want, Accel * dt);
                float step = speed * dt;
                if (left <= step || speed <= 0f)
                {
                    turned = 0f;
                    speed = 0f;
                    stopping = false;
                }
                else turned += step;
            }

            Apply();
        }

        /// <summary>The menu closed: slow down to the next upright place far enough ahead to stop smoothly.</summary>
        private void BeginStop()
        {
            if (speed <= 0f)
            {
                stopping = false;
                turned = 0f;
                return;
            }
            float need = speed * speed / (2f * Accel);
            stopAt = Mathf.Ceil((turned + need) / 360f) * 360f;
            stopping = true;
        }

        private void Apply()
        {
            if (logo != null) logo.localEulerAngles = new Vector3(0f, 0f, -Mathf.Repeat(turned, 360f));
        }
    }
}

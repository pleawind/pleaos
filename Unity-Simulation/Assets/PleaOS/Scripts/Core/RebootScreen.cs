using System;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The computer starting: black, a broken ring of short bars in the middle and "Restarting"
    /// under it, for a while; then whoever started it carries on (the lock screen).
    /// The ring spins up, turns at full speed for a while, slows down and stops, rests a moment
    /// and goes again. The arcs turn together, as one ring.
    /// The arcs and their bars are scene objects; this only turns the arcs.
    /// </summary>
    public class RebootScreen : MonoBehaviour
    {
        [Tooltip("The arcs that turn, each round the ring's centre. Their bars are their children.")]
        [SerializeField] private RectTransform[] arcs;
        [Tooltip("Seconds one spin takes, from standing still to standing still.")]
        [SerializeField] private float spinSeconds = 5f;
        [Tooltip("Degrees one spin turns, clockwise.")]
        [SerializeField] private float spinDegrees = 2160f;
        [Tooltip("Share of a spin spent speeding up, and the same slowing down; the rest is full speed.")]
        [Range(0.05f, 0.5f)] [SerializeField] private float rampShare = 0.4f;
        [Tooltip("Seconds it stands still between two spins.")]
        [SerializeField] private float restSeconds = 0.6f;
        [Tooltip("Seconds the restart takes, picked between the two.")]
        [SerializeField] private Vector2 seconds = new(10f, 15f);

        private float[] home;
        private float started;
        private float lasts;
        private float asked = -1f;
        private Action done;

        /// <summary>Opens it over everything; calls <paramref name="then"/> once the restart is over and it has closed.</summary>
        public void Show(Action then) => Show(then, -1f);

        /// <summary>
        /// The same for <paramref name="duration"/> seconds instead of the restart's own time: the
        /// computer starting when the power comes back.
        /// </summary>
        public void Show(Action then, float duration)
        {
            done = then;
            asked = duration;
            if (gameObject.activeSelf) lasts = duration > 0f ? duration : lasts;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }

        /// <summary>Gone at once, nothing called (the power went again while it was starting).</summary>
        public void Cancel()
        {
            done = null;
            gameObject.SetActive(false);
        }

        private void Awake()
        {
            // Where each arc sits in the scene: the spin is added to it.
            home = new float[arcs != null ? arcs.Length : 0];
            for (int i = 0; i < home.Length; i++) home[i] = arcs[i] != null ? arcs[i].localEulerAngles.z : 0f;
        }

        // How many are on screen: the computer is still starting while any is.
        private static int showing;
        private bool counted;

        /// <summary>One is on screen: the computer is not up yet (<see cref="OsState"/>).</summary>
        public static bool Showing => showing > 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetShowing() => showing = 0;

        private void OnEnable()
        {
            if (!counted) { showing++; counted = true; }
            started = Time.unscaledTime;
            lasts = asked > 0f ? asked : UnityEngine.Random.Range(seconds.x, Mathf.Max(seconds.x, seconds.y));
            OsCursor.Hidden = true;
            Spin(0f);
        }

        private void OnDisable()
        {
            if (counted) { showing--; counted = false; }
            OsCursor.Hidden = false;
        }

        private void Update()
        {
            float t = Time.unscaledTime - started;
            Spin(t);
            if (t < lasts) return;

            gameObject.SetActive(false);
            var then = done;
            done = null;
            then?.Invoke();
        }

        private void Spin(float t)
        {
            if (arcs == null || home == null) return;
            float spin = Mathf.Max(0.1f, spinSeconds);
            float cycle = spin + Mathf.Max(0f, restSeconds);

            float spins = Mathf.Floor(t / cycle);
            float turned = (spins + Turned(Mathf.Clamp01((t - spins * cycle) / spin))) * spinDegrees;
            for (int i = 0; i < arcs.Length && i < home.Length; i++)
            {
                if (arcs[i] != null) arcs[i].localRotation = Quaternion.Euler(0f, 0f, home[i] - turned);
            }
        }

        /// <summary>
        /// How much of a spin is done at <paramref name="u"/> (0-1 of its time): speeding up, full
        /// speed, slowing down to a stop. The speed eases in and out of each ramp (smoothstep), so it
        /// neither jerks off nor brakes hard at the end, it drifts to a stop.
        /// </summary>
        private float Turned(float u)
        {
            float f = Mathf.Clamp(rampShare, 0.05f, 0.5f);
            float top = 1f / (1f - f);
            if (u < f) return top * f * Ramp(u / f);
            if (u > 1f - f) return 1f - top * f * Ramp((1f - u) / f);
            return top * (u - f / 2f);
        }

        /// <summary>Distance covered while the speed goes 0 to 1 along a smoothstep, over a ramp of length 1.</summary>
        private static float Ramp(float x) => x * x * x - x * x * x * x / 2f;
    }
}

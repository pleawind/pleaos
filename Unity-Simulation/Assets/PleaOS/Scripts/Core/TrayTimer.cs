using System;
using TMPro;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The tray's time slot, where the clock was: time counting up from 00:00, MM:SS (H:MM:SS
    /// from an hour up), that stops when it reaches its length.
    /// For now it starts with play and runs a minute. Anything can start it over with
    /// <see cref="StartTimer"/>. Real time: it keeps counting while the game is paused.
    /// </summary>
    public class TrayTimer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timeText;
        [Tooltip("Seconds it counts up to, then stops there.")]
        [SerializeField] private float lengthSeconds = 60f;
        [Tooltip("Starts counting when play starts. Off: it waits on 00:00 for StartTimer.")]
        [SerializeField] private bool startOnPlay = true;

        private static float startedAt;
        private static float length;
        private static float stoppedAt;
        private static bool started;

        /// <summary>Counting now.</summary>
        public static bool Running { get; private set; }

        /// <summary>Seconds counted so far; stays where it stopped.</summary>
        public static float Elapsed => Running ? Mathf.Min(Time.unscaledTime - startedAt, length) : stoppedAt;

        /// <summary>It reached its length (not when stopped by hand).</summary>
        public static event Action Finished;

        /// <summary>Counts up from 00:00 again, stopping at <paramref name="seconds"/>.</summary>
        public static void StartTimer(float seconds)
        {
            startedAt = Time.unscaledTime;
            length = Mathf.Max(0f, seconds);
            stoppedAt = 0f;
            Running = true;
            started = true;
        }

        /// <summary>Stops where it is.</summary>
        public static void StopTimer()
        {
            stoppedAt = Elapsed;
            Running = false;
        }

        // Play mode may start without a domain reload: nothing is carried over.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Running = false;
            started = false;
            stoppedAt = 0f;
            Finished = null;
        }

        private void Awake()
        {
            if (timeText == null) timeText = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            if (startOnPlay && !started) StartTimer(lengthSeconds);
        }

        private void Update()
        {
            if (Running && Time.unscaledTime - startedAt >= length)
            {
                stoppedAt = length;
                Running = false;
                Finished?.Invoke();
            }

            if (timeText != null) timeText.text = Format(Elapsed);
        }

        private static string Format(float seconds)
        {
            int total = Mathf.FloorToInt(seconds);
            int h = total / 3600, m = total / 60 % 60, s = total % 60;
            return h > 0 ? $"{h}:{m:00}:{s:00}" : $"{m:00}:{s:00}";
        }
    }
}

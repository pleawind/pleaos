using System;
using TMPro;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The tray's clock: the computer's own time, HH:mm.
    /// </summary>
    public class TrayClock : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timeText;

        private int shownMinute = -1;

        /// <summary>The time as the tray shows it.</summary>
        public static string Now => DateTime.Now.ToString("HH:mm");

        private void Awake()
        {
            if (timeText == null) timeText = GetComponent<TextMeshProUGUI>();
        }

        private void Update()
        {
            var now = DateTime.Now;
            int minute = now.Hour * 60 + now.Minute;
            if (minute == shownMinute || timeText == null) return;
            shownMinute = minute;
            timeText.text = now.ToString("HH:mm");
        }
    }
}

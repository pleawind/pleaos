using System;
using System.Collections;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// The few short animations PleaOS has, as in Windows XP: quick, eased out, real time
    /// (they run while the game is paused too).
    /// </summary>
    public static class UiTween
    {
        /// <summary>Calls <paramref name="step"/> every frame with 0..1, eased out, ending on exactly 1.</summary>
        public static IEnumerator Run(float seconds, Action<float> step)
        {
            float start = Time.unscaledTime;
            while (true)
            {
                float t = seconds > 0f ? Mathf.Clamp01((Time.unscaledTime - start) / seconds) : 1f;
                step(1f - (1f - t) * (1f - t) * (1f - t));
                if (t >= 1f) yield break;
                yield return null;
            }
        }

        /// <summary>The object's CanvasGroup, added the first time one is needed.</summary>
        public static CanvasGroup Group(GameObject go)
        {
            var group = go.GetComponent<CanvasGroup>();
            return group != null ? group : go.AddComponent<CanvasGroup>();
        }
    }
}

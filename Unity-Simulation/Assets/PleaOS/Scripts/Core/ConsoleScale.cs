using TMPro;
using UnityEngine;

namespace PleaOS
{
    /// <summary>
    /// Letter size for a console that follows its window, like Minesweeper's cells: the text's
    /// size the first time it is measured counts as 1, and the letters grow and shrink with the
    /// smaller of the two ratios, so a maximised console reads at the same density.
    /// </summary>
    public static class ConsoleScale
    {
        public static float FontSize(TMP_Text text, float baseFontSize, ref Vector2 baseSize)
        {
            var size = ((RectTransform)text.transform).rect.size;
            if (size.x <= 0f || size.y <= 0f) return baseFontSize;
            if (baseSize.x <= 0f || baseSize.y <= 0f) baseSize = size;
            float k = Mathf.Min(size.x / baseSize.x, size.y / baseSize.y);
            return Mathf.Max(8f, baseFontSize * k);
        }

        /// <summary>How many times the first size's lines fit now, with the letters already scaled.</summary>
        public static float Lines(TMP_Text text, Vector2 baseSize, float baseFontSize)
        {
            var size = ((RectTransform)text.transform).rect.size;
            if (baseSize.y <= 0f || text.fontSize <= 0f) return 1f;
            return (size.y / baseSize.y) / (text.fontSize / baseFontSize);
        }
    }
}

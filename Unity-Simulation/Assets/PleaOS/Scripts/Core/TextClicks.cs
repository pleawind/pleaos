using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// Clicking into a text field as in Windows: one click puts the caret there, two
    /// select the word, three the whole line; a fourth the word again, a fifth the line. Clicks count together only
    /// while each comes within <see cref="clickSeconds"/> of the last and lands within <see cref="clickSlop"/>
    /// of it; otherwise, or after a drag, the count starts again. Shift+click is left to the field (it
    /// stretches the selection). Put on the TMP_InputField itself. A field that selects all when it takes the
    /// focus keeps that first click.
    /// <para>The field's own double click (a word, by time alone, never the line) is overruled: this one
    /// sets the selection after the field has handled the press, and once more the frames after, as the
    /// field may still move its caret when it takes the focus.</para>
    /// </summary>
    [RequireComponent(typeof(TMP_InputField))]
    public class TextClicks : MonoBehaviour, IPointerDownHandler, IBeginDragHandler
    {
        [Tooltip("Seconds between two clicks that count together (Windows: 0.5).")]
        [SerializeField] private float clickSeconds = 0.5f;
        [Tooltip("How far the clicks may land from each other, in screen pixels.")]
        [SerializeField] private float clickSlop = 4f;

        private TMP_InputField field;
        private int count;
        private float lastTime = -1f;
        private Vector2 lastAt;

        // The selection to keep for a few frames after a click, string indices.
        private int start, end;
        private int keepFrames;

        private void Awake() => field = GetComponent<TMP_InputField>();

        private void OnDisable()
        {
            count = 0;
            keepFrames = 0;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // A drag selects by itself; the next click starts a new count.
            count = 0;
            keepFrames = 0;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || field == null || !field.IsInteractable()) return;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.shiftKey.isPressed)
            {
                count = 0;
                return;
            }

            var at = Where(eventData);
            // The real clock: the frame clock stands still while the editor sleeps in the background.
            float now = Time.realtimeSinceStartup;
            bool together = count > 0 && now - lastTime <= clickSeconds && (at - lastAt).sqrMagnitude <= clickSlop * clickSlop;
            // 1 caret, 2 word, 3 line; going on, it swings between word and line (4 word, 5 line...).
            count = !together ? 1 : count >= 3 ? 2 : count + 1;
            lastTime = now;
            lastAt = at;

            // A field that selects everything when it takes the focus (as an address bar does): its first
            // click is left to it; a quick second one still selects the word.
            if (count == 1 && field.onFocusSelectAll && !field.isFocused)
            {
                keepFrames = 0;
                return;
            }

            int index = IndexAt(eventData);
            var text = field.text ?? "";
            index = Mathf.Clamp(index, 0, text.Length);
            switch (count)
            {
                case 2: Word(text, index, out start, out end); break;
                case 3: Line(text, index, out start, out end); break;
                default: start = end = index; break;
            }
            keepFrames = 2;
            Apply();
        }

        private void LateUpdate()
        {
            if (keepFrames <= 0) return;
            keepFrames--;
            Apply();
        }

        private void Apply()
        {
            if (field == null) return;
            int length = field.text != null ? field.text.Length : 0;
            field.selectionStringAnchorPosition = Mathf.Clamp(start, 0, length);
            field.selectionStringFocusPosition = Mathf.Clamp(end, 0, length);
            field.ForceLabelUpdate();
        }

        /// <summary>Where the click is, in screen pixels.</summary>
        private static Vector2 Where(PointerEventData eventData) => eventData.position;

        /// <summary>The place in the text the click points at (between two characters), as the field itself works it out.</summary>
        private int IndexAt(PointerEventData eventData)
        {
            var label = field.textComponent;
            if (label == null) return 0;
            var info = label.textInfo;
            if (info == null || info.characterCount == 0) return 0;

            int i = TMP_TextUtilities.GetCursorIndexFromPosition(label, eventData.position, eventData.pressEventCamera, out var side);
            i = Mathf.Clamp(i, 0, info.characterCount - 1);
            if (side == CaretPosition.Right) return info.characterInfo[i].index + info.characterInfo[i].stringLength;
            return i == 0 ? info.characterInfo[0].index : info.characterInfo[i - 1].index + info.characterInfo[i - 1].stringLength;
        }

        private enum Kind { Word, Space, Other, LineEnd }

        private static Kind KindOf(char c)
        {
            if (c == '\n' || c == '\r') return Kind.LineEnd;
            if (char.IsLetterOrDigit(c) || c == '_') return Kind.Word;
            if (char.IsWhiteSpace(c)) return Kind.Space;
            return Kind.Other;
        }

        /// <summary>
        /// The word at <paramref name="index"/>, as Windows picks it: the run of letters and digits the click is on
        /// (or of spaces, between two words); a sign on its own. At the end of a line it takes what is just before.
        /// </summary>
        private static void Word(string text, int index, out int from, out int to)
        {
            from = to = index;
            if (text.Length == 0) return;
            int at = index;
            // The character after the click, or the one before it at a line's end.
            if (at >= text.Length || KindOf(text[at]) == Kind.LineEnd) at--;
            if (at < 0 || KindOf(text[at]) == Kind.LineEnd) return;

            var kind = KindOf(text[at]);
            from = at;
            to = at + 1;
            if (kind == Kind.Other) return;
            while (from > 0 && KindOf(text[from - 1]) == kind) from--;
            while (to < text.Length && KindOf(text[to]) == kind) to++;
        }

        /// <summary>The whole line <paramref name="index"/> is on, between two line breaks (a wrapped line counts as one).</summary>
        private static void Line(string text, int index, out int from, out int to)
        {
            from = index;
            while (from > 0 && text[from - 1] != '\n') from--;
            to = index;
            while (to < text.Length && text[to] != '\n' && text[to] != '\r') to++;
        }
    }
}

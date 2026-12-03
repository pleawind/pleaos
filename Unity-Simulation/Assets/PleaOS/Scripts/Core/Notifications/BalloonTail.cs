using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The balloon's pointed tail, drawn rather than a picture so it can lean: its root stays put
    /// on the balloon's bottom edge and its tip goes to whatever the notification is about (the
    /// bell, the network icon, the shield). Straight under the root it is an even point, both
    /// sides the same; aimed to the left its right side grows longer, and the other way round. Far
    /// off, the root itself moves along the edge, so it leans at most <c>maxLean</c> and never lies flat.
    /// The balloons stay in one column and only the tail moves (2026-11-27).
    /// Laid along the balloon's bottom edge: stretched across it, its top on that edge.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class BalloonTail : MaskableGraphic
    {
        [Tooltip("Where the root's middle is, from the balloon's right edge (negative: inside).")]
        [SerializeField] private float rootFromRight = -30f;
        [SerializeField] private float rootWidth = 18f;
        [Tooltip("How far the tip may be to one side of the root's middle. Further off, the root follows along the edge, so the tail leans but never lies flat.")]
        [SerializeField] private float maxLean = 14f;
        [Tooltip("How far below the balloon the tip is.")]
        [SerializeField] private float depth = 22f;
        [Tooltip("How far the filling reaches up into the balloon, over its border, so the two read as one shape.")]
        [SerializeField] private float overlap = 3f;
        [SerializeField] private float lineWidth = 1.5f;
        [Tooltip("The tip stays this far inside the balloon's left and right edges.")]
        [SerializeField] private float edgeMargin = 10f;
        [SerializeField] private Color fill = new Color32(255, 255, 225, 255);
        [SerializeField] private Color line = new Color32(64, 64, 64, 255);

        private float tipX;
        private bool aimed;

        /// <summary>The tip over this x, in this graphic's own space. Not aimed: straight under the root.</summary>
        public void Aim(float localX)
        {
            if (aimed && Mathf.Abs(localX - tipX) < 0.05f) return;
            tipX = localX;
            aimed = true;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            float top = r.yMax;
            float root = r.xMax + rootFromRight;
            float tip = aimed ? Mathf.Clamp(tipX, r.xMin + edgeMargin, r.xMax - edgeMargin) : root;
            // Under the root: an even point. To one side: the root follows to within maxLean of it,
            // and the tail leans that way, the far side longer.
            root = Mathf.Clamp(root, tip - maxLean, tip + maxLean);
            root = Mathf.Clamp(root, r.xMin + edgeMargin + rootWidth * 0.5f, r.xMax - edgeMargin - rootWidth * 0.5f);

            var left = new Vector2(root - rootWidth * 0.5f, top);
            var right = new Vector2(root + rootWidth * 0.5f, top);
            var point = new Vector2(tip, top - depth);

            // The filling, a little up into the balloon to cover its border between the two roots.
            var up = new Vector2(0f, overlap);
            Quad(vh, left + up, right + up, right, left, fill * color);
            Triangle(vh, left, right, point, fill * color);

            // The two sides' outline, from the balloon's edge to the tip.
            Line(vh, left, point, line * color);
            Line(vh, right, point, line * color);
        }

        private void Line(VertexHelper vh, Vector2 from, Vector2 to, Color c)
        {
            var along = (to - from).normalized;
            var side = new Vector2(-along.y, along.x) * (lineWidth * 0.5f);
            // A hair past the tip so the two lines meet in a point, not a notch.
            to += along * (lineWidth * 0.5f);
            Quad(vh, from - side, from + side, to + side, to - side, c);
        }

        private static void Triangle(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color colour)
        {
            int i = vh.currentVertCount;
            vh.AddVert(a, colour, Vector2.zero);
            vh.AddVert(b, colour, Vector2.zero);
            vh.AddVert(c, colour, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2);
        }

        private static void Quad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color colour)
        {
            int i = vh.currentVertCount;
            vh.AddVert(a, colour, Vector2.zero);
            vh.AddVert(b, colour, Vector2.zero);
            vh.AddVert(c, colour, Vector2.zero);
            vh.AddVert(d, colour, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }
    }
}

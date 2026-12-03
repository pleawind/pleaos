using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The tools above the Paint canvas. The bar and its buttons live in the scene and are
    /// laid out there; this only wires them up and shows which tool, size and colour is on.
    /// </summary>
    public class PaintToolbar : MonoBehaviour
    {
        [SerializeField] private PaintCanvas canvas;
        [Tooltip("The visible bar. The window cannot get narrower than what is on it.")]
        [SerializeField] private RectTransform bar;

        [Header("Tools")]
        [SerializeField] private Button brushButton;
        [SerializeField] private Button eraserButton;
        [SerializeField] private Button clearButton;

        [Header("Brush Sizes")]
        [Tooltip("One button per size, smallest first.")]
        [SerializeField] private Button[] sizeButtons;
        [Tooltip("Brush radius in texture pixels for each size button.")]
        [SerializeField] private int[] sizes = { 1, 3, 6, 12 };

        [Header("Colours")]
        [Tooltip("Shows the colour the brush paints with.")]
        [SerializeField] private Image currentColour;
        [Tooltip("The palette: clicking one picks its own colour, so change a swatch's colour here to change the palette.")]
        [SerializeField] private Image[] swatches;

        [Header("Look")]
        [SerializeField] private Color buttonColour = new Color(0.88f, 0.88f, 0.88f, 1f);
        [Tooltip("The tool and size that are on look pressed in.")]
        [SerializeField] private Color pressedColour = new Color(0.62f, 0.62f, 0.62f, 1f);

        private void Awake()
        {
            if (brushButton != null) brushButton.onClick.AddListener(() => SetErasing(false));
            if (eraserButton != null) eraserButton.onClick.AddListener(() => SetErasing(true));
            if (clearButton != null && canvas != null) clearButton.onClick.AddListener(canvas.ClearCanvas);

            for (int i = 0; i < sizeButtons.Length && i < sizes.Length; i++)
            {
                int size = sizes[i];
                if (sizeButtons[i] != null) sizeButtons[i].onClick.AddListener(() => SetSize(size));
            }

            foreach (var swatch in swatches)
            {
                if (swatch == null) continue;
                var button = swatch.GetComponentInParent<Button>();
                // Read when clicked, not now, so a colour changed in the scene is the one picked.
                if (button != null) button.onClick.AddListener(() => SetColour(swatch.color));
            }

            KeepToolbarOnScreen();
            Refresh();
        }

        // Opening shows the brush as it is now: a restart may have put it back to the start.
        private void OnEnable() => Refresh();

        /// <summary>The window cannot get narrower than the bar's contents.</summary>
        private void KeepToolbarOnScreen()
        {
            if (bar == null) return;

            float left = 0f, right = 0f;
            foreach (RectTransform child in bar)
            {
                if (child.anchorMin.x <= 0f) left = Mathf.Max(left, child.anchoredPosition.x + child.rect.width * (1f - child.pivot.x));
                else if (child.anchorMin.x >= 1f) right = Mathf.Max(right, -child.anchoredPosition.x + child.rect.width * child.pivot.x);
            }

            var window = GetComponentInParent<Window>(true);
            var resizer = window != null ? window.GetComponentInChildren<WindowResizer>(true) : null;
            if (resizer == null) return;

            float needed = left + right + 12f - bar.offsetMin.x + bar.offsetMax.x;
            resizer.MinSize = new Vector2(Mathf.Max(resizer.MinSize.x, needed), resizer.MinSize.y);
        }

        private void SetErasing(bool erasing)
        {
            canvas.Erasing = erasing;
            Refresh();
        }

        private void SetSize(int size)
        {
            canvas.SetBrushSize(size);
            Refresh();
        }

        private void SetColour(Color colour)
        {
            canvas.SetBrushColor(colour);
            Refresh();
        }

        /// <summary>Pressed-in look on the active tool and size; the current colour box shows the colour.</summary>
        private void Refresh()
        {
            if (canvas == null) return;

            Tint(brushButton, !canvas.Erasing);
            Tint(eraserButton, canvas.Erasing);
            for (int i = 0; i < sizeButtons.Length && i < sizes.Length; i++)
            {
                Tint(sizeButtons[i], canvas.BrushSize == sizes[i]);
            }
            if (currentColour != null) currentColour.color = canvas.BrushColor;
        }

        private void Tint(Button button, bool on)
        {
            if (button != null && button.targetGraphic != null) button.targetGraphic.color = on ? pressedColour : buttonColour;
        }
    }
}

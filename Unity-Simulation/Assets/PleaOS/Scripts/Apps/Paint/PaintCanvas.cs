using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// The drawing surface. It takes whatever size the PaintArea is given in the scene: the
    /// texture has one pixel per canvas unit, so the brush stays round at any size.
    /// </summary>
    [RequireComponent(typeof(RawImage))]
    public class PaintCanvas : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IRestartReset
    {
        [Header("Brush Settings")]
        [SerializeField] private Color brushColor = Color.black;
        [SerializeField] private int brushSize = 3;
        [SerializeField] private Color backgroundColor = Color.white;

        private RawImage rawImage;
        private Texture2D drawableTexture;
        private RectTransform rectTransform;
        private Vector2? lastPixelPos = null;
        // The brush as set in the scene: what a restart goes back to.
        private Color startColor;
        private int startSize;

        // The texture only grows. The area shows its top-left part, viewWidth by viewHeight.
        private int textureWidth;
        private int textureHeight;
        private int viewWidth;
        private int viewHeight;

        /// <summary>The eraser paints with the background colour, at the brush size.</summary>
        public bool Erasing { get; set; }

        public Color BrushColor => brushColor;
        public int BrushSize => brushSize;

        private Color InkColor => Erasing ? backgroundColor : brushColor;

        private void Awake()
        {
            rawImage = GetComponent<RawImage>();
            rectTransform = GetComponent<RectTransform>();
            startColor = brushColor;
            startSize = brushSize;

            FitTexture();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (rawImage != null) FitTexture();
        }

        private void OnDestroy()
        {
            if (drawableTexture != null) Destroy(drawableTexture);
        }

        /// <summary>
        /// Keeps the texture at least as big as the area. It never shrinks: a smaller window hides
        /// the edge of the drawing and a bigger one brings it back, as in Paint.
        /// </summary>
        private void FitTexture()
        {
            var size = rectTransform.rect.size;
            int w = Mathf.Max(1, Mathf.CeilToInt(size.x));
            int h = Mathf.Max(1, Mathf.CeilToInt(size.y));

            if (drawableTexture == null || w > textureWidth || h > textureHeight)
            {
                int newWidth = Mathf.Max(w, textureWidth);
                int newHeight = Mathf.Max(h, textureHeight);

                var grown = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };

                var blank = new Color[newWidth * newHeight];
                for (int i = 0; i < blank.Length; i++) blank[i] = backgroundColor;
                grown.SetPixels(blank);

                if (drawableTexture != null)
                {
                    // The drawing stays in the top-left corner, where the area shows it.
                    grown.SetPixels(0, newHeight - textureHeight, textureWidth, textureHeight, drawableTexture.GetPixels());
                    Destroy(drawableTexture);
                }

                grown.Apply();
                drawableTexture = grown;
                textureWidth = newWidth;
                textureHeight = newHeight;
                rawImage.texture = grown;
            }

            viewWidth = w;
            viewHeight = h;
            rawImage.uvRect = new Rect(0f, 1f - (float)h / textureHeight, (float)w / textureWidth, (float)h / textureHeight);
        }

        /// <summary>
        /// The computer restarted: the drawing is gone, as nothing was saved, and Paint is as it
        /// first opens: the brush, its colour and size as set in the scene. The toolbar shows it
        /// when the window next opens.
        /// </summary>
        public void ResetOnRestart()
        {
            if (drawableTexture == null) return; // never opened: already as it starts
            Erasing = false;
            brushColor = startColor;
            brushSize = startSize;
            ClearCanvas();
        }

        public void ClearCanvas()
        {
            Color[] pixels = new Color[textureWidth * textureHeight];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = backgroundColor;
            }
            drawableTexture.SetPixels(pixels);
            drawableTexture.Apply();
            lastPixelPos = null;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // The canvas takes the press, so the window would not hear it: bring it forward here.
            var window = GetComponentInParent<Window>();
            if (window != null) window.BringToFront();

            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (GetPixelCoord(eventData, out Vector2 pixelPos))
            {
                DrawCircle((int)pixelPos.x, (int)pixelPos.y, brushSize, InkColor);
                drawableTexture.Apply();
                lastPixelPos = pixelPos;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            lastPixelPos = null;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;

            // Off the canvas nothing is drawn, and coming back in starts a new stroke instead of a
            // line along the edge from where it left.
            if (!GetPixelCoord(eventData, out Vector2 pixelPos))
            {
                lastPixelPos = null;
                return;
            }
            {
                if (lastPixelPos.HasValue)
                {
                    DrawLine((int)lastPixelPos.Value.x, (int)lastPixelPos.Value.y, (int)pixelPos.x, (int)pixelPos.y, InkColor, brushSize);
                }
                else
                {
                    DrawCircle((int)pixelPos.x, (int)pixelPos.y, brushSize, InkColor);
                }

                drawableTexture.Apply();
                lastPixelPos = pixelPos;
            }
        }

        private bool GetPixelCoord(PointerEventData eventData, out Vector2 pixelCoord)
        {
            pixelCoord = Vector2.zero;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                return false;
            }

            Rect rect = rectTransform.rect;
            // Outside the canvas (dragged off it, or over another window): no pixel at all, rather than
            // one clamped onto the edge.
            if (!rect.Contains(localPoint)) return false;
            float normalizedX = Mathf.InverseLerp(rect.xMin, rect.xMax, localPoint.x);
            float normalizedY = Mathf.InverseLerp(rect.yMin, rect.yMax, localPoint.y);

            // Into the visible top-left part of the texture.
            int px = Mathf.Clamp(Mathf.FloorToInt(normalizedX * viewWidth), 0, viewWidth - 1);
            int py = textureHeight - viewHeight + Mathf.Clamp(Mathf.FloorToInt(normalizedY * viewHeight), 0, viewHeight - 1);

            pixelCoord = new Vector2(px, py);
            return true;
        }

        private void DrawLine(int x0, int y0, int x1, int y1, Color col, int radius)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                DrawCircle(x0, y0, radius, col);

                if (x0 == x1 && y0 == y1) break;

                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }

        private void DrawCircle(int cx, int cy, int r, Color col)
        {
            int minX = Mathf.Max(0, cx - r);
            int maxX = Mathf.Min(textureWidth - 1, cx + r);
            int minY = Mathf.Max(0, cy - r);
            int maxY = Mathf.Min(textureHeight - 1, cy + r);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    {
                        drawableTexture.SetPixel(x, y, col);
                    }
                }
            }
        }

        /// <summary>Picking a colour goes back to the brush, as in Paint.</summary>
        public void SetBrushColor(Color newColor)
        {
            brushColor = newColor;
            Erasing = false;
        }

        public void SetBrushSize(int newSize) => brushSize = Mathf.Clamp(newSize, 1, 20);
    }
}
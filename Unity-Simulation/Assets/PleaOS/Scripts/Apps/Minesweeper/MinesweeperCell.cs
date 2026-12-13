using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PleaOS
{
    public class MinesweeperCell : MonoBehaviour, IPointerClickHandler
    {
        [Header("UI References")]
        [SerializeField] private Image background;
        [SerializeField] private TextMeshProUGUI cellText;

        [Header("Look")]
        [Tooltip("A hidden cell, drawn sliced so its bevel keeps its width at any cell size.")]
        [SerializeField] private Sprite hiddenSprite;
        [Tooltip("An opened cell.")]
        [SerializeField] private Sprite openSprite;
        [Tooltip("Tint of the mine that was clicked.")]
        [SerializeField] private Color explodedColor = new Color(0.9f, 0.2f, 0.2f, 1f);
        [Tooltip("The mine, the same bomb as the Start menu's Minesweeper icon. Without it the cell shows the 💣 character.")]
        [SerializeField] private Sprite mineSprite;
        [Tooltip("How much of the cell the mine covers.")]
        [Range(0.4f, 1f)]
        [SerializeField] private float mineFill = 0.82f;

        public int X { get; private set; }
        public int Y { get; private set; }
        public bool IsMine { get; set; }
        public bool IsRevealed { get; private set; }
        public bool IsFlagged { get; private set; }
        public int AdjacentMines { get; set; }

        public Image Background => background;
        public TextMeshProUGUI CellText => cellText;

        private MinesweeperGame game;
        private Image mineImage;

        private void Awake()
        {
            EnsureReferences();
        }

        public void EnsureReferences()
        {
            if (background == null)
            {
                background = GetComponent<Image>();
            }

            if (cellText == null)
            {
                cellText = GetComponentInChildren<TextMeshProUGUI>();
            }
        }

        /// <summary>Hidden cells look raised, opened ones flat.</summary>
        private void ShowSurface(bool opened, Color tint)
        {
            if (background == null) return;

            var sprite = opened ? openSprite : hiddenSprite;
            if (sprite != null)
            {
                background.sprite = sprite;
                background.type = Image.Type.Sliced;
            }
            background.color = tint;
        }

        /// <summary>How thick the bevel is drawn, set by the game whenever the cell size changes.</summary>
        public void SetBevelScale(float multiplier)
        {
            EnsureReferences();
            if (background != null) background.pixelsPerUnitMultiplier = multiplier;
        }

        public void Init(MinesweeperGame gameInstance, int x, int y)
        {
            game = gameInstance;
            X = x;
            Y = y;
            ResetCell();
        }

        public void ResetCell()
        {
            EnsureReferences();

            IsMine = false;
            IsRevealed = false;
            IsFlagged = false;
            AdjacentMines = 0;

            ShowSurface(false, Color.white);

            if (cellText != null)
            {
                cellText.text = string.Empty;
                cellText.color = Color.black;
            }
            ShowMine(false);
        }

        /// <summary>The mine's picture, made the first time a mine is shown: centred, over the background, under nothing.</summary>
        private void ShowMine(bool show)
        {
            if (mineImage == null)
            {
                if (!show || mineSprite == null) return;
                var go = new GameObject("Mine", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.layer = gameObject.layer;
                var rt = (RectTransform)go.transform;
                rt.SetParent(transform, false);
                float inset = (1f - mineFill) * 0.5f;
                rt.anchorMin = new Vector2(inset, inset);
                rt.anchorMax = new Vector2(1f - inset, 1f - inset);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                mineImage = go.GetComponent<Image>();
                mineImage.sprite = mineSprite;
                mineImage.preserveAspect = true;
                mineImage.raycastTarget = false;
            }
            mineImage.gameObject.SetActive(show);
        }

        private string GetFlagSymbol()
        {
            if (cellText != null && cellText.font != null && cellText.font.HasCharacter(0x1F6A9))
                return "🚩";
            return "⚑";
        }

        private string GetMineSymbol()
        {
            if (cellText != null && cellText.font != null && cellText.font.HasCharacter(0x1F4A3))
                return "💣";
            return "✹";
        }

        private string GetWrongFlagSymbol()
        {
            if (cellText != null && cellText.font != null && cellText.font.HasCharacter(0x274C))
                return "❌";
            return "✖";
        }

        public void SetFlagged(bool flagged)
        {
            if (IsRevealed) return;

            IsFlagged = flagged;
            EnsureReferences();

            if (cellText != null)
            {
                cellText.text = IsFlagged ? GetFlagSymbol() : string.Empty;
                cellText.color = Color.red;
            }
        }

        public void Reveal(bool isExplodedMine = false)
        {
            IsRevealed = true;
            EnsureReferences();

            if (IsMine)
            {
                ShowSurface(true, isExplodedMine ? explodedColor : Color.white);

                ShowMine(mineSprite != null);
                if (cellText != null)
                {
                    cellText.text = mineSprite != null ? string.Empty : GetMineSymbol();
                    cellText.color = Color.black;
                }
            }
            else
            {
                ShowSurface(true, Color.white);

                if (cellText != null)
                {
                    if (AdjacentMines > 0)
                    {
                        cellText.text = AdjacentMines.ToString();
                        cellText.color = GetNumberColor(AdjacentMines);
                    }
                    else
                    {
                        cellText.text = string.Empty;
                    }
                }
            }
        }

        public void ShowWrongFlag()
        {
            EnsureReferences();
            if (cellText != null)
            {
                cellText.text = GetWrongFlagSymbol();
                cellText.color = Color.red;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (game == null) return;

            if (eventData.button == PointerEventData.InputButton.Left)
            {
                game.OnCellLeftClick(this, eventData.clickCount);
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                game.OnCellRightClick(this);
            }
        }

        private Color GetNumberColor(int number)
        {
            switch (number)
            {
                case 1: return new Color(0.0f, 0.0f, 0.9f);       // 1 = Blue
                case 2: return new Color(0.0f, 0.5f, 0.0f);       // 2 = Green
                case 3: return new Color(0.85f, 0.0f, 0.0f);      // 3 = Red
                case 4: return new Color(0.0f, 0.0f, 0.5f);       // 4 = Dark blue
                case 5: return new Color(0.5f, 0.0f, 0.0f);       // 5 = Maroon / dark red
                case 6: return new Color(0.0f, 0.5f, 0.5f);       // 6 = Teal / cyan
                case 7: return Color.black;                       // 7 = Black
                case 8: return new Color(0.45f, 0.45f, 0.45f);   // 8 = Grey
                default: return Color.black;
            }
        }
    }
}

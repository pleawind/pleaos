using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS
{
    public class MinesweeperGame : MonoBehaviour
    {
        public enum GameState
        {
            Ready,
            Playing,
            Won,
            Lost
        }

        [Header("Game Configuration")]
        [SerializeField] private int gridWidth = 9;
        [SerializeField] private int gridHeight = 9;
        [SerializeField] private int totalMines = 10;

        [Header("Prefab & Hierarchy References")]
        [SerializeField] private GameObject cellPrefab;
        [Tooltip("Everything under the title bar. The board is centred in it.")]
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform header;
        [SerializeField] private RectTransform mineCounterBox;
        [SerializeField] private RectTransform timerBox;
        [SerializeField] private RectTransform gridContainer;
        [SerializeField] private Button smileyButton;
        [SerializeField] private Image faceImage;
        [SerializeField] private TextMeshProUGUI mineCounterText;
        [SerializeField] private TextMeshProUGUI timerText;

        [Header("Faces")]
        [SerializeField] private Sprite faceReady;
        [SerializeField] private Sprite faceWon;
        [SerializeField] private Sprite faceLost;

        [Header("Layout")]
        [Tooltip("Header height, in cells. Everything in the header scales with the cell size.")]
        [SerializeField] private float headerCells = 1.7f;
        [Tooltip("Space around the board and between the header and the grid.")]
        [SerializeField] private float boardMargin = 8f;
        [Tooltip("Border width, in pixels, of the sliced bevel sprites (frame, cells, smiley button).")]
        [SerializeField] private int bevelPixels = 3;

        public int Width => gridWidth;
        public int Height => gridHeight;
        public int TotalMines => totalMines;
        public GameState State => gameState;

        private MinesweeperCell[,] grid;
        private GameState gameState = GameState.Ready;
        private bool isFirstClick = true;
        private int flaggedCount = 0;
        private int revealedCount = 0;
        private int elapsedSeconds = 0;
        private Coroutine timerCoroutine;

        private void Awake()
        {
            EnforceWindowMinSize();
            InitializeGrid();
            ResetGame();
            UpdateLayout();
        }

        private void Start()
        {
            EnforceWindowMinSize();
            UpdateLayout();
        }

        private void OnEnable()
        {
            EnforceWindowMinSize();
            if (smileyButton != null)
            {
                smileyButton.onClick.RemoveListener(ResetGame);
                smileyButton.onClick.AddListener(ResetGame);
            }
            UpdateLayout();
        }

        private void OnDisable()
        {
            StopTimer();
        }

        private void OnRectTransformDimensionsChange()
        {
            UpdateLayout();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            EnforceWindowMinSize();
            UpdateLayout();
        }
#endif

        public void EnforceWindowMinSize()
        {
            var resizer = GetComponentInChildren<WindowResizer>(true);
            if (resizer != null)
            {
                resizer.MinSize = new Vector2(300f, 390f);
                resizer.MaxSize = new Vector2(1920f, 1080f);
            }

            RectTransform winRt = GetComponent<RectTransform>();
            if (winRt != null)
            {
                Vector2 cur = winRt.sizeDelta;
                if (cur.x < 300f || cur.y < 390f)
                {
                    winRt.sizeDelta = new Vector2(Mathf.Max(300f, cur.x), Mathf.Max(390f, cur.y));
                }
            }
        }

        private void SetFace(Sprite face)
        {
            if (faceImage != null && face != null) faceImage.sprite = face;
        }

        /// <summary>
        /// Fits the board — header and grid as one block, as wide as the grid — into the window
        /// and scales it with the cell size: frames, counters, face, numbers. Only sizes and
        /// positions; how things look is set on the objects in the scene.
        /// </summary>
        public void UpdateLayout()
        {
            if (content == null || header == null || gridContainer == null) return;

            float availW = content.rect.width - 2f * boardMargin;
            float availH = content.rect.height - 2f * boardMargin;
            if (availW <= 0f || availH <= 0f) return;

            // First guess without the frames, then again with frames sized from that guess.
            float cell = Mathf.Min(availW / gridWidth, availH / (gridHeight + headerCells));
            int frame = FrameFor(cell);
            cell = Mathf.Floor(Mathf.Min(
                (availW - 2f * frame) / gridWidth,
                (availH - 4f * frame - boardMargin) / (gridHeight + headerCells)));
            cell = Mathf.Max(12f, cell);
            frame = FrameFor(cell);

            float boardW = cell * gridWidth + 2f * frame;
            float headerH = Mathf.Round(cell * headerCells) + 2f * frame;
            float gridH = cell * gridHeight + 2f * frame;
            float total = headerH + boardMargin + gridH;

            Place(header, new Vector2(boardW, headerH), new Vector2(0f, (total - headerH) * 0.5f));
            Place(gridContainer, new Vector2(boardW, gridH), new Vector2(0f, (gridH - total) * 0.5f));

            // Inside the header: counters at the two ends, the face in the middle.
            float inner = headerH - 2f * frame;
            float boxH = Mathf.Round(inner * 0.72f);
            float boxW = Mathf.Round(boxH * 2f);
            float inset = frame + Mathf.Round((inner - boxH) * 0.5f);
            Place(mineCounterBox, new Vector2(boxW, boxH), new Vector2(-boardW * 0.5f + inset + boxW * 0.5f, 0f));
            Place(timerBox, new Vector2(boxW, boxH), new Vector2(boardW * 0.5f - inset - boxW * 0.5f, 0f));

            float smiley = Mathf.Round(inner * 0.86f);
            if (smileyButton != null) Place((RectTransform)smileyButton.transform, new Vector2(smiley, smiley), Vector2.zero);

            if (mineCounterText != null) mineCounterText.fontSize = boxH * 0.8f;
            if (timerText != null) timerText.fontSize = boxH * 0.8f;

            float frameScale = bevelPixels / (float)frame;
            SetBevel(header, frameScale);
            SetBevel(gridContainer, frameScale);
            if (smileyButton != null) SetBevel((RectTransform)smileyButton.transform, bevelPixels / Mathf.Max(2f, smiley * 0.08f));

            var gridLayout = gridContainer.GetComponent<GridLayoutGroup>();
            if (gridLayout != null)
            {
                gridLayout.cellSize = new Vector2(cell, cell);
                gridLayout.spacing = Vector2.zero;
                gridLayout.padding = new RectOffset(frame, frame, frame, frame);
                gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                gridLayout.constraintCount = gridWidth;
                gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
                gridLayout.childAlignment = TextAnchor.UpperLeft;
            }

            if (grid == null) return;

            // A hidden cell's bevel is about an eighth of the cell, never thinner than 2 units.
            float cellBevel = 1f / Mathf.Max(0.67f, cell * 0.042f);
            float fontSize = cell * 0.62f;
            foreach (var c in grid)
            {
                if (c == null) continue;
                if (c.CellText != null)
                {
                    // Auto size would cap numbers and flags at its maximum on a large board.
                    c.CellText.enableAutoSizing = false;
                    c.CellText.fontSize = fontSize;
                }
                c.SetBevelScale(cellBevel);
            }
        }

        private static int FrameFor(float cell) => Mathf.Max(2, Mathf.RoundToInt(cell * 0.1f));

        private static void Place(RectTransform rt, Vector2 size, Vector2 position)
        {
            if (rt == null) return;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = position;
        }

        private static void SetBevel(RectTransform rt, float multiplier)
        {
            var image = rt != null ? rt.GetComponent<Image>() : null;
            if (image != null) image.pixelsPerUnitMultiplier = multiplier;
        }

        private static void SetLayerRecursively(GameObject go, int layer)
        {
            if (go == null) return;
            go.layer = layer;
            foreach (Transform child in go.transform)
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }

        private void InitializeGrid()
        {
            grid = new MinesweeperCell[gridWidth, gridHeight];

            if (gridContainer == null) return;

            // If cells already exist in gridContainer, link them up
            if (gridContainer.childCount == gridWidth * gridHeight)
            {
                for (int i = 0; i < gridContainer.childCount; i++)
                {
                    int x = i % gridWidth;
                    int y = i / gridWidth;
                    MinesweeperCell cell = gridContainer.GetChild(i).GetComponent<MinesweeperCell>();
                    if (cell != null)
                    {
                        cell.Init(this, x, y);
                        grid[x, y] = cell;
                    }
                }
                return;
            }

            // Clean up any stale children
            for (int i = gridContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(gridContainer.GetChild(i).gameObject);
            }

            // Create cells
            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    grid[x, y] = CreateCell(x, y);
                }
            }
        }

        private MinesweeperCell CreateCell(int x, int y)
        {
            GameObject cellObj;
            if (cellPrefab != null)
            {
                cellObj = Instantiate(cellPrefab, gridContainer);
            }
            else
            {
                GameObject loaded = Resources.Load<GameObject>("MinesweeperCellPrefab");
                if (loaded != null)
                {
                    cellObj = Instantiate(loaded, gridContainer);
                }
                else
                {
                    cellObj = new GameObject($"Cell_{x}_{y}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(MinesweeperCell));
                    cellObj.transform.SetParent(gridContainer, false);

                    RectTransform rt = cellObj.GetComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(24f, 24f);

                    Image img = cellObj.GetComponent<Image>();
                    img.color = new Color(0.75f, 0.75f, 0.75f, 1f);

                    GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                    textGo.transform.SetParent(cellObj.transform, false);

                    RectTransform textRt = textGo.GetComponent<RectTransform>();
                    textRt.anchorMin = Vector2.zero;
                    textRt.anchorMax = Vector2.one;
                    textRt.sizeDelta = Vector2.zero;

                    TextMeshProUGUI tmp = textGo.GetComponent<TextMeshProUGUI>();
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.fontSize = 15;
                    tmp.fontStyle = FontStyles.Bold;
                    tmp.color = Color.black;
                    tmp.raycastTarget = false;
                }
            }

            cellObj.name = $"Cell_{x}_{y}";
            SetLayerRecursively(cellObj, 5);
            MinesweeperCell cell = cellObj.GetComponent<MinesweeperCell>();
            if (cell == null)
            {
                cell = cellObj.AddComponent<MinesweeperCell>();
            }

            cell.Init(this, x, y);
            return cell;
        }

        public void ResetGame()
        {
            StopTimer();
            elapsedSeconds = 0;
            isFirstClick = true;
            gameState = GameState.Ready;
            flaggedCount = 0;
            revealedCount = 0;

            if (timerText != null)
            {
                timerText.text = "000";
            }

            if (mineCounterText != null)
            {
                mineCounterText.text = totalMines.ToString("D3");
            }

            SetFace(faceReady);

            if (grid == null || (gridContainer != null && gridContainer.childCount != gridWidth * gridHeight))
            {
                InitializeGrid();
            }
            else
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    for (int y = 0; y < gridHeight; y++)
                    {
                        if (grid[x, y] != null)
                        {
                            grid[x, y].ResetCell();
                        }
                    }
                }
            }
        }

        /// <param name="clickCount">2 on a double click: a double click on a number chords, as in the real game.</param>
        public void OnCellLeftClick(MinesweeperCell cell, int clickCount = 1)
        {
            if (gameState == GameState.Won || gameState == GameState.Lost) return;
            if (cell.IsFlagged) return;

            if (cell.IsRevealed)
            {
                if (clickCount >= 2 && cell.AdjacentMines > 0) Chord(cell);
                return;
            }

            if (isFirstClick)
            {
                isFirstClick = false;
                gameState = GameState.Playing;
                GenerateMines(cell.X, cell.Y);
                StartTimer();
            }

            if (cell.IsMine)
            {
                GameOver(cell);
            }
            else
            {
                if (cell.AdjacentMines == 0)
                {
                    FloodFillReveal(cell);
                }
                else
                {
                    cell.Reveal();
                    revealedCount++;
                }

                CheckWinCondition();
            }
        }

        /// <summary>
        /// Double-clicking a revealed number: once as many neighbours are flagged as the number says,
        /// every other hidden neighbour opens. A wrong flag means one of them is a mine, and the
        /// game is lost, as in the real Minesweeper.
        /// </summary>
        private void Chord(MinesweeperCell cell)
        {
            int flags = 0;
            ForEachNeighbour(cell, n => { if (n.IsFlagged) flags++; });
            if (flags != cell.AdjacentMines) return;

            MinesweeperCell hitMine = null;
            ForEachNeighbour(cell, n =>
            {
                if (n.IsRevealed || n.IsFlagged) return;

                if (n.IsMine)
                {
                    if (hitMine == null) hitMine = n;
                }
                else if (n.AdjacentMines == 0)
                {
                    FloodFillReveal(n);
                }
                else
                {
                    n.Reveal();
                    revealedCount++;
                }
            });

            if (hitMine != null) GameOver(hitMine);
            else CheckWinCondition();
        }

        private void ForEachNeighbour(MinesweeperCell cell, System.Action<MinesweeperCell> action)
        {
            for (int ox = -1; ox <= 1; ox++)
            {
                for (int oy = -1; oy <= 1; oy++)
                {
                    if (ox == 0 && oy == 0) continue;

                    int nx = cell.X + ox;
                    int ny = cell.Y + oy;
                    if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight) action(grid[nx, ny]);
                }
            }
        }

        public void OnCellRightClick(MinesweeperCell cell)
        {
            if (gameState == GameState.Won || gameState == GameState.Lost) return;
            if (cell.IsRevealed) return;

            bool newFlag = !cell.IsFlagged;
            cell.SetFlagged(newFlag);

            if (newFlag)
            {
                flaggedCount++;
            }
            else
            {
                flaggedCount--;
            }

            UpdateMineCounter();
        }

        private void UpdateMineCounter()
        {
            if (mineCounterText != null)
            {
                int remaining = totalMines - flaggedCount;
                if (remaining >= 0)
                {
                    mineCounterText.text = remaining.ToString("D3");
                }
                else
                {
                    mineCounterText.text = "-" + Mathf.Abs(remaining).ToString("D2");
                }
            }
        }

        /// <summary>
        /// Generates mines ensuring the first-clicked cell and its immediate neighbors are never mines (safe first-click).
        /// </summary>
        private void GenerateMines(int excludeX, int excludeY)
        {
            List<Vector2Int> primaryCandidates = new List<Vector2Int>();
            List<Vector2Int> secondaryCandidates = new List<Vector2Int>();

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    int dx = Mathf.Abs(x - excludeX);
                    int dy = Mathf.Abs(y - excludeY);

                    if (dx <= 1 && dy <= 1)
                    {
                        if (x != excludeX || y != excludeY)
                        {
                            secondaryCandidates.Add(new Vector2Int(x, y));
                        }
                    }
                    else
                    {
                        primaryCandidates.Add(new Vector2Int(x, y));
                    }
                }
            }

            // Shuffle primary candidates (Fisher-Yates)
            for (int i = 0; i < primaryCandidates.Count; i++)
            {
                int rand = Random.Range(i, primaryCandidates.Count);
                Vector2Int temp = primaryCandidates[i];
                primaryCandidates[i] = primaryCandidates[rand];
                primaryCandidates[rand] = temp;
            }

            int placed = 0;
            for (int i = 0; i < primaryCandidates.Count && placed < totalMines; i++)
            {
                grid[primaryCandidates[i].x, primaryCandidates[i].y].IsMine = true;
                placed++;
            }

            // Fallback if totalMines > primary candidates
            if (placed < totalMines)
            {
                for (int i = 0; i < secondaryCandidates.Count && placed < totalMines; i++)
                {
                    grid[secondaryCandidates[i].x, secondaryCandidates[i].y].IsMine = true;
                    placed++;
                }
            }

            // Calculate adjacent mine counts for each cell
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y].IsMine) continue;

                    int count = 0;
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        for (int oy = -1; oy <= 1; oy++)
                        {
                            if (ox == 0 && oy == 0) continue;
                            int nx = x + ox;
                            int ny = y + oy;
                            if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                            {
                                if (grid[nx, ny].IsMine) count++;
                            }
                        }
                    }
                    grid[x, y].AdjacentMines = count;
                }
            }
        }

        /// <summary>
        /// Queue-based BFS flood-fill reveal for 0-neighbor cells.
        /// </summary>
        private void FloodFillReveal(MinesweeperCell startCell)
        {
            Queue<MinesweeperCell> queue = new Queue<MinesweeperCell>();

            startCell.Reveal();
            revealedCount++;
            queue.Enqueue(startCell);

            while (queue.Count > 0)
            {
                MinesweeperCell current = queue.Dequeue();

                for (int ox = -1; ox <= 1; ox++)
                {
                    for (int oy = -1; oy <= 1; oy++)
                    {
                        if (ox == 0 && oy == 0) continue;

                        int nx = current.X + ox;
                        int ny = current.Y + oy;

                        if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                        {
                            MinesweeperCell neighbor = grid[nx, ny];

                            if (!neighbor.IsRevealed && !neighbor.IsFlagged && !neighbor.IsMine)
                            {
                                neighbor.Reveal();
                                revealedCount++;

                                if (neighbor.AdjacentMines == 0)
                                {
                                    queue.Enqueue(neighbor);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void CheckWinCondition()
        {
            int safeCellsTotal = (gridWidth * gridHeight) - totalMines;
            if (revealedCount >= safeCellsTotal)
            {
                gameState = GameState.Won;
                StopTimer();

                SetFace(faceWon);

                // Automatically flag all unflagged mines
                for (int x = 0; x < gridWidth; x++)
                {
                    for (int y = 0; y < gridHeight; y++)
                    {
                        if (grid[x, y].IsMine && !grid[x, y].IsFlagged)
                        {
                            grid[x, y].SetFlagged(true);
                        }
                    }
                }

                if (mineCounterText != null)
                {
                    mineCounterText.text = "000";
                }
            }
        }

        private void GameOver(MinesweeperCell hitCell)
        {
            gameState = GameState.Lost;
            StopTimer();

            SetFace(faceLost);

            // Reveal clicked mine in red
            if (hitCell != null)
            {
                hitCell.Reveal(isExplodedMine: true);
            }

            // Reveal all other mines and mark incorrect flags
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    MinesweeperCell cell = grid[x, y];
                    if (cell == hitCell) continue;

                    if (cell.IsMine && !cell.IsFlagged)
                    {
                        cell.Reveal(isExplodedMine: false);
                    }
                    else if (!cell.IsMine && cell.IsFlagged)
                    {
                        cell.ShowWrongFlag();
                    }
                }
            }
        }

        private void StartTimer()
        {
            StopTimer();
            if (gameObject.activeInHierarchy)
            {
                timerCoroutine = StartCoroutine(TimerRoutine());
            }
        }

        private void StopTimer()
        {
            if (timerCoroutine != null)
            {
                StopCoroutine(timerCoroutine);
                timerCoroutine = null;
            }
        }

        private IEnumerator TimerRoutine()
        {
            while (gameState == GameState.Playing && elapsedSeconds < 999)
            {
                yield return new WaitForSeconds(1f);
                if (gameState != GameState.Playing) yield break;

                elapsedSeconds++;
                if (timerText != null)
                {
                    timerText.text = elapsedSeconds.ToString("D3");
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureMinesweeperAttached()
        {
            var windows = Resources.FindObjectsOfTypeAll<Window>();
            foreach (var window in windows)
            {
                if (window.WindowTitle == "Minesweeper" || window.gameObject.name == "Window_Minesweeper")
                {
                    if (window.GetComponent<MinesweeperGame>() == null)
                    {
                        window.gameObject.AddComponent<MinesweeperGame>();
                    }
                }
            }
        }
    }
}

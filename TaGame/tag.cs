using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaGame
{
    // ====================== IDA* СОЛВЕР ======================
    // IDA* не хранит всё дерево в памяти — использует итеративное углубление по f = g + h.
    // Manhattan + Linear Conflicts как эвристика — решает любую раскладку пятнашек за секунды.
    internal static class PuzzleSolver
    {
        private const int N = 4;
        private const int Found = -1;
        private const int MaxMoves = 80; // теоретический максимум для 15-puzzle = 80

        // Возвращает список индексов (row*4+col) плиток, которые нужно двинуть по порядку.
        // Запускается в фоне через Task, чтобы не блокировать UI.
        public static List<(int row, int col)>? Solve(int[,] tiles, int emptyRow, int emptyCol)
        {
            var board = new byte[16];
            for (int r = 0; r < N; r++)
                for (int c = 0; c < N; c++)
                    board[r * N + c] = (byte)tiles[r, c];

            int emptyIdx = emptyRow * N + emptyCol;
            int h = Heuristic(board);
            if (h == 0) return new List<(int, int)>();

            int bound = h;
            var path = new List<int> { emptyIdx }; // путь пустой клетки

            while (bound <= MaxMoves)
            {
                int t = Search(board, emptyIdx, 0, bound, -1, path);
                if (t == Found)
                {
                    // path содержит индексы пустой клетки; плитка = предыдущий элемент пути
                    // Нам нужны позиции плиток (куда уходит пустая = откуда пришла плитка)
                    var result = new List<(int, int)>();
                    for (int i = 1; i < path.Count; i++)
                        result.Add((path[i] / N, path[i] % N));
                    return result;
                }
                if (t == int.MaxValue) return null; // не решаемо
                bound = t;
            }
            return null;
        }

        private static int Search(byte[] board, int emptyIdx, int g, int bound, int prevEmpty, List<int> path)
        {
            int h = Heuristic(board);
            int f = g + h;
            if (f > bound) return f;
            if (h == 0) return Found;

            int min = int.MaxValue;
            int er = emptyIdx / N, ec = emptyIdx % N;

            // Порядок: up, down, left, right
            Span<int> deltas = stackalloc int[] { -N, N, -1, 1 };
            for (int d = 0; d < 4; d++)
            {
                int ni = emptyIdx + deltas[d];
                if (ni < 0 || ni >= 16) continue;
                if (deltas[d] == -1 && ec == 0) continue;
                if (deltas[d] == 1 && ec == N - 1) continue;
                if (ni == prevEmpty) continue; // не возвращаться назад

                // Двигаем плитку
                board[emptyIdx] = board[ni];
                board[ni] = 0;
                path.Add(ni);

                int t = Search(board, ni, g + 1, bound, emptyIdx, path);
                if (t == Found) return Found;
                if (t < min) min = t;

                // Откат
                board[ni] = board[emptyIdx];
                board[emptyIdx] = 0;
                path.RemoveAt(path.Count - 1);
            }
            return min;
        }

        // Manhattan Distance + Linear Conflicts
        private static int Heuristic(byte[] board)
        {
            int h = 0;

            // Manhattan
            for (int i = 0; i < 16; i++)
            {
                int val = board[i];
                if (val == 0) continue;
                int goal = val - 1;
                h += Math.Abs(i / N - goal / N) + Math.Abs(i % N - goal % N);
            }

            // Linear Conflicts — добавляем +2 за каждый конфликт в строке/столбце
            // Строки
            for (int row = 0; row < N; row++)
            {
                for (int c1 = 0; c1 < N - 1; c1++)
                {
                    int v1 = board[row * N + c1];
                    if (v1 == 0) continue;
                    int goalRow1 = (v1 - 1) / N;
                    if (goalRow1 != row) continue;
                    for (int c2 = c1 + 1; c2 < N; c2++)
                    {
                        int v2 = board[row * N + c2];
                        if (v2 == 0) continue;
                        int goalRow2 = (v2 - 1) / N;
                        if (goalRow2 != row) continue;
                        if ((v1 - 1) % N > (v2 - 1) % N) h += 2;
                    }
                }
            }

            // Столбцы
            for (int col = 0; col < N; col++)
            {
                for (int r1 = 0; r1 < N - 1; r1++)
                {
                    int v1 = board[r1 * N + col];
                    if (v1 == 0) continue;
                    int goalCol1 = (v1 - 1) % N;
                    if (goalCol1 != col) continue;
                    for (int r2 = r1 + 1; r2 < N; r2++)
                    {
                        int v2 = board[r2 * N + col];
                        if (v2 == 0) continue;
                        int goalCol2 = (v2 - 1) % N;
                        if (goalCol2 != col) continue;
                        if ((v1 - 1) / N > (v2 - 1) / N) h += 2;
                    }
                }
            }

            return h;
        }
    }

    // ====================== ЛОГИКА ПОЛЯ ======================
    public class GameBoard
    {
        public const int Size = 4;
        public int[,] Tiles { get; private set; } = new int[Size, Size];
        public int EmptyRow { get; private set; }
        public int EmptyCol { get; private set; }
        public int Moves { get; private set; }
        public bool IsSolved => CheckSolved();

        private readonly Random _rng = new();

        public GameBoard() { NewGame(); }

        public void NewGame()
        {
            Moves = 0;
            do { FillSequential(); Shuffle(); } while (CheckSolved());
        }

        private void FillSequential()
        {
            int n = 1;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    Tiles[r, c] = n < Size * Size ? n++ : 0;
            EmptyRow = Size - 1;
            EmptyCol = Size - 1;
        }

        private void Shuffle()
        {
            int steps = 300 + _rng.Next(300);
            for (int i = 0; i < steps; i++)
            {
                var moves = GetValidMoves();
                var (dr, dc) = moves[_rng.Next(moves.Count)];
                SwapWithEmpty(EmptyRow + dr, EmptyCol + dc);
            }
            Moves = 0;
        }

        private List<(int dr, int dc)> GetValidMoves()
        {
            var list = new List<(int, int)>();
            if (EmptyRow > 0) list.Add((-1, 0));
            if (EmptyRow < Size - 1) list.Add((1, 0));
            if (EmptyCol > 0) list.Add((0, -1));
            if (EmptyCol < Size - 1) list.Add((0, 1));
            return list;
        }

        public bool TryMove(int tileRow, int tileCol)
        {
            if (!IsAdjacent(tileRow, tileCol)) return false;
            SwapWithEmpty(tileRow, tileCol);
            Moves++;
            return true;
        }

        public void ForceMove(int tileRow, int tileCol)
        {
            if (IsAdjacent(tileRow, tileCol)) SwapWithEmpty(tileRow, tileCol);
        }

        private bool IsAdjacent(int r, int c) =>
            (Math.Abs(r - EmptyRow) == 1 && c == EmptyCol) ||
            (Math.Abs(c - EmptyCol) == 1 && r == EmptyRow);

        private void SwapWithEmpty(int r, int c)
        {
            Tiles[EmptyRow, EmptyCol] = Tiles[r, c];
            Tiles[r, c] = 0;
            EmptyRow = r;
            EmptyCol = c;
        }

        public bool TryMove_Preview(int r, int c) => IsAdjacent(r, c) && Tiles[r, c] != 0;

        private bool CheckSolved()
        {
            int expected = 1;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    int val = (r == Size - 1 && c == Size - 1) ? 0 : expected++;
                    if (Tiles[r, c] != val) return false;
                }
            return true;
        }

        // Снимок состояния для солвера (не изменяет сам объект)
        public (int[,] tiles, int er, int ec) Snapshot() => ((int[,])Tiles.Clone(), EmptyRow, EmptyCol);
    }

    // ====================== ПАНЕЛЬ БЕЗ МЕРЦАНИЯ ======================
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            UpdateStyles();
        }
    }

    // ====================== ФОРМА ======================
    public partial class tag : Form
    {
        private GameBoard _board = new();
        private int _elapsedSeconds = 0;
        private bool _gameOver = false;

        // ── Автосолвер ──
        private List<(int row, int col)>? _solvePath = null;
        private int _solveStep = 0;
        private bool _isSolving = false;
        private readonly System.Windows.Forms.Timer _solveTimer = new() { Interval = 1000 };
        private (int r, int c) _solveHighlight = (-1, -1);

        // ── Подсказка (3 плитки без порядка, зелёный контур 3 сек) ──
        private HashSet<(int r, int c)> _hintTiles = new();
        private readonly System.Windows.Forms.Timer _hintTimer = new() { Interval = 3000 };

        // ── Тренировка (одна плитка за раз, зелёный, ждёт правильного клика) ──
        private List<(int row, int col)>? _trainPath = null;
        private int _trainStep = 0;
        private bool _isTraining = false;
        private (int r, int c) _trainHighlight = (-1, -1);

        // Цвета
        private static readonly Color ColBg = Color.FromArgb(14, 14, 20);
        private static readonly Color ColTile = Color.FromArgb(45, 45, 68);
        private static readonly Color ColTileHover = Color.FromArgb(60, 60, 92);
        private static readonly Color ColTileText = Color.FromArgb(230, 230, 255);
        private static readonly Color ColAccent = Color.FromArgb(255, 210, 80);
        private static readonly Color ColEmpty = Color.FromArgb(18, 18, 26);
        private static readonly Color ColBorder = Color.FromArgb(80, 80, 120);
        private static readonly Color ColSolved = Color.FromArgb(50, 180, 100);
        private static readonly Color ColHint = Color.FromArgb(60, 220, 100);
        private static readonly Color ColSolveHL = Color.FromArgb(80, 160, 255);
        private static readonly Color ColTrain = Color.FromArgb(60, 220, 100);

        private int _hoverRow = -1, _hoverCol = -1;

        public tag()
        {
            InitializeComponent();
            panelGame.MouseMove += panelGame_MouseMove;
            panelGame.MouseLeave += (s, e) => { _hoverRow = _hoverCol = -1; panelGame.Invalidate(); };
            _solveTimer.Tick += SolveTimer_Tick;
            _hintTimer.Tick += (s, e) => { _hintTiles.Clear(); _hintTimer.Stop(); panelGame.Invalidate(); };
        }

        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; }
        }

        private void tag_Load(object? sender, EventArgs e) { RelayoutControls(); StartNewGame(); }
        private void tag_Resize(object? sender, EventArgs e) { RelayoutControls(); panelGame.Invalidate(); }

        private void RelayoutControls()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            int menuH = menuStrip.Height;
            int titleH = 60;
            int statsH = 40;
            int btnH = 44;
            int padding = 20;

            int boardSize = Math.Min(w - padding * 2, h - menuH - titleH - statsH - btnH - padding * 4);
            boardSize = Math.Max(boardSize, 200);

            int boardX = (w - boardSize) / 2;
            int boardY = menuH + titleH + statsH + padding;

            lblTitle.Location = new Point(0, menuH + 4);
            lblTitle.Size = new Size(w, titleH);

            lblMoves.Location = new Point(boardX, menuH + titleH + 4);
            lblMoves.Size = new Size(boardSize / 2, statsH);

            lblTime.Location = new Point(boardX + boardSize / 2, menuH + titleH + 4);
            lblTime.Size = new Size(boardSize / 2, statsH);

            panelGame.Location = new Point(boardX, boardY);
            panelGame.Size = new Size(boardSize, boardSize);

            int btnY = boardY + boardSize + padding;
            int btnW = 170;
            int gap = 12;
            int totalBtnW = btnW * 3 + gap * 2;
            int bx = (w - totalBtnW) / 2;

            btnSolve.Location = new Point(bx, btnY);
            btnSolve.Size = new Size(btnW, btnH);
            btnHint.Location = new Point(bx + btnW + gap, btnY);
            btnHint.Size = new Size(btnW, btnH);
            btnTraining.Location = new Point(bx + (btnW + gap) * 2, btnY);
            btnTraining.Size = new Size(btnW, btnH);
        }

        // ─────────────────────────── Игра ───────────────────────────
        private void StartNewGame()
        {
            StopSolver();
            StopTraining();
            _hintTiles.Clear();
            _hintTimer.Stop();

            _board.NewGame();
            _elapsedSeconds = 0;
            _gameOver = false;
            gameTimer.Start();

            btnSolve.Text = "▶ Решить";
            btnSolve.Enabled = true;
            btnHint.Enabled = true;
            btnTraining.Text = "🎓 Тренировка";
            btnTraining.Enabled = true;

            UpdateStats();
            panelGame.Invalidate();
        }

        private void UpdateStats()
        {
            lblMoves.Text = $"Ходов: {_board.Moves}";
            int m = _elapsedSeconds / 60, s = _elapsedSeconds % 60;
            lblTime.Text = $"Время: {m}:{s:D2}";
        }

        private void gameTimer_Tick(object? sender, EventArgs e)
        {
            if (!_gameOver) _elapsedSeconds++;
            UpdateStats();
        }

        private void menuNew_Click(object? sender, EventArgs e) => StartNewGame();
        private void menuExit_Click(object? sender, EventArgs e) => Application.Exit();
        private void tag_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.F2) StartNewGame(); }

        // ─────────────────────────── Клик по полю ───────────────────────────
        private void panelGame_MouseClick(object? sender, MouseEventArgs e)
        {
            if (_gameOver || _isSolving) return;
            var (r, c) = GetCell(e.X, e.Y);
            if (r < 0) return;

            if (_isTraining)
            {
                HandleTrainingClick(r, c);
                return;
            }

            if (_board.TryMove(r, c))
            {
                _hintTiles.Clear();
                _hintTimer.Stop();
                UpdateStats();
                panelGame.Invalidate();
                if (_board.IsSolved) OnGameSolved();
            }
        }

        private void OnGameSolved()
        {
            _gameOver = true;
            gameTimer.Stop();
            StopSolver();
            StopTraining();
            panelGame.Invalidate();

            int m = _elapsedSeconds / 60, s = _elapsedSeconds % 60;
            string extra = $"\nХодов: {_board.Moves}   Время: {m}:{s:D2}";
            var res = MessageBox.Show($"Пятнашки собраны!{extra}\n\nСыграть ещё раз?",
                "Победа!", MessageBoxButtons.YesNo, MessageBoxIcon.None);
            if (res == DialogResult.Yes) StartNewGame();
        }

        // ─────────────────────────── Общий запуск солвера (async) ───────────────────────────
        // Считаем решение в фоне, чтобы UI не зависал
        private async Task<List<(int row, int col)>?> ComputeSolutionAsync()
        {
            var (tiles, er, ec) = _board.Snapshot();
            return await Task.Run(() => PuzzleSolver.Solve(tiles, er, ec));
        }

        // ─────────────────────────── КНОПКА «РЕШИТЬ» ───────────────────────────
        private async void btnSolve_Click(object? sender, EventArgs e)
        {
            if (_isSolving) { StopSolver(); return; }
            if (_board.IsSolved) return;

            StopTraining();
            _hintTiles.Clear();
            _hintTimer.Stop();

            SetButtonsBusy("⏳ Поиск...");

            var path = await ComputeSolutionAsync();

            if (path == null)
            {
                MessageBox.Show("Не удалось найти решение.\nПопробуйте начать новую игру.", "Солвер", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RestoreButtons();
                return;
            }

            _solvePath = path;
            _solveStep = 0;
            _isSolving = true;
            gameTimer.Stop();

            btnSolve.Text = "⏹ Остановить";
            btnSolve.Enabled = true;
            btnHint.Enabled = false;
            btnTraining.Enabled = false;

            _solveTimer.Start();
        }

        private void SolveTimer_Tick(object? sender, EventArgs e)
        {
            if (_solvePath == null || _solveStep >= _solvePath.Count)
            {
                StopSolver();
                if (_board.IsSolved) OnGameSolved();
                return;
            }

            var (r, c) = _solvePath[_solveStep];
            _solveHighlight = (r, c);
            _board.ForceMove(r, c);
            _solveStep++;
            UpdateStats();
            panelGame.Invalidate();

            if (_board.IsSolved) { StopSolver(); OnGameSolved(); }
        }

        private void StopSolver()
        {
            _solveTimer.Stop();
            _isSolving = false;
            _solvePath = null;
            _solveHighlight = (-1, -1);
            RestoreButtons();
        }

        // ─────────────────────────── КНОПКА «ПОДСКАЗКА» ───────────────────────────
        private async void btnHint_Click(object? sender, EventArgs e)
        {
            if (_isSolving || _isTraining || _board.IsSolved) return;

            _hintTiles.Clear();
            _hintTimer.Stop();
            SetButtonsBusy("💡 Считаю...");

            var path = await ComputeSolutionAsync();

            RestoreButtons();

            if (path == null || path.Count == 0) return;

            // Берём первые 3 хода, симулируем на копии — собираем позиции плиток
            int take = Math.Min(3, path.Count);
            var simTiles = (int[,])_board.Tiles.Clone();
            int er = _board.EmptyRow, ec = _board.EmptyCol;
            var newHint = new HashSet<(int, int)>();

            for (int i = 0; i < take; i++)
            {
                var (tr, tc) = path[i];
                newHint.Add((tr, tc));
                // симулируем ход
                simTiles[er, ec] = simTiles[tr, tc];
                simTiles[tr, tc] = 0;
                er = tr; ec = tc;
            }

            // Перемешиваем — не раскрываем порядок
            _hintTiles = newHint.OrderBy(_ => Guid.NewGuid()).ToHashSet();
            _hintTimer.Start();
            panelGame.Invalidate();
        }

        // ─────────────────────────── КНОПКА «ТРЕНИРОВКА» ───────────────────────────
        private async void btnTraining_Click(object? sender, EventArgs e)
        {
            if (_isTraining)
            {
                StopTraining();
                return;
            }

            if (_board.IsSolved) return;

            StopSolver();
            _hintTiles.Clear();
            _hintTimer.Stop();

            SetButtonsBusy("⏳ Поиск...");

            var path = await ComputeSolutionAsync();

            if (path == null)
            {
                MessageBox.Show("Не удалось найти решение.", "Тренировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RestoreButtons();
                return;
            }

            _trainPath = path;
            _trainStep = 0;
            _isTraining = true;

            btnTraining.Text = "⏹ Стоп тренировку";
            btnTraining.Enabled = true;
            btnSolve.Enabled = false;
            btnHint.Enabled = false;

            ShowTrainingStep();
        }

        // Подсвечиваем текущую плитку которую надо нажать
        private void ShowTrainingStep()
        {
            if (_trainPath == null || _trainStep >= _trainPath.Count)
            {
                StopTraining();
                return;
            }
            _trainHighlight = _trainPath[_trainStep];
            panelGame.Invalidate();
        }

        // Обрабатываем клик в режиме тренировки
        private void HandleTrainingClick(int r, int c)
        {
            if (_trainPath == null) return;

            var (tr, tc) = _trainPath[_trainStep];

            if (r == tr && c == tc)
            {
                // Правильный ход
                _board.TryMove(r, c);
                _trainStep++;
                UpdateStats();

                if (_board.IsSolved)
                {
                    StopTraining();
                    OnGameSolved();
                    return;
                }

                if (_trainStep >= _trainPath.Count)
                {
                    StopTraining();
                    return;
                }

                ShowTrainingStep();
            }
            else
            {
                // Неправильный — мигаем подсказкой (просто перерисовываем)
                panelGame.Invalidate();
            }
        }

        private void StopTraining()
        {
            _isTraining = false;
            _trainPath = null;
            _trainHighlight = (-1, -1);
            RestoreButtons();
        }

        // ─────────────────────────── Утилиты кнопок ───────────────────────────
        private void SetButtonsBusy(string label)
        {
            btnSolve.Enabled = false;
            btnHint.Enabled = false;
            btnTraining.Enabled = false;
            // Показываем статус на той кнопке, которая инициировала
            // (просто меняем lblTitle на время — не трогаем кнопки чужого назначения)
            lblTitle.Text = label;
        }

        private void RestoreButtons()
        {
            lblTitle.Text = "ПЯТНАШКИ";
            btnSolve.Text = _isSolving ? "⏹ Остановить" : "▶ Решить";
            btnTraining.Text = _isTraining ? "⏹ Стоп тренировку" : "🎓 Тренировка";
            btnSolve.Enabled = !_gameOver && !_isTraining;
            btnHint.Enabled = !_gameOver && !_isSolving && !_isTraining;
            btnTraining.Enabled = !_gameOver && !_isSolving;
        }

        // ─────────────────────────── Вспомогательное ───────────────────────────
        private (int row, int col) GetCell(int mx, int my)
        {
            int cell = panelGame.Width / GameBoard.Size;
            int c = mx / cell, r = my / cell;
            if (r < 0 || r >= GameBoard.Size || c < 0 || c >= GameBoard.Size) return (-1, -1);
            return (r, c);
        }

        private void panelGame_MouseMove(object? sender, MouseEventArgs e)
        {
            var (r, c) = GetCell(e.X, e.Y);
            if (r != _hoverRow || c != _hoverCol) { _hoverRow = r; _hoverCol = c; panelGame.Invalidate(); }
        }

        // ─────────────────────────── ОТРИСОВКА ───────────────────────────
        private void panelGame_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int totalSize = panelGame.Width;
            int cellSize = totalSize / GameBoard.Size;
            int gap = Math.Max(4, cellSize / 20);
            int radius = Math.Max(8, cellSize / 8);

            g.Clear(ColBg);

            for (int r = 0; r < GameBoard.Size; r++)
            {
                for (int c = 0; c < GameBoard.Size; c++)
                {
                    int val = _board.Tiles[r, c];
                    int x = c * cellSize + gap;
                    int y = r * cellSize + gap;
                    int w = cellSize - gap * 2;
                    int h = cellSize - gap * 2;

                    if (val == 0)
                    {
                        using var eb = new SolidBrush(ColEmpty);
                        using var ep = RoundedRect(x, y, w, h, radius / 2);
                        g.FillPath(eb, ep);
                        continue;
                    }

                    bool isSolveHL = (_solveHighlight == (r, c));
                    bool isTrainHL = (_isTraining && _trainHighlight == (r, c));
                    bool isHint = _hintTiles.Contains((r, c));
                    bool isHover = (r == _hoverRow && c == _hoverCol
                                      && !_isSolving && !_isTraining
                                      && _board.TryMove_Preview(r, c));
                    bool solved = _gameOver;

                    Color tileColor =
                        solved ? ColSolved :
                        isSolveHL ? Color.FromArgb(50, 80, 160) :
                        isTrainHL ? Color.FromArgb(30, 100, 50) :
                        isHover ? ColTileHover :
                        ColTile;

                    Color borderColor =
                        solved ? Color.FromArgb(80, 220, 130) :
                        isSolveHL ? ColSolveHL :
                        isTrainHL ? ColTrain :
                        isHint ? ColHint :
                        isHover ? ColAccent :
                        ColBorder;

                    float borderWidth = (isSolveHL || isTrainHL || isHint) ? 3.5f : isHover ? 2.5f : 1.5f;

                    using var tp = RoundedRect(x, y, w, h, radius);
                    using var bg = new LinearGradientBrush(new Point(x, y), new Point(x + w, y + h),
                        AdjustBrightness(tileColor, 1.15f), tileColor);
                    g.FillPath(bg, tp);
                    using var bp = new Pen(borderColor, borderWidth);
                    g.DrawPath(bp, tp);

                    // Блик
                    using var hlp = RoundedRect(x + 3, y + 3, w - 6, h / 3, radius);
                    using var hlb = new LinearGradientBrush(new Point(x, y), new Point(x, y + h / 3),
                        Color.FromArgb(40, 255, 255, 255), Color.Transparent);
                    g.FillPath(hlb, hlp);

                    // Число
                    float fs = cellSize * 0.28f;
                    using var font = new Font("Segoe UI", fs, FontStyle.Bold, GraphicsUnit.Pixel);
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    var rect = new RectangleF(x, y, w, h);
                    using var shbr = new SolidBrush(Color.FromArgb(80, 0, 0, 0));
                    g.DrawString(val.ToString(), font, shbr, new RectangleF(x + 2, y + 2, w, h), sf);
                    Color tc = (solved || isSolveHL || isTrainHL) ? Color.White : isHover ? ColAccent : ColTileText;
                    using var tbr = new SolidBrush(tc);
                    g.DrawString(val.ToString(), font, tbr, rect, sf);
                }
            }

            // Рамка
            using var framePen = new Pen(Color.FromArgb(60, ColBorder), 2);
            g.DrawRectangle(framePen, 1, 1, totalSize - 2, panelGame.Height - 2);

            // Статус авто-решения
            if (_isSolving && _solvePath != null)
            {
                string status = $"Авторешение: шаг {_solveStep} / {_solvePath.Count}";
                using var sf2 = new StringFormat { Alignment = StringAlignment.Center };
                using var sfnt = new Font("Segoe UI", 11F);
                using var sbr = new SolidBrush(Color.FromArgb(200, ColSolveHL));
                g.DrawString(status, sfnt, sbr, new RectangleF(0, totalSize - 28, totalSize, 24), sf2);
            }

            // Статус тренировки
            if (_isTraining && _trainPath != null)
            {
                string status = $"Тренировка: ход {_trainStep + 1} / {_trainPath.Count}  —  нажмите зелёную плитку";
                using var sf2 = new StringFormat { Alignment = StringAlignment.Center };
                using var sfnt = new Font("Segoe UI", 11F);
                using var sbr = new SolidBrush(Color.FromArgb(200, ColTrain));
                g.DrawString(status, sfnt, sbr, new RectangleF(0, totalSize - 28, totalSize, 24), sf2);
            }
        }

        private static GraphicsPath RoundedRect(int x, int y, int w, int h, int r)
        {
            r = Math.Min(r, Math.Min(w, h) / 2);
            var p = new GraphicsPath();
            p.AddArc(x, y, r * 2, r * 2, 180, 90);
            p.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
            p.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
            p.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static Color AdjustBrightness(Color c, float f) =>
            Color.FromArgb(c.A, Math.Min(255, (int)(c.R * f)), Math.Min(255, (int)(c.G * f)), Math.Min(255, (int)(c.B * f)));
    }
}
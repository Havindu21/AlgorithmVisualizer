using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AlgorithmVisualizer.Algorithms.Pathfinding;

namespace AlgorithmVisualizer.Forms
{
    public partial class PathfindingVisualizerForm : Form
    {
        private enum TileState
        {
            Empty,
            Wall,
            Start,
            End,
            Visited,
            Path
        }

        private bool[,] walls = new bool[20, 30];

        private readonly HashSet<Point> visited = new HashSet<Point>();
        private readonly HashSet<Point> path = new HashSet<Point>();

        private Point? start;
        private Point? end;

        private int gridRows = 20;
        private int gridCols = 30;

        private int animationSpeed = 30;

        private bool isAnimating;

        private bool isMouseDown;
        private bool drawWalls;

        private Queue<Point> visitedQueue = new Queue<Point>();
        private List<Point> finalPath = new List<Point>();
        private int pathIndex;

        private readonly BfsPathfinder bfs = new BfsPathfinder();

        public PathfindingVisualizerForm()
        {
            InitializeComponent();
        }

        private void PathfindingVisualizerForm_Load(object sender, EventArgs e)
        {
            ApplyGridSize(gridRows, gridCols);
            pathTimer.Interval = animationSpeed;
        }

        private void PathfindingVisualizerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            pathTimer.Stop();
        }

        private void ApplyGridSize(int rows, int cols)
        {
            gridRows = rows;
            gridCols = cols;

            walls = new bool[gridRows, gridCols];
            visited.Clear();
            path.Clear();
            start = null;
            end = null;
            isAnimating = false;
            visitedQueue.Clear();
            finalPath.Clear();
            pathIndex = 0;

            btnStart.Enabled = true;
            btnClear.Enabled = true;

            panelGrid.Invalidate();
        }

        private (int cellSize, int offsetX, int offsetY) GetGridLayout()
        {
            int cellW = panelGrid.Width / gridCols;
            int cellH = panelGrid.Height / gridRows;
            int cellSize = Math.Max(1, Math.Min(cellW, cellH));

            int gridPixelW = cellSize * gridCols;
            int gridPixelH = cellSize * gridRows;

            int offsetX = (panelGrid.Width - gridPixelW) / 2;
            int offsetY = (panelGrid.Height - gridPixelH) / 2;

            return (cellSize, offsetX, offsetY);
        }

        private bool TryGetCellFromMouse(Point mouse, out Point cell)
        {
            var (cellSize, offsetX, offsetY) = GetGridLayout();

            int x = (mouse.X - offsetX) / cellSize;
            int y = (mouse.Y - offsetY) / cellSize;

            if (x < 0 || y < 0 || x >= gridCols || y >= gridRows)
            {
                cell = default;
                return false;
            }

            cell = new Point(x, y);
            return true;
        }

        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {
            var (cellSize, offsetX, offsetY) = GetGridLayout();

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

            for (int r = 0; r < gridRows; r++)
            {
                for (int c = 0; c < gridCols; c++)
                {
                    var cell = new Point(c, r);

                    TileState state = TileState.Empty;
                    if (walls[r, c]) state = TileState.Wall;
                    if (visited.Contains(cell)) state = TileState.Visited;
                    if (path.Contains(cell)) state = TileState.Path;
                    if (start.HasValue && cell == start.Value) state = TileState.Start;
                    if (end.HasValue && cell == end.Value) state = TileState.End;

                    using var brush = new SolidBrush(GetTileColor(state));

                    int x = offsetX + c * cellSize;
                    int y = offsetY + r * cellSize;

                    e.Graphics.FillRectangle(brush, x, y, cellSize, cellSize);
                    e.Graphics.DrawRectangle(Pens.LightGray, x, y, cellSize, cellSize);
                }
            }
        }

        private static Color GetTileColor(TileState state)
        {
            return state switch
            {
                TileState.Empty => Color.White,
                TileState.Wall => Color.Black,
                TileState.Start => Color.DodgerBlue,
                TileState.End => Color.Red,
                TileState.Visited => Color.Gold,
                TileState.Path => Color.LimeGreen,
                _ => Color.White
            };
        }

        private void panelGrid_MouseDown(object sender, MouseEventArgs e)
        {
            if (isAnimating)
                return;

            isMouseDown = true;

            if (!TryGetCellFromMouse(e.Location, out var cell))
                return;

            if (e.Button == MouseButtons.Right)
            {
                SetEnd(cell);
                panelGrid.Invalidate();
                return;
            }

            if (e.Button == MouseButtons.Left && (ModifierKeys & Keys.Shift) == Keys.Shift)
            {
                SetStart(cell);
                panelGrid.Invalidate();
                return;
            }

            if (e.Button == MouseButtons.Left)
            {
                drawWalls = !walls[cell.Y, cell.X];
                ToggleWall(cell, drawWalls);
                panelGrid.Invalidate();
            }
        }

        private void panelGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (isAnimating || !isMouseDown)
                return;

            if (e.Button != MouseButtons.Left)
                return;

            if ((ModifierKeys & Keys.Shift) == Keys.Shift)
                return;

            if (!TryGetCellFromMouse(e.Location, out var cell))
                return;

            ToggleWall(cell, drawWalls);
            panelGrid.Invalidate();
        }

        private void panelGrid_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }

        private void ToggleWall(Point cell, bool makeWall)
        {
            if (start.HasValue && cell == start.Value)
                return;
            if (end.HasValue && cell == end.Value)
                return;

            walls[cell.Y, cell.X] = makeWall;
        }

        private void SetStart(Point cell)
        {
            if (walls[cell.Y, cell.X])
                walls[cell.Y, cell.X] = false;

            if (end.HasValue && cell == end.Value)
                end = null;

            start = cell;
        }

        private void SetEnd(Point cell)
        {
            if (walls[cell.Y, cell.X])
                walls[cell.Y, cell.X] = false;

            if (start.HasValue && cell == start.Value)
                start = null;

            end = cell;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            pathTimer.Stop();
            isAnimating = false;

            visited.Clear();
            path.Clear();
            visitedQueue.Clear();
            finalPath.Clear();
            pathIndex = 0;

            for (int r = 0; r < gridRows; r++)
                for (int c = 0; c < gridCols; c++)
                    walls[r, c] = false;

            start = null;
            end = null;

            btnStart.Enabled = true;
            btnClear.Enabled = true;

            panelGrid.Invalidate();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (isAnimating)
                return;

            if (!start.HasValue || !end.HasValue)
            {
                MessageBox.Show("Please place both a Start tile (Shift+Left click) and an End tile (Right click) before starting.", "Missing tiles", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            visited.Clear();
            path.Clear();
            visitedQueue.Clear();
            finalPath.Clear();
            pathIndex = 0;

            var result = bfs.FindPath(walls, start.Value, end.Value);

            foreach (var p in result.VisitedOrder)
                visitedQueue.Enqueue(p);

            finalPath = result.Path;

            isAnimating = true;
            btnStart.Enabled = false;
            btnClear.Enabled = false;

            pathTimer.Interval = animationSpeed;
            pathTimer.Start();
        }

        private void pathTimer_Tick(object sender, EventArgs e)
        {
            if (visitedQueue.Count > 0)
            {
                var next = visitedQueue.Dequeue();

                if (!walls[next.Y, next.X])
                    visited.Add(next);

                panelGrid.Invalidate();
                return;
            }

            if (finalPath.Count == 0)
            {
                pathTimer.Stop();
                isAnimating = false;
                btnStart.Enabled = true;
                btnClear.Enabled = true;

                MessageBox.Show("No path found between Start and End.", "Path not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (pathIndex < finalPath.Count)
            {
                var nextPath = finalPath[pathIndex++];
                path.Add(nextPath);
                panelGrid.Invalidate();
                return;
            }

            pathTimer.Stop();
            isAnimating = false;
            btnStart.Enabled = true;
            btnClear.Enabled = true;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (isAnimating)
                return;

            using SettingsForm settingsForm = new SettingsForm(SettingsForm.SettingsMode.Pathfinding);

            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                int size = Math.Clamp(settingsForm.GridSize, 10, 60);
                ApplyGridSize(size, size);

                animationSpeed = Math.Clamp(settingsForm.AnimationSpeed, 1, 500);
                pathTimer.Interval = animationSpeed;
            }
        }

        private void lblMode_Click(object sender, EventArgs e)
        {

        }
    }
}

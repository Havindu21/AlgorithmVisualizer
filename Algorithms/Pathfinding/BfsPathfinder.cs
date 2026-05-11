using System.Collections.Generic;
using System.Drawing;

namespace AlgorithmVisualizer.Algorithms.Pathfinding
{
    public sealed class BfsPathfinder
    {
        public PathfindingResult FindPath(bool[,] walls, Point start, Point end)
        {
            int rows = walls.GetLength(0);
            int cols = walls.GetLength(1);

            var visitedOrder = new List<Point>();
            var path = new List<Point>();

            if (!InBounds(start, rows, cols) || !InBounds(end, rows, cols))
                return new PathfindingResult(visitedOrder, path);

            if (walls[start.Y, start.X] || walls[end.Y, end.X])
                return new PathfindingResult(visitedOrder, path);

            var queue = new Queue<Point>();
            var visited = new bool[rows, cols];
            var cameFrom = new Point?[rows, cols];

            visited[start.Y, start.X] = true;
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                visitedOrder.Add(current);

                if (current == end)
                {
                    BuildPath(cameFrom, start, end, path);
                    return new PathfindingResult(visitedOrder, path);
                }

                foreach (var next in GetNeighbors(current))
                {
                    if (!InBounds(next, rows, cols))
                        continue;

                    if (visited[next.Y, next.X])
                        continue;

                    if (walls[next.Y, next.X])
                        continue;

                    visited[next.Y, next.X] = true;
                    cameFrom[next.Y, next.X] = current;
                    queue.Enqueue(next);
                }
            }

            return new PathfindingResult(visitedOrder, path);
        }

        private static void BuildPath(Point?[,] cameFrom, Point start, Point end, List<Point> path)
        {
            if (start == end)
            {
                path.Add(start);
                return;
            }

            Point? current = end;
            while (current.HasValue)
            {
                path.Add(current.Value);
                if (current.Value == start)
                    break;

                current = cameFrom[current.Value.Y, current.Value.X];
            }

            if (path.Count == 0 || path[path.Count - 1] != start)
            {
                path.Clear();
                return;
            }

            path.Reverse();
        }

        private static bool InBounds(Point p, int rows, int cols)
            => p.X >= 0 && p.Y >= 0 && p.X < cols && p.Y < rows;

        private static IEnumerable<Point> GetNeighbors(Point p)
        {
            yield return new Point(p.X + 1, p.Y);
            yield return new Point(p.X - 1, p.Y);
            yield return new Point(p.X, p.Y + 1);
            yield return new Point(p.X, p.Y - 1);
        }
    }
}

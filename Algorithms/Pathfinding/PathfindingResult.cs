using System.Collections.Generic;
using System.Drawing;

namespace AlgorithmVisualizer.Algorithms.Pathfinding
{
    public sealed class PathfindingResult
    {
        public PathfindingResult(List<Point> visitedOrder, List<Point> path)
        {
            VisitedOrder = visitedOrder;
            Path = path;
        }

        public List<Point> VisitedOrder { get; }
        public List<Point> Path { get; }

        public bool PathFound => Path.Count > 0;
    }
}

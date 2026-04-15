using SnakeAI.Models;

namespace SnakeAI.Services;

/// <summary>
/// Breadth-First Search — explores nodes level by level with no heuristic.
/// Guarantees the shortest path in terms of step count.
/// Slower than A* on large boards but always optimal.
/// Falls back to flood-fill survival when food is unreachable.
/// </summary>
public class BfsService : SnakeAIBase
{
    public override string Name => "BFS";

    public override Direction GetNextMove(GameState state)
    {
        var path = FindPath(state);

        if (path is { Count: > 1 })
        {
            IsSurvivalMode = false;
            CurrentPath    = path;
            return GetDirectionBetween(path[0], path[1]);
        }

        IsSurvivalMode = true;
        CurrentPath    = new List<Point>();
        return SurvivalMove(state);
    }

    private List<Point>? FindPath(GameState state)
    {
        var start     = state.SnakeBody[0];
        var goal      = state.FoodPosition;
        var walls     = BuildWallSet(state);
        var queue     = new Queue<Point>();
        var visited   = new HashSet<Point> { start };
        var parentMap = new Dictionary<Point, Point>();

        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == goal)
                return BuildPath(start, current, parentMap);

            foreach (var nb in GetNeighbors(current, state.BoardWidth, state.BoardHeight))
            {
                if (!visited.Contains(nb) && !walls.Contains(nb))
                {
                    visited.Add(nb);
                    parentMap[nb] = current;
                    queue.Enqueue(nb);
                }
            }
        }

        return null;
    }

    private static List<Point> BuildPath(Point start, Point goal, Dictionary<Point, Point> parentMap)
    {
        var path = new List<Point>();
        var pos  = goal;
        while (pos != start)
        {
            path.Add(pos);
            pos = parentMap[pos];
        }
        path.Add(start);
        path.Reverse();
        return path;
    }
}

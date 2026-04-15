using SnakeAI.Models;

namespace SnakeAI.Services;

/// <summary>
/// Greedy Best-First Search — priority queue ordered by h(n) only (no g cost).
/// Faster than A* but not guaranteed to find the shortest path; can take
/// winding routes and get trapped. Falls back to flood-fill survival.
/// </summary>
public class GreedyBFSService : SnakeAIBase
{
    public override string Name => "Greedy Best-First";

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
        var start = state.SnakeBody[0];
        var goal  = state.FoodPosition;
        var walls = BuildWallSet(state);

        // Priority queue ordered only by h(n) — no g cost tracked
        var openSet = new SortedSet<(int h, int id, Node node)>(
            Comparer<(int h, int id, Node node)>.Create((a, b) =>
            {
                int c = a.h.CompareTo(b.h);
                return c != 0 ? c : a.id.CompareTo(b.id);
            }));

        var visited = new HashSet<Point>();
        int nextId  = 0;

        openSet.Add((Manhattan(start, goal), nextId++, new Node(start, 0, Manhattan(start, goal))));

        while (openSet.Count > 0)
        {
            var (_, _, current) = openSet.Min;
            openSet.Remove(openSet.Min);

            if (visited.Contains(current.Position)) continue;
            visited.Add(current.Position);

            if (current.Position == goal)
                return ReconstructPath(current);

            foreach (var nb in GetNeighbors(current.Position, state.BoardWidth, state.BoardHeight))
            {
                if (visited.Contains(nb) || walls.Contains(nb)) continue;
                int h = Manhattan(nb, goal);
                openSet.Add((h, nextId++, new Node(nb, 0, h, current)));
            }
        }

        return null;
    }
}

using SnakeAI.Models;

namespace SnakeAI.Services;

/// <summary>
/// A* — f(n) = g(n) + h(n).
/// Explores the least-cost known path first; optimal when h is admissible.
/// Falls back to flood-fill survival when no path to food exists.
/// </summary>
public class AStarService : SnakeAIBase
{
    public override string Name => "A*";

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

        var openSet = new SortedSet<(int f, int id, Node node)>(
            Comparer<(int f, int id, Node node)>.Create((a, b) =>
            {
                int c = a.f.CompareTo(b.f);
                return c != 0 ? c : a.id.CompareTo(b.id);
            }));

        var closedSet = new HashSet<Point>();
        var gCosts    = new Dictionary<Point, int>();
        int nextId    = 0;

        var startNode = new Node(start, 0, Manhattan(start, goal));
        openSet.Add((startNode.FCost, nextId++, startNode));
        gCosts[start] = 0;

        while (openSet.Count > 0)
        {
            var (_, _, current) = openSet.Min;
            openSet.Remove(openSet.Min);

            if (closedSet.Contains(current.Position)) continue;
            closedSet.Add(current.Position);

            if (current.Position == goal)
                return ReconstructPath(current);

            foreach (var nb in GetNeighbors(current.Position, state.BoardWidth, state.BoardHeight))
            {
                if (closedSet.Contains(nb) || walls.Contains(nb)) continue;

                int tentG = current.GCost + 1;
                if (!gCosts.TryGetValue(nb, out int knownG) || tentG < knownG)
                {
                    gCosts[nb] = tentG;
                    int h      = Manhattan(nb, goal);
                    var node   = new Node(nb, tentG, h, current);
                    openSet.Add((node.FCost, nextId++, node));
                }
            }
        }

        return null;
    }
}

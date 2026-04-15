using SnakeAI.Models;

namespace SnakeAI.Services;

/// <summary>
/// Shared helpers used by every AI algorithm.
/// </summary>
public abstract class SnakeAIBase : ISnakeAI
{
    public abstract string Name { get; }
    public bool IsSurvivalMode { get; protected set; } = false;

    protected List<Point> CurrentPath { get; set; } = new();
    public List<Point> GetCurrentPath() => CurrentPath;

    public abstract Direction GetNextMove(GameState state);

    // ── Wall / board helpers ──────────────────────────────────────

    protected static HashSet<Point> BuildWallSet(GameState state)
    {
        var walls = new HashSet<Point>();
        var body  = state.SnakeBody;
        // Exclude tail: it will move away this tick, so the cell is free
        for (int i = 0; i < body.Count - 1; i++)
            walls.Add(body[i]);
        return walls;
    }

    protected static IEnumerable<Point> GetNeighbors(Point p, int w, int h)
    {
        if (p.X > 0)     yield return new Point(p.X - 1, p.Y);
        if (p.X < w - 1) yield return new Point(p.X + 1, p.Y);
        if (p.Y > 0)     yield return new Point(p.X, p.Y - 1);
        if (p.Y < h - 1) yield return new Point(p.X, p.Y + 1);
    }

    protected static int Manhattan(Point a, Point b) =>
        Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    protected static Direction GetDirectionBetween(Point from, Point to) =>
        (to.X - from.X, to.Y - from.Y) switch
        {
            ( 1,  0) => Direction.Right,
            (-1,  0) => Direction.Left,
            ( 0,  1) => Direction.Down,
            ( 0, -1) => Direction.Up,
            _         => Direction.None
        };

    // ── Survival mode (flood-fill) ────────────────────────────────

    /// <summary>
    /// When no path to food exists: pick the move that leaves the
    /// most reachable empty cells (flood-fill score).
    /// </summary>
    protected static Direction SurvivalMove(GameState state)
    {
        var walls = BuildWallSet(state);
        var head  = state.SnakeBody[0];

        Direction bestDir   = Direction.None;
        int       bestScore = -1;

        foreach (var dir in new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right })
        {
            if (dir == state.CurrentDirection.Opposite()) continue;

            var (dx, dy) = dir.ToDelta();
            var next     = new Point(head.X + dx, head.Y + dy);

            if (next.X < 0 || next.X >= state.BoardWidth  ||
                next.Y < 0 || next.Y >= state.BoardHeight  ||
                walls.Contains(next))
                continue;

            int score = FloodFill(next, walls, state.BoardWidth, state.BoardHeight);
            if (score > bestScore)
            {
                bestScore = score;
                bestDir   = dir;
            }
        }

        return bestDir == Direction.None ? GetAnyFreeDirection(state, walls) : bestDir;
    }

    protected static int FloodFill(Point start, HashSet<Point> walls, int width, int height)
    {
        var visited = new HashSet<Point> { start };
        var queue   = new Queue<Point>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            foreach (var nb in GetNeighbors(cur, width, height))
            {
                if (!visited.Contains(nb) && !walls.Contains(nb))
                {
                    visited.Add(nb);
                    queue.Enqueue(nb);
                }
            }
        }

        return visited.Count;
    }

    private static Direction GetAnyFreeDirection(GameState state, HashSet<Point> walls)
    {
        var head = state.SnakeBody[0];
        foreach (var dir in new[] { Direction.Right, Direction.Down, Direction.Left, Direction.Up })
        {
            var (dx, dy) = dir.ToDelta();
            var next = new Point(head.X + dx, head.Y + dy);
            if (next.X >= 0 && next.X < state.BoardWidth &&
                next.Y >= 0 && next.Y < state.BoardHeight &&
                !walls.Contains(next))
                return dir;
        }
        return Direction.Right;
    }

    // ── Path reconstruction (node-based algorithms) ───────────────

    protected static List<Point> ReconstructPath(Node goal)
    {
        var path    = new List<Point>();
        var current = (Node?)goal;
        while (current is not null)
        {
            path.Add(current.Position);
            current = current.Parent;
        }
        path.Reverse();
        return path;
    }
}

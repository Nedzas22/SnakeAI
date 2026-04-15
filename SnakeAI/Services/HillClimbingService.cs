using SnakeAI.Models;

namespace SnakeAI.Services;

/// <summary>
/// Hill Climbing — greedy single-step lookahead.
/// At each tick, picks the immediately adjacent cell that is closest to the
/// food (minimum Manhattan distance). No search, no backtracking.
/// Gets stuck in local minima easily; falls back to flood-fill survival.
/// </summary>
public class HillClimbingService : SnakeAIBase
{
    public override string Name => "Hill Climbing";

    public override Direction GetNextMove(GameState state)
    {
        var walls = BuildWallSet(state);
        var head  = state.SnakeBody[0];
        var goal  = state.FoodPosition;

        Direction bestDir  = Direction.None;
        int       bestDist = int.MaxValue;

        foreach (var dir in new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right })
        {
            if (dir == state.CurrentDirection.Opposite()) continue;

            var (dx, dy) = dir.ToDelta();
            var next     = new Point(head.X + dx, head.Y + dy);

            if (next.X < 0 || next.X >= state.BoardWidth  ||
                next.Y < 0 || next.Y >= state.BoardHeight  ||
                walls.Contains(next))
                continue;

            int dist = Manhattan(next, goal);
            if (dist < bestDist)
            {
                bestDist = dist;
                bestDir  = dir;
            }
        }

        if (bestDir != Direction.None)
        {
            IsSurvivalMode = false;
            CurrentPath    = new List<Point>();
            return bestDir;
        }

        IsSurvivalMode = true;
        return SurvivalMove(state);
    }
}

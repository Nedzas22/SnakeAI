using SnakeAI.Models;

namespace SnakeAI.Services;

public interface ISnakeAI
{
    string Name { get; }
    Direction GetNextMove(GameState state);
    List<Point> GetCurrentPath();
    bool IsSurvivalMode { get; }
}

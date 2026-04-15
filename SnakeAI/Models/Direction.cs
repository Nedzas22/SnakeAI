namespace SnakeAI.Models;

/// <summary>
/// Judėjimo kryptys
/// </summary>
public enum Direction
{
    Up,
    Down,
    Left,
    Right,
    None
}

/// <summary>
/// Pagalbiniai metodai kryptims
/// </summary>
public static class DirectionExtensions
{
    /// <summary>
    /// Grąžina priešingą kryptį
    /// </summary>
    public static Direction Opposite(this Direction dir) => dir switch
    {
        Direction.Up    => Direction.Down,
        Direction.Down  => Direction.Up,
        Direction.Left  => Direction.Right,
        Direction.Right => Direction.Left,
        _               => Direction.None
    };

    /// <summary>
    /// Paverčia kryptį į koordinačių pokytį (dx, dy)
    /// </summary>
    public static (int dx, int dy) ToDelta(this Direction dir) => dir switch
    {
        Direction.Up    => (0, -1),
        Direction.Down  => (0,  1),
        Direction.Left  => (-1, 0),
        Direction.Right => (1,  0),
        _               => (0,  0)
    };
}

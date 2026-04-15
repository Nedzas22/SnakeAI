namespace SnakeAI.Models;

/// <summary>
/// Maisto modelis — saugoja maisto poziciją lentoje
/// </summary>
public class Food
{
    public Point Position { get; private set; }

    public Food(Point position)
    {
        Position = position;
    }

    /// <summary>
    /// Perkelia maistą į naują poziciją (po suvalgant)
    /// </summary>
    public void Relocate(Point newPosition)
    {
        Position = newPosition;
    }
}

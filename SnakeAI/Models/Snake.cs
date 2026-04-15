namespace SnakeAI.Models;

/// <summary>
/// Gyvatės modelis ir visa žaidimo logika.
/// Gyvatė reprezentuojama kaip dvigubai susieta eilė (LinkedList),
/// kad galvos pridėjimas ir uodegos pašalinimas vyktų per O(1).
/// </summary>
public class Snake
{
    // Lentos matmenys
    public const int BoardWidth  = 20;
    public const int BoardHeight = 20;

    /// <summary>Gyvatės segmentų sąrašas (pirmas = galva)</summary>
    public LinkedList<Point> Body { get; } = new();

    /// <summary>Dabartinė judėjimo kryptis</summary>
    public Direction CurrentDirection { get; private set; } = Direction.Right;

    /// <summary>Kita kryptis (buffered input — kad neprarastume greitų paspaudimų)</summary>
    private Direction _nextDirection = Direction.Right;

    /// <summary>Ar žaidimas baigtas</summary>
    public bool IsDead { get; private set; } = false;

    /// <summary>Rezultatas</summary>
    public int Score { get; private set; } = 0;

    private readonly Random _rng = new();

    public Snake()
    {
        // Pradinė gyvatė — 3 segmentai centre
        int cx = BoardWidth  / 2;
        int cy = BoardHeight / 2;
        Body.AddFirst(new Point(cx,     cy));
        Body.AddLast (new Point(cx - 1, cy));
        Body.AddLast (new Point(cx - 2, cy));
    }

    /// <summary>Galvos pozicija</summary>
    public Point Head => Body.First!.Value;

    /// <summary>
    /// Nustato kitą kryptį.
    /// Draudžiama pasukti atgal (180°).
    /// </summary>
    public void SetDirection(Direction dir)
    {
        if (dir != Direction.None && dir != CurrentDirection.Opposite())
            _nextDirection = dir;
    }

    /// <summary>
    /// Atlieka vieną žingsnį:
    /// 1. Atnaujina kryptį
    /// 2. Skaičiuoja naują galvos poziciją
    /// 3. Tikrina kolizijas
    /// 4. Juda (prideda naują galvą, pašalina uodegą arba palieka jei valgė)
    /// </summary>
    /// <param name="food">Maisto objektas</param>
    /// <returns>True jei suvalgė maistą</returns>
    public bool Move(Food food)
    {
        if (IsDead) return false;

        CurrentDirection = _nextDirection;
        var (dx, dy) = CurrentDirection.ToDelta();
        var newHead  = new Point(Head.X + dx, Head.Y + dy);

        // Sienų kolizija
        if (newHead.X < 0 || newHead.X >= BoardWidth ||
            newHead.Y < 0 || newHead.Y >= BoardHeight)
        {
            IsDead = true;
            return false;
        }

        // Savęs kolizija (netikrinamas paskutinis segmentas — jis bus pašalintas)
        var bodyList = Body.ToList();
        for (int i = 0; i < bodyList.Count - 1; i++)
        {
            if (bodyList[i] == newHead)
            {
                IsDead = true;
                return false;
            }
        }

        bool ate = newHead == food.Position;

        // Pridedame naują galvą
        Body.AddFirst(newHead);

        if (ate)
        {
            Score++;
            // Uodegos NEPAŠALINAME — gyvatė auga
            return true;
        }
        else
        {
            // Pašaliname uodegą
            Body.RemoveLast();
            return false;
        }
    }

    /// <summary>
    /// Generuoja naują maisto poziciją atsitiktinėje laisvoje vietoje
    /// </summary>
    public Point GenerateFoodPosition()
    {
        var occupied = new HashSet<Point>(Body);
        var free     = new List<Point>();

        for (int x = 0; x < BoardWidth; x++)
            for (int y = 0; y < BoardHeight; y++)
            {
                var p = new Point(x, y);
                if (!occupied.Contains(p))
                    free.Add(p);
            }

        if (free.Count == 0)
            return new Point(0, 0); // Lenta pilna — žaidimas laimėtas

        return free[_rng.Next(free.Count)];
    }

    /// <summary>
    /// Sukuria GameState objektą AI servisui
    /// </summary>
    public GameState CreateGameState(Food food) => new GameState(
        SnakeBody:        Body.ToList(),
        FoodPosition:     food.Position,
        BoardWidth:       BoardWidth,
        BoardHeight:      BoardHeight,
        CurrentDirection: CurrentDirection
    );
}

/// <summary>
/// Žaidimo būsena — perduodama į AStarService.
/// Atskiria AI logiką nuo komponento.
/// </summary>
public record GameState(
    List<Point>  SnakeBody,
    Point        FoodPosition,
    int          BoardWidth,
    int          BoardHeight,
    Direction    CurrentDirection
);

/// <summary>
/// 2D taškas — value type palyginimui HashSet/Dictionary naudojimui
/// </summary>
public record struct Point(int X, int Y);

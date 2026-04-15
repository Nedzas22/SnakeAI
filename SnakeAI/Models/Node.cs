namespace SnakeAI.Models;

/// <summary>
/// A* algoritmo mazgas (node).
/// Kiekvienas mazgas reprezentuoja vieną ląstelę žaidimo lentoje.
/// f(n) = g(n) + h(n)
/// </summary>
public class Node : IComparable<Node>
{
    /// <summary>Mazgo pozicija lentoje</summary>
    public Point Position { get; set; }

    /// <summary>
    /// g(n) — tikrasis kelias nuo pradžios iki šio mazgo.
    /// Kiekvienas žingsnis kainuoja 1.
    /// </summary>
    public int GCost { get; set; }

    /// <summary>
    /// h(n) — euristika: Manheteno atstumas nuo šio mazgo iki tikslo.
    /// Manhattan distance = |x1-x2| + |y1-y2|
    /// </summary>
    public int HCost { get; set; }

    /// <summary>
    /// f(n) = g(n) + h(n) — bendra kaina.
    /// Mažesnė f(n) → aukštesnis prioritetas.
    /// </summary>
    public int FCost => GCost + HCost;

    /// <summary>Tėvinis mazgas — reikalingas kelio atkūrimui</summary>
    public Node? Parent { get; set; }

    public Node(Point position, int gCost = 0, int hCost = 0, Node? parent = null)
    {
        Position = position;
        GCost    = gCost;
        HCost    = hCost;
        Parent   = parent;
    }

    /// <summary>
    /// Lyginimas pagal f(n) — naudojamas min-heap prioritetinėje eilėje.
    /// Jei f(n) vienodi, pirmenybė mažesniam h(n) (arčiau tikslo).
    /// </summary>
    public int CompareTo(Node? other)
    {
        if (other is null) return -1;
        int cmp = FCost.CompareTo(other.FCost);
        return cmp != 0 ? cmp : HCost.CompareTo(other.HCost);
    }
}

namespace DSAExperimentation.Domain.Games.LightsOut;

// Merlin's magic square (Parker Brothers' Merlin, 1978): nine lights in three rows of three, each its
// own button. A corner toggles the 2x2 quadrant it heads, an edge the three lights of its side, and
// the center its cross: itself and its four edge neighbors. No neighborhood gives these patterns, so
// they are written out. The nine presses are independent over two states, so every board is solvable
// in exactly one set of presses.
/// <summary>Merlin's magic square: corners toggle their quadrant, edges their side, the center its cross.</summary>
public readonly struct MerlinsMagicSquare : IPressRule
{
    private const int Side = 3;
    private const int Cells = Side * Side;

    // Each button's lights, row by row: the corners' quadrants, the edges' sides and the center's cross.
    private static readonly int[][] Patterns =
    [
        [0, 1, 3, 4], [0, 1, 2], [1, 2, 4, 5],
        [0, 3, 6], [1, 3, 4, 5, 7], [2, 5, 8],
        [3, 4, 6, 7], [6, 7, 8], [4, 5, 7, 8],
    ];

    /// <summary>Nine.</summary>
    public int LightCount => Cells;

    /// <summary>Nine.</summary>
    public int ButtonCount => Cells;

    /// <summary>Adds the lights a button toggles: its quadrant, side or cross.</summary>
    /// <param name="button">The button, numbered row by row from 0.</param>
    /// <param name="lights">The list the lights are added to; what it already holds stays.</param>
    public void AddLightsAdvancedBy(int button, List<int> lights) => lights.AddRange(Patterns[button]);
}

using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Domain.Games.Hex;

// Hex's board: a rhombus of side n on the hexagonal grid, which in axial coordinates is an n by n
// rectangle (GridRegion, bounded) whose cells touch their six hexagonal neighbors
// (HexDirections.AxialNeighbors), so a cell touches the cells left and right of it, above and below
// it, and the one up and right and the one down and left. A player has won when their stones join
// their two sides: the stones are united with their neighbors of the same color in a union-find
// forest, beside one extra node for each of the player's sides, and the sides are joined when their
// nodes share a root. Every full board has exactly one winner (the Hex theorem), so the game has no
// draw; the tests check it on every full 3x3 and 4x4 board.
/// <summary>Hex's rhombus board: whose stones join their sides.</summary>
/// <param name="side">The rhombus's side, at least one.</param>
public readonly struct HexBoard(int side)
{
    private const int SideNodes = 2;

    private readonly GridRegion _region = new(side, side, wraps: false);

    /// <summary>The rhombus's side.</summary>
    public int Side => side;

    /// <summary>How many cells the board has: the side squared.</summary>
    public int CellCount => _region.CellCount;

    /// <summary>Finds whether a player's stones join their two sides.</summary>
    /// <param name="cells">Each cell's stone, numbered row by row.</param>
    /// <param name="player">The player asked about.</param>
    /// <returns>Whether a chain of the player's stones, each touching the next, runs from one of their sides to the other.</returns>
    public bool Joins(ReadOnlySpan<HexPlayer> cells, HexPlayer player)
    {
        var first = CellCount;
        var second = CellCount + 1;
        var forest = new DisjointSet(CellCount + SideNodes);
        var neighbors = new List<int>(HexDirections.AxialNeighbors.Length);

        for (var cell = 0; cell < CellCount; cell++)
        {
            if (cells[cell] != player)
            {
                continue;
            }

            neighbors.Clear();
            _region.AddNeighbors(cell, HexDirections.AxialNeighbors, neighbors);

            foreach (var neighbor in neighbors)
            {
                if (cells[neighbor] == player)
                {
                    forest.Union(cell, neighbor);
                }
            }

            var along = player == HexPlayer.Vertical ? cell / side : cell % side;

            if (along == 0)
            {
                forest.Union(cell, first);
            }

            if (along == side - 1)
            {
                forest.Union(cell, second);
            }
        }

        return forest.IsConnected(first, second);
    }

    /// <summary>Finds who has won.</summary>
    /// <param name="cells">Each cell's stone, numbered row by row.</param>
    /// <returns>The player whose stones join their sides, or <see cref="HexPlayer.None"/> while neither does.</returns>
    public HexPlayer Winner(ReadOnlySpan<HexPlayer> cells) =>
        Joins(cells, HexPlayer.Vertical) ? HexPlayer.Vertical
        : Joins(cells, HexPlayer.Horizontal) ? HexPlayer.Horizontal
        : HexPlayer.None;
}

using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Minesweeper;

// Minesweeper's rules on any board of the square lattice: some cells hide mines, a revealed safe cell
// shows how many of its neighbors do, and revealing a cell with none opens its neighbors too, and
// theirs, until every cell around the opened area shows a number: the cascade the game is known by.
// Which cells are neighbors is a neighborhood of lattice steps, the king's eight in the classic game
// (GridDirections.Octilinear), and the board's edge is the lattice's GridRegion, bounded as the game
// is played or wrapped into a torus. The board is cleared when every safe cell is revealed.
/// <summary>Minesweeper's rules: counts of neighboring mines, the cascade that opens empty areas, and a cleared board.</summary>
/// <param name="region">The board's rows and columns, and whether its edges wrap.</param>
/// <param name="neighborhood">The steps from a cell to its neighbors, such as <see cref="GridDirections.Octilinear"/>.</param>
public readonly struct MinesweeperBoard(GridRegion region, ImmutableArray<GridStep> neighborhood)
{
    /// <summary>The board's rows and columns, and whether its edges wrap.</summary>
    public GridRegion Region => region;

    /// <summary>The steps from a cell to its neighbors.</summary>
    public ImmutableArray<GridStep> Neighborhood => neighborhood;

    /// <summary>Counts the mines among a cell's neighbors.</summary>
    /// <param name="mines">Whether each cell hides a mine, numbered row by row.</param>
    /// <param name="cell">The cell.</param>
    /// <returns>How many of the cell's neighbors hide a mine, a neighbor reached by two steps counted twice.</returns>
    public int MinesAround(ReadOnlySpan<bool> mines, int cell)
    {
        var neighbors = new List<int>(neighborhood.Length);
        region.AddNeighbors(cell, neighborhood, neighbors);
        var count = 0;

        foreach (var neighbor in neighbors)
        {
            count += mines[neighbor] ? 1 : 0;
        }

        return count;
    }

    /// <summary>Reveals a cell, and when it shows no mines around it, the area the cascade opens.</summary>
    /// <param name="mines">Whether each cell hides a mine.</param>
    /// <param name="cell">The cell revealed.</param>
    /// <param name="revealed">Which cells are revealed; the cell and the cascade's cells are set in place.</param>
    /// <returns>Whether the cell was safe; a mine ends the game and opens nothing else.</returns>
    public bool Reveal(ReadOnlySpan<bool> mines, int cell, Span<bool> revealed)
    {
        revealed[cell] = true;

        if (mines[cell])
        {
            return false;
        }

        var pending = new Stack<int>();
        var neighbors = new List<int>(neighborhood.Length);
        pending.Push(cell);

        // Each cell is pushed only when it is first revealed, so the cascade ends.
        while (pending.TryPop(out var opened))
        {
            if (MinesAround(mines, opened) != 0)
            {
                continue;
            }

            neighbors.Clear();
            region.AddNeighbors(opened, neighborhood, neighbors);

            foreach (var neighbor in neighbors)
            {
                if (!revealed[neighbor])
                {
                    revealed[neighbor] = true;
                    pending.Push(neighbor);
                }
            }
        }

        return true;
    }

    /// <summary>Finds whether every safe cell is revealed.</summary>
    /// <param name="mines">Whether each cell hides a mine.</param>
    /// <param name="revealed">Which cells are revealed.</param>
    /// <returns>Whether no safe cell is still hidden.</returns>
    public bool IsCleared(ReadOnlySpan<bool> mines, ReadOnlySpan<bool> revealed)
    {
        for (var cell = 0; cell < region.CellCount; cell++)
        {
            if (!mines[cell] && !revealed[cell])
            {
                return false;
            }
        }

        return true;
    }
}

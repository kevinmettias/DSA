using System.Numerics;
using DSAExperimentation.Algorithms.Search.ModelCounting;
using DSAExperimentation.Domain.Games.Minesweeper;
using DSAExperimentation.Domain.Mathematics.Relation.Constraint;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;

// What a Minesweeper player can know. Each hidden cell is a boolean variable, a mine or not, and each
// revealed number a cardinality constraint: exactly that many of its hidden neighbors are mines, a
// neighbor reached twice counted twice. Every placement meeting the numbers is counted, by how many
// mines it holds and where, by the general constrained model counting (Search/ModelCounting, the
// review of cc92615f's finding 10), of which this is the first consumer: the hidden cells a number
// touches (the frontier) fall into parts no number joins, each part is searched alone and the parts'
// counts convolved, and the cells no number touches are the free variables, counted by binomial
// coefficients rather than searched.
//
// From the numbers alone, a cell is a certain mine when every placement hides a mine there and safe
// when none does; a hidden cell no number touches is a mine in half of them, so it stays undetermined.
// With the board's mine total too, the placements of that many mines are the layouts of the whole
// board, counted exactly, and each cell's share of them, which decides untouched cells as well (none
// left, or all of them mines) and weighs every cell's chance (MineLayouts). Exact, and exponential in
// the largest part at worst: deciding whether numbers can be satisfied at all is NP-complete (Kaye,
// 2000), so no shortcut is exact in general.
/// <summary>Finds which hidden cells a Minesweeper board's revealed numbers prove safe or mined, and with its mine total counts every layout, by counting the placements meeting the numbers.</summary>
public static class MinesweeperInference
{
    /// <summary>Finds what the revealed numbers prove about every cell.</summary>
    /// <param name="board">The board's rules.</param>
    /// <param name="revealed">Which cells are revealed, numbered row by row; a revealed cell is safe.</param>
    /// <param name="clues">Each revealed cell's number, the mines among its neighbors; read only where revealed.</param>
    /// <param name="certainty">What is proven about each cell; every cell undetermined when the numbers allow no placement.</param>
    /// <returns>Whether some placement of mines agrees with every revealed number.</returns>
    public static bool TryInfer(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, out CellCertainty[] certainty)
    {
        var models = Placements(board, revealed, clues, out var variableOf);
        var consistent = !models.Count.IsZero;
        certainty = new CellCertainty[board.Region.CellCount];

        // An array starts undetermined, which is what numbers that cannot all hold leave every cell.
        for (var cell = 0; consistent && cell < certainty.Length; cell++)
        {
            certainty[cell] = revealed[cell] ? CellCertainty.Safe : CertaintyOf(models.CountWithTrue(variableOf[cell]), models.Count);
        }

        return consistent;
    }

    /// <summary>Finds what the revealed numbers and the board's mine total prove about every cell.</summary>
    /// <param name="board">The board's rules.</param>
    /// <param name="revealed">Which cells are revealed, numbered row by row; a revealed cell is safe.</param>
    /// <param name="clues">Each revealed cell's number, the mines among its neighbors; read only where revealed.</param>
    /// <param name="mines">How many mines the board hides in all.</param>
    /// <param name="certainty">What is proven about each cell; every cell undetermined when no layout agrees.</param>
    /// <returns>Whether some layout of that many mines agrees with every revealed number.</returns>
    public static bool TryInfer(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, int mines, out CellCertainty[] certainty)
    {
        var consistent = TryCount(board, revealed, clues, mines, out var layouts);
        certainty = [.. Enumerable.Range(0, board.Region.CellCount).Select(layouts.Certainty)];
        return consistent;
    }

    /// <summary>Counts every layout of the board's mines that agrees with the revealed numbers, and how many hide a mine on each cell.</summary>
    /// <param name="board">The board's rules.</param>
    /// <param name="revealed">Which cells are revealed, numbered row by row; a revealed cell is safe.</param>
    /// <param name="clues">Each revealed cell's number, the mines among its neighbors; read only where revealed.</param>
    /// <param name="mines">How many mines the board hides in all.</param>
    /// <param name="layouts">The layouts, counted in all and per cell; a count of zero when none agrees.</param>
    /// <returns>Whether some layout of that many mines agrees with every revealed number.</returns>
    public static bool TryCount(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, int mines, out MineLayouts layouts)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mines);

        var models = Placements(board, revealed, clues, out var variableOf);
        var withMine = new BigInteger[revealed.Length];

        for (var cell = 0; cell < withMine.Length; cell++)
        {
            withMine[cell] = revealed[cell] ? BigInteger.Zero : models.CountHoldingWithTrue(mines, variableOf[cell]);
        }

        layouts = new MineLayouts(models.CountHolding(mines), withMine);
        return !layouts.Count.IsZero;
    }

    // The board as constraints: the hidden cells numbered as variables in row order (a revealed cell has
    // none, -1), and each revealed number exactly that many mines among its hidden neighbors.
    private static CardinalityModels Placements(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, out int[] variableOf)
    {
        variableOf = new int[board.Region.CellCount];
        var variables = 0;

        for (var cell = 0; cell < variableOf.Length; cell++)
        {
            variableOf[cell] = revealed[cell] ? -1 : variables++;
        }

        var constraints = new List<BooleanCardinalityConstraint>();
        var neighbors = new List<int>(board.Neighborhood.Length);
        var hidden = new List<int>(board.Neighborhood.Length);

        for (var cell = 0; cell < variableOf.Length; cell++)
        {
            if (!revealed[cell])
            {
                continue;
            }

            neighbors.Clear();
            hidden.Clear();
            board.Region.AddNeighbors(cell, board.Neighborhood, neighbors);

            foreach (var neighbor in neighbors)
            {
                if (!revealed[neighbor])
                {
                    hidden.Add(variableOf[neighbor]);
                }
            }

            constraints.Add(BooleanCardinalityConstraint.Exactly(hidden.ToArray(), clues[cell]));
        }

        return CardinalityModelCounting.Count(variables, [.. constraints]);
    }

    // Safe when no placement mines the cell, a mine when every one does; the placements are some.
    private static CellCertainty CertaintyOf(BigInteger withMine, BigInteger placements) =>
        withMine.IsZero ? CellCertainty.Safe
        : withMine == placements ? CellCertainty.Mine
        : CellCertainty.Undetermined;
}

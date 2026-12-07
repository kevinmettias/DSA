using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;

// Every way to hide a board's mines that agrees with its revealed numbers and its mine total, counted:
// how many layouts there are, and for each cell how many of them hide a mine there. When the mines
// were placed uniformly at random, every such layout is equally likely, so a cell's chance of hiding a
// mine is its count over the total; all cells share the total, so comparing two cells' counts compares
// their chances exactly. Windows moving a mine away from the first click makes the layouts slightly
// unequal, which is not modelled. The counts are exact however large: an untouched expert board has
// C(480, 99) layouts, about 10^103.
/// <summary>The layouts of a board's mines that agree with its revealed numbers and mine total, counted per cell.</summary>
public sealed class MineLayouts
{
    // Probability's quotient is taken to this many bits before it becomes a double, past a double's 53.
    private const int QuotientBits = 64;

    private readonly BigInteger[] _withMine;

    internal MineLayouts(BigInteger count, BigInteger[] withMine)
    {
        Count = count;
        _withMine = withMine;
    }

    /// <summary>Gets how many layouts agree with every revealed number and the mine total; zero when none does.</summary>
    public BigInteger Count { get; }

    /// <summary>Counts the layouts that hide a mine on a cell.</summary>
    /// <param name="cell">The cell, numbered row by row.</param>
    /// <returns>How many of the layouts hide a mine there; zero for a revealed cell.</returns>
    public BigInteger WithMineAt(int cell) => _withMine[cell];

    /// <summary>Says what the layouts prove about a cell.</summary>
    /// <param name="cell">The cell, numbered row by row.</param>
    /// <returns>Safe when no layout hides a mine there, a mine when every one does, else undetermined; undetermined everywhere when there is no layout.</returns>
    public CellCertainty Certainty(int cell)
    {
        if (Count.IsZero)
        {
            return CellCertainty.Undetermined;
        }

        var withMine = _withMine[cell];
        return withMine.IsZero ? CellCertainty.Safe
            : withMine == Count ? CellCertainty.Mine
            : CellCertainty.Undetermined;
    }

    /// <summary>A cell's chance of hiding a mine, every layout equally likely, rounded to a double.</summary>
    /// <param name="cell">The cell, numbered row by row.</param>
    /// <returns>The cell's count over the total; not a number when there is no layout.</returns>
    public double Probability(int cell) =>
        Count.IsZero ? double.NaN : (double)((_withMine[cell] << QuotientBits) / Count) / Math.Pow(2, QuotientBits);
}

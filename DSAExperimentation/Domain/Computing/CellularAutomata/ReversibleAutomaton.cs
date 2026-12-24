using System.Numerics;

namespace DSAExperimentation.Domain.Computing.CellularAutomata;

// Two rows that a rule sends to the same row are read together, two cells of each at a time: a path through the sixteen pairs of such
// blocks, along the edges on which the rule gives both rows the same cell. So the questions about infinitely many rows become questions
// about one graph of sixteen vertices (Amoroso and Patt, 1972; Sutner, 1991).
/// <summary>Whether the rows of an elementary automaton determine the rows before them.</summary>
public static class ReversibleAutomaton
{
    private const int BlockCount = 4;
    private const int PairCount = BlockCount * BlockCount;

    /// <summary>Whether no two rows, infinite both ways, have the same next row. Another automaton then undoes the rule.</summary>
    /// <param name="rule">The elementary rule.</param>
    /// <returns>True when the rule can be undone.</returns>
    public static bool IsReversible(int rule)
    {
        var next = PairGraph(rule);
        var kept = Enumerable.Range(0, PairCount).ToHashSet();

        // What is left lies on paths that are infinite both ways.
        while (kept.RemoveWhere(pair => !next[pair].Any(kept.Contains) || !kept.Any(before => next[before].Contains(pair))) > 0)
        {
        }

        return kept.All(IsSame);
    }

    // The garden of Eden theorem of Moore (1962) and Myhill (1963): a row without a row before it exists exactly when two rows that
    // differ in finitely many cells have the same next row.
    /// <summary>Whether every row, infinite both ways, is the next row of some row.</summary>
    /// <param name="rule">The elementary rule.</param>
    /// <returns>True when no row is without a predecessor.</returns>
    public static bool IsSurjective(int rule)
    {
        var next = PairGraph(rule);
        var apart = Enumerable.Range(0, PairCount).Where(IsSame).SelectMany(pair => next[pair]).Where(pair => !IsSame(pair)).ToHashSet();
        var waiting = new Stack<int>(apart);

        while (waiting.TryPop(out var pair))
        {
            if (next[pair].Any(IsSame))
            {
                return false;
            }

            foreach (var further in next[pair].Where(apart.Add))
            {
                waiting.Push(further);
            }
        }

        return true;
    }

    // Two rows that repeat after n cells and have the same next row are a closed path of n steps. Each row makes one with itself, so
    // the rule is reversible when there are no more than these 2^n.
    /// <summary>Whether the rule only permutes the rows that lie around a ring.</summary>
    /// <param name="rule">The elementary rule.</param>
    /// <param name="length">The number of cells on the ring.</param>
    /// <returns>True when every row has a next row of its own.</returns>
    public static bool IsReversibleOnCycle(int rule, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        var next = PairGraph(rule);
        var closed = BigInteger.Zero;

        for (var start = 0; start < PairCount; start++)
        {
            var paths = Enumerable.Range(0, PairCount).Select(pair => pair == start ? BigInteger.One : BigInteger.Zero).ToArray();

            for (var step = 0; step < length; step++)
            {
                paths = [.. next.Select(successors => successors.Aggregate(BigInteger.Zero, (sum, pair) => sum + paths[pair]))];
            }

            closed += paths[start];
        }

        return closed == BigInteger.One << length;
    }

    private static bool IsSame(int pair) => pair / BlockCount == pair % BlockCount;

    private static int[][] PairGraph(int rule)
    {
        var automaton = new ElementaryAutomaton(rule);

        return
        [
            .. Enumerable.Range(0, PairCount).Select(pair =>
            {
                var (first, second) = (pair / BlockCount, pair % BlockCount);
                return (from left in Enumerable.Range(0, 2)
                        from right in Enumerable.Range(0, 2)
                        where Cell(first, left) == Cell(second, right)
                        select (After(first, left) * BlockCount) + After(second, right)).ToArray();
            }),
        ];

        bool Cell(int block, int cell) => automaton.Next((block & 2) != 0, (block & 1) != 0, cell != 0);

        static int After(int block, int cell) => ((block & 1) << 1) | cell;
    }
}

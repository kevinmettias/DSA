using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The review's range-query family (the architecture review of 2026-12-04, its range-query section)
// lists the sparse table's decomposition as power-of-two intervals and its algebra as associative and
// idempotent. It builds every block [i, i + 2^k) in O(n log n), then answers a range as the combine of
// the two largest power-of-two blocks that cover it from each end - they may overlap, which
// idempotence licenses, and any op without it would count the overlap twice.
//
// It is a query-only structure: no update is stated, so a caller that changes its elements rebuilds
// it, the workload the family's table separates from the tree-shaped members.
/// <summary>A fixed sequence answering range combines in O(1) after O(n log n) preparation.</summary>
/// <typeparam name="Element">The element type the structure combines.</typeparam>
/// <typeparam name="TOperation">The idempotent monoid a range query combines with.</typeparam>
/// <param name="initial">The elements, in index order.</param>
public sealed class SparseTable<Element, TOperation>(IReadOnlyList<Element> initial) : IRangeQuery<Element>
    where TOperation : struct, IIdempotentMonoid<Element>
{
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the sparse table, or left exceeded right.";

    private readonly Element[][] _blocks = BuildBlocks(initial);
    private readonly int[] _logs = BuildLogs(initial.Count);

    /// <summary>The number of elements, fixed at construction.</summary>
    public int Count => initial.Count;

    /// <summary>Combines the elements of the inclusive range from <paramref name="left"/> through <paramref name="right"/>.</summary>
    /// <param name="left">The 0-based index of the range's first element.</param>
    /// <param name="right">The 0-based index of the range's last element.</param>
    /// <returns>The elements' combined value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The range is reversed or reaches outside the sequence.</exception>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, Count, RangeOutOfBoundsMessage);

        var block = _logs[right - left + 1];
        var width = 1 << block;

        return TOperation.Combine(_blocks[block][left], _blocks[block][right - width + 1]);
    }

    // _blocks[k][i] combines the 2^k elements from i on. Level k comes from two level k - 1 blocks;
    // a level whose width exceeds the sequence holds no block and is not allocated.
    private static Element[][] BuildBlocks(IReadOnlyList<Element> initial)
    {
        var levels = initial.Count == 0 ? 0 : LogOf(initial.Count) + 1;
        var blocks = new Element[levels][];

        if (levels == 0)
        {
            return blocks;
        }

        blocks[0] = [.. initial];

        for (var level = 1; level < levels; level++)
        {
            var width = 1 << level;
            var half = width >> 1;
            var count = initial.Count - width + 1;

            if (count <= 0)
            {
                break;
            }

            var previous = blocks[level - 1];
            var current = new Element[count];

            for (var index = 0; index < count; index++)
            {
                current[index] = TOperation.Combine(previous[index], previous[index + half]);
            }

            blocks[level] = current;
        }

        return blocks;
    }

    private static int[] BuildLogs(int count)
    {
        var logs = new int[count + 1];

        for (var value = 2; value <= count; value++)
        {
            logs[value] = logs[value / 2] + 1;
        }

        return logs;
    }

    private static int LogOf(int value)
    {
        var log = 0;

        while (value >= 2)
        {
            value >>= 1;
            log++;
        }

        return log;
    }
}

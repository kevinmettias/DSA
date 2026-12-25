using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Products.Sequences.Searching;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// An order-statistic set specialized by its value domain (program S; the problem-minimal arm of
// IOrderStatisticSet, the way order-statistic problems over small integers are solved): the members are integers
// from 0 to universe - 1, each present or not, and the library's Fenwick tree keeps a count per value, so RankOf is
// one prefix sum and Select the least value whose prefix sum passes the rank, found by binary search over prefix
// sums - O(log^2 U) composed from the tree, where a descent written into the tree would take O(log U). Every
// operation costs O(log U) whatever the set holds, where a balanced tree's depends on its size; the price is the
// narrower contract - a value outside the universe is refused on insert and simply absent otherwise.
/// <summary>An order-statistic set of integers from a bounded universe, counted in a Fenwick tree.</summary>
public sealed class FenwickOrderStatisticSet : IOrderStatisticSet<int>
{
    private const string OutsideMessage = "The value is outside the set's universe.";

    private readonly FenwickTree<int, Addition<int>> _counts;
    private readonly bool[] _present;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Creates an empty set over the integers 0 to universe - 1.</summary>
    /// <param name="universe">How many values the set can hold.</param>
    public FenwickOrderStatisticSet(int universe)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(universe);
        _counts = new FenwickTree<int, Addition<int>>(universe);
        _present = new bool[universe];
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside the universe.</exception>
    public void Insert(int value)
    {
        if (!IsInside(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, OutsideMessage);
        }

        if (!_present[value])
        {
            Mark(value, true);
        }
    }

    /// <inheritdoc/>
    public bool Has(int value) => IsInside(value) && _present[value];

    /// <inheritdoc/>
    public bool TryDelete(int value)
    {
        if (!Has(value))
        {
            return false;
        }

        Mark(value, false);
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out int value) => TrySelect(0, out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out int value) => TrySelect(Count - 1, out value);

    /// <inheritdoc/>
    public int Select(int rank)
    {
        if ((uint)rank >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rank), rank, OrderStatisticConstants.RankMessage);
        }

        // The last value has every member up to it, so it needs no question.
        var values = new SearchRange<int>(0, _present.Length - 1);

        while (values.IsOpen)
        {
            var middle = values.Middle;
            values = values.Narrowed(middle, _counts.PrefixQuery(middle) > rank);
        }

        return values.First;
    }

    /// <inheritdoc/>
    public int RankOf(int value)
    {
        if (value <= 0)
        {
            return 0;
        }

        if (value >= _present.Length)
        {
            return Count;
        }

        return _counts.PrefixQuery(value - 1);
    }

    private bool IsInside(int value) => (uint)value < (uint)_present.Length;

    private void Mark(int value, bool present)
    {
        _present[value] = present;
        var delta = present ? 1 : -1;
        _counts.Add(value, delta);
        Count += delta;
    }

    private bool TrySelect(int rank, out int value)
    {
        value = 0;

        if (Count == 0)
        {
            return false;
        }

        value = Select(rank);
        return true;
    }
}

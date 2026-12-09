using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// Square-root decomposition (program S; the blocked arm of IPointAddRangeQuery): the sequence cut into blocks of
// about the square root of its length, each block's total kept beside its values - an addition updates one value and
// one total in O(1), and a range combines the partial blocks at its ends value by value and the whole blocks between
// by their totals, O(sqrt n). The decomposition between the plain array's O(n) query and a tree's O(log n), with
// O(1) updates no tree has; the monoid must commute, since an addition reaches a block's total out of order.
/// <summary>Point additions and range queries over blocks of about the square root of the length.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOperation">The commutative monoid the values combine under.</typeparam>
public sealed class SqrtBlocks<Element, TOperation> : IPointAddRangeQuery<Element>
    where TOperation : struct, ICommutativeMonoid<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the square-root blocks.";
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the square-root blocks, or left exceeded right.";

    private readonly Element[] _values;
    private readonly Element[] _blockTotals;
    private readonly int _blockSize;

    /// <inheritdoc/>
    public int Count => _values.Length;

    /// <summary>Cuts the values into blocks and totals each.</summary>
    /// <param name="initial">The values, in index order.</param>
    public SqrtBlocks(IReadOnlyList<Element> initial)
    {
        ArgumentNullException.ThrowIfNull(initial);
        _values = [.. initial];
        _blockSize = Math.Max(1, (int)Math.Sqrt(_values.Length));
        _blockTotals = new Element[(_values.Length + _blockSize - 1) / _blockSize];
        Array.Fill(_blockTotals, TOperation.Identity);

        for (var index = 0; index < _values.Length; index++)
        {
            _blockTotals[index / _blockSize] = TOperation.Combine(_blockTotals[index / _blockSize], _values[index]);
        }
    }

    /// <inheritdoc/>
    public void Add(int index, Element delta)
    {
        RangeBounds.ValidateIndex(index, _values.Length, IndexOutOfBoundsMessage);
        _values[index] = TOperation.Combine(_values[index], delta);
        _blockTotals[index / _blockSize] = TOperation.Combine(_blockTotals[index / _blockSize], delta);
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, _values.Length, RangeOutOfBoundsMessage);
        var (firstBlock, lastBlock) = (left / _blockSize, right / _blockSize);

        if (firstBlock == lastBlock)
        {
            return CombineValues(left, right);
        }

        var total = CombineValues(left, ((firstBlock + 1) * _blockSize) - 1);

        for (var block = firstBlock + 1; block < lastBlock; block++)
        {
            total = TOperation.Combine(total, _blockTotals[block]);
        }

        var tail = CombineValues(lastBlock * _blockSize, right);

        return TOperation.Combine(total, tail);
    }

    // The values from left to right, one by one.
    private Element CombineValues(int left, int right)
    {
        var total = TOperation.Identity;

        for (var index = left; index <= right; index++)
        {
            total = TOperation.Combine(total, _values[index]);
        }

        return total;
    }
}

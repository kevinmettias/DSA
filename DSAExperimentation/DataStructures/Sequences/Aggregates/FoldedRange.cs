using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// What is kept, at its lowest setting (program Y, proof C): nothing beyond the values themselves. Every query
// folds its range, every update writes one element, and no preparation precedes either. It is the version the
// others are measured against - a rebuilt structure answers as this one does, by construction, because there is
// nothing in it to fall out of step.
//
// It is also the only version of the family that asks for a bare monoid. Reading a range left to right needs
// associativity and an identity for the empty range and no more: not commutativity, which a prefix difference
// needs; not an inverse, which a Fenwick tree needs; not idempotence, which overlapping windows need. Joining
// strings is the witness - PointAddArray, the plain array beside it, cannot be named over Concatenation at all,
// because accumulating into a position out of order is what its Add means and that is commutative.
//
// The identity is what makes the fold total. A range is at least one element by the contract, so the fold could
// begin at its first value; beginning at Identity instead keeps the loop one shape and costs one combine.
/// <summary>Point assignments and range queries over the values alone, each range folded when it is asked for.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOperation">The monoid the values combine under.</typeparam>
public sealed class FoldedRange<Element, TOperation> : IPointAssignRangeQuery<Element>
    where TOperation : struct, IMonoid<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the folded range.";
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the folded range, or left exceeded right.";

    private readonly Element[] _values;

    /// <inheritdoc/>
    public int Count => _values.Length;

    /// <summary>Copies the values.</summary>
    /// <param name="initial">The values, in index order.</param>
    /// <exception cref="ArgumentNullException">The values are null.</exception>
    public FoldedRange(IReadOnlyList<Element> initial)
    {
        ArgumentNullException.ThrowIfNull(initial);
        _values = [.. initial];
    }

    /// <inheritdoc/>
    public void Update(int index, Element value)
    {
        if ((uint)index >= (uint)_values.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, IndexOutOfBoundsMessage);
        }

        _values[index] = value;
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        if (left < 0 || right >= _values.Length || left > right)
        {
            throw new ArgumentOutOfRangeException(nameof(left), left, RangeOutOfBoundsMessage);
        }

        var combined = TOperation.Identity;

        for (var index = left; index <= right; index++)
        {
            combined = TOperation.Combine(combined, _values[index]);
        }

        return combined;
    }
}

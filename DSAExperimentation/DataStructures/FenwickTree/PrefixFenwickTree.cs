using DSAExperimentation.Domain.Mathematics.Algebra;

namespace DSAExperimentation.DataStructures.FenwickTree;

// The review's algebraic separation (the architecture review of 2026-12-04, its range-query
// discussion): point-combine plus prefix query needs only a commutative monoid, not an abelian group,
// because the tree never takes a prefix apart. FenwickTree keeps the abelian-group contract for its
// arbitrary-range Query, which subtracts one prefix from another; this type states the weaker
// requirement its own two operations actually use, so a min/max-style monoid that has no inverse can
// back a prefix structure.
//
// It is the same two walks - FenwickIndex.UpdateTreeParent and QueryTreeParent over FenwickArray - so
// the low-bit-aligned decomposition is shared rather than reimplemented, and only the algebra narrows.
/// <summary>
/// A Fenwick tree over a commutative monoid that combines a value into one element and answers prefix combinations in O(log n).
/// </summary>
public sealed class PrefixFenwickTree<Element, TOperation>
    where TOperation : struct, ICommutativeMonoid<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the prefix Fenwick tree.";

    private readonly FenwickArray<Element> _nodes;
    private readonly int _size;

    /// <summary>The number of elements, fixed when the tree is built.</summary>
    public int Count => _size;

    /// <summary>Creates a tree over a fixed number of elements, each holding the operation's identity.</summary>
    /// <param name="size">The number of elements, which must not change.</param>
    public PrefixFenwickTree(int size)
    {
        _size = size;
        _nodes = new FenwickArray<Element>(size);

        for (var oneBasedIndex = 1; oneBasedIndex <= size; oneBasedIndex++)
        {
            _nodes.Set(oneBasedIndex, TOperation.Identity);
        }
    }

    /// <summary>Creates a tree holding a given run of elements, in order.</summary>
    /// <param name="initial">The elements to store, from index 0 on.</param>
    public PrefixFenwickTree(IReadOnlyList<Element> initial)
        : this(initial.Count)
    {
        for (var index = 0; index < initial.Count; index++)
        {
            Combine(index, initial[index]);
        }
    }

    /// <summary>Combines a value into the element at an index and into every range that contains it.</summary>
    /// <param name="index">The 0-based index of the element to combine into.</param>
    /// <param name="value">The value to combine with the element's current value.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="index"/> is negative or not less than <see cref="Count"/>.
    /// </exception>
    public void Combine(int index, Element value)
    {
        ValidateIndex(index);

        for (var oneBasedIndex = index + 1;
            oneBasedIndex <= _size;
            oneBasedIndex = FenwickIndex.UpdateTreeParent(oneBasedIndex))
        {
            var combined = TOperation.Combine(_nodes.Get(oneBasedIndex), value);
            _nodes.Set(oneBasedIndex, combined);
        }
    }

    /// <summary>Combines every element from index 0 through a given index.</summary>
    /// <param name="index">The 0-based index of the last element to include.</param>
    /// <returns>The combined value of the elements from 0 through <paramref name="index"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="index"/> is negative or not less than <see cref="Count"/>.
    /// </exception>
    public Element PrefixQuery(int index)
    {
        ValidateIndex(index);

        var result = TOperation.Identity;

        for (var oneBasedIndex = index + 1;
            oneBasedIndex > 0;
            oneBasedIndex = FenwickIndex.QueryTreeParent(oneBasedIndex))
        {
            result = TOperation.Combine(result, _nodes.Get(oneBasedIndex));
        }

        return result;
    }

    private void ValidateIndex(int index) => RangeBounds.ValidateIndex(index, _size, IndexOutOfBoundsMessage);
}

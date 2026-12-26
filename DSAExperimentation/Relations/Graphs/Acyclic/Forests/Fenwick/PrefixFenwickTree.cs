using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The review's algebraic separation (the architecture review of 2026-12-04, its range-query
// discussion): point-combine plus prefix query needs only a commutative monoid, not an abelian group,
// because the tree never takes a prefix apart. FenwickTree keeps the abelian-group contract for its
// arbitrary-range Query, which subtracts one prefix from another; this type states the weaker
// requirement its own two operations actually use, so a min/max-style monoid that has no inverse can
// back a prefix structure.
//
// It is the two walks of FenwickPrefixes and nothing else, so only the law asked of TOperation differs between the trees.
/// <summary>
/// A Fenwick tree over a commutative monoid that combines a value into one element and answers prefix combinations in O(log n).
/// </summary>
public sealed class PrefixFenwickTree<Element, TOperation>
    where TOperation : struct, ICommutativeMonoid<Element>
{
    private readonly FenwickPrefixes<Element, TOperation> _prefixes;

    /// <summary>The number of elements, fixed when the tree is built.</summary>
    public int Count => _prefixes.Count;

    /// <summary>Creates a tree over a fixed number of elements, each holding the operation's identity.</summary>
    /// <param name="size">The number of elements, which must not change.</param>
    public PrefixFenwickTree(int size) => _prefixes = new(size);

    /// <summary>Creates a tree holding a given run of elements, in order.</summary>
    /// <param name="initial">The elements to store, from index 0 on.</param>
    public PrefixFenwickTree(IReadOnlyList<Element> initial) => _prefixes = new(initial);

    /// <summary>Combines a value into the element at an index and into every range that contains it.</summary>
    /// <param name="index">The 0-based index of the element to combine into.</param>
    /// <param name="value">The value to combine with the element's current value.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="index"/> is negative or not less than <see cref="Count"/>.
    /// </exception>
    public void Combine(int index, Element value) => _prefixes.Combine(index, value);

    /// <summary>Combines every element from index 0 through a given index.</summary>
    /// <param name="index">The 0-based index of the last element to include.</param>
    /// <returns>The combined value of the elements from 0 through <paramref name="index"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="index"/> is negative or not less than <see cref="Count"/>.
    /// </exception>
    public Element PrefixQuery(int index) => _prefixes.Through(index);
}

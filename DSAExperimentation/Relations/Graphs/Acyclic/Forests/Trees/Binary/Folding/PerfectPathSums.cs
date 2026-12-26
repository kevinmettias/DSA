using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// In a perfect tree everything on one level looks the same. When every vertex weighs the same too, the two sums below a vertex
// are one, so the sum follows from the height, with one step of the algebra for each level and not one for each vertex. With
// every weight 1 this is how a perfect tree of height h comes to have 2^h - 1 vertices, and it holds in every semiring.
//
// Whether a part is perfect is read off its two outer sides. In a complete tree, whose levels are full except for the last and
// whose last level is filled from the left, the part below a vertex is perfect exactly when its leftmost and its rightmost way
// down are equally long. And of the two parts below any vertex at least one is perfect. So with these for a shortcut a sum over
// a complete tree of n vertices looks at about log n of them, and walks down from each: O(log² n) in place of O(n).
//
// That the weights are equal is said by the type. That the tree is complete is the caller's to know, since seeing it takes a
// walk over all of it. In any other tree equal sides say nothing about what lies between them.
/// <summary>
/// The sums over all paths down from a vertex of a complete tree with equal weights, for the vertices below which it is perfect.
/// </summary>
/// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSlots">The places of one vertex.</typeparam>
/// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <param name="source">Finds the places of a vertex. The tree it shows has to be complete.</param>
/// <param name="weight">What each vertex adds to a path.</param>
public readonly struct PerfectPathSums<TSource, TVertex, TSlots, TSemiring, TValue>(TSource source, EqualWeight<TVertex, TValue> weight)
    : IPropertySource<TVertex, TValue>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSemiring : struct, ISemiringOperations<TValue>
{
    /// <inheritdoc/>
    public bool TryGetValue(TVertex key, [MaybeNullWhen(false)] out TValue value)
    {
        var levels = LevelsAlong(BinaryChildSlot.Left, key);

        if (levels != LevelsAlong(BinaryChildSlot.Right, key))
        {
            value = default;

            return false;
        }

        var algebra = new DownwardPathSumAlgebra<TVertex, TSemiring, TValue, EqualWeight<TVertex, TValue>>(weight);
        value = algebra.Combine(key, []);

        for (var level = 1; level < levels; level++)
        {
            value = algebra.Combine(key, [value, value]);
        }

        return true;
    }

    private int LevelsAlong(int side, TVertex top)
    {
        var levels = 1;

        for (var slots = source.SlotsOf(top); slots.HasChildIn(side); slots = source.SlotsOf(slots.ChildIn(side)!))
        {
            levels++;
        }

        return levels;
    }
}

using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
//
// The three sums over paths, for a tree with two places at each vertex. Each is what FoldRecurrence does with the algebra
// of the same sum: the general fold was run at a vertex that is not known, and what it did stands here. A place that is
// empty has no question of its own where the laws named below make the result the same as for "no way".
//
// The vertices reached must form a tree. A vertex that is reached twice is worked out twice, and a cycle does not end.
/// <summary>Sums over the paths of a binary tree, in any semiring.</summary>
public static class BinaryPathSum
{
    // Holds because adding 0 changes nothing, and neither does multiplying by 1.
    /// <summary>The sum over all paths down from a vertex, of the product of the weights on each.</summary>
    /// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TSlots">The places of one vertex.</typeparam>
    /// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
    /// <typeparam name="TValue">The value of a path.</typeparam>
    /// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
    /// <param name="source">Finds the places of a vertex.</param>
    /// <param name="vertex">The topmost vertex.</param>
    /// <param name="weight">What each vertex adds to a path.</param>
    /// <returns>The sum.</returns>
    public static TValue Downward<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(TSource source, TVertex vertex, TWeight weight)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSemiring : struct, ISemiringOperations<TValue>
        where TWeight : struct, IVertexWeight<TVertex, TValue>
    {
        var slots = source.SlotsOf(vertex);
        var own = weight.Of(vertex);
        var left = slots.HasChildIn(BinaryChildSlot.Left) ? Downward<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Left)!, weight) : TSemiring.Zero;
        var right = slots.HasChildIn(BinaryChildSlot.Right) ? Downward<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Right)!, weight) : TSemiring.Zero;

        return TSemiring.Multiply(own, TSemiring.Add(TSemiring.Add(TSemiring.One, left), right));
    }

    // Holds because adding 0 changes nothing, and neither does multiplying by 1.
    /// <summary>The sum over the paths from a vertex down to a leaf, of the product of the weights on each.</summary>
    /// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TSlots">The places of one vertex.</typeparam>
    /// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
    /// <typeparam name="TValue">The value of a path.</typeparam>
    /// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
    /// <param name="source">Finds the places of a vertex.</param>
    /// <param name="vertex">The topmost vertex.</param>
    /// <param name="weight">What each vertex adds to a path.</param>
    /// <returns>The sum.</returns>
    public static TValue ToLeaves<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(TSource source, TVertex vertex, TWeight weight)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSemiring : struct, ISemiringOperations<TValue>
        where TWeight : struct, IVertexWeight<TVertex, TValue>
    {
        var slots = source.SlotsOf(vertex);
        var own = weight.Of(vertex);

        if (slots.HasChildIn(BinaryChildSlot.Left))
        {
            var left = ToLeaves<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Left)!, weight);
            var right = slots.HasChildIn(BinaryChildSlot.Right) ? ToLeaves<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Right)!, weight) : TSemiring.Zero;

            return TSemiring.Multiply(own, TSemiring.Add(left, right));
        }

        if (slots.HasChildIn(BinaryChildSlot.Right))
        {
            var right = ToLeaves<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Right)!, weight);

            return TSemiring.Multiply(own, right);
        }

        return own;
    }

    // Holds because multiplying by 0 gives 0.
    /// <summary>The sum over all paths below a vertex, and over those that begin there, of the product of the weights on each.</summary>
    /// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TSlots">The places of one vertex.</typeparam>
    /// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
    /// <typeparam name="TValue">The value of a path.</typeparam>
    /// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
    /// <param name="source">Finds the places of a vertex.</param>
    /// <param name="vertex">The topmost vertex.</param>
    /// <param name="weight">What each vertex adds to a path.</param>
    /// <returns>The sum.</returns>
    public static PathSums<TValue> Anywhere<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(TSource source, TVertex vertex, TWeight weight)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSemiring : struct, IRoundedSemiring<TValue>
        where TWeight : struct, IVertexWeight<TVertex, TValue>
    {
        var slots = source.SlotsOf(vertex);
        var own = weight.Of(vertex);
        var left = slots.HasChildIn(BinaryChildSlot.Left) ? Anywhere<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Left)!, weight) : new(TSemiring.Zero, TSemiring.Zero);
        var right = slots.HasChildIn(BinaryChildSlot.Right) ? Anywhere<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn(BinaryChildSlot.Right)!, weight) : new(TSemiring.Zero, TSemiring.Zero);
        var shared1 = TSemiring.Add(TSemiring.One, left.Downward);

        return new(TSemiring.Multiply(own, TSemiring.Add(shared1, right.Downward)), TSemiring.Add(TSemiring.Multiply(own, TSemiring.Add(shared1, TSemiring.Multiply(shared1, right.Downward))), TSemiring.Add(left.Anywhere, right.Anywhere)));
    }
}

using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// Two weighted relations one after the other. The weight from u to w is the sum, over every v between them, of the first
// relation's weight from u to v times the second's from v to w. Over numbers that is the product of two matrices, over
// counts the number of walks made of an edge of each, and over min-plus the length of the shortest of those walks.
//
// The answer for one source is one weighted step (WeightedStep.Spread): it starts from the source's own edges in the
// first relation, where WeightedStep starts from a vector. So neither relation has to be a table. Each is asked only for
// the edges that leave a vertex, and the work is one operation for every edge of the first followed by an edge of the
// second. Two full tables of n by n are the case where that is n³.
//
// An edge that carries Zero is not followed. Zero annihilates, exactly even where the other laws only hold up to
// rounding (IRoundedSemiring), so what would come of it adds nothing. This is what the step asks a semiring for, and
// why a table that is mostly Zero costs little more than a list of its edges.
//
// Skipping has one effect to know about: a NaN or an infinity in the second relation is not seen through an edge of
// weight 0, where 0 times NaN would have been NaN. Neither is a number the laws speak of.
//
// Composition may be regrouped as far as the semiring's laws hold, so a relation composed with itself n times can be
// found by doubling (RepeatedCombination over MatrixRing).
/// <summary>Two weighted relations taken one after the other, in any semiring.</summary>
public static class WeightedComposition
{
    /// <summary>Finds what one source reaches by an edge of the first relation and then one of the second.</summary>
    /// <typeparam name="TSemiring">Adds the ways and multiplies along each.</typeparam>
    /// <typeparam name="TValue">The weights.</typeparam>
    /// <typeparam name="TFirstEdges">The view over one source's edges in the first relation.</typeparam>
    /// <typeparam name="TSecondEdges">The view over one vertex's edges in the second relation.</typeparam>
    /// <typeparam name="TSecond">The second relation.</typeparam>
    /// <param name="leaving">The source's edges in the first relation.</param>
    /// <param name="second">The second relation, whose sources are the first one's targets.</param>
    /// <param name="gathered">
    /// Receives the weight to each target of the second relation. It must be no part of what the two relations read.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void From<TSemiring, TValue, TFirstEdges, TSecondEdges, TSecond>(
        TFirstEdges leaving, TSecond second, Span<TValue> gathered)
        where TSemiring : struct, IRoundedSemiring<TValue>
        where TFirstEdges : struct, IEdges<int, TValue>
        where TSecondEdges : struct, IEdges<int, TValue>
        where TSecond : struct, IWeightedSuccessors<int, TSecondEdges, TValue>
    {
        gathered.Fill(TSemiring.Zero);
        AddFrom<TSemiring, TValue, TFirstEdges, TSecondEdges, TSecond>(leaving, second, gathered);
    }

    /// <summary>Finds what one source reaches by two edges and adds it to what each target holds.</summary>
    /// <typeparam name="TSemiring">Adds the ways and multiplies along each.</typeparam>
    /// <typeparam name="TValue">The weights.</typeparam>
    /// <typeparam name="TFirstEdges">The view over one source's edges in the first relation.</typeparam>
    /// <typeparam name="TSecondEdges">The view over one vertex's edges in the second relation.</typeparam>
    /// <typeparam name="TSecond">The second relation.</typeparam>
    /// <param name="leaving">The source's edges in the first relation.</param>
    /// <param name="second">The second relation, whose sources are the first one's targets.</param>
    /// <param name="gathered">
    /// Holds what each target has so far. It must be no part of what the two relations read.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void AddFrom<TSemiring, TValue, TFirstEdges, TSecondEdges, TSecond>(
        TFirstEdges leaving, TSecond second, Span<TValue> gathered)
        where TSemiring : struct, IRoundedSemiring<TValue>
        where TFirstEdges : struct, IEdges<int, TValue>
        where TSecondEdges : struct, IEdges<int, TValue>
        where TSecond : struct, IWeightedSuccessors<int, TSecondEdges, TValue>
    {
        var count = leaving.Count;

        for (var index = 0; index < count; index++)
        {
            var (weight, middle) = leaving.Get(index);

            if (!EqualityComparer<TValue>.Default.Equals(weight, TSemiring.Zero))
            {
                WeightedStep.Spread<TSemiring, TValue, TSecondEdges>(weight, second.Successors(middle), gathered);
            }
        }
    }

    // Two edges that end at one target are two ways to it and are given apart, as the edges of a relation may be. A caller
    // that keeps only the targets it reaches adds them up itself, and pays for the ways there are and not for the targets
    // there could be.
    /// <summary>Lists the ways from one source by an edge of the first relation and then one of the second.</summary>
    /// <typeparam name="TSemiring">Multiplies along a way.</typeparam>
    /// <typeparam name="TValue">The weights.</typeparam>
    /// <typeparam name="TFirstEdges">The view over one source's edges in the first relation.</typeparam>
    /// <typeparam name="TSecondEdges">The view over one vertex's edges in the second relation.</typeparam>
    /// <typeparam name="TSecond">The second relation.</typeparam>
    /// <param name="leaving">The source's edges in the first relation.</param>
    /// <param name="second">The second relation, whose sources are the first one's targets.</param>
    /// <returns>The weight and the target of every way, in the order of the first relation's edges.</returns>
    public static IEnumerable<(TValue Weight, int Target)> Ways<TSemiring, TValue, TFirstEdges, TSecondEdges, TSecond>(
        TFirstEdges leaving, TSecond second)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TFirstEdges : struct, IEdges<int, TValue>
        where TSecondEdges : struct, IEdges<int, TValue>
        where TSecond : struct, IWeightedSuccessors<int, TSecondEdges, TValue>
    {
        for (var index = 0; index < leaving.Count; index++)
        {
            var (weight, middle) = leaving.Get(index);
            var further = second.Successors(middle);

            for (var step = 0; step < further.Count; step++)
            {
                var (next, target) = further.Get(step);

                yield return (TSemiring.Multiply(weight, next), target);
            }
        }
    }
}

using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// A matrix times a column vector: the edge's weight is extended by the target's value, in that order. What a source
// gathers is added in the order it lists its edges, and the sum begins at what the answer holds for it, so a second
// relation added into one answer continues the first one's sum and associates as one loop over both would.
/// <summary>Asks each source what the targets its edges reach are worth.</summary>
public readonly struct AgainstEdges : IStepDirection
{
    /// <inheritdoc/>
    public static int ReadCount(int sources, int targets) => targets;

    /// <inheritdoc/>
    public static int GatheredCount(int sources, int targets) => sources;

    /// <inheritdoc/>
    public static void Gather<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        for (var from = 0; from < gathered.Length; from++)
        {
            var leaving = edges.Successors(from);
            var total = gathered[from];
            var count = leaving.Count;

            for (var index = 0; index < count; index++)
            {
                var (weight, to) = leaving.Get(index);

                if ((uint)to >= (uint)vector.Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(edges), to, "An edge leads past the last target.");
                }

                total = TSemiring.Add(total, TSemiring.Multiply(weight, vector[to]));
            }

            gathered[from] = total;
        }
    }
}

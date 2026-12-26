using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// A row vector times a matrix: the source's value is extended by the edge's weight, in that order, which matters
// wherever Multiply does not commute. What arrives at a target is added source by source.
/// <summary>Sends each source's value along its edges and gathers what arrives at each target.</summary>
public readonly struct AlongEdges : IStepDirection
{
    /// <inheritdoc/>
    public static int ReadCount(int sources, int targets) => sources;

    /// <inheritdoc/>
    public static int GatheredCount(int sources, int targets) => targets;

    /// <inheritdoc/>
    public static void Gather<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        for (var from = 0; from < vector.Length; from++)
        {
            Spread<TSemiring, TValue, TEdges>(vector[from], edges.Successors(from), gathered);
        }
    }

    // What one source contributes. WeightedComposition is made of the same loop: its sources are the edges of another
    // relation where this step's are the entries of a vector.
    internal static void Spread<TSemiring, TValue, TEdges>(TValue value, TEdges leaving, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
    {
        var count = leaving.Count;

        for (var index = 0; index < count; index++)
        {
            var (weight, to) = leaving.Get(index);

            if ((uint)to >= (uint)gathered.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(leaving), to, "An edge leads past the last target.");
            }

            gathered[to] = TSemiring.Add(gathered[to], TSemiring.Multiply(value, weight));
        }
    }
}

using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// Which end of an edge a weighted step reads its value at, and so at which end it gathers. The edges themselves are
// read forwards either way, every source's own edges once, because that is the one question a graph answers.
/// <summary>Which way a weighted step goes along the edges of a relation.</summary>
public interface IStepDirection
{
    /// <summary>Counts the entries of the vector that the step reads.</summary>
    /// <param name="sources">How many sources the relation has.</param>
    /// <param name="targets">How many targets it has.</param>
    /// <returns>One of the two.</returns>
    static abstract int ReadCount(int sources, int targets);

    /// <summary>Counts the entries of the vector that the step answers with.</summary>
    /// <param name="sources">How many sources the relation has.</param>
    /// <param name="targets">How many targets it has.</param>
    /// <returns>The other one of the two.</returns>
    static abstract int GatheredCount(int sources, int targets);

    /// <summary>Takes the step, and adds what it gathers to what the answer already holds.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation.</param>
    /// <param name="vector">The value at each vertex that the step reads from.</param>
    /// <param name="gathered">Holds what each vertex has gathered so far. It does not overlap the vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    static abstract void Gather<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>;
}

using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// One step of a weighted relation over a vector. It is the computation a Markov chain takes a step with, a weighted
// automaton reads a symbol with, a linear map is applied with and a count of words grows by (Program Y, proof B).
//
// The step is made from two choices. The direction says at which end of an edge a value is read and at which it is
// gathered: AlongEdges or AgainstEdges. The relation says which edges leave a source: a list of them, or a table with a
// weight for every pair, which the forms for every pair read as one more relation. What is left for this class is what
// both choices share: the answer is cleared first or added to, and it does not overlap what is read.
//
// A relation runs from a set of sources to a set of targets, which need not be the same set, so the vector the step
// reads and the vector it writes are counted apart. Where Multiply commutes, a step against the edges is a step along
// the edges of the relation read backwards, up to the order the terms arrive in. A caller with the reversed edges to
// hand may use either where Add is exact. Where Add rounds the two agree up to rounding, and digit for digit only when
// the edges are listed in the order of their ends.
//
// Two parallel edges both count, since the edges are read as a sequence and not as a table: this is the one thing a
// matrix cannot say, and the reason the sparse reading is not merely the dense one with its zeroes left out.
//
// Into and AddInto write into the caller's own span, as SemiringRelaxation does, so that a caller stepping many times
// over one relation - a Krylov method, a chain iterated to its limit - allocates nothing per step; Of gives a fresh
// answer. The two spans must not overlap, which is checked rather than only asked for: a step reads every value after
// the first answer is written, so an answer written over the input would be read as input.
//
// Adding into what the answer already holds is the step, and Into is that step begun from Zero. A value gathered over
// several relations in turn - a state advanced by its own matrix and then by its input's, which is two relations into
// one answer - is therefore one answer summed in one order, with no second vector to add afterwards and no joined
// relation to build.
//
// The step takes the semiring's operations and nothing else, not even its laws: it adds in one order and never groups the
// terms another way. No row of the relation has to add up to anything, no weight has to be a probability, and no vertex
// has to be reachable. A caller that needs such a rule states it itself, as MarkovChains does, and a caller that regroups
// steps asks for the laws, exact or rounded.
/// <summary>One step of a weighted relation applied to a vector, in any semiring.</summary>
/// <typeparam name="TDirection">Whether values are sent along the edges or asked for against them.</typeparam>
public static class WeightedStep<TDirection>
    where TDirection : struct, IStepDirection
{
    /// <summary>Takes the step into the caller's own span.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation.</param>
    /// <param name="vector">The value at each vertex that the step reads from.</param>
    /// <param name="gathered">Receives what each vertex at the other end gathers.</param>
    /// <exception cref="ArgumentException">The answer overlaps the vector.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void Into<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        RequireApart(vector, gathered);
        gathered.Fill(TSemiring.Zero);
        TDirection.Gather<TSemiring, TValue, TEdges, TWeighted>(edges, vector, gathered);
    }

    /// <summary>Takes the step and adds what it gathers to what the caller's span already holds.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation.</param>
    /// <param name="vector">The value at each vertex that the step reads from.</param>
    /// <param name="gathered">Holds what each vertex has gathered so far, and receives this step added to it.</param>
    /// <exception cref="ArgumentException">The answer overlaps the vector.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void AddInto<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        RequireApart(vector, gathered);
        TDirection.Gather<TSemiring, TValue, TEdges, TWeighted>(edges, vector, gathered);
    }

    /// <summary>Takes the step into a fresh vector.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation.</param>
    /// <param name="vector">The value at each vertex that the step reads from.</param>
    /// <param name="gatheredCount">How many vertices the relation has at the other end, and so how long the answer is.</param>
    /// <returns>A new vector holding what each vertex at the other end gathers.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static TValue[] Of<TSemiring, TValue, TEdges, TWeighted>(TWeighted edges, TValue[] vector, int gatheredCount)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        ArgumentNullException.ThrowIfNull(vector);
        ArgumentOutOfRangeException.ThrowIfNegative(gatheredCount);
        var gathered = new TValue[gatheredCount];
        Into<TSemiring, TValue, TEdges, TWeighted>(edges, vector, gathered);

        return gathered;
    }

    /// <summary>Takes the step through a table of every pair, into the caller's own span.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each vertex that the step reads from, one entry for each.</param>
    /// <param name="gathered">Receives what each vertex at the other end gathers, one entry for each.</param>
    /// <exception cref="ArgumentException">Either span is of the wrong length, or the two overlap.</exception>
    public static void IntoEveryPair<TSemiring, TValue, TMatrix>(
        TMatrix matrix, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        RequireShape(matrix, vector, gathered);
        Into<TSemiring, TValue, MatrixRow<TMatrix, TValue>, DenseWeights<TMatrix, TValue>>(new(matrix), vector, gathered);
    }

    /// <summary>Takes the step through a table of every pair, and adds to what the caller's span already holds.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each vertex that the step reads from, one entry for each.</param>
    /// <param name="gathered">Holds what each vertex has gathered so far, and receives this table added to it.</param>
    /// <exception cref="ArgumentException">Either span is of the wrong length, or the two overlap.</exception>
    public static void AddIntoEveryPair<TSemiring, TValue, TMatrix>(
        TMatrix matrix, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        RequireShape(matrix, vector, gathered);
        AddInto<TSemiring, TValue, MatrixRow<TMatrix, TValue>, DenseWeights<TMatrix, TValue>>(new(matrix), vector, gathered);
    }

    /// <summary>Takes the step through a table of every pair, into a fresh vector.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each vertex that the step reads from, one entry for each.</param>
    /// <returns>A new vector holding what each vertex at the other end gathers.</returns>
    /// <exception cref="ArgumentException">The vector has another number of entries.</exception>
    public static TValue[] OfEveryPair<TSemiring, TValue, TMatrix>(TMatrix matrix, TValue[] vector)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        ArgumentNullException.ThrowIfNull(vector);
        var gathered = new TValue[TDirection.GatheredCount(matrix.SourceCount, matrix.TargetCount)];
        IntoEveryPair<TSemiring, TValue, TMatrix>(matrix, vector, gathered);

        return gathered;
    }

    private static void RequireApart<TValue>(ReadOnlySpan<TValue> vector, Span<TValue> gathered)
    {
        if (vector.Overlaps(gathered))
        {
            throw new ArgumentException("The answer must not overlap the vector it is computed from.", nameof(gathered));
        }
    }

    // A table says both its counts, so a span of any other length is the caller's mistake rather than a part of the table
    // to be read or left: a step that answered about as many sources as it was given would answer a different question in
    // silence, as a linear map would (MapShape).
    private static void RequireShape<TValue, TMatrix>(TMatrix matrix, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        if (vector.Length != TDirection.ReadCount(matrix.SourceCount, matrix.TargetCount))
        {
            throw new ArgumentException("The vector has one entry for each vertex that the step reads from.", nameof(vector));
        }

        if (gathered.Length != TDirection.GatheredCount(matrix.SourceCount, matrix.TargetCount))
        {
            throw new ArgumentException("The answer has one entry for each vertex that the step gathers at.", nameof(gathered));
        }
    }
}

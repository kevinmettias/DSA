using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// One step of a weighted relation over a vector, in either direction: Over sends each source's value
// along its edges and gathers what arrives at each target, and Back asks each source what the targets its
// edges reach are worth. It is the computation a Markov chain takes a step with, a weighted automaton
// reads a symbol with, a linear map is applied with and a count of words grows by (Program Y, proof B).
// Each of those used to carry its own copy of these two loops.
//
// A relation runs from a set of sources to a set of targets, which need not be the same set, so the
// vector the step reads and the vector it writes are counted apart. The edges are always read forwards -
// every source's own edges once - because that is the one question a graph answers; the direction of the
// step is which end of an edge the value is read from and which end it is gathered at. Over therefore
// extends the source's value by the edge's weight, and Back the edge's weight by the target's value: in
// that order, which matters wherever Multiply does not commute. Where it does commute, Back is Over over
// the relation read backwards, up to the order the terms arrive in: Over adds them source by source, and Back in the
// order each source lists its edges. A caller with the reversed edges to hand may use either where Add is exact. Where
// Add rounds the two agree up to rounding, and digit for digit only when the edges are listed in the order of their ends.
//
// Two parallel edges both count, since the edges are read as a sequence and not as a table: this is the
// one thing a matrix cannot say, and the reason the sparse reading is not merely the dense one with its
// zeroes left out.
//
// Each direction has a workspace form writing into the caller's own span, as SemiringRelaxation has, so
// that a caller stepping many times over one relation - a Krylov method, a chain iterated to its limit -
// allocates nothing per step; the array-returning forms are those with a fresh answer. The two spans
// must not overlap, which is checked rather than only asked for: a step reads every source's value after
// the first answer is written, so an answer written over the input would be read as input.
//
// Adding into what the answer already holds is the step; Over and Back are that step begun from Zero,
// and clear the answer first for exactly that reason. AddOver and AddBack begin from what is there, so a
// value gathered over several relations in turn - a state advanced by its own matrix and then by its
// input's, which is two relations into one answer - is one answer summed in one order, with no second
// vector to add afterwards and no joined relation to build. Each source's total is accumulated in the
// answer's own entry, so a sum of two relations associates exactly as one loop over both would.
//
// The step takes the semiring's operations and nothing else, not even its laws: it adds in the one order just named and
// never groups the terms another way. No row of the relation has to add up to anything, no weight has to be a
// probability, and no vertex has to be reachable. A caller that needs such a rule states it itself, as MarkovChains
// does, and a caller that regroups steps asks for the laws, exact or rounded.
/// <summary>One step of a weighted relation applied to a vector, in any semiring, either way round.</summary>
public static class WeightedStep
{
    private const string OverlapMessage = "The answer must not overlap the vector it is computed from.";

    /// <summary>Sends each source's value along its edges and gathers what arrives at each target.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation, whose sources are the positions of <paramref name="vector"/>.</param>
    /// <param name="vector">The value at each source before the step.</param>
    /// <param name="gathered">Receives the value gathered at each target; one entry per target.</param>
    /// <exception cref="ArgumentException">The answer overlaps the vector.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void Over<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        if (vector.Overlaps(gathered))
        {
            throw new ArgumentException(OverlapMessage, nameof(gathered));
        }

        gathered.Fill(TSemiring.Zero);
        GatherOver<TSemiring, TValue, TEdges, TWeighted>(edges, vector, gathered);
    }

    /// <summary>Sends each source's value along its edges and adds what arrives to what each target holds.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation, whose sources are the positions of <paramref name="vector"/>.</param>
    /// <param name="vector">The value at each source before the step.</param>
    /// <param name="gathered">Holds what each target has gathered so far, and receives this step added to it.</param>
    /// <exception cref="ArgumentException">The answer overlaps the vector.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void AddOver<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> gathered)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        if (vector.Overlaps(gathered))
        {
            throw new ArgumentException(OverlapMessage, nameof(gathered));
        }

        GatherOver<TSemiring, TValue, TEdges, TWeighted>(edges, vector, gathered);
    }

    /// <summary>Asks each source what the targets its edges reach are worth.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation, whose targets are the positions of <paramref name="vector"/>.</param>
    /// <param name="vector">The value at each target before the step.</param>
    /// <param name="reached">Receives each source's edges extended by what they reach; one entry per source.</param>
    /// <exception cref="ArgumentException">The answer overlaps the vector.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void Back<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> reached)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        if (vector.Overlaps(reached))
        {
            throw new ArgumentException(OverlapMessage, nameof(reached));
        }

        reached.Fill(TSemiring.Zero);
        GatherBack<TSemiring, TValue, TEdges, TWeighted>(edges, vector, reached);
    }

    /// <summary>Asks each source what its edges reach, and adds that to what the source already holds.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation, whose targets are the positions of <paramref name="vector"/>.</param>
    /// <param name="vector">The value at each target before the step.</param>
    /// <param name="reached">Holds what each source has gathered so far, and receives this step added to it.</param>
    /// <exception cref="ArgumentException">The answer overlaps the vector.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static void AddBack<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> reached)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        if (vector.Overlaps(reached))
        {
            throw new ArgumentException(OverlapMessage, nameof(reached));
        }

        GatherBack<TSemiring, TValue, TEdges, TWeighted>(edges, vector, reached);
    }

    /// <summary>Sends each source's value along its edges into a fresh vector of its targets.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation, whose sources are the positions of <paramref name="vector"/>.</param>
    /// <param name="vector">The value at each source before the step.</param>
    /// <param name="targetCount">How many targets the relation has, and so how long the answer is.</param>
    /// <returns>A new vector holding the value gathered at each target.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static TValue[] Over<TSemiring, TValue, TEdges, TWeighted>(TWeighted edges, TValue[] vector, int targetCount)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        ArgumentNullException.ThrowIfNull(vector);
        ArgumentOutOfRangeException.ThrowIfNegative(targetCount);
        var gathered = new TValue[targetCount];
        Over<TSemiring, TValue, TEdges, TWeighted>(edges, vector, gathered);

        return gathered;
    }

    /// <summary>Asks each source what the targets its edges reach are worth, into a fresh vector.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each edge.</typeparam>
    /// <typeparam name="TEdges">The view over one source's edges.</typeparam>
    /// <typeparam name="TWeighted">The relation asked which edges leave a source.</typeparam>
    /// <param name="edges">The relation, whose targets are the positions of <paramref name="vector"/>.</param>
    /// <param name="vector">The value at each target before the step.</param>
    /// <param name="sourceCount">How many sources the relation has, and so how long the answer is.</param>
    /// <returns>A new vector holding, at each source, its edges' weights extended by what they reach.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An edge leads past the last target.</exception>
    public static TValue[] Back<TSemiring, TValue, TEdges, TWeighted>(TWeighted edges, TValue[] vector, int sourceCount)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        ArgumentNullException.ThrowIfNull(vector);
        ArgumentOutOfRangeException.ThrowIfNegative(sourceCount);
        var reached = new TValue[sourceCount];
        Back<TSemiring, TValue, TEdges, TWeighted>(edges, vector, reached);

        return reached;
    }

    /// <summary>Sends a vector of sources through a table of every pair, as a row vector times a matrix.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each source, one entry per source of the table.</param>
    /// <returns>A new vector holding the value gathered at each target.</returns>
    /// <exception cref="ArgumentException">The vector has an entry for a different number of sources.</exception>
    public static TValue[] OverEveryPair<TSemiring, TValue, TMatrix>(TMatrix matrix, TValue[] vector)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        ArgumentNullException.ThrowIfNull(vector);

        if (vector.Length != matrix.SourceCount)
        {
            throw new ArgumentException("The vector has one entry per source of the table.", nameof(vector));
        }

        return Over<TSemiring, TValue, MatrixRow<TMatrix, TValue>, DenseWeights<TMatrix, TValue>>(
            new(matrix), vector, matrix.TargetCount);
    }

    /// <summary>Reads a vector of targets back through a table of every pair, as a matrix times a column vector.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each target, one entry per target of the table.</param>
    /// <returns>A new vector holding, at each source, its row extended by what the targets are worth.</returns>
    /// <exception cref="ArgumentException">The vector has an entry for a different number of targets.</exception>
    public static TValue[] BackOverEveryPair<TSemiring, TValue, TMatrix>(TMatrix matrix, TValue[] vector)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        ArgumentNullException.ThrowIfNull(vector);

        if (vector.Length != matrix.TargetCount)
        {
            throw new ArgumentException("The vector has one entry per target of the table.", nameof(vector));
        }

        return Back<TSemiring, TValue, MatrixRow<TMatrix, TValue>, DenseWeights<TMatrix, TValue>>(
            new(matrix), vector, matrix.SourceCount);
    }

    /// <summary>Reads a vector of targets back through a table of every pair, into the caller's own span.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each target, one entry per target of the table.</param>
    /// <param name="reached">Receives each source's row extended by what the targets are worth.</param>
    /// <exception cref="ArgumentException">Either span is of the wrong length, or the two overlap.</exception>
    public static void BackOverEveryPair<TSemiring, TValue, TMatrix>(
        TMatrix matrix, ReadOnlySpan<TValue> vector, Span<TValue> reached)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        RequireShape(matrix, vector, reached);
        Back<TSemiring, TValue, MatrixRow<TMatrix, TValue>, DenseWeights<TMatrix, TValue>>(new(matrix), vector, reached);
    }

    /// <summary>Reads a vector of targets back through a table of every pair, adding to what the sources hold.</summary>
    /// <typeparam name="TSemiring">The algebra that chooses between ways and extends a way by a step.</typeparam>
    /// <typeparam name="TValue">The value held at each vertex and carried by each pair.</typeparam>
    /// <typeparam name="TMatrix">The table of weights, a struct so that reading it costs no call.</typeparam>
    /// <param name="matrix">The weight of every pair of a source and a target.</param>
    /// <param name="vector">The value at each target, one entry per target of the table.</param>
    /// <param name="reached">Holds what each source has gathered so far, and receives this table added to it.</param>
    /// <exception cref="ArgumentException">Either span is of the wrong length, or the two overlap.</exception>
    public static void AddBackOverEveryPair<TSemiring, TValue, TMatrix>(
        TMatrix matrix, ReadOnlySpan<TValue> vector, Span<TValue> reached)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        RequireShape(matrix, vector, reached);
        AddBack<TSemiring, TValue, MatrixRow<TMatrix, TValue>, DenseWeights<TMatrix, TValue>>(new(matrix), vector, reached);
    }

    // A table says both its counts, so a span of any other length is the caller's mistake rather than a
    // part of the table to be read or left: a step that answered about as many sources as it was given
    // would answer a different question in silence, as a linear map would (MapShape).
    private static void RequireShape<TValue, TMatrix>(TMatrix matrix, ReadOnlySpan<TValue> vector, Span<TValue> reached)
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        if (vector.Length != matrix.TargetCount)
        {
            throw new ArgumentException("The vector has one entry per target of the table.", nameof(vector));
        }

        if (reached.Length != matrix.SourceCount)
        {
            throw new ArgumentException("The answer has one entry per source of the table.", nameof(reached));
        }
    }

    // The forward direction, which adds what arrives to what each target holds. Over
    // clears the answer first, so starting from Zero is the same computation with nothing yet gathered.
    private static void GatherOver<TSemiring, TValue, TEdges, TWeighted>(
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

    // The one loop of the backward direction. Each source's total begins at what the answer holds for it,
    // so a second relation added into the same answer continues the first one's sum in the same order
    // rather than being added to it afterwards, and the two associate as one loop over both edges would.
    private static void GatherBack<TSemiring, TValue, TEdges, TWeighted>(
        TWeighted edges, ReadOnlySpan<TValue> vector, Span<TValue> reached)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TEdges : struct, IEdges<int, TValue>
        where TWeighted : struct, IWeightedSuccessors<int, TEdges, TValue>
    {
        for (var from = 0; from < reached.Length; from++)
        {
            var leaving = edges.Successors(from);
            var total = reached[from];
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

            reached[from] = total;
        }
    }
}

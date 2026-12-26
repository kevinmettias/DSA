using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Groups;

namespace DSAExperimentation.Transitions.LinearSystems;

/// <summary>A discrete-time linear state-space model.</summary>
public sealed class StateSpaceModel
{
    private readonly double[][] _a;
    private readonly double[][] _b;
    private readonly double[][] _c;
    private readonly double[][] _d;

    /// <summary>Creates a state-space model from its A, B, C and D matrices.</summary>
    /// <param name="a">The state transition matrix.</param>
    /// <param name="b">The input matrix.</param>
    /// <param name="c">The output matrix.</param>
    /// <param name="d">The feedthrough matrix.</param>
    public StateSpaceModel(
        IReadOnlyList<double[]> a,
        IReadOnlyList<double[]> b,
        IReadOnlyList<double[]> c,
        IReadOnlyList<double[]> d)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        ArgumentNullException.ThrowIfNull(c);
        ArgumentNullException.ThrowIfNull(d);
        var n = a.Count;
        if (n == 0 || a.Any(row => row.Length != n))
        {
            throw new ArgumentException("A must be a nonempty square matrix.", nameof(a));
        }

        var m = b[0].Length;
        var p = c.Count;
        if (b.Count != n || b.Any(row => row.Length != m) || m == 0
            || c.Any(row => row.Length != n) || p == 0
            || d.Count != p || d.Any(row => row.Length != m))
        {
            throw new ArgumentException("B, C and D must be dimensionally compatible with A.");
        }

        _a = a.Select(row => row.ToArray()).ToArray();
        _b = b.Select(row => row.ToArray()).ToArray();
        _c = c.Select(row => row.ToArray()).ToArray();
        _d = d.Select(row => row.ToArray()).ToArray();
    }

    // While the input u stays the same, the pair (x, u) follows the linear equation (x, u)' = (Ax + Bu, 0), whose flow is the
    // exponential of one matrix. Its upper rows are the two matrices wanted, so no inverse of A is needed.
    /// <summary>Samples the model x' = Ax + Bu of continuous time at regular moments, the input being held in between.</summary>
    /// <param name="a">The matrix A of the state's own change.</param>
    /// <param name="b">The input matrix.</param>
    /// <param name="c">The output matrix.</param>
    /// <param name="d">The feedthrough matrix.</param>
    /// <param name="interval">The time from one sample to the next, positive.</param>
    /// <returns>The model in discrete time that agrees with it at every sample, but for rounding.</returns>
    public static StateSpaceModel Sampled(
        IReadOnlyList<double[]> a,
        IReadOnlyList<double[]> b,
        IReadOnlyList<double[]> c,
        IReadOnlyList<double[]> d,
        double interval)
    {
        if (!(interval > 0) || !double.IsFinite(interval))
        {
            throw new ArgumentOutOfRangeException(nameof(interval));
        }

        var model = new StateSpaceModel(a, b, c, d);
        var (states, size) = (model.StateCount, model.StateCount + model.InputCount);
        var flow = MatrixExponential.Of(
            RealMatrix.Tabulate(size, size, (row, column) => row >= states ? 0 : column < states ? a[row][column] : b[row][column - states]),
            interval);

        return new(Part(0, states), Part(states, model.InputCount), c, d);

        double[][] Part(int first, int count) =>
            [.. Enumerable.Range(0, states).Select(row => Enumerable.Range(first, count).Select(column => flow[row, column]).ToArray())];
    }

    /// <summary>The number of states.</summary>
    public int StateCount => _a.Length;

    /// <summary>The number of inputs.</summary>
    public int InputCount => _b[0].Length;

    /// <summary>The number of outputs.</summary>
    public int OutputCount => _c.Length;

    /// <summary>Advances one discrete step, returning the next state and the current output.</summary>
    /// <param name="state">The current state vector.</param>
    /// <param name="input">The current input vector.</param>
    /// <returns>The next state and current output.</returns>
    public (double[] NextState, double[] Output) Step(IReadOnlyList<double> state, IReadOnlyList<double> input)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(input);
        if (state.Count != StateCount || input.Count != InputCount)
        {
            throw new ArgumentException("State or input vector has the wrong length.");
        }

        // A·state + B·input and C·state + D·input are each two weighted steps read backwards into one
        // answer, which is what adding into what is there is for: the second matrix continues the first
        // one's sum in the same order rather than being added to it afterwards, so each entry is summed
        // exactly as one loop over both matrices was (WeightedStep, Program Y proof B). The vectors are
        // copied into spans because the step reads a span and a caller may hand over any list.
        double[] states = [.. state];
        double[] inputs = [.. input];
        var nextState = new double[StateCount];
        var output = new double[OutputCount];
        Add(_a, states, nextState);
        Add(_b, inputs, nextState);
        Add(_c, states, output);
        Add(_d, inputs, output);

        return (nextState, output);

        static void Add(double[][] matrix, ReadOnlySpan<double> vector, Span<double> into) =>
            WeightedStep<AgainstEdges>.AddIntoEveryPair<FloatingPlusTimes<double>, double, JaggedWeights<double>>(
                new(matrix, vector.Length), vector, into);
    }

    /// <summary>
    /// Tests whether some input sequence drives the model from any state to any other. The answer is exact for the
    /// entries as they are stored, and as stored 0.1 + 0.2 is not 0.3. A system that is uncontrollable on paper is
    /// therefore usually reported as controllable when its entries were rounded; scale such a system to integers first.
    /// </summary>
    /// <returns>True when the columns of B, AB, ..., A^(n-1)B span the state space.</returns>
    public bool IsControllable() => ReachableDimension(_a, _b) == StateCount;

    /// <summary>
    /// Tests whether the outputs of finitely many steps determine the initial state. The answer is exact for the entries
    /// as they are stored, so <see cref="IsControllable"/>'s warning about rounded entries applies here too.
    /// </summary>
    /// <returns>True when the rows of C, CA, ..., CA^(n-1) span the state space: the dual of controllability.</returns>
    public bool IsObservable() => ReachableDimension(Transpose(_a), Transpose(_c)) == StateCount;

    // Whether a direction is new depends on whether what is left of it is zero, and rounding cannot tell that from a small
    // remainder in every system. So the space is spanned in integers: scaling A as a whole, or an input by itself, does
    // not change it. Each new vector is multiplied by A once, and only its part outside the span so far is kept.
    private static int ReachableDimension(double[][] a, double[][] b)
    {
        var size = a.Length;
        var matrix = CommonIntegerMultiple.Of([.. a.SelectMany(row => row)]).Chunk(size).ToArray();
        var basis = new List<(int Pivot, BigInteger[] Vector)>();

        foreach (var column in Transpose(b))
        {
            Extend(basis, CommonIntegerMultiple.Of(column));
        }

        for (var index = 0; index < basis.Count && basis.Count < size; index++)
        {
            var vector = basis[index].Vector;
            Extend(basis, [.. matrix.Select(row =>
                row.Zip(vector, (entry, part) => entry * part).Aggregate(BigInteger.Zero, BigInteger.Add))]);
        }

        return basis.Count;
    }

    // Each vector is zero at the pivots of the ones before it, so clearing the pivots in order clears them all.
    private static void Extend(List<(int Pivot, BigInteger[] Vector)> basis, BigInteger[] vector)
    {
        foreach (var (pivot, other) in basis)
        {
            var factor = vector[pivot];

            if (!factor.IsZero)
            {
                vector = WithoutCommonFactor(
                    [.. vector.Zip(other, (entry, part) => (entry * other[pivot]) - (part * factor))]);
            }
        }

        var first = Array.FindIndex(vector, entry => !entry.IsZero);

        if (first >= 0)
        {
            basis.Add((first, WithoutCommonFactor(vector)));
        }
    }

    private static BigInteger[] WithoutCommonFactor(BigInteger[] vector)
    {
        var divisor = vector.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);
        return divisor <= BigInteger.One ? vector : [.. vector.Select(entry => entry / divisor)];
    }

    private static double[][] Transpose(double[][] matrix) =>
        WrittenWeights.AsRows<double, TransposedWeights<double, JaggedWeights<double>>>(new(new(matrix, matrix[0].Length)));
}

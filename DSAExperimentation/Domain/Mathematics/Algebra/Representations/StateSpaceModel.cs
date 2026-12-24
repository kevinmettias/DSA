using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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

        var nextState = new double[StateCount];
        for (var row = 0; row < StateCount; row++)
        {
            var value = 0.0;
            for (var column = 0; column < StateCount; column++)
            {
                value += _a[row][column] * state[column];
            }

            for (var column = 0; column < InputCount; column++)
            {
                value += _b[row][column] * input[column];
            }

            nextState[row] = value;
        }

        var output = new double[OutputCount];
        for (var row = 0; row < OutputCount; row++)
        {
            var value = 0.0;
            for (var column = 0; column < StateCount; column++)
            {
                value += _c[row][column] * state[column];
            }

            for (var column = 0; column < InputCount; column++)
            {
                value += _d[row][column] * input[column];
            }

            output[row] = value;
        }

        return (nextState, output);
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
        [.. matrix[0].Select((_, column) => matrix.Select(row => row[column]).ToArray())];
}

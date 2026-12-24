using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A discrete-time linear state-space model.</summary>
public sealed class StateSpaceModel
{
    private const double RoundingFactor = 8;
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

    /// <summary>Tests whether some input sequence drives the model from any state to any other.</summary>
    /// <returns>True when the columns of B, AB, ..., A^(n-1)B span the state space.</returns>
    public bool IsControllable() => ReachableDimension(_a, _b) == StateCount;

    /// <summary>Tests whether the outputs of finitely many steps determine the initial state.</summary>
    /// <returns>True when the rows of C, CA, ..., CA^(n-1) span the state space: the dual of controllability.</returns>
    public bool IsObservable() => ReachableDimension(Transpose(_a), Transpose(_c)) == StateCount;

    // The powers of A line up with its dominant eigenvector, so the matrix [B, AB, ...] looks rank-deficient
    // long before it is. Its column space is built from an orthonormal basis instead: each new direction is
    // multiplied by A and only the part outside the basis is kept, unless that part is rounding noise.
    private static int ReachableDimension(double[][] a, double[][] b)
    {
        var basis = new List<double[]>();

        foreach (var column in Transpose(b))
        {
            Extend(basis, column, Norm(column));
        }

        for (var index = 0; index < basis.Count; index++)
        {
            var direction = basis[index];
            var image = a.Select(row => row.Zip(direction, (entry, part) => entry * part).Sum()).ToArray();
            var size = a.Select(row => row.Zip(direction, (entry, part) => Math.Abs(entry * part)).Sum()).ToArray();
            Extend(basis, image, Norm(size));
        }

        return basis.Count;
    }

    private static void Extend(List<double[]> basis, double[] vector, double size)
    {
        if (size == 0 || basis.Count == vector.Length)
        {
            return;
        }

        var residue = vector.Select(entry => entry / size).ToArray();

        // The second pass removes what rounding leaves of the first.
        for (var pass = 0; pass < 2; pass++)
        {
            foreach (var direction in basis)
            {
                var projection = residue.Zip(direction, (first, second) => first * second).Sum();
                for (var index = 0; index < residue.Length; index++)
                {
                    residue[index] -= projection * direction[index];
                }
            }
        }

        var remaining = Norm(residue);
        if (remaining > RoundingFactor * vector.Length * Binary64.MachineEpsilon)
        {
            basis.Add([.. residue.Select(entry => entry / remaining)]);
        }
    }

    private static double Norm(double[] vector)
    {
        var largest = vector.Max(Math.Abs);
        return largest == 0 ? 0 : largest * Math.Sqrt(vector.Sum(entry => entry / largest * (entry / largest)));
    }

    private static double[][] Transpose(double[][] matrix) =>
        [.. matrix[0].Select((_, column) => matrix.Select(row => row[column]).ToArray())];
}

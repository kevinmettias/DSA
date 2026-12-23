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

    /// <summary>Tests controllability from the rank of the controllability matrix.</summary>
    /// <returns>True when [B, AB, ..., A^(n-1)B] has full row rank.</returns>
    public bool IsControllable()
    {
        var n = StateCount;
        var m = InputCount;
        var matrix = new double[n][];
        for (var row = 0; row < n; row++)
        {
            matrix[row] = new double[n * m];
        }

        var block = new double[n][];
        for (var row = 0; row < n; row++)
        {
            block[row] = _b[row].ToArray();
            Array.Copy(block[row], 0, matrix[row], 0, m);
        }

        for (var power = 1; power < n; power++)
        {
            var nextBlock = new double[n][];
            for (var row = 0; row < n; row++)
            {
                nextBlock[row] = new double[m];
                for (var sourceRow = 0; sourceRow < n; sourceRow++)
                {
                    for (var column = 0; column < m; column++)
                    {
                        nextBlock[row][column] += _a[row][sourceRow] * block[sourceRow][column];
                    }
                }

                Array.Copy(nextBlock[row], 0, matrix[row], power * m, m);
            }

            block = nextBlock;
        }

        return MatrixRank.Of(matrix) == n;
    }

    /// <summary>Tests observability from the rank of the observability matrix.</summary>
    /// <returns>True when [C; CA; ...; CA^(n-1)] has full column rank.</returns>
    public bool IsObservable()
    {
        var n = StateCount;
        var p = OutputCount;
        var rows = new List<double[]>();
        var block = _c.Select(row => row.ToArray()).ToArray();
        for (var power = 0; power < n; power++)
        {
            rows.AddRange(block.Select(row => row.ToArray()));
            var nextBlock = new double[p][];
            for (var row = 0; row < p; row++)
            {
                nextBlock[row] = new double[n];
                for (var sourceRow = 0; sourceRow < n; sourceRow++)
                {
                    for (var column = 0; column < n; column++)
                    {
                        nextBlock[row][column] += block[row][sourceRow] * _a[sourceRow][column];
                    }
                }
            }

            block = nextBlock;
        }

        return MatrixRank.Of(rows) == n;
    }
}

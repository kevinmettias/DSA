using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Polynomial root finding for the low-degree polynomials used by control witnesses.</summary>
public static class PolynomialRoots
{
    /// <summary>Finds the complex roots of a real polynomial given in ascending coefficient order.</summary>
    /// <param name="coefficients">Coefficients from the constant term upward.</param>
    /// <returns>The roots; empty for a nonzero constant polynomial.</returns>
    public static Complex[] Of(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        var degree = coefficients.Count - 1;
        while (degree > 0 && Math.Abs(coefficients[degree]) < 1e-12)
        {
            degree--;
        }

        if (degree < 0 || (degree == 0 && Math.Abs(coefficients[0]) < 1e-12))
        {
            throw new ArgumentException("A polynomial needs at least one nonzero coefficient.", nameof(coefficients));
        }

        if (degree == 0)
        {
            return [];
        }

        if (degree == 1)
        {
            return [new Complex(-coefficients[0] / coefficients[1], 0)];
        }

        if (degree == 2)
        {
            var a = coefficients[2];
            var b = coefficients[1];
            var c = coefficients[0];
            var discriminant = new Complex((b * b) - (4 * a * c), 0);
            var root = Complex.Sqrt(discriminant);
            return
            [
                (-b + root) / (2 * a),
                (-b - root) / (2 * a),
            ];
        }

        if (degree > 16)
        {
            throw new ArgumentException("Polynomial degree is too large for this witness.", nameof(coefficients));
        }

        var leading = coefficients[degree];
        var radius = 1.0;
        for (var index = 0; index < degree; index++)
        {
            radius = Math.Max(radius, 1.0 + (Math.Abs(coefficients[index] / leading)));
        }

        var roots = new Complex[degree];
        for (var index = 0; index < degree; index++)
        {
            var angle = (2.0 * Math.PI * (index + 0.25)) / degree;
            roots[index] = Complex.FromPolarCoordinates(radius, angle);
        }

        for (var iteration = 0; iteration < 500; iteration++)
        {
            var maximumDelta = 0.0;
            for (var index = 0; index < degree; index++)
            {
                var value = Evaluate(coefficients, degree, roots[index]);
                var denominator = new Complex(leading, 0);
                for (var other = 0; other < degree; other++)
                {
                    if (other != index)
                    {
                        denominator *= roots[index] - roots[other];
                    }
                }

                if (denominator.Magnitude < 1e-18)
                {
                    denominator = new Complex(1e-18, 0);
                }

                var delta = value / denominator;
                roots[index] -= delta;
                maximumDelta = Math.Max(maximumDelta, delta.Magnitude);
            }

            if (maximumDelta < 1e-12)
            {
                break;
            }
        }

        return roots;
    }

    private static Complex Evaluate(IReadOnlyList<double> coefficients, int degree, Complex value)
    {
        var result = new Complex(coefficients[degree], 0);
        for (var index = degree - 1; index >= 0; index--)
        {
            result = (result * value) + coefficients[index];
        }

        return result;
    }
}

/// <summary>A rational transfer function with real numerator and denominator coefficients.</summary>
public sealed class TransferFunction
{
    private readonly double[] _numerator;
    private readonly double[] _denominator;

    private TransferFunction(double[] numerator, double[] denominator)
    {
        _numerator = numerator;
        _denominator = denominator;
    }

    /// <summary>Creates a transfer function from numerator and denominator polynomials.</summary>
    /// <param name="numerator">Numerator coefficients in ascending order.</param>
    /// <param name="denominator">Denominator coefficients in ascending order.</param>
    /// <returns>The transfer function.</returns>
    public static TransferFunction Of(IReadOnlyList<double> numerator, IReadOnlyList<double> denominator)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        if (numerator.Count == 0 || denominator.Count == 0)
        {
            throw new ArgumentException("Numerator and denominator must be nonempty.");
        }

        if (denominator.All(coefficient => Math.Abs(coefficient) < 1e-12))
        {
            throw new ArgumentException("The denominator must not be the zero polynomial.", nameof(denominator));
        }

        return new TransferFunction(numerator.ToArray(), denominator.ToArray());
    }

    /// <summary>The numerator coefficients in ascending order.</summary>
    public IReadOnlyList<double> Numerator => _numerator;

    /// <summary>The denominator coefficients in ascending order.</summary>
    public IReadOnlyList<double> Denominator => _denominator;

    /// <summary>Evaluates the transfer function at a real value.</summary>
    /// <param name="s">The evaluation point.</param>
    /// <returns>The ratio of numerator and denominator.</returns>
    public double Evaluate(double s)
    {
        var denominator = Polynomial(_denominator, s);
        if (Math.Abs(denominator) < 1e-15)
        {
            throw new DivideByZeroException("The transfer function has a pole at this point.");
        }

        return Polynomial(_numerator, s) / denominator;
    }

    /// <summary>Evaluates the transfer function at a complex value.</summary>
    /// <param name="s">The evaluation point.</param>
    /// <returns>The complex ratio.</returns>
    public Complex Evaluate(Complex s)
    {
        var denominator = Polynomial(_denominator, s);
        if (denominator.Magnitude < 1e-15)
        {
            throw new DivideByZeroException("The transfer function has a pole at this point.");
        }

        return Polynomial(_numerator, s) / denominator;
    }

    /// <summary>The steady-state gain at zero frequency.</summary>
    public double DcGain => Evaluate(0.0);

    /// <summary>The poles of the transfer function.</summary>
    public Complex[] Poles => PolynomialRoots.Of(_denominator);

    /// <summary>True when every pole lies strictly in the open left half-plane.</summary>
    public bool IsStable => Poles.All(pole => pole.Real < 0);

    /// <summary>Connects two systems in series.</summary>
    /// <param name="first">The first system.</param>
    /// <param name="second">The second system.</param>
    /// <returns>The series product.</returns>
    public static TransferFunction Series(TransferFunction first, TransferFunction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return new TransferFunction(
            Multiply(first._numerator, second._numerator),
            Multiply(first._denominator, second._denominator));
    }

    /// <summary>Closes a negative-feedback loop around a plant with a feedback transfer function.</summary>
    /// <param name="plant">The forward transfer function.</param>
    /// <param name="feedback">The feedback transfer function.</param>
    /// <returns>The closed-loop transfer function.</returns>
    public static TransferFunction NegativeFeedback(TransferFunction plant, TransferFunction feedback)
    {
        ArgumentNullException.ThrowIfNull(plant);
        ArgumentNullException.ThrowIfNull(feedback);
        var loop = Multiply(plant._numerator, feedback._numerator);
        var denominator = Add(
            Multiply(plant._denominator, feedback._denominator),
            loop);
        return new TransferFunction(
            Multiply(plant._numerator, feedback._denominator),
            denominator);
    }

    private static double Polynomial(double[] coefficients, double value)
    {
        var result = 0.0;
        for (var index = coefficients.Length - 1; index >= 0; index--)
        {
            result = (result * value) + coefficients[index];
        }

        return result;
    }

    private static Complex Polynomial(double[] coefficients, Complex value)
    {
        var result = Complex.Zero;
        for (var index = coefficients.Length - 1; index >= 0; index--)
        {
            result = (result * value) + coefficients[index];
        }

        return result;
    }

    private static double[] Multiply(double[] first, double[] second)
    {
        var result = new double[first.Length + second.Length - 1];
        for (var i = 0; i < first.Length; i++)
        {
            for (var j = 0; j < second.Length; j++)
            {
                result[i + j] += first[i] * second[j];
            }
        }

        return result;
    }

    private static double[] Add(double[] first, double[] second)
    {
        var length = Math.Max(first.Length, second.Length);
        var result = new double[length];
        for (var index = 0; index < first.Length; index++)
        {
            result[index] += first[index];
        }

        for (var index = 0; index < second.Length; index++)
        {
            result[index] += second[index];
        }

        return result;
    }
}

/// <summary>A Bode magnitude/phase sample.</summary>
/// <param name="Magnitude">The linear magnitude.</param>
/// <param name="MagnitudeDb">The magnitude in decibels.</param>
/// <param name="PhaseDegrees">The phase in degrees.</param>
public readonly record struct FrequencyResponse(double Magnitude, double MagnitudeDb, double PhaseDegrees);

/// <summary>Frequency-domain analysis: Bode samples, Nyquist points and root-locus poles.</summary>
public static class ControlAnalysis
{
    /// <summary>Samples the frequency response of a transfer function at a real frequency.</summary>
    /// <param name="function">The transfer function.</param>
    /// <param name="omega">The angular frequency, nonnegative.</param>
    /// <returns>The Bode response.</returns>
    public static FrequencyResponse Bode(TransferFunction function, double omega)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (double.IsNaN(omega) || omega < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(omega));
        }

        var value = function.Evaluate(new Complex(0, omega));
        var magnitude = value.Magnitude;
        return new FrequencyResponse(
            magnitude,
            magnitude > 0 ? 20 * Math.Log10(magnitude) : double.NegativeInfinity,
            value.Phase * 180 / Math.PI);
    }

    /// <summary>Evaluates the open-loop transfer function on the imaginary axis.</summary>
    /// <param name="function">The open-loop transfer function.</param>
    /// <param name="omega">The angular frequency, nonnegative.</param>
    /// <returns>The Nyquist point at that frequency.</returns>
    public static Complex NyquistPoint(TransferFunction function, double omega)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (double.IsNaN(omega) || omega < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(omega));
        }

        return function.Evaluate(new Complex(0, omega));
    }

    /// <summary>Counts Nyquist encirclements of −1 by sampling the open-loop imaginary-axis response.</summary>
    /// <param name="openLoop">The open-loop transfer function.</param>
    /// <param name="maximumOmega">The positive frequency half-range.</param>
    /// <param name="samples">The number of interval samples, at least four.</param>
    /// <returns>The signed winding number of 1 + G(jω) around the origin.</returns>
    public static int NyquistEncirclements(
        TransferFunction openLoop, double maximumOmega = 1000.0, int samples = 20_000)
    {
        ArgumentNullException.ThrowIfNull(openLoop);
        if (maximumOmega <= 0 || samples < 4)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumOmega));
        }

        var totalTurn = 0.0;
        double? previousAngle = null;
        for (var index = 0; index <= samples; index++)
        {
            var omega = -maximumOmega + (2 * maximumOmega * index / samples);
            var value = openLoop.Evaluate(new Complex(0, omega)) + 1;
            if (value.Magnitude < 1e-10)
            {
                continue;
            }

            var angle = Math.Atan2(value.Imaginary, value.Real);
            if (previousAngle.HasValue)
            {
                var delta = angle - previousAngle.Value;
                while (delta > Math.PI)
                {
                    delta -= 2 * Math.PI;
                }

                while (delta < -Math.PI)
                {
                    delta += 2 * Math.PI;
                }

                totalTurn += delta;
            }

            previousAngle = angle;
        }

        return (int)Math.Round(totalTurn / (2 * Math.PI));
    }

    /// <summary>Computes the closed-loop poles for negative feedback with gain K.</summary>
    /// <param name="openLoop">The open-loop transfer function.</param>
    /// <param name="gain">The proportional gain.</param>
    /// <returns>The roots of D(s) + K N(s).</returns>
    public static Complex[] RootLocusPoles(TransferFunction openLoop, double gain)
    {
        ArgumentNullException.ThrowIfNull(openLoop);
        var degree = Math.Max(openLoop.Numerator.Count, openLoop.Denominator.Count) - 1;
        var characteristic = new double[degree + 1];
        for (var index = 0; index < openLoop.Denominator.Count; index++)
        {
            characteristic[index] += openLoop.Denominator[index];
        }

        for (var index = 0; index < openLoop.Numerator.Count; index++)
        {
            characteristic[index] += gain * openLoop.Numerator[index];
        }

        return PolynomialRoots.Of(characteristic);
    }
}

/// <summary>The rank of a real matrix computed by Gaussian elimination.</summary>
public static class MatrixRank
{
    /// <summary>Computes the numeric rank of a rectangular matrix.</summary>
    /// <param name="matrix">The rows of the matrix.</param>
    /// <returns>The number of independent rows.</returns>
    public static int Of(IReadOnlyList<double[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Count == 0)
        {
            return 0;
        }

        var columns = matrix[0].Length;
        if (matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("Matrix rows must have equal length.", nameof(matrix));
        }

        var copy = matrix.Select(row => row.ToArray()).ToArray();
        var rank = 0;
        for (var column = 0; column < columns && rank < copy.Length; column++)
        {
            var pivotRow = rank;
            var pivotMagnitude = Math.Abs(copy[rank][column]);
            for (var row = rank + 1; row < copy.Length; row++)
            {
                var magnitude = Math.Abs(copy[row][column]);
                if (magnitude > pivotMagnitude)
                {
                    pivotMagnitude = magnitude;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-12)
            {
                continue;
            }

            (copy[rank], copy[pivotRow]) = (copy[pivotRow], copy[rank]);
            var pivot = copy[rank][column];
            for (var row = rank + 1; row < copy.Length; row++)
            {
                var factor = copy[row][column] / pivot;
                if (Math.Abs(factor) < 1e-15)
                {
                    continue;
                }

                for (var inner = column; inner < columns; inner++)
                {
                    copy[row][inner] -= factor * copy[rank][inner];
                }
            }

            rank++;
        }

        return rank;
    }
}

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

/// <summary>A scalar Kalman filter with a predict/update cycle.</summary>
public sealed class KalmanFilter1D
{
    /// <summary>Creates a scalar Kalman filter from its initial belief and noise variances.</summary>
    /// <param name="initialEstimate">The initial state estimate.</param>
    /// <param name="initialVariance">The initial estimate variance, positive.</param>
    /// <param name="processNoise">The process-noise variance, nonnegative.</param>
    /// <param name="measurementNoise">The measurement-noise variance, positive.</param>
    public KalmanFilter1D(
        double initialEstimate,
        double initialVariance,
        double processNoise,
        double measurementNoise)
    {
        if (double.IsNaN(initialVariance) || initialVariance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialVariance));
        }

        if (double.IsNaN(processNoise) || processNoise < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(processNoise));
        }

        if (double.IsNaN(measurementNoise) || measurementNoise <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(measurementNoise));
        }

        Estimate = initialEstimate;
        Variance = initialVariance;
        ProcessNoise = processNoise;
        MeasurementNoise = measurementNoise;
    }

    /// <summary>The current state estimate.</summary>
    public double Estimate { get; private set; }

    /// <summary>The current estimate variance.</summary>
    public double Variance { get; private set; }

    /// <summary>The process-noise variance.</summary>
    public double ProcessNoise { get; }

    /// <summary>The measurement-noise variance.</summary>
    public double MeasurementNoise { get; }

    /// <summary>Predicts the next state under a scalar linear transition.</summary>
    /// <param name="transition">The state transition coefficient.</param>
    /// <param name="control">The control input.</param>
    /// <param name="controlGain">The control gain.</param>
    public void Predict(double transition = 1, double control = 0, double controlGain = 0)
    {
        Estimate = (transition * Estimate) + (controlGain * control);
        Variance = (transition * transition * Variance) + ProcessNoise;
    }

    /// <summary>Updates the estimate with a scalar measurement and returns the Kalman gain.</summary>
    /// <param name="measurement">The measured value.</param>
    /// <param name="observation">The observation coefficient.</param>
    /// <returns>The Kalman gain.</returns>
    public double Update(double measurement, double observation = 1)
    {
        if (Math.Abs(observation) < 1e-15)
        {
            throw new ArgumentException("The observation coefficient must be nonzero.", nameof(observation));
        }

        var innovationVariance = (observation * observation * Variance) + MeasurementNoise;
        var gain = (Variance * observation) / innovationVariance;
        Estimate += gain * (measurement - (observation * Estimate));
        Variance = Math.Max(0, Variance * (1 - (gain * observation)));
        return gain;
    }
}

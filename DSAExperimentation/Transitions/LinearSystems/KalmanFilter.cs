using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;

namespace DSAExperimentation.Transitions.LinearSystems;

// What is known about a state is a normal distribution: an estimate and the covariance of its error. A linear step and a linear
// measurement keep it normal (Kalman, 1960), so two small updates carry everything the past has to say, and the estimate is the one
// that a least-squares fit to all measurements so far would give.
//
// The covariance after a measurement is written as a sum of two squares, (I - KC)P(I - KC)' + KRK', instead of the shorter P - KCP.
// The two are equal on paper, and only the sum stays free of negative variances when the measurement is far more exact than the state.
/// <summary>The estimate of the state of a noisy linear system, kept up to date step by step.</summary>
public sealed class KalmanFilter
{
    private double[] _estimate;
    private double[,] _covariance;

    /// <summary>Starts from what is known before the first step.</summary>
    /// <param name="estimate">The expected state.</param>
    /// <param name="covariance">The covariance of its error, symmetric with no negative variance in any direction.</param>
    /// <exception cref="ArgumentException">The covariance does not fit the estimate, or is no covariance.</exception>
    public KalmanFilter(IReadOnlyList<double> estimate, double[,] covariance)
    {
        ArgumentNullException.ThrowIfNull(estimate);
        QuadraticRegulator.RequireNonnegative(covariance, estimate.Count, nameof(covariance));
        (_estimate, _covariance) = ([.. estimate], (double[,])covariance.Clone());
    }

    /// <summary>The expected state.</summary>
    public IReadOnlyList<double> Estimate => _estimate;

    /// <summary>The covariance of the estimate's error, as a copy.</summary>
    public double[,] Covariance => (double[,])_covariance.Clone();

    /// <summary>Follows the system through one step, x becomes Ax + shift + noise.</summary>
    /// <param name="transition">The square matrix A.</param>
    /// <param name="noise">The covariance of the noise added.</param>
    /// <param name="shift">What the step adds for certain, such as the effect of an input; nothing when null.</param>
    /// <exception cref="ArgumentException">The sizes do not fit the state, or the noise is no covariance.</exception>
    public void Predict(double[,] transition, double[,] noise, IReadOnlyList<double>? shift = null)
    {
        ArgumentNullException.ThrowIfNull(transition);
        RequireShape(transition, _estimate.Length, _estimate.Length, nameof(transition));
        QuadraticRegulator.RequireNonnegative(noise, _estimate.Length, nameof(noise));

        if (shift is not null && shift.Count != _estimate.Length)
        {
            throw new ArgumentException("The shift must have one entry for each of the state's.", nameof(shift));
        }

        _estimate = [.. Times(transition, _estimate).Select((entry, index) => entry + (shift?[index] ?? 0))];
        _covariance = RealMatrix.Sum(Between(transition, _covariance), noise);
    }

    /// <summary>Takes in one measurement, y = Cx + noise.</summary>
    /// <param name="measurement">The measured values y.</param>
    /// <param name="observation">The matrix C, a row for each measured value.</param>
    /// <param name="noise">The covariance of the measurement's noise.</param>
    /// <returns>The gain: how much of each surprise in the measurement each entry of the state takes over.</returns>
    /// <exception cref="ArgumentException">
    /// The sizes do not fit, the noise is no covariance, or some measured value is certain beforehand, so that nothing can be learned
    /// from it.
    /// </exception>
    public double[,] Update(IReadOnlyList<double> measurement, double[,] observation, double[,] noise)
    {
        ArgumentNullException.ThrowIfNull(measurement);
        ArgumentNullException.ThrowIfNull(observation);
        RequireShape(observation, measurement.Count, _estimate.Length, nameof(observation));
        QuadraticRegulator.RequireNonnegative(noise, measurement.Count, nameof(noise));

        if (!CholeskyFactorization.TryFactor(RealMatrix.Sum(Between(observation, _covariance), noise), out var surprise))
        {
            throw new ArgumentException("Some measured value is certain beforehand.", nameof(noise));
        }

        var gain = RealMatrix.Transpose(RealMatrix.Solve(surprise, RealMatrix.Product(observation, _covariance)));
        var expected = Times(observation, _estimate);
        var change = Times(gain, [.. measurement.Zip(expected, (value, guess) => value - guess)]);
        var taken = RealMatrix.Product(gain, observation);
        var left = RealMatrix.Tabulate(_estimate.Length, _estimate.Length, (row, column) => (row == column ? 1 : 0) - taken[row, column]);
        _estimate = [.. _estimate.Zip(change, (entry, part) => entry + part)];
        _covariance = RealMatrix.Sum(Between(left, _covariance), Between(gain, noise));
        return gain;
    }

    // MPM', made exactly symmetric.
    private static double[,] Between(double[,] outer, double[,] middle) =>
        RealMatrix.Symmetrized(RealMatrix.Product(RealMatrix.Product(outer, middle), RealMatrix.Transpose(outer)));

    // Mx, which is one weighted step read backwards over the matrix as a relation from its rows to its
    // columns (WeightedStep, Program Y proof B): each row is extended by what the entries of the vector
    // it reaches are worth. The sum runs over the columns in order, as it did when this was its own loop.
    private static double[] Times(double[,] matrix, double[] vector) =>
        WeightedStep<AgainstEdges>.OfEveryPair<FloatingPlusTimes<double>, double, ArrayWeights<double>>(new(matrix), vector);

    private static void RequireShape(double[,] matrix, int rows, int columns, string name)
    {
        if (matrix.GetLength(0) != rows || matrix.GetLength(1) != columns)
        {
            throw new ArgumentException($"The matrix must have {rows} rows and {columns} columns.", name);
        }
    }
}

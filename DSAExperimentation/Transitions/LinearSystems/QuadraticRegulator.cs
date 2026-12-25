using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using DSAExperimentation.Transformations.LinearMaps.Spectra;

namespace DSAExperimentation.Transitions.LinearSystems;

// Steering x to zero under x := Ax + Bu while each step costs x'Qx + u'Ru. The least cost from x on is again a square, x'Hx, so
// looking one step ahead turns one matrix into the next, and the matrix that this leaves alone is the answer (Riccati's equation).
// The best input is then a fixed matrix times the state.
//
// The recursion is run by doubling: from what k steps do, (A, G, H), follows what 2k steps do, at the price of one solve. Each round
// squares what is still missing, so a few dozen steps ahead become five rounds.
//
// It is also the filter's equation, read backwards: the error covariance that a KalmanFilter settles at, before each measurement, is
// the cost of the regulator for A', C' and the two noise covariances.
/// <summary>The linear feedback that steers a linear system to rest at the least total quadratic cost.</summary>
public sealed class QuadraticRegulator
{
    private const int MostDoublings = 60;
    private const double Settled = 1e-12;
    private const double Rounding = 1e-9;

    private readonly double[,] _gain;
    private readonly double[,] _cost;

    private QuadraticRegulator(double[,] gain, double[,] cost) => (_gain, _cost) = (gain, cost);

    /// <summary>The matrix K of the best input u = -Kx, as a copy.</summary>
    public double[,] Gain => (double[,])_gain.Clone();

    /// <summary>The matrix H of the least total cost x'Hx from the state x on, as a copy.</summary>
    public double[,] Cost => (double[,])_cost.Clone();

    /// <summary>Finds the regulator of a system.</summary>
    /// <param name="transition">The square matrix A.</param>
    /// <param name="input">The matrix B, a column for each input.</param>
    /// <param name="stateCost">The symmetric matrix Q, with no negative cost. A part of the state that costs nothing is left alone, even when it grows.</param>
    /// <param name="inputCost">The symmetric matrix R, with a positive cost for every input.</param>
    /// <returns>The feedback and its cost.</returns>
    /// <exception cref="ArgumentException">The sizes do not fit, or a cost matrix is not as described.</exception>
    /// <exception cref="InvalidOperationException">Every input leaves some state with an infinite cost.</exception>
    public static QuadraticRegulator Of(double[,] transition, double[,] input, double[,] stateCost, double[,] inputCost)
    {
        ArgumentNullException.ThrowIfNull(transition);
        ArgumentNullException.ThrowIfNull(input);
        var size = transition.GetLength(0);

        if (size == 0 || transition.GetLength(1) != size || input.GetLength(0) != size)
        {
            throw new ArgumentException("The transition must be square, and the input matrix must have as many rows.");
        }

        RequireNonnegative(stateCost, size, nameof(stateCost));
        RequireNonnegative(inputCost, input.GetLength(1), nameof(inputCost));

        if (!CholeskyFactorization.TryFactor(inputCost, out var effort))
        {
            throw new ArgumentException("Every input must have a positive cost.", nameof(inputCost));
        }

        var toInput = RealMatrix.Transpose(input);
        var reach = RealMatrix.Symmetrized(RealMatrix.Product(input, RealMatrix.Solve(effort, toInput)));
        var cost = LeastCost(transition, reach, stateCost);
        var weighted = RealMatrix.Product(toInput, cost);

        return CholeskyFactorization.TryFactor(RealMatrix.Symmetrized(RealMatrix.Sum(inputCost, RealMatrix.Product(weighted, input))), out var total)
            ? new(RealMatrix.Solve(total, RealMatrix.Product(weighted, transition)), cost)
            : throw NoFiniteCost();
    }

    // A symmetric matrix that is negative in no direction, up to rounding: a covariance, or a cost.
    internal static void RequireNonnegative(double[,] matrix, int size, string name)
    {
        ArgumentNullException.ThrowIfNull(matrix, name);

        if (matrix.GetLength(0) != size || matrix.GetLength(1) != size)
        {
            throw new ArgumentException($"The matrix must have {size} rows and columns.", name);
        }

        var values = SymmetricEigenbasis.Of(matrix).Values;

        if (values.Count > 0 && values[0] < -Rounding * Math.Abs(values[^1]))
        {
            throw new ArgumentException("The matrix must be negative in no direction.", name);
        }
    }

    // A becomes A(I + GH)^-1 A, G becomes G + A(I + GH)^-1 GA' and H becomes H + A'H(I + GH)^-1 A.
    private static double[,] LeastCost(double[,] transition, double[,] reach, double[,] cost)
    {
        var size = transition.GetLength(0);

        for (var doubling = 0; doubling < MostDoublings; doubling++)
        {
            var coupled = RealMatrix.Product(reach, cost);
            var solver = LuFactorization.Of(RealMatrix.Tabulate(size, size, (row, column) => (row == column ? 1 : 0) + coupled[row, column]));
            var ahead = RealMatrix.Solve(solver, transition);
            var back = RealMatrix.Transpose(transition);
            var added = RealMatrix.Symmetrized(RealMatrix.Product(back, RealMatrix.Product(cost, ahead)));
            var next = RealMatrix.Sum(cost, added);

            if (!next.Cast<double>().All(double.IsFinite))
            {
                throw NoFiniteCost();
            }

            if (Largest(added) <= Settled * Largest(next))
            {
                return next;
            }

            reach = RealMatrix.Sum(reach, RealMatrix.Symmetrized(RealMatrix.Product(transition, RealMatrix.Product(RealMatrix.Solve(solver, reach), back))));
            (transition, cost) = (RealMatrix.Product(transition, ahead), next);
        }

        throw NoFiniteCost();
    }

    private static double Largest(double[,] matrix) => matrix.Cast<double>().Max(Math.Abs);

    private static InvalidOperationException NoFiniteCost() => new("Every input leaves some state with an infinite cost.");
}

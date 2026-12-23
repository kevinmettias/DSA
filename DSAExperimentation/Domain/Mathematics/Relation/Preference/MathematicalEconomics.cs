namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite envelope-theorem value-function derivative and optimizer partial.</summary>
public static class EnvelopeTheorem
{
    /// <summary>The value function V(p) = max_x (−x² + p x) = p²/4.</summary>
    /// <param name="parameter">The parameter p.</param>
    /// <returns>The optimized value.</returns>
    public static double Value(double parameter) => parameter * parameter / 4.0;

    /// <summary>Finite-difference derivative of the value function.</summary>
    /// <param name="parameter">The parameter p.</param>
    /// <param name="step">The finite-difference step.</param>
    /// <returns>The numerical derivative.</returns>
    public static double ValueDerivative(double parameter, double step = 1e-5)
    {
        if (step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step));
        }

        return (Value(parameter + step) - Value(parameter - step)) / (2 * step);
    }

    /// <summary>The Lagrangian partial derivative ∂f/∂p at the optimizer x* = p/2.</summary>
    /// <param name="parameter">The parameter p.</param>
    /// <returns>The partial derivative x*.</returns>
    public static double PartialDerivativeAtOptimizer(double parameter) => parameter / 2.0;
}

/// <summary>Finite Shephard, Hotelling, Roy and Myerson envelope corollary witnesses.</summary>
public static class EnvelopeCorollaries
{
    /// <summary>Shephard's lemma: ∂c/∂p for c(p,u)=p·u equals Hicksian demand u.</summary>
    /// <param name="price">The price p.</param>
    /// <param name="utility">The utility level u.</param>
    /// <returns>The Hicksian demand.</returns>
    public static double ShephardHicksianDemand(double price, double utility) => utility;

    /// <summary>Hotelling's lemma: ∂π/∂p for π(p)=p²/4 equals supply p/2.</summary>
    /// <param name="price">The output price p.</param>
    /// <returns>The profit-maximizing supply.</returns>
    public static double HotellingSupply(double price) => price / 2.0;

    /// <summary>Roy's identity: −(∂v/∂p)/(∂v/∂y) for v=y/p equals y/p.</summary>
    /// <param name="price">The price p.</param>
    /// <param name="income">The income y.</param>
    /// <returns>The Marshallian demand.</returns>
    public static double RoyDemand(double price, double income) => income / price;

    /// <summary>Myerson revenue equivalence: fixed allocation expected revenue equals expected virtual value.</summary>
    /// <param name="allocationProbability">The allocation probability.</param>
    /// <param name="virtualValue">The expected virtual value.</param>
    /// <returns>The expected revenue.</returns>
    public static double MyersonExpectedRevenue(double allocationProbability, double virtualValue) =>
        allocationProbability * virtualValue;
}

/// <summary>Finite pure best-response Nash fixed-point witness.</summary>
public static class NashEquilibrium
{
    /// <summary>Checks whether a finite normal-form game has a pure Nash equilibrium.</summary>
    /// <param name="rowPayoffs">The row player's payoff matrix.</param>
    /// <param name="columnPayoffs">The column player's payoff matrix.</param>
    /// <returns>True when some action profile is a mutual best response.</returns>
    public static bool HasPureNash(double[,] rowPayoffs, double[,] columnPayoffs)
    {
        ArgumentNullException.ThrowIfNull(rowPayoffs);
        ArgumentNullException.ThrowIfNull(columnPayoffs);
        var rows = rowPayoffs.GetLength(0);
        var columns = rowPayoffs.GetLength(1);
        if (rows == 0 || columns == 0
            || columnPayoffs.GetLength(0) != rows || columnPayoffs.GetLength(1) != columns)
        {
            throw new ArgumentException("Payoff matrices must be nonempty and dimensionally equal.");
        }

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var rowBest = true;
                for (var alternative = 0; alternative < rows; alternative++)
                {
                    if (rowPayoffs[alternative, column] > rowPayoffs[row, column] + 1e-12)
                    {
                        rowBest = false;
                        break;
                    }
                }

                if (!rowBest)
                {
                    continue;
                }

                var columnBest = true;
                for (var alternative = 0; alternative < columns; alternative++)
                {
                    if (columnPayoffs[row, alternative] > columnPayoffs[row, column] + 1e-12)
                    {
                        columnBest = false;
                        break;
                    }
                }

                if (columnBest)
                {
                    return true;
                }
            }
        }

        return false;
    }
}

/// <summary>Finite Bellman contraction fixed-point iteration witness.</summary>
public static class BellmanContraction
{
    /// <summary>Iterates a discounted Bellman operator to its unique fixed point.</summary>
    /// <param name="bellman">The contraction operator T.</param>
    /// <param name="initial">The initial value estimate.</param>
    /// <param name="discount">The discount factor in [0, 1).</param>
    /// <param name="tolerance">The convergence tolerance.</param>
    /// <returns>The fixed point v = T v.</returns>
    public static double Solve(
        Func<double, double> bellman, double initial, double discount, double tolerance = 1e-12)
    {
        ArgumentNullException.ThrowIfNull(bellman);
        if (discount < 0 || discount >= 1 || tolerance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(discount));
        }

        var value = initial;
        for (var iteration = 0; iteration < 10_000; iteration++)
        {
            var next = bellman(value);
            if (Math.Abs(next - value) <= tolerance)
            {
                return next;
            }

            value = next;
        }

        throw new InvalidOperationException("Bellman iteration did not converge.");
    }
}

/// <summary>Finite cost/profit/expenditure and convex-set support-function dualities.</summary>
public static class DualitySpine
{
    /// <summary>Profit as the Legendre-Fenchel conjugate of cost c(q)=q²/2.</summary>
    /// <param name="price">The output price p.</param>
    /// <returns>The profit-maximizing value p²/2.</returns>
    public static double ProfitFromQuadraticCost(double price) => price * price / 2.0;

    /// <summary>The expenditure function dual to linear utility u·q at price p.</summary>
    /// <param name="utility">The utility target u.</param>
    /// <param name="price">The price p.</param>
    /// <returns>The minimum expenditure p·u.</returns>
    public static double Expenditure(double utility, double price) => utility * price;

    /// <summary>The support function max_{x∈S} x·d of a finite convex set.</summary>
    /// <param name="points">The finite point set.</param>
    /// <param name="directionX">The direction x component.</param>
    /// <param name="directionY">The direction y component.</param>
    /// <returns>The maximum dot product.</returns>
    public static double SupportFunction(
        IReadOnlyList<(double X, double Y)> points, double directionX, double directionY)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (points.Count == 0)
        {
            throw new ArgumentException("At least one point is required.", nameof(points));
        }

        var best = double.NegativeInfinity;
        foreach (var (x, y) in points)
        {
            best = Math.Max(best, (x * directionX) + (y * directionY));
        }

        return best;
    }
}

/// <summary>Finite two-by-two zero-sum minimax value and mixed-strategy saddle witness.</summary>
public static class ZeroSumGame
{
    /// <summary>Computes the minimax value of a two-by-two zero-sum payoff matrix.</summary>
    /// <param name="payoff">The two-by-two row-player payoff matrix.</param>
    /// <returns>The game value.</returns>
    public static double MinimaxValue(double[,] payoff)
    {
        ArgumentNullException.ThrowIfNull(payoff);
        if (payoff.GetLength(0) != 2 || payoff.GetLength(1) != 2)
        {
            throw new ArgumentException("Only two-by-two zero-sum payoff matrices are supported.", nameof(payoff));
        }

        var a = payoff[0, 0];
        var b = payoff[0, 1];
        var c = payoff[1, 0];
        var d = payoff[1, 1];
        var lower = Math.Max(Math.Min(a, b), Math.Min(c, d));
        var upper = Math.Min(Math.Max(a, c), Math.Max(b, d));
        if (Math.Abs(upper - lower) <= 1e-12)
        {
            return lower;
        }

        var denominator = a - b - c + d;
        if (Math.Abs(denominator) <= 1e-12)
        {
            throw new InvalidOperationException("Game has no unique mixed saddle.");
        }

        return ((a * d) - (b * c)) / denominator;
    }
}

namespace DSAExperimentation.Relations.Constraints.Linear;

// Minimizes a convex quadratic over a box cut by one linear equation. No coordinate can move alone without leaving
// the equation, so each step moves two of them along it: the pair whose slopes differ the most, to the lowest point
// the box allows. This is sequential minimal optimization, which trains a support vector machine and chooses a
// portfolio without borrowing. At a minimum no pair has a slope left to follow. Slopes are sums that rounding blurs in
// proportion to their terms, so how nearly two of them must agree is measured against those terms.
/// <summary>Minimizes a convex quadratic over a box and one linear equation, two coordinates at a time.</summary>
public static class PairwiseQuadraticMinimizer
{
    private const int MaximumSteps = 1_000_000;

    /// <summary>Minimizes ½xᵀQx + cᵀx subject to aᵀx = aᵀs and 0 ≤ x ≤ u, starting at s.</summary>
    /// <param name="quadratic">The symmetric positive semidefinite matrix Q.</param>
    /// <param name="linear">The vector c.</param>
    /// <param name="normal">The vector a, with no entry equal to 0.</param>
    /// <param name="upper">The upper bounds u, which may be infinite.</param>
    /// <param name="start">A point s of the box, which fixes the right-hand side of the equation.</param>
    /// <param name="tolerance">How far the slopes of two coordinates may still differ at the end, as a share of their terms.</param>
    /// <returns>A minimizer.</returns>
    public static double[] Minimize(
        double[][] quadratic, double[] linear, double[] normal, double[] upper, double[] start, double tolerance = 1e-12)
    {
        Validate(quadratic, linear, normal, upper, start);
        var point = (double[])start.Clone();
        var gradient = Gradient(quadratic, linear, point);

        for (var step = 0; step < MaximumSteps; step++)
        {
            var (raised, lowered) = SteepestPair(gradient, normal, upper, point);
            if (raised < 0 || lowered < 0 || Settled(raised, lowered))
            {
                // The updates add up their own rounding, so the end is only believed of a gradient computed afresh.
                gradient = Gradient(quadratic, linear, point);
                (raised, lowered) = SteepestPair(gradient, normal, upper, point);
                if (raised < 0 || lowered < 0 || Settled(raised, lowered))
                {
                    return point;
                }
            }

            Move(quadratic, normal, upper, point, gradient, raised, lowered);
        }

        throw new InvalidOperationException("The slopes did not settle within the allowed number of steps.");

        bool Settled(int raised, int lowered) =>
            Slope(raised) - Slope(lowered) <= tolerance * (Terms(raised) + Terms(lowered));

        double Slope(int index) => -gradient[index] / normal[index];

        double Terms(int index) =>
            (Math.Abs(linear[index]) + quadratic[index].Zip(point, (entry, value) => Math.Abs(entry) * value).Sum()) / Math.Abs(normal[index]);
    }

    /// <summary>The gradient Qx + c of the objective.</summary>
    /// <param name="quadratic">The matrix Q.</param>
    /// <param name="linear">The vector c.</param>
    /// <param name="point">The point x.</param>
    /// <returns>The gradient at the point.</returns>
    public static double[] Gradient(double[][] quadratic, double[] linear, double[] point)
    {
        ArgumentNullException.ThrowIfNull(quadratic);
        ArgumentNullException.ThrowIfNull(linear);
        ArgumentNullException.ThrowIfNull(point);

        return [.. linear.Select((constant, row) => constant + quadratic[row].Zip(point, (entry, value) => entry * value).Sum())];
    }

    // Raising a coordinate means moving the point so that its term of the equation grows; the other term shrinks as much.
    private static (int Raised, int Lowered) SteepestPair(double[] gradient, double[] normal, double[] upper, double[] point)
    {
        var (raised, lowered) = (-1, -1);
        for (var index = 0; index < point.Length; index++)
        {
            var slope = -gradient[index] / normal[index];
            var (canGrow, canShrink) = (point[index] < upper[index], point[index] > 0.0);
            var (canRaise, canLower) = normal[index] > 0.0 ? (canGrow, canShrink) : (canShrink, canGrow);

            if (canRaise && (raised < 0 || slope > -gradient[raised] / normal[raised]))
            {
                raised = index;
            }

            if (canLower && (lowered < 0 || slope < -gradient[lowered] / normal[lowered]))
            {
                lowered = index;
            }
        }

        return (raised, lowered);
    }

    private static void Move(
        double[][] quadratic, double[] normal, double[] upper, double[] point, double[] gradient, int raised, int lowered)
    {
        var (up, down) = (1.0 / normal[raised], -1.0 / normal[lowered]);
        var gain = -((gradient[raised] * up) + (gradient[lowered] * down));
        var curvature = (quadratic[raised][raised] * up * up) + (quadratic[lowered][lowered] * down * down)
            + (2.0 * quadratic[raised][lowered] * up * down);
        var room = Math.Min(Room(raised, up), Room(lowered, down));
        var length = curvature > 0.0 ? Math.Min(room, gain / curvature) : room;
        if (double.IsPositiveInfinity(length))
        {
            throw new ArgumentException("The objective has no minimum on the feasible set.", nameof(quadratic));
        }

        Shift(raised, up);
        Shift(lowered, down);

        double Room(int index, double direction) =>
            (direction > 0.0 ? upper[index] - point[index] : point[index]) / Math.Abs(direction);

        void Shift(int index, double direction)
        {
            var before = point[index];
            // A coordinate that uses up its room lands on the bound itself, so rounding cannot leave it just inside.
            point[index] = length >= Room(index, direction)
                ? direction > 0.0 ? upper[index] : 0.0
                : before + (length * direction);
            for (var row = 0; row < gradient.Length; row++)
            {
                gradient[row] += quadratic[row][index] * (point[index] - before);
            }
        }
    }

    private static void Validate(double[][] quadratic, double[] linear, double[] normal, double[] upper, double[] start)
    {
        ArgumentNullException.ThrowIfNull(quadratic);
        ArgumentNullException.ThrowIfNull(linear);
        ArgumentNullException.ThrowIfNull(normal);
        ArgumentNullException.ThrowIfNull(upper);
        ArgumentNullException.ThrowIfNull(start);
        var size = linear.Length;
        if (size == 0 || quadratic.Length != size || quadratic.Any(row => row.Length != size)
            || normal.Length != size || upper.Length != size || start.Length != size)
        {
            throw new ArgumentException("The matrix must be square and as large as every vector.", nameof(quadratic));
        }

        if (normal.Any(entry => entry == 0.0))
        {
            throw new ArgumentException("Every coordinate must occur in the equation.", nameof(normal));
        }

        if (start.Where((value, index) => !(value >= 0.0 && value <= upper[index])).Any())
        {
            throw new ArgumentException("The start must lie in the box.", nameof(start));
        }
    }
}

using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// An element of the Lie algebra of the rigid motions of space, held as the 4 by 4 matrix that acts on (x, y, z, 1): a
// turn about a line together with a slide along it. Its exponential is the motion itself, so a hinge, a slider and a
// threaded rod are the same thing with a different ratio of the two.
/// <summary>A joint that turns about a line, slides along a direction, or does both in proportion.</summary>
public sealed class Screw
{
    private readonly double[,] _generator;

    private Screw(double[] turn, double[] slide) => _generator = new[,]
    {
        { 0.0, -turn[2], turn[1], slide[0] },
        { turn[2], 0.0, -turn[0], slide[1] },
        { -turn[1], turn[0], 0.0, slide[2] },
        { 0.0, 0.0, 0.0, 0.0 },
    };

    /// <summary>The matrix of the velocity field at one unit of motion a second.</summary>
    public double[,] Generator => (double[,])_generator.Clone();

    /// <summary>Turns about a line, and advances along it by the pitch for each radian.</summary>
    /// <param name="axis">The direction of the line, of any length but 0.</param>
    /// <param name="point">A point on the line.</param>
    /// <param name="pitch">The advance for each radian; 0 for a hinge.</param>
    /// <returns>The screw.</returns>
    public static Screw Turning(IReadOnlyList<double> axis, IReadOnlyList<double> point, double pitch = 0.0)
    {
        ArgumentNullException.ThrowIfNull(point);
        var unit = Unit(axis);

        // A point p of the body moves at unit × (p − point), so the origin moves at point × unit.
        return new Screw(unit, [.. Cross(point, unit).Zip(unit, (across, along) => across + (pitch * along))]);
    }

    /// <summary>Slides along a direction without turning.</summary>
    /// <param name="direction">The direction, of any length but 0.</param>
    /// <returns>The screw.</returns>
    public static Screw Sliding(IReadOnlyList<double> direction) => new(new double[3], Unit(direction));

    /// <summary>The rigid motion after some amount of the joint: radians for a turn, a length for a slide.</summary>
    /// <param name="amount">The amount, of either sign.</param>
    /// <returns>The motion as a 4 by 4 matrix.</returns>
    public double[,] Motion(double amount) => MatrixExponential.Of(
        RealMatrix.Tabulate(4, 4, (row, column) => amount < 0.0 ? -_generator[row, column] : _generator[row, column]),
        Math.Abs(amount));

    private static double[] Unit(IReadOnlyList<double> direction)
    {
        ArgumentNullException.ThrowIfNull(direction);
        var length = Math.Sqrt(direction.Sum(entry => entry * entry));
        if (direction.Count != 3 || !(length > 0.0) || double.IsInfinity(length))
        {
            throw new ArgumentException("A direction in space has three finite entries that are not all 0.", nameof(direction));
        }

        return [.. direction.Select(entry => entry / length)];
    }

    private static double[] Cross(IReadOnlyList<double> left, IReadOnlyList<double> right) =>
    [
        (left[1] * right[2]) - (left[2] * right[1]),
        (left[2] * right[0]) - (left[0] * right[2]),
        (left[0] * right[1]) - (left[1] * right[0]),
    ];
}

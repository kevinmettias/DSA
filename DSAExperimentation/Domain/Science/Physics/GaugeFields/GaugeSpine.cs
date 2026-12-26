using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Domain.Science.Physics.GaugeFields;

/// <summary>The curvature of a U(1) connection and its gauge invariance.</summary>
public static class GaugeSpine
{
    /// <summary>The U(1) curvature F_01 = dA at a point.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <returns>The curvature component.</returns>
    public static double Curvature(U1Connection connection, double x, double y) =>
        U1FieldStrength.FieldTensor(connection, x, y);

    /// <summary>Checks that adding another connection leaves the curvature unchanged, as adding a gradient does.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="shift">What is added to it.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <param name="tolerance">The numerical tolerance, as a fraction of the largest slope of the shift when that is above 1.</param>
    /// <returns>True when the curvature is the same with and without the shift.</returns>
    public static bool GaugeShiftPreservesCurvature(
        U1Connection connection, U1Connection shift, double x, double y, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(shift);

        // The curvature is a difference of two slopes, so its rounding error grows with them.
        var largest = Math.Max(
            Math.Abs(shift.Component(0).DerivativeIn(1).ValueAt(x, y)), Math.Abs(shift.Component(1).DerivativeIn(0).ValueAt(x, y)));

        return Math.Abs(Curvature(connection, x, y) - Curvature(connection.Plus(shift), x, y)) <= tolerance * Math.Max(1.0, largest);
    }
}

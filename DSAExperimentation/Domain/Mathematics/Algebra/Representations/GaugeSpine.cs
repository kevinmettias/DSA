namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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

    /// <summary>Checks that a pure-gradient gauge shift leaves curvature unchanged.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="gradient0">The ∂_0 χ gradient.</param>
    /// <param name="gradient1">The ∂_1 χ gradient.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <param name="tolerance">The numerical tolerance, as a fraction of the largest potential when that is above 1.</param>
    /// <returns>True when the curvature is gauge invariant.</returns>
    public static bool GaugeShiftPreservesCurvature(
        U1Connection connection,
        Func<double, double, double> gradient0,
        Func<double, double, double> gradient1,
        double x,
        double y,
        double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(connection);
        var shifted = connection.GaugeShift(gradient0, gradient1);

        // The curvature is a difference of potentials at neighbouring points, so its rounding error grows with them.
        var largest = new[] { connection, shifted }
            .SelectMany(gauge => new[] { gauge.Component(0, x, y), gauge.Component(1, x, y) })
            .Max(Math.Abs);

        return Math.Abs(Curvature(connection, x, y) - Curvature(shifted, x, y)) <= tolerance * Math.Max(1.0, largest);
    }
}

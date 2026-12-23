namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite gauge-curvature and index-theorem witnesses.</summary>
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
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the curvature is gauge invariant.</returns>
    public static bool GaugeShiftPreservesCurvature(
        U1Connection connection,
        Func<double, double, double> gradient0,
        Func<double, double, double> gradient1,
        double x,
        double y,
        double tolerance = 1e-9)
    {
        var before = Curvature(connection, x, y);
        var after = Curvature(connection.GaugeShift(gradient0, gradient1), x, y);
        return Math.Abs(before - after) <= tolerance;
    }
}

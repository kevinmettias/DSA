namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>U1FieldStrength as U(1) curvature of a connection and gauge invariance.</summary>
public static class U1FieldStrength
{
    private const double Step = 1e-5;

    /// <summary>The field tensor F_01 = ∂_0 A_1 - ∂_1 A_0 at a point.</summary>
    /// <param name="connection">The U(1) connection.</param>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>The magnetic field component F_01.</returns>
    public static double FieldTensor(U1Connection connection, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(connection);
        var derivative0A1 = (connection.Component(1, x + Step, y) - connection.Component(1, x - Step, y)) / (2.0 * Step);
        var derivative1A0 = (connection.Component(0, x, y + Step) - connection.Component(0, x, y - Step)) / (2.0 * Step);
        return derivative0A1 - derivative1A0;
    }

    /// <summary>The uniform magnetic connection A = (-By/2, Bx/2).</summary>
    /// <param name="fieldStrength">The magnetic field B.</param>
    /// <returns>The connection.</returns>
    public static U1Connection UniformMagnetic(double fieldStrength) =>
        new((x, y) => -0.5 * fieldStrength * y, (x, y) => 0.5 * fieldStrength * x);

    /// <summary>Gauge invariance statement: F is unchanged by A ↦ A + dχ.</summary>
    public static string GaugeInvariance => "The field tensor F = dA is invariant under A ↦ A + dχ.";
}

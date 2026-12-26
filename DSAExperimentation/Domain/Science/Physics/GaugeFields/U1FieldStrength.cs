using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Domain.Science.Physics.GaugeFields;

/// <summary>U1FieldStrength as U(1) curvature of a connection and gauge invariance.</summary>
public static class U1FieldStrength
{
    /// <summary>The field tensor F_01 = ∂_0 A_1 - ∂_1 A_0 at a point.</summary>
    /// <param name="connection">The U(1) connection.</param>
    /// <param name="x">The first coordinate.</param>
    /// <param name="y">The second coordinate.</param>
    /// <returns>The magnetic field component F_01.</returns>
    public static double FieldTensor(U1Connection connection, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(connection);

        return connection.Component(1).DerivativeIn(0).ValueAt(x, y) - connection.Component(0).DerivativeIn(1).ValueAt(x, y);
    }

    /// <summary>The uniform magnetic connection A = (-By/2, Bx/2).</summary>
    /// <param name="fieldStrength">The magnetic field B.</param>
    /// <returns>The connection.</returns>
    public static U1Connection UniformMagnetic(double fieldStrength) =>
        new(new Proportional(-0.5 * fieldStrength, 1), new Proportional(0.5 * fieldStrength, 0));

    private sealed class Proportional(double factor, int variable) : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => factor * point[variable];
    }
}

using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Domain.Science.Physics.GaugeFields;

/// <summary>A U(1) gauge connection A = (A_0, A_1) on the plane.</summary>
/// <param name="component0">The component A_0 as a function of the two coordinates.</param>
/// <param name="component1">The component A_1 as a function of the two coordinates.</param>
public sealed class U1Connection(ISmoothFunction component0, ISmoothFunction component1)
{
    private readonly ISmoothFunction _component0 = component0 ?? throw new ArgumentNullException(nameof(component0));
    private readonly ISmoothFunction _component1 = component1 ?? throw new ArgumentNullException(nameof(component1));

    // Its two parts are derivatives of one function, so nobody can state a pair that is no gradient and call it one.
    /// <summary>The connection dχ, which is only a change of phase and has no curvature.</summary>
    /// <param name="phase">The phase χ as a function of the two coordinates.</param>
    /// <returns>The connection (∂_0 χ, ∂_1 χ).</returns>
    public static U1Connection Gradient(ISmoothFunction phase)
    {
        ArgumentNullException.ThrowIfNull(phase);

        return new(phase.DerivativeIn(0), phase.DerivativeIn(1));
    }

    /// <summary>The connection component in a coordinate direction.</summary>
    /// <param name="direction">The coordinate direction, 0 or 1.</param>
    /// <returns>The potential along that direction, a function of the two coordinates.</returns>
    public ISmoothFunction Component(int direction) => direction switch
    {
        0 => _component0,
        1 => _component1,
        _ => throw new ArgumentOutOfRangeException(nameof(direction)),
    };

    /// <summary>Adds another connection.</summary>
    /// <param name="other">The other connection.</param>
    /// <returns>The sum of the two at each point.</returns>
    public U1Connection Plus(U1Connection other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new(
            new SmoothSum<ISmoothFunction, ISmoothFunction>(_component0, other._component0),
            new SmoothSum<ISmoothFunction, ISmoothFunction>(_component1, other._component1));
    }

    /// <summary>Changes the phase from point to point, which leaves the curvature as it is.</summary>
    /// <param name="phase">The phase χ as a function of the two coordinates.</param>
    /// <returns>The connection A + dχ.</returns>
    public U1Connection GaugeShift(ISmoothFunction phase) => Plus(Gradient(phase));
}

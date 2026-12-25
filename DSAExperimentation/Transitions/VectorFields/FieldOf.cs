namespace DSAExperimentation.Transitions.VectorFields;

/// <summary>Writes the velocity at a point and a time.</summary>
/// <param name="time">The time.</param>
/// <param name="state">The point.</param>
/// <param name="velocity">Receives the velocity.</param>
public delegate void VelocityRule(double time, ReadOnlySpan<double> state, Span<double> velocity);

/// <summary>A field given by a function.</summary>
/// <param name="dimension">How many coordinates a point has.</param>
/// <param name="rule">Writes the velocity.</param>
public readonly struct FieldOf(int dimension, VelocityRule rule) : ITimeVaryingField
{
    /// <inheritdoc/>
    public int Dimension => dimension;

    /// <inheritdoc/>
    public void Velocity(double time, ReadOnlySpan<double> state, Span<double> velocity) => rule(time, state, velocity);
}

namespace DSAExperimentation.Transitions.VectorFields;

/// <summary>How fast each coordinate of a point moves, by the point and the time: an ordinary differential equation.</summary>
public interface ITimeVaryingField
{
    /// <summary>How many coordinates a point has.</summary>
    int Dimension { get; }

    /// <summary>Reads the velocity at a point.</summary>
    /// <param name="time">The time.</param>
    /// <param name="state">The point.</param>
    /// <param name="velocity">Receives the velocity; it does not overlap the point.</param>
    void Velocity(double time, ReadOnlySpan<double> state, Span<double> velocity);
}

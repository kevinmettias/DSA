namespace DSAExperimentation.Transitions.VectorFields.Splitting;

/// <summary>A motion whose velocity depends on the momentum alone and whose force on the position alone.</summary>
public interface ISeparableMotion
{
    /// <summary>How many coordinates a position has, and a momentum.</summary>
    int Dimension { get; }

    /// <summary>Reads the velocity.</summary>
    /// <param name="momentum">The momentum.</param>
    /// <param name="velocity">Receives how fast the position changes.</param>
    void Velocity(ReadOnlySpan<double> momentum, Span<double> velocity);

    /// <summary>Reads the force.</summary>
    /// <param name="position">The position.</param>
    /// <param name="force">Receives how fast the momentum changes.</param>
    void Force(ReadOnlySpan<double> position, Span<double> force);
}

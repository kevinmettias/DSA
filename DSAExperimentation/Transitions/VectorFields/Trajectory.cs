namespace DSAExperimentation.Transitions.VectorFields;

/// <summary>The points a method went through.</summary>
/// <param name="Times">The time at each point, the first being where it began.</param>
/// <param name="States">The points.</param>
/// <param name="Evaluations">How often the field was looked at.</param>
/// <param name="HasArrived">Whether the last point is at the time asked for; if not, the method could go no farther.</param>
public sealed record Trajectory(IReadOnlyList<double> Times, IReadOnlyList<double[]> States, int Evaluations, bool HasArrived)
{
    /// <summary>The last point.</summary>
    public IReadOnlyList<double> End => States[^1];
}

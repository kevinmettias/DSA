namespace DSAExperimentation.Transitions.VectorFields.Implicit;

/// <summary>How much the velocity where a step ends counts for in the step; the rest is that where it begins.</summary>
public interface IImplicitRule
{
    /// <summary>The share of the end, from a half to 1: with less than a half, long steps could grow without bound.</summary>
    static abstract double ShareOfTheEnd { get; }
}

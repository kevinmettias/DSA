using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The finite jump chain of Turing degrees with the jump operation.</summary>
/// <param name="Level">The number of jumps above the computable degree.</param>
public readonly record struct TuringDegree(int Level) : IPartialOrder<TuringDegree>
{
    /// <summary>The computable degree 0.</summary>
    public static TuringDegree Zero => new(0);

    /// <summary>The Turing jump 0^(n+1) of this degree.</summary>
    public TuringDegree Jump => new(Level + 1);

    /// <summary>Says whether one jump level is below or equal to another.</summary>
    /// <param name="left">The left degree.</param>
    /// <param name="right">The right degree.</param>
    /// <returns>True when left ≤ right.</returns>
    public static bool LessThanOrEqual(TuringDegree left, TuringDegree right) => left.Level <= right.Level;
}

namespace DSAExperimentation.Transitions.VectorFields.Implicit;

/// <summary>The velocity at the end alone. Of the first order, and whatever should die out quickly does in one long step.</summary>
public readonly struct BackwardEuler : IImplicitRule
{
    /// <inheritdoc/>
    public static double ShareOfTheEnd => 1;
}

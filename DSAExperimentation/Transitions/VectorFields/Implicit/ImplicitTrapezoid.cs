namespace DSAExperimentation.Transitions.VectorFields.Implicit;

// Crank and Nicolson's method (1947) when the field is that of heat.
/// <summary>Both velocities equally. Of the second order, but what should die out in a long step swings from side to side instead.</summary>
public readonly struct ImplicitTrapezoid : IImplicitRule
{
    /// <inheritdoc/>
    public static double ShareOfTheEnd => 0.5;
}

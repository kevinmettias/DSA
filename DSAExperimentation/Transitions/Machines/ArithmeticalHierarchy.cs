namespace DSAExperimentation.Transitions.Machines;

/// <summary>The decidable relations, which the arithmetical hierarchy is built over.</summary>
public readonly struct DecidableRelations : IAlternationBase
{
    /// <inheritdoc/>
    public static string Name => "the decidable relations";
}

/// <summary>Classes of the arithmetical hierarchy that have a name of their own.</summary>
public static class ArithmeticalHierarchy
{
    /// <summary>The decidable class Δ₀.</summary>
    public static AlternationClass<DecidableRelations> Decidable => new(AlternationKind.Delta, 0);

    /// <summary>The halting problem's Σ₁ class.</summary>
    public static AlternationClass<DecidableRelations> Halting => new(AlternationKind.Sigma, 1);
}

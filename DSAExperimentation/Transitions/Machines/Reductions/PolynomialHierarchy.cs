namespace DSAExperimentation.Transitions.Machines.Reductions;

/// <summary>The relations decided in polynomial time, which the polynomial hierarchy is built over.</summary>
public readonly struct PolynomialTimeRelations : IAlternationBase
{
    /// <inheritdoc/>
    public static string Name => "the polynomial-time relations";
}

/// <summary>Classes of the polynomial hierarchy that have a name of their own.</summary>
public static class PolynomialHierarchy
{
    /// <summary>P, the deterministic class Δ₀.</summary>
    public static AlternationClass<PolynomialTimeRelations> Deterministic => new(AlternationKind.Delta, 0);

    /// <summary>NP, the existential class Σ₁.</summary>
    public static AlternationClass<PolynomialTimeRelations> Nondeterministic => new(AlternationKind.Sigma, 1);

    /// <summary>coNP, the universal class Π₁.</summary>
    public static AlternationClass<PolynomialTimeRelations> CoNondeterministic => new(AlternationKind.Pi, 1);
}

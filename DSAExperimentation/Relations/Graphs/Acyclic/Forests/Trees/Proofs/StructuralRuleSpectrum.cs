namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>The substructural spectrum is one monoidal-logic family parameterized by its rules.</summary>
public static class StructuralRuleSpectrum
{
    /// <summary>The four structural-rule points named by the semantics note.</summary>
    public static IReadOnlyList<StructuralRules> Spectrum { get; } =
    [
        StructuralRules.Linear,
        StructuralRules.Affine,
        StructuralRules.Relevant,
        StructuralRules.Cartesian,
    ];

    /// <summary>Whether a rule set admits both the Cartesian structural rules.</summary>
    /// <param name="rules">The structural rules.</param>
    /// <returns>True for classical Cartesian logic.</returns>
    public static bool IsCartesian(StructuralRules rules) => rules.Weakening && rules.Contraction && rules.Exchange;

    /// <summary>Whether a rule set is linear (no weakening or contraction).</summary>
    /// <param name="rules">The structural rules.</param>
    /// <returns>True when weakening and contraction are both absent.</returns>
    public static bool IsLinear(StructuralRules rules) => !rules.Weakening && !rules.Contraction;
}

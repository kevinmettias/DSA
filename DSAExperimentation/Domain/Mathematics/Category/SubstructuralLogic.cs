namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The structural rules a substructural logic admits.</summary>
/// <param name="Weakening">Whether hypotheses may be added unused.</param>
/// <param name="Contraction">Whether hypotheses may be used twice.</param>
/// <param name="Exchange">Whether hypotheses may be reordered.</param>
public readonly record struct StructuralRules(bool Weakening, bool Contraction, bool Exchange)
{
    /// <summary>Classical/intuitionistic Cartesian logic: all three structural rules.</summary>
    public static StructuralRules Cartesian => new(true, true, true);

    /// <summary>Affine logic: weakening without contraction.</summary>
    public static StructuralRules Affine => new(true, false, true);

    /// <summary>Relevant logic: contraction without weakening.</summary>
    public static StructuralRules Relevant => new(false, true, true);

    /// <summary>Linear logic: neither weakening nor contraction.</summary>
    public static StructuralRules Linear => new(false, false, true);
}

/// <summary>The substructural spectrum is one monoidal-logic family parameterized by its rules.</summary>
public static class SubstructuralLogic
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
}

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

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

    /// <summary>Ordered logic: no structural rules, including no exchange.</summary>
    public static StructuralRules Ordered => new(false, false, false);
}

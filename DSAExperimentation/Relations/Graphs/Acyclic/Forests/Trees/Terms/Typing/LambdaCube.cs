namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A vertex of the lambda cube: the three axes of type dependency.</summary>
/// <param name="TermsDependOnTypes">Whether terms may depend on types (System F axis).</param>
/// <param name="TypesDependOnTerms">Whether types may depend on terms (LF axis).</param>
/// <param name="TypesDependOnTypes">Whether types may depend on types (Fω axis).</param>
public readonly record struct LambdaCube(
    bool TermsDependOnTypes,
    bool TypesDependOnTerms,
    bool TypesDependOnTypes)
{
    /// <summary>Simply typed lambda calculus, none of the dependency axes.</summary>
    public static LambdaCube SimplyTyped => default;

    /// <summary>System F: terms depend on types.</summary>
    public static LambdaCube SystemF => new(true, false, false);

    /// <summary>The calculus of constructions: all three axes.</summary>
    public static LambdaCube CalculusOfConstructions => new(true, true, true);

    /// <summary>All eight vertices of the cube.</summary>
    public static IReadOnlyList<LambdaCube> All { get; } =
    [
        .. Enumerable.Range(0, 8).Select(bits => new LambdaCube(
            (bits & 1) != 0,
            (bits & 2) != 0,
            (bits & 4) != 0)),
    ];
}

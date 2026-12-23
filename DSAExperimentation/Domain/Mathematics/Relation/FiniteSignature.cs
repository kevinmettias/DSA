namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A finite signature listing its relation symbols.</summary>
/// <param name="relationNames">The relation symbol names.</param>
public sealed class FiniteSignature(params string[] relationNames) : ISignature
{
    /// <inheritdoc/>
    public IReadOnlyList<string> RelationNames { get; } = [.. relationNames];
}

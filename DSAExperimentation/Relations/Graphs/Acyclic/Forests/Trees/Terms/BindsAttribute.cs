namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>Marks the parameter that is the name a case binds, and says over which of its other parameters.</summary>
/// <param name="parts">The names of the parts in which the name is bound.</param>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class BindsAttribute(params string[] parts) : Attribute
{
    /// <summary>The names of the parts in which the name is bound.</summary>
    public IReadOnlyList<string> Parts { get; } = parts;
}

namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A finite-signature structure with an explicit relation table.</summary>
public sealed class FiniteStructure : IStructure
{
    private readonly Dictionary<(string Relation, string Tuple), bool> _relations = [];

    /// <summary>Builds a structure over the given finite domain.</summary>
    /// <param name="domain">The domains elements.</param>
    public FiniteStructure(IReadOnlyList<int> domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        Domain = [.. domain];
    }

    /// <inheritdoc/>
    public IReadOnlyList<int> Domain { get; }

    /// <summary>Adds a tuple to a relation.</summary>
    /// <param name="relation">The relation name.</param>
    /// <param name="tuple">The tuple elements.</param>
    public void Add(string relation, params int[] tuple) =>
        _relations[(relation, string.Join(",", tuple))] = true;

    /// <inheritdoc/>
    public bool Holds(string relation, IReadOnlyList<int> arguments) =>
        _relations.TryGetValue((relation, string.Join(",", arguments)), out var present) && present;
}

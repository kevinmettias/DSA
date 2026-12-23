namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A finite relational structure.</summary>
public interface IStructure
{
    /// <summary>The finite domain elements.</summary>
    IReadOnlyList<int> Domain { get; }

    /// <summary>Evaluates a relation symbol on a tuple of domain elements.</summary>
    /// <param name="relation">The relation name.</param>
    /// <param name="arguments">The tuple arguments.</param>
    /// <returns>True when the tuple is in the relation.</returns>
    bool Holds(string relation, IReadOnlyList<int> arguments);
}

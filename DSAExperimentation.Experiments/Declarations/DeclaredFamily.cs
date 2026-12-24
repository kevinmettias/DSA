namespace DSAExperimentation.Experiments.Declarations;

// One declared family as the declaration readers see it (phase 5, P5.1): the declaring class, its family facts, its
// configurations in declaration order, and the configurations it names but has not built (P5.4).
/// <summary>One declared family: its declaring class, its facts and its configurations, built and not.</summary>
/// <param name="Declaration">The class that declares the family.</param>
/// <param name="Facts">The family's facts: its contract, law suite and benchmark class.</param>
/// <param name="Configurations">Its configurations, in declaration order.</param>
/// <param name="Unbuilt">The configurations it names but has not built, ordered by name.</param>
public sealed record DeclaredFamily(
    Type Declaration,
    FamilyAttribute Facts,
    IReadOnlyList<DeclaredConfiguration> Configurations,
    IReadOnlyList<UnbuiltConfigurationAttribute> Unbuilt)
{
    /// <summary>Whether the configuration's closed type states the family's contract; an open generic contract
    /// definition matches every closed instantiation of it implemented by the type.</summary>
    /// <param name="candidate">The closed configuration type.</param>
    /// <returns>true when it implements the family's contract; false otherwise.</returns>
    public bool States(Type candidate)
    {
        var contract = Facts.Contract;
        if (!contract.IsGenericTypeDefinition)
        {
            return contract.IsAssignableFrom(candidate);
        }

        return (candidate.IsGenericType && candidate.GetGenericTypeDefinition() == contract)
            || System.Array.Exists(
                candidate.GetInterfaces(),
                implemented => implemented.IsGenericType && implemented.GetGenericTypeDefinition() == contract);
    }
}

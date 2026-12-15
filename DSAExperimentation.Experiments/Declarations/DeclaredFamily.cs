namespace DSAExperimentation.Experiments.Declarations;

// One declared family as the declaration readers see it (phase 5, P5.1): the declaring class, its family facts and its
// configurations in declaration order.
/// <summary>One declared family: its declaring class, its facts and its configurations.</summary>
/// <param name="Declaration">The class that declares the family.</param>
/// <param name="Facts">The family's facts: its contract, law suite and benchmark class.</param>
/// <param name="Configurations">Its configurations, in declaration order.</param>
public sealed record DeclaredFamily(Type Declaration, FamilyAttribute Facts, IReadOnlyList<DeclaredConfiguration> Configurations);

namespace DSAExperimentation.Experiments.Declarations;

// What makes a refinement strict: one instance that the general tier takes and the specialized tier does not.
// A sentence saying what a tier adds can be wrong for years without a test failing. This one was: the matrix
// said that a DAG adds unique ancestry, while the DAG in the library takes a diamond. An instance is run
// against both tiers, so a guarantee written one tier too early is refused by the diamond itself.
/// <summary>One instance that shows a refinement or a restriction to be strict, run against both of its tiers.</summary>
/// <param name="Instance">The instance, named so that a reader can draw it.</param>
/// <param name="GeneralTakes">Whether the general tier takes the instance. A valid separation answers true.</param>
/// <param name="SpecializedTakes">Whether the specialized tier takes it. A valid separation answers false.</param>
public sealed record TierSeparation(string Instance, Func<bool> GeneralTakes, Func<bool> SpecializedTakes);

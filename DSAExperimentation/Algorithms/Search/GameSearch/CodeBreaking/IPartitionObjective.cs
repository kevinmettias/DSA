namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// What makes one split of the candidates better than another. A guess divides the candidates into
// classes by the answer each would give, and only the classes' sizes matter to these rules.
/// <summary>How bad a guess's split of the candidates is, from the sizes of its classes.</summary>
public interface IPartitionObjective
{
    /// <summary>Judges a split.</summary>
    /// <param name="classSizes">How many candidates give each answer; zeros are answers no candidate gives.</param>
    /// <returns>The split's cost: the guess with the least is chosen.</returns>
    static abstract double Cost(ReadOnlySpan<int> classSizes);
}

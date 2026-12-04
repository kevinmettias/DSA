namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// One strategy carrying both a declared domain and a reach narrower than it: a case inside the domain but
// beyond the reach is skipped for its budget, while a case the domain refuses is not applicable even
// though the reach would also leave it out (CatalogVerification).
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesDomainReachProbeSolution
{
    [LeetCodeDomain(typeof(MoveZeroesShortDomain))]
    [LeetCodeReach(typeof(MoveZeroesTinyReach))]
    [StrategyRoles(StrategyRole.Restricted)]
    public static void MoveByShortCompaction(int[] numbers) => MoveZeroesProbeSolution.MoveByStableCompaction(numbers);
}

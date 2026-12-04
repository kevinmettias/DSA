namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// Two agreeing strategies where one carries a declared domain that keeps only short inputs: on a long case
// the restricted strategy is not applicable and never compared, while the other strategy's own run still
// includes the case (CatalogVerification, CatalogColumns).
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesDomainProbeSolution
{
    [LeetCodeDomain(typeof(MoveZeroesShortDomain))]
    [StrategyRoles(StrategyRole.Restricted)]
    public static void MoveByRestrictedCompaction(int[] numbers) => MoveZeroesProbeSolution.MoveByStableCompaction(numbers);

    public static void MoveBySwaps(int[] numbers) => MoveZeroesProbeSolution.MoveBySwaps(numbers);
}

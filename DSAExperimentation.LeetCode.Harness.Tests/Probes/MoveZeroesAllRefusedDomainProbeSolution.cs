namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// A strategy whose declared domain refuses every catalog case: it is never judged, so P0.3's coverage
// rule - which exempts a strategy only when a case was judged - does not exempt it from a named test
// (CatalogVerification.HasJudged).
[LeetCodeQuestion("move-zeroes", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal sealed class MoveZeroesAllRefusedDomainProbeSolution
{
    [LeetCodeDomain(typeof(MoveZeroesNoInputDomain))]
    [StrategyRoles(StrategyRole.Restricted)]
    public static void MoveByNeverApplicable(int[] numbers) => MoveZeroesProbeSolution.MoveByStableCompaction(numbers);
}

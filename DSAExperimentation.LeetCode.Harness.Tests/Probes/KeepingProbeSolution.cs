namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// A solution-shaped class for the input check's tests, outside the solutions project and never enrolled:
// it reads its array and writes nothing, so the check reports no change.
[LeetCodeQuestion("sort-colors", LeetCodeAnswerOrder.AsWritten)]
internal static class KeepingProbeSolution
{
    public static int CountByLoop(int[] values) => values.Length;
}

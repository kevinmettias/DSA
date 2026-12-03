namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// A strategy carrying two reaches, which the catalog refuses by name: a strategy has one budget.
[LeetCodeQuestion("climbing-stairs", LeetCodeAnswerOrder.AsWritten)]
internal static class DoubleReachProbeSolution
{
    [LeetCodeReach(typeof(ReachProbeReach))]
    [LeetCodeReach(typeof(ReachProbeReach))]
    public static int DoubleByCounting(int stairs) => stairs;
}

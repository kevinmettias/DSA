namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// The same question answered by one reached strategy alone, so a test can show that adding a second,
// reach-limited strategy leaves the first strategy's own case list unchanged.
[LeetCodeQuestion("climbing-stairs", LeetCodeAnswerOrder.AsWritten)]
internal static class ReachOnlyProbeSolution
{
    [LeetCodeReach(typeof(ReachProbeReach))]
    public static int WaysByCounting(int stairs) => stairs;
}

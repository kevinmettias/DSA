namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// A solution-shaped class for CatalogColumnsTests, outside the solutions project and never enrolled: it
// answers Climbing Stairs twice, one strategy carrying a reach that keeps only the shorter flights.
[LeetCodeQuestion("climbing-stairs", LeetCodeAnswerOrder.AsWritten)]
internal static class ReachProbeSolution
{
    [LeetCodeReach(typeof(ReachProbeReach))]
    public static int WaysByCounting(int stairs) => stairs;

    public static int WaysByAdding(int stairs) => stairs;
}

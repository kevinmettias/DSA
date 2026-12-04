using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// A solution's strategies and their roles (ARCHITECTURE 21.2, 21.3), read from the code: the public
// static methods a solution type declares and the StrategyRoles attribute each carries. A slice
// problem's solution type gives the test a real solution to read.
public sealed partial class StrategySetTests
{
    private const string ComposedRoleName = "Composed";

    [Fact]
    public void NamesIn_ReadsASolutionsPublicStaticStrategies()
    {
        var strategies = StrategySet.NamesIn(SliceProblems.All[0]);

        Assert.Contains("SearchInsertByLinearScan", strategies);
        Assert.Contains("SearchInsertByBinarySearchLowerBound", strategies);
    }

    [Fact]
    public void RolesOf_ReadsTheRolesADeclaredStrategyCarries()
    {
        var roles = StrategySet.RolesOf(SliceProblems.All[0], "SearchInsertByBinarySearchLowerBound");

        Assert.Equal([ComposedRoleName], roles);
    }

    [Fact]
    public void RolesOf_AStrategyTheTypeDoesNotDeclare_ReturnsNothing()
    {
        var roles = StrategySet.RolesOf(SliceProblems.All[0], "NoSuchStrategy");

        Assert.Empty(roles);
    }
}

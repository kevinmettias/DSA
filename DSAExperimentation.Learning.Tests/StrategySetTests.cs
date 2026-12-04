using System.Reflection;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// A solution's strategies, their roles and their declared domains (ARCHITECTURE 21.2, 21.3, 21.5),
// read from the code: the public static methods a solution type declares and the attributes each
// carries. A slice problem's solution type gives the test a real unrestricted solution, and Rectangle
// Overlap's unit-grid scan a real restricted strategy whose domain the model reads through W1's
// LeetCodeDomainAttribute. The solutions are internal to their project, which does not grant this test
// assembly its internals, so the restricted solution is named here by reflection.
public sealed partial class StrategySetTests
{
    private const string SolutionsAssemblyName = "DSAExperimentation.LeetCode.Solutions";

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

    [Fact]
    public void DomainOf_ReadsARealRestrictedStrategysDeclaredDomain()
    {
        var solution = RestrictedSolution();

        Assert.Equal(
            "RectangleOverlapDomain",
            StrategySet.DomainOf(solution, "IsOverlappingByUnitGridIntersectionScan")?.Name);
    }

    [Fact]
    public void DomainOf_AStrategyThatAnswersEveryInput_ReturnsNull() =>
        Assert.Null(StrategySet.DomainOf(SliceProblems.All[0], "SearchInsertByBinarySearchLowerBound"));

    [Fact]
    public void DomainOf_AStrategyTheTypeDoesNotDeclare_ReturnsNull() =>
        Assert.Null(StrategySet.DomainOf(SliceProblems.All[0], "NoSuchStrategy"));

    // Rectangle Overlap's solution is a type of the solutions assembly this test loaded; a missing type
    // would mean the assembly and the name disagree, so it is thrown rather than promised away.
    private static Type RestrictedSolution() =>
        Assembly.Load(SolutionsAssemblyName)
            .GetType($"{SolutionsAssemblyName}.RectangleOverlap.RectangleOverlapSolution")
        ?? throw new InvalidOperationException("Rectangle Overlap's solution type is missing from its assembly.");
}

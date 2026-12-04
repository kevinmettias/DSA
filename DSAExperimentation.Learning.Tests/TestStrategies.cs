using System.Reflection;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// A solution type and one of its strategies, read by reflection: the solutions are internal to their
// project, which grants the learning project its internals but not this test assembly, so a test names
// a strategy by reflection rather than with typeof. One copy serves every test that needs an end.
internal static class TestStrategies
{
    private const string SolutionsAssemblyName = "DSAExperimentation.LeetCode.Solutions";

    internal static (Type Solution, string Strategy) Any()
    {
        var solutions = Assembly.Load(SolutionsAssemblyName);
        var solution = solutions.GetTypes()
            .Where(type => type.IsClass
                && type.Namespace?.StartsWith($"{SolutionsAssemblyName}.", StringComparison.Ordinal) == true)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .First(type => StrategySet.NamesIn(type).Count > 0);

        return (solution, StrategySet.NamesIn(solution)[0]);
    }
}

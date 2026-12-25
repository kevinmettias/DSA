using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

// The cover's size against the least number of cubes any cover needs, found over every set of covered minterms.
public sealed partial class LogicMinimizationTests
{
    private const int Seed = 20261223;

    [Fact]
    public void Minimize_TheWidestCubeIsNotInTheSmallestCover_UsesTwoTerms()
    {
        Assert.Equal(2, QuineMcCluskey.Minimize(3, [0, 1, 3, 4]).Count);
    }

    [Fact]
    public void Minimize_EveryFunctionOfThreeVariables_UsesTheFewestCubes()
    {
        for (var function = 1; function < 1 << 8; function++)
        {
            AssertSmallestCover(variableCount: 3, function);
        }
    }

    [Fact]
    public void Minimize_RandomFunctionsOfFourVariables_UsesTheFewestCubes()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 60; round++)
        {
            AssertSmallestCover(variableCount: 4, random.Next(1, 1 << 16));
        }
    }

    private static void AssertSmallestCover(int variableCount, int function)
    {
        int[] minterms = [.. Enumerable.Range(0, 1 << variableCount).Where(minterm => ((function >> minterm) & 1) == 1)];

        var cover = QuineMcCluskey.Minimize(variableCount, minterms);

        Assert.Equal(function, cover.Aggregate(0, (covered, cube) => covered | CoveredBy(cube, variableCount)));
        Assert.Equal(FewestCubes(variableCount, function), cover.Count);
    }

    private static int FewestCubes(int variableCount, int function)
    {
        var full = (1 << variableCount) - 1;
        int[] cubes =
        [
            .. from mask in Enumerable.Range(0, full + 1)
               from value in Enumerable.Range(0, full + 1)
               where (value & ~mask) == 0
               let covered = CoveredBy(new Implicant(value, mask), variableCount)
               where (covered & ~function) == 0
               select covered,
        ];
        var reached = new HashSet<int> { 0 };
        for (var count = 0; ; count++)
        {
            if (reached.Contains(function))
            {
                return count;
            }

            reached = [.. from covered in reached from cube in cubes select covered | cube];
        }
    }

    private static int CoveredBy(Implicant cube, int variableCount) =>
        Enumerable.Range(0, 1 << variableCount).Where(cube.Covers).Aggregate(0, (covered, minterm) => covered | (1 << minterm));
}

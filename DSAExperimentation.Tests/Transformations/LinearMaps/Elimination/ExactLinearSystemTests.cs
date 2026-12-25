using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Modulo 3 there are few enough vectors to try them all, so every answer is held to what the rows do to each vector.
public sealed class ExactLinearSystemTests
{
    private const int Trials = 200;

    [Fact]
    public void Solve_EverySystemModuloThree_SaysWhetherAnyVectorSolvesIt()
    {
        foreach (var (rows, vectors) in RandomSystems(35))
        {
            var target = rows.Select((_, index) => (long)(index * 7 % 3)).ToArray();
            var solution = ExactLinearSystem<long, ResidueArithmetic<ModuloThree>>.Solve(rows, target, vectors[0].Length);

            Assert.Equal(vectors.Any(vector => Image(rows, vector).SequenceEqual(target)), solution is not null);

            if (solution is not null)
            {
                Assert.Equal(target, Image(rows, solution));
            }
        }
    }

    // A space of dimension d has 3^d vectors, and the null space's dimension and the rank add up to the number of columns.
    [Fact]
    public void Rank_AndNullSpace_CountTheVectorsThatEveryRowTakesToZero()
    {
        foreach (var (rows, vectors) in RandomSystems(36))
        {
            var columns = vectors[0].Length;
            var basis = ExactLinearSystem<long, ResidueArithmetic<ModuloThree>>.NullSpace(rows, columns);
            var taken = vectors.Count(vector => Image(rows, vector).All(entry => entry == 0));

            Assert.Equal(Math.Pow(3, basis.Count), taken);
            Assert.Equal(columns - basis.Count, ExactLinearSystem<long, ResidueArithmetic<ModuloThree>>.Rank(rows));
            Assert.All(basis, vector => Assert.All(Image(rows, vector), entry => Assert.Equal(0, entry)));
        }
    }

    [Fact]
    public void Reduced_WorksOnCopies()
    {
        long[][] rows = [[0, 2], [2, 1]];
        var (reduced, pivots) = ExactLinearSystem<long, ResidueArithmetic<ModuloThree>>.Reduced(rows, 2);

        Assert.Equal([[1, 0], [0, 1]], reduced);
        Assert.Equal([0, 1], pivots);
        Assert.Equal([[0, 2], [2, 1]], rows);
    }

    private static IEnumerable<(long[][] Rows, long[][] Vectors)> RandomSystems(int seed)
    {
        var random = new Random(seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            var (height, width) = (random.Next(1, 6), random.Next(1, 6));

            yield return (
                [.. Enumerable.Range(0, height).Select(_ => Enumerable.Range(0, width).Select(_ => (long)random.Next(3)).ToArray())],
                [.. Enumerable.Range(0, (int)Math.Pow(3, width)).Select(number => DigitsInBaseThree(number, width))]);
        }
    }

    private static long[] DigitsInBaseThree(int number, int count)
    {
        var digits = new long[count];

        for (var index = 0; index < count; index++, number /= 3)
        {
            digits[index] = number % 3;
        }

        return digits;
    }

    private static long[] Image(long[][] rows, long[] vector) =>
        [.. rows.Select(row => row.Zip(vector, (coefficient, entry) => coefficient * entry).Sum() % 3)];
}

using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Diagonalization against enumeration on seeded random systems modulo 4, 6, 8, 9 and 12, and modulo 7,
// a prime, where elimination answers too: with every vector of up to three residues tried, the system
// is solvable exactly when some vector satisfies it, the solution found satisfies it, the solutions
// number what enumeration counts, and the least-sum solution satisfies it with the least sum of any.
// Modulo 7 the count is 7 to the power of the null space's size, as ModularLinearSystem's rank says.
public sealed partial class ResidueRingLinearSystemDifferentialTests
{
    private const int TrialCount = 200;
    private const int MostRows = 3;
    private const int MostColumns = 3;

    [Fact]
    public void ModuloFour_AgreesWithEnumeration() => AssertAgrees<ModuloFour>(new Random(4));

    [Fact]
    public void ModuloSix_AgreesWithEnumeration() => AssertAgrees<ModuloSix>(new Random(6));

    [Fact]
    public void ModuloEight_AgreesWithEnumeration() => AssertAgrees<ModuloEight>(new Random(8));

    [Fact]
    public void ModuloNine_AgreesWithEnumeration() => AssertAgrees<ModuloNine>(new Random(9));

    [Fact]
    public void ModuloTwelve_AgreesWithEnumeration() => AssertAgrees<ModuloTwelve>(new Random(12));

    [Fact]
    public void ModuloSeven_AgreesWithEnumeration() => AssertAgrees<ModuloSeven>(new Random(7));

    [Fact]
    public void ModuloSeven_CountsSevenToTheNullity()
    {
        var random = new Random(77);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var columns = random.Next(1, MostColumns + 1);
            var matrix = RandomMatrix(random, random.Next(1, MostRows + 1), columns, 7);
            var nullity = columns - ModularLinearSystem<ModuloSeven>.Rank(matrix);

            Assert.Equal(Math.Pow(7, nullity), (double)ResidueRingLinearSystem<ModuloSeven>.CountSolutions(matrix, new long[matrix.Length]));
        }
    }

    private static void AssertAgrees<TModulus>(Random random)
        where TModulus : struct, IModulus
    {
        var modulus = (int)TModulus.Value;

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var columns = random.Next(1, MostColumns + 1);
            var matrix = RandomMatrix(random, random.Next(1, MostRows + 1), columns, modulus);
            var target = matrix.Select(_ => (long)random.Next(modulus)).ToArray();
            var solutions = AllVectors(columns, modulus).Where(x => Satisfies(matrix, x, target, modulus)).ToList();
            var solvable = ResidueRingLinearSystem<TModulus>.TrySolve(matrix, target, out var solution);

            Assert.Equal(solutions.Count > 0, solvable);
            Assert.Equal(solutions.Count, (int)ResidueRingLinearSystem<TModulus>.CountSolutions(matrix, target));
            Assert.Equal(solvable, ResidueRingLinearSystem<TModulus>.TrySolveLeastSum(matrix, target, out var least));

            if (solvable)
            {
                Assert.True(Satisfies(matrix, solution, target, modulus));
                Assert.True(Satisfies(matrix, least, target, modulus));
                Assert.Equal(solutions.Min(x => x.Sum()), least.Sum());
            }
        }
    }

    private static long[][] RandomMatrix(Random random, int rows, int columns, int modulus) =>
    [
        .. Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, columns).Select(_ => (long)random.Next(modulus)).ToArray()),
    ];

    private static IEnumerable<long[]> AllVectors(int length, int modulus)
    {
        var count = (int)Math.Pow(modulus, length);

        for (var code = 0; code < count; code++)
        {
            var vector = new long[length];

            for (int index = 0, rest = code; index < length; index++, rest /= modulus)
            {
                vector[index] = rest % modulus;
            }

            yield return vector;
        }
    }

    private static bool Satisfies(long[][] matrix, long[] x, long[] target, int modulus) =>
        matrix.Select((row, index) => (row, index))
            .All(pair => pair.row.Zip(x, (entry, value) => entry * value).Sum() % modulus == target[pair.index] % modulus);
}

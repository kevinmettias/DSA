using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Elimination against enumeration on seeded random systems: with every vector x of up to four
// residues tried, the system is solvable exactly when some x satisfies it, a returned solution
// satisfies it, the least-sum solution satisfies it with the least sum of any x that does, the null
// space's vectors satisfy M x = 0, and the solutions of M x = 0 number the
// prime to the power of the null space's size, which is the columns less the rank.
public sealed partial class ModularLinearSystemDifferentialTests
{
    private const int TrialCount = 300;
    private const int MostRows = 4;
    private const int MostColumns = 4;

    [Fact]
    public void ModuloTwo_AgreesWithEnumeration() => AssertAgrees<ModuloTwo>(new Random(20261207));

    [Fact]
    public void ModuloThree_AgreesWithEnumeration() => AssertAgrees<ModuloThree>(new Random(31415));

    [Fact]
    public void ModuloSeven_AgreesWithEnumeration() => AssertAgrees<ModuloSeven>(new Random(2718));

    private static void AssertAgrees<TModulus>(Random random)
        where TModulus : struct, IPrimeModulus
    {
        var prime = (int)TModulus.Value;

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var columns = random.Next(1, MostColumns + 1);
            var matrix = RandomMatrix(random, random.Next(1, MostRows + 1), columns, prime);
            var target = matrix.Select(_ => (long)random.Next(prime)).ToArray();
            var vectors = AllVectors(columns, prime).ToList();

            var solvable = ModularLinearSystem<TModulus>.TrySolve(matrix, target, out var solution);
            var solutions = vectors.Where(x => Satisfies(matrix, x, target, prime)).ToList();

            Assert.Equal(solutions.Count > 0, solvable);
            Assert.Equal(solvable, ModularLinearSystem<TModulus>.TrySolveLeastSum(matrix, target, out var least));

            if (solvable)
            {
                Assert.True(Satisfies(matrix, solution, target, prime));
                Assert.True(Satisfies(matrix, least, target, prime));
                Assert.Equal(solutions.Min(x => x.Sum()), least.Sum());
            }

            var zero = new long[matrix.Length];
            var basis = ModularLinearSystem<TModulus>.NullSpace(matrix);

            Assert.All(basis, vector => Assert.True(Satisfies(matrix, vector, zero, prime)));
            Assert.Equal(columns - ModularLinearSystem<TModulus>.Rank(matrix), basis.Count);
            Assert.Equal(Math.Pow(prime, basis.Count), vectors.Count(x => Satisfies(matrix, x, zero, prime)));
        }
    }

    private static long[][] RandomMatrix(Random random, int rows, int columns, int prime) =>
    [
        .. Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, columns).Select(_ => (long)random.Next(prime)).ToArray()),
    ];

    private static IEnumerable<long[]> AllVectors(int length, int prime)
    {
        var count = (int)Math.Pow(prime, length);

        for (var code = 0; code < count; code++)
        {
            var vector = new long[length];

            for (int index = 0, rest = code; index < length; index++, rest /= prime)
            {
                vector[index] = rest % prime;
            }

            yield return vector;
        }
    }

    private static bool Satisfies(long[][] matrix, long[] x, long[] target, int prime) =>
        matrix.Select((row, index) => (row, index))
            .All(pair => pair.row.Zip(x, (entry, value) => entry * value).Sum() % prime == target[pair.index] % prime);
}

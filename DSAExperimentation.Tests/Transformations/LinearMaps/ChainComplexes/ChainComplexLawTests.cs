using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes;

// The chain-complex law Boundary ∘ Boundary = 0, held to the filled triangle and the bare cycle over
// F_2. Both complexes satisfy the law; changing the triangle's face boundary breaks it and kills the
// law test.
public sealed class ChainComplexLawTests
{
    [Fact]
    public void FilledTriangle_BoundariesComposeToZero() =>
        AssertBoundarySquaredIsZero(new FilledTriangle());

    [Fact]
    public void Cycle_BoundariesComposeToZero() =>
        AssertBoundarySquaredIsZero(new Cycle());

    private static void AssertBoundarySquaredIsZero<TModule>(IChainComplex<TModule> complex)
        where TModule : struct, IModulus
    {
        var modulus = TModule.Value;

        for (var degree = 1; degree < complex.DegreeCount; degree++)
        {
            var lower = complex.BoundaryAt(degree - 1);
            var higher = complex.BoundaryAt(degree);
            var rows = lower.Length;
            var inner = higher.Length;
            var columns = higher.Length > 0 ? higher[0].Length : 0;

            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    var sum = 0L;

                    for (var index = 0; index < inner; index++)
                    {
                        sum += lower[row][index] * higher[index][column];
                    }

                    Assert.True(
                        ((sum % modulus) + modulus) % modulus == 0,
                        $"Boundary composition at degree {degree} is nonzero at ({row}, {column}): {sum} mod {modulus}.");
                }
            }
        }
    }

    private readonly struct ModulusTwo : IPrimeModulus
    {
        public static long Value => 2;
    }

    // Vertices 0, 1, 2; edges 0 -> 1, 1 -> 2, 2 -> 0 represented as e01, e12, e20; one face.
    private readonly struct FilledTriangle : IChainComplex<ModulusTwo>
    {
        private static readonly long[][] EdgeToVertex =
        [
            [1, 0, 1],
            [1, 1, 0],
            [0, 1, 1],
        ];

        private static readonly long[][] FaceToEdge =
        [
            [1],
            [1],
            [1],
        ];

        public int DegreeCount => 3;

        public int RankAt(int degree) => degree == 2 ? 1 : 3;

        public long[][] BoundaryAt(int degree) => degree switch
        {
            0 => [],
            1 => EdgeToVertex,
            2 => FaceToEdge,
            _ => throw new ArgumentOutOfRangeException(nameof(degree)),
        };
    }

    // The same three edges without the face: degree 2 does not exist.
    private readonly struct Cycle : IChainComplex<ModulusTwo>
    {
        private static readonly long[][] EdgeToVertex =
        [
            [1, 0, 1],
            [1, 1, 0],
            [0, 1, 1],
        ];

        public int DegreeCount => 2;

        public int RankAt(int degree) => 3;

        public long[][] BoundaryAt(int degree) => degree switch
        {
            0 => [],
            1 => EdgeToVertex,
            _ => throw new ArgumentOutOfRangeException(nameof(degree)),
        };
    }
}

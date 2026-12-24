using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class DiracIndexSpineTests
{
    private static readonly int[][] Circle = [[0, 1], [1, 2], [0, 2]];
    private static readonly int[][] Disc = [[0, 1, 2]];
    private static readonly int[][] Sphere = [[0, 1, 2], [0, 1, 3], [0, 2, 3], [1, 2, 3]];
    private static readonly int[][] TwoCircles = [[0, 1], [1, 2], [0, 2], [2, 3], [3, 4], [2, 4]];

    // Möbius's torus: seven vertices, every two of them joined, and fourteen triangles.
    private static readonly int[][] Torus =
    [
        .. Enumerable.Range(0, 7).Select(i => new[] { i, (i + 1) % 7, (i + 3) % 7 }),
        .. Enumerable.Range(0, 7).Select(i => new[] { i, (i + 2) % 7, (i + 3) % 7 }),
    ];

    public static TheoryData<int[][], int[]> Surfaces => new()
    {
        { Circle, [1, 1] },
        { Disc, [1, 0, 0] },
        { Sphere, [1, 0, 1] },
        { TwoCircles, [1, 2] },
        { Torus, [1, 2, 1] },
        { [[0, 1], [2]], [2, 0] },
    };

    // One harmonic form per piece, per independent loop and per enclosed hollow, which is also what homology counts.
    [Theory]
    [MemberData(nameof(Surfaces))]
    public void HarmonicForms_CountTheHoles(int[][] maximalFaces, int[] expected)
    {
        var complex = FiniteSimplicialComplex.FromMaximalFaces(maximalFaces);

        Assert.Equal(expected, DiracIndexSpine.HarmonicDimensions(complex));
        Assert.Equal(SimplicialHomology.BettiNumbers<ModuloSeven>(complex), DiracIndexSpine.HarmonicDimensions(complex));
    }

    // The index counts forms and the Euler characteristic counts faces.
    [Theory]
    [MemberData(nameof(Surfaces))]
    public void Index_IsTheEulerCharacteristic(int[][] maximalFaces, int[] harmonic)
    {
        var complex = FiniteSimplicialComplex.FromMaximalFaces(maximalFaces);
        var characteristic = complex.Faces.Sum(face => face.Length % 2 == 1 ? 1 : -1);

        Assert.Equal(characteristic, DiracIndexSpine.Index(complex));
        Assert.Equal(harmonic.Length, complex.Faces.Max(face => face.Length));
    }

    // d changes the degree by one and is zero when applied twice, so the square of D has no entries between degrees.
    [Fact]
    public void SquareOfTheOperator_KeepsTheDegree()
    {
        var complex = FiniteSimplicialComplex.FromMaximalFaces(Torus);
        var dirac = DiracIndexSpine.DiracMatrix(complex);

        Assert.Equal(7 + 21 + 14, dirac.Length);

        for (var row = 0; row < dirac.Length; row++)
        {
            for (var column = 0; column < dirac.Length; column++)
            {
                var square = dirac[row].Zip(dirac[column], (left, right) => left * right).Sum();

                Assert.Equal(dirac[row][column], dirac[column][row]);
                Assert.True(complex.Faces[row].Length == complex.Faces[column].Length || square == 0);
            }
        }
    }
}

using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// A hole of even dimension gives a form in the kernel, and one of odd dimension a form in the cokernel.
public sealed class IndexSpineTests
{
    public static TheoryData<int[][], int, int> Spaces => new()
    {
        { [[0]], 1, 0 },
        { [[0, 1], [1, 2], [0, 2]], 1, 1 },
        { [[0, 1], [1, 2], [0, 2], [2, 3], [3, 4], [2, 4]], 1, 2 },
        { [[0, 1, 2], [0, 1, 3], [0, 2, 3], [1, 2, 3]], 2, 0 },
        { [[0, 1, 2], [3, 4]], 2, 0 },
        {
            [
                [0, 1, 3], [1, 2, 4], [2, 3, 5], [3, 4, 6], [0, 4, 5], [1, 5, 6], [0, 2, 6],
                [0, 2, 3], [1, 3, 4], [2, 4, 5], [3, 5, 6], [0, 4, 6], [0, 1, 5], [1, 2, 6],
            ],
            2,
            2
        },
    };

    [Theory]
    [MemberData(nameof(Spaces))]
    public void AnalyticIndex_CountsHolesAndMatchesTheFaces(int[][] maximalFaces, int kernel, int cokernel)
    {
        var complex = FiniteSimplicialComplex.FromMaximalFaces(maximalFaces);

        Assert.Equal((kernel, cokernel), IndexSpine.AnalyticIndex(complex));
        Assert.Equal(kernel - cokernel, IndexSpine.TopologicalIndex(complex));
        Assert.True(IndexSpine.MatchesTopologicalIndex(complex));
    }
}

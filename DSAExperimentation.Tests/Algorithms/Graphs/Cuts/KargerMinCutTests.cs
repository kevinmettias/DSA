using DSAExperimentation.Algorithms.Graphs.Cuts;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Cuts;

public sealed class KargerMinCutTests
{
    [Fact]
    public void KargerMinCut_FindsTriangleAndCliqueMinCuts()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (2, 0)];
        Assert.Equal(2, KargerMinCut.MinCut(3, triangle, trials: 8));

        (int First, int Second)[] clique4 =
        [
            (0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3),
        ];
        Assert.Equal(3, KargerMinCut.MinCut(4, clique4, trials: 16));
    }
}

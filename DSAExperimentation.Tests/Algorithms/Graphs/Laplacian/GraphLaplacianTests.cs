using DSAExperimentation.Algorithms.Graphs.Laplacian;
using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Laplacian;

// The graph Laplacian on the path P3 and cycle C3: the path spectrum is {0,1,3}, the cycle {0,3,3},
// and repeated explicit heat steps on the path drive [1,0,0] to the constant equilibrium 1/3.
public sealed class GraphLaplacianTests
{
    private static readonly int[] Vertices = [0, 1, 2];

    [Fact]
    public void Path3_HasKnownLaplacianSpectrum()
    {
        var laplacian = GraphLaplacian.Build<int, ListChildren<int>, PathSuccessors>(new PathSuccessors(), Vertices);
        var spectrum = GraphLaplacian.Spectrum(laplacian);

        Assert.Equal(0.0, spectrum[0], 9);
        Assert.Equal(1.0, spectrum[1], 9);
        Assert.Equal(3.0, spectrum[2], 9);
    }

    [Fact]
    public void Cycle3_HasKnownLaplacianSpectrum()
    {
        var laplacian = GraphLaplacian.Build<int, ListChildren<int>, CycleSuccessors>(new CycleSuccessors(), Vertices);
        var spectrum = GraphLaplacian.Spectrum(laplacian);

        Assert.Equal(0.0, spectrum[0], 9);
        Assert.Equal(3.0, spectrum[1], 9);
        Assert.Equal(3.0, spectrum[2], 9);
    }

    [Fact]
    public void HeatEvolution_OnPath3_ConvergesToTheConstantEquilibrium()
    {
        var laplacian = GraphLaplacian.Build<int, ListChildren<int>, PathSuccessors>(new PathSuccessors(), Vertices);
        var temperatures = new[] { 1.0, 0.0, 0.0 };

        for (var step = 0; step < 400; step++)
        {
            temperatures = GraphLaplacian.HeatStep(laplacian, temperatures, 0.1);
        }

        Assert.Equal(1.0 / 3.0, temperatures[0], 9);
        Assert.Equal(1.0 / 3.0, temperatures[1], 9);
        Assert.Equal(1.0 / 3.0, temperatures[2], 9);
    }

    private readonly struct PathSuccessors : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(vertex switch
        {
            0 => [1],
            1 => [0, 2],
            _ => [1],
        });
    }

    private readonly struct CycleSuccessors : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(vertex switch
        {
            0 => [1, 2],
            1 => [0, 2],
            _ => [0, 1],
        });
    }
}

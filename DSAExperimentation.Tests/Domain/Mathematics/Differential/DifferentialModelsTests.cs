using DSAExperimentation.Algorithms.Graphs.Laplacian;
using DSAExperimentation.Algorithms.Probability;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Differential;
using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Tests.Domain.Mathematics.Differential;

// Euler integration of x'=x from 1 with dt=0.001 over 1000 steps approximates e; the matrix
// Laplacian operator's heat step agrees with U14's GraphLaplacian.HeatStep on P3; and the C2
// generator step [1,0] with dt=0.1 gives [0.9,0.1], matching U6's MarkovChains.Step on I+dtQ.
public sealed class DifferentialModelsTests
{
    private static readonly double[][] P3Laplacian =
    [
        [1, -1, 0],
        [-1, 2, -1],
        [0, -1, 1],
    ];

    [Fact]
    public void EulerIntegration_OfExponentialGrowth_ApproximatesE()
    {
        var state = 1.0;

        for (var step = 0; step < 1000; step++)
        {
            state = DifferentialModels.EulerStep(new ExponentialGrowthField(), state, 0.001);
        }

        Assert.InRange(state, Math.E - 0.01, Math.E + 0.01);
    }

    [Fact]
    public void HeatStep_MatchesU14GraphLaplacianOnP3()
    {
        var operatorValue = new MatrixDifferentialOperator(P3Laplacian);
        double[] temperatures = [0.0, 1.0, 0.0];

        var viaContract = DifferentialModels.HeatStep(operatorValue, temperatures, 0.1);
        var viaEngine = GraphLaplacian.HeatStep(P3Laplacian, temperatures, 0.1);

        Assert.Equal([0.1, 0.8, 0.1], viaContract.Select(value => Math.Round(value, 12)));
        for (var index = 0; index < viaEngine.Length; index++)
        {
            Assert.Equal(viaEngine[index], viaContract[index], 12);
        }
    }

    [Fact]
    public void GeneratorStep_MatchesU6MarkovChainStep()
    {
        IGenerator generator = new FiniteMarkovGenerator(2, (from, to) => from == to ? -1.0 : 1.0);
        double[] distribution = [1.0, 0.0];
        var l = generator.Rate(0, 0);
        var r = generator.Rate(0, 1);
        var u = generator.Rate(1, 0);
        var d = generator.Rate(1, 1);
        Assert.Equal(0.0, l + r);
        Assert.Equal(0.0, u + d);

        var step = DifferentialModels.GeneratorStep(generator, distribution, 0.1);
        Assert.Equal(0.9, step[0], 12);
        Assert.Equal(0.1, step[1], 12);
        Assert.Equal(1.0, step[0] + step[1], 12);

        IMarkovChain<RealSemiring, double> chain = new TwoStateChain(0.9, 0.1);
        var viaEngine = MarkovChains.Step<RealSemiring, double>(chain, distribution);
        Assert.Equal(viaEngine[0], step[0], 12);
        Assert.Equal(viaEngine[1], step[1], 12);
    }

    private readonly struct RealSemiring : ISemiring<double>
    {
        public static double Zero => 0.0;

        public static double One => 1.0;

        public static double Add(double left, double right) => left + right;

        public static double Multiply(double left, double right) => left * right;
    }

    private sealed class TwoStateChain(double stay, double move) : IMarkovChain<RealSemiring, double>
    {
        public int StateCount => 2;

        public double Transition(int from, int to) => from == to ? stay : move;
    }
}

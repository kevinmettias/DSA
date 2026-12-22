using DSAExperimentation.Algorithms.Probability;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Tests.Algorithms.Probability;

// The Markov-chain engines over a real semiring: the two-state chain with a 1/2 and 1 rows
// converges to stationary [2/3, 1/3], and an absorbing two-state chain puts 1/2 of state 1's mass
// into state 0 after one step and 3/4 after two.
public sealed class MarkovChainTests
{
    [Fact]
    public void TwoStateChain_ConvergesToTheKnownStationaryDistribution()
    {
        var chain = new TwoStateChain();
        var stationary = MarkovChains.Stationary(chain, [1.0, 0.0], 100);

        Assert.Equal(2.0 / 3.0, stationary[0], 9);
        Assert.Equal(1.0 / 3.0, stationary[1], 9);
    }

    [Fact]
    public void AbsorbingChain_CarriesKnownMassToTheAbsorbingState()
    {
        var chain = new AbsorbingChain();

        Assert.Equal(0.5, MarkovChains.AbsorptionProbability(chain, [0.0, 1.0], 0, 1), 12);
        Assert.Equal(0.75, MarkovChains.AbsorptionProbability(chain, [0.0, 1.0], 0, 2), 12);
    }

    private readonly struct RealSemiring : ISemiring<double>
    {
        public static double Zero => 0.0;

        public static double One => 1.0;

        public static double Add(double left, double right) => left + right;

        public static double Multiply(double left, double right) => left * right;
    }

    private readonly struct TwoStateChain : IMarkovChain<RealSemiring, double>
    {
        public int StateCount => 2;

        public double Transition(int from, int to) => (from, to) switch
        {
            (0, 0) => 0.5,
            (0, 1) => 0.5,
            (1, 0) => 1.0,
            (1, 1) => 0.0,
            _ => throw new ArgumentOutOfRangeException(nameof(from)),
        };
    }

    private readonly struct AbsorbingChain : IMarkovChain<RealSemiring, double>
    {
        public int StateCount => 2;

        public double Transition(int from, int to) => (from, to) switch
        {
            (0, 0) => 1.0,
            (0, 1) => 0.0,
            (1, 0) => 0.5,
            (1, 1) => 0.5,
            _ => throw new ArgumentOutOfRangeException(nameof(from)),
        };
    }
}

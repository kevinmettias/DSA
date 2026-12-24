using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The Markov-chain engines over a real semiring: the two-state chain with a 1/2 and 1 rows
// converges to stationary [2/3, 1/3], and an absorbing two-state chain puts 1/2 of state 1's mass
// into state 0 after one step and 3/4 after two.
public sealed class MarkovChainTests
{
    [Fact]
    public void TwoStateChain_ConvergesToTheKnownStationaryDistribution()
    {
        var chain = new TwoStateChain();
        var stationary = MarkovChains.Stationary(chain);

        Assert.Equal(2.0 / 3.0, stationary[0], 12);
        Assert.Equal(1.0 / 3.0, stationary[1], 12);
        Assert.Equal(stationary[0], MarkovChains.After(chain, [1.0, 0.0], 100)[0], 9);
    }

    // A chain that alternates is after any number of steps in one state or the other, and spends half its time in each.
    [Fact]
    public void AlternatingChain_HasAStationaryDistributionThatItNeverApproaches()
    {
        var chain = new TableChain([[0, 1], [1, 0]]);

        Assert.Equal([0.5, 0.5], MarkovChains.Stationary(chain));
        Assert.Equal([1.0, 0.0], MarkovChains.After(chain, [1.0, 0.0], 100));
    }

    // The first state is left for good. The walk on the other three is balanced when each share times the chance of a
    // step to the right equals the next share times the chance of a step to the left: 1 : 4 : 2.
    [Fact]
    public void StatesThatAreLeftForGood_HaveNoShare()
    {
        var shares = MarkovChains.Stationary(new TableChain(
            [[0.5, 0.25, 0, 0.25], [0, 0, 1, 0], [0, 0.25, 0.5, 0.25], [0, 0, 0.5, 0.5]]));

        Assert.Equal(0.0, shares[0]);
        Assert.Equal(1.0 / 7.0, shares[1], 12);
        Assert.Equal(4.0 / 7.0, shares[2], 12);
        Assert.Equal(2.0 / 7.0, shares[3], 12);
    }

    [Fact]
    public void Stationary_OfAChainWithTwoTraps_OrRowsThatAreNoProbabilities_IsRefused()
    {
        Assert.Throws<InvalidOperationException>(() => MarkovChains.Stationary(new TableChain([[1, 0], [0, 1]])));
        Assert.Throws<ArgumentException>(() => MarkovChains.Stationary(new TableChain([[0.5, 0.4], [0, 1]])));
        Assert.Throws<ArgumentException>(() => MarkovChains.Stationary(new TableChain([[double.NaN, 1], [0, 1]])));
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

    private sealed class TableChain(double[][] rows) : IMarkovChain<RealSemiring, double>
    {
        public int StateCount => rows.Length;

        public double Transition(int from, int to) => rows[from][to];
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

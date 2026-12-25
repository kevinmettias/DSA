using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Operations.Semirings;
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

    // A chain that can list the transitions out of a state reaches every engine, not only one step, and
    // pays for the transitions it has: three steps along a path of 64 states read three times its 63
    // transitions, where a chain that can only be asked about pairs would be asked 3 x 4,096 times. The
    // mass arrives where the path leads, which is the same answer the dense reading gives.
    [Fact]
    public void AChainThatListsItsTransitions_IteratesWithoutBeingAskedAboutEveryPair()
    {
        const int states = 64;
        const int steps = 3;
        var transitions = new List<(double Weight, int Target)>[states];

        for (var state = 0; state < states; state++)
        {
            transitions[state] = state + 1 < states ? [(1.0, state + 1)] : [];
        }

        var start = new double[states];
        start[0] = 1.0;
        var reads = new int[1];
        var counted = new CountingTransitions(transitions, reads);
        var after = MarkovChains.After<FloatingPlusTimes<double>, double, CountingEdges, CountingTransitions>(counted, start, steps);

        Assert.Equal(1.0, after[steps]);
        Assert.Equal(1.0, start[0]);
        Assert.Equal(steps * (states - 1), reads[0]);
        Assert.Equal(
            1.0,
            MarkovChains.AbsorptionProbability<FloatingPlusTimes<double>, double, CountingEdges, CountingTransitions>(
                counted, start, steps, steps));
    }

    // One state's transitions, counting how often one is read, so the test can say what the iteration costs.
    private readonly struct CountingEdges(List<(double Weight, int Target)> transitions, int[] reads)
        : IEdges<int, double>
    {
        public int Count => transitions.Count;

        public (double Data, int Target) Get(int index)
        {
            reads[0]++;

            return (transitions[index].Weight, transitions[index].Target);
        }
    }

    private readonly struct CountingTransitions(List<(double Weight, int Target)>[] transitions, int[] reads)
        : IWeightedSuccessors<int, CountingEdges, double>
    {
        public CountingEdges Successors(int state) => new(transitions[state], reads);
    }

    private sealed class TableChain(double[][] rows) : IMarkovChain<FloatingPlusTimes<double>, double>
    {
        public int StateCount => rows.Length;

        public double Transition(int from, int to) => rows[from][to];
    }

    private readonly struct TwoStateChain : IMarkovChain<FloatingPlusTimes<double>, double>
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

    private readonly struct AbsorbingChain : IMarkovChain<FloatingPlusTimes<double>, double>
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

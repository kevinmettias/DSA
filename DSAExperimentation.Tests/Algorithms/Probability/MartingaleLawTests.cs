using DSAExperimentation.Algorithms.Probability;
using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Tests.Algorithms.Probability;

// A two-step symmetric binomial martingale (random walk with ±1 increments): the conditional
// expectation equals the current value on every history, and stopping at the first hit of 1 or at
// the two-step horizon has stopped expectation equal to the initial value 0.
public sealed class MartingaleLawTests
{
    private static readonly BinomialFiltration Filtration = new();
    private static readonly RandomWalk Walk = new();

    [Fact]
    public void RandomWalk_IsAMartingaleOnTheBinomialFiltration() =>
        Assert.True(Martingales.IsMartingale(Filtration, Walk));

    [Fact]
    public void OptionalStopping_AtHitOfOneOrHorizon_EqualsTheInitialValue()
    {
        var stopped = Martingales.OptionalStoppingValue(Filtration, Walk, (time, atom) => time == 1 && atom == 1);

        Assert.Equal(0.0, stopped, 12);
        Assert.Equal(0.0, Walk.ValueAt(0, 0));
    }

    private readonly struct BinomialFiltration : IFiniteFiltration<int>
    {
        public int TimeCount => 3;

        public int Root => 0;

        public IReadOnlyList<int> ChildrenOf(int atom) => atom switch
        {
            0 => [1, 2],
            1 => [3, 4],
            2 => [5, 6],
            _ => [],
        };

        public double TransitionProbability(int atom, int child) => 0.5;
    }

    private readonly struct RandomWalk : IMartingale<int, double>
    {
        public double ValueAt(int time, int atom) => atom switch
        {
            0 => 0,
            1 => 1,
            2 => -1,
            3 => 2,
            4 => 0,
            5 => 0,
            6 => -2,
            _ => throw new ArgumentOutOfRangeException(nameof(atom)),
        };
    }
}

using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class BuchiAutomatonTests
{
    [Fact]
    public void BuchiAutomaton_AcceptsUltimatelyPeriodicWords()
    {
        var buchi = new BuchiAutomaton(2, 0, new HashSet<int> { 1 }, (state, symbol) => symbol == 'a' ? 1 : 0);
        Assert.True(buchi.AcceptsUltimatelyPeriodic("", "a"));
        Assert.False(buchi.AcceptsUltimatelyPeriodic("", "b"));
    }

    [Fact]
    public void AcceptsUltimatelyPeriodic_TheAcceptingStateIsLeftForGood_Rejects()
    {
        var buchi = new BuchiAutomaton(3, 0, new HashSet<int> { 1 }, (state, _) => Math.Min(state + 1, 2));

        Assert.False(buchi.AcceptsUltimatelyPeriodic("", "a"));
    }

    [Fact]
    public void AcceptsUltimatelyPeriodic_TheAcceptingStateTakesSeveralCyclesToReach_Accepts()
    {
        var buchi = new BuchiAutomaton(3, 0, new HashSet<int> { 2 }, (state, _) => (state + 1) % 3);

        Assert.True(buchi.AcceptsUltimatelyPeriodic("", "a"));
    }

    [Fact]
    public void AcceptsUltimatelyPeriodic_AnEmptyCycle_IsNoInfiniteWord()
    {
        var buchi = new BuchiAutomaton(1, 0, new HashSet<int> { 0 }, (state, _) => state);

        Assert.Throws<ArgumentException>(() => buchi.AcceptsUltimatelyPeriodic("a", ""));
    }

    // Any run settles into its loop within as many cycles as there are states, and repeats it within as many again.
    [Fact]
    public void AcceptsUltimatelyPeriodic_RandomAutomata_AgreesWithALongRun()
    {
        var random = new Random(20261223);
        for (var round = 0; round < 1_000; round++)
        {
            var stateCount = random.Next(1, 7);
            var table = Enumerable.Range(0, stateCount * 2).Select(_ => random.Next(stateCount)).ToArray();
            var accepting = Enumerable.Range(0, stateCount).Where(_ => random.Next(3) == 0).ToHashSet();
            int Next(int state, char symbol) => table[(state * 2) + (symbol - 'a')];
            var prefix = Word(random, random.Next(0, 4));
            var cycle = Word(random, random.Next(1, 4));
            var settled = (prefix + string.Concat(Enumerable.Repeat(cycle, stateCount))).Aggregate(0, Next);
            var recurring = new HashSet<int>();
            foreach (var symbol in string.Concat(Enumerable.Repeat(cycle, stateCount)))
            {
                settled = Next(settled, symbol);
                recurring.Add(settled);
            }

            Assert.Equal(
                recurring.Overlaps(accepting),
                new BuchiAutomaton(stateCount, 0, accepting, Next).AcceptsUltimatelyPeriodic(prefix, cycle));
        }
    }

    private static string Word(Random random, int length) =>
        string.Concat(Enumerable.Range(0, length).Select(_ => (char)('a' + random.Next(2))));
}

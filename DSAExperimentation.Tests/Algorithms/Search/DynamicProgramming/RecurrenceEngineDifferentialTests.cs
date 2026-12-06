using DSAExperimentation.Algorithms.Search.DynamicProgramming;

namespace DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming;

// The review's dependency-evaluation models (its dynamic-programming section): a recurrence over a
// dependency DAG can be evaluated demand-driven through a hash cache, demand-driven through a dense
// array, or bottom-up in dependency order, and the three engines must agree with the recurrence's own
// plain recursive definition. The graphs are seeded: each state depends on a random subset of the
// states below it, which the ascending tabulation order satisfies and the memoizers resolve in any
// order; a state with no dependency is its base value.
public sealed partial class RecurrenceEngineDifferentialTests
{
    private const int TrialCount = 50;

    [Fact]
    public void EveryEngine_MatchesThePlainRecursionOnRandomDependencyGraphs()
    {
        var random = new Random(424242);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var recurrence = RandomRecurrence(random);
            var stateCount = recurrence.StateCount;
            var results = Tabulation.Fill(stateCount, recurrence);

            for (var state = 0; state < stateCount; state++)
            {
                Assert.Equal(PlainValue(recurrence, state), results[state]);
            }

            Assert.Equal(PlainValue(recurrence, stateCount - 1), Memoizer.Memoize(stateCount - 1, recurrence));
            Assert.Equal(PlainValue(recurrence, stateCount - 1), DenseMemoizer.Memoize(stateCount - 1, stateCount, recurrence));
        }
    }

    // The recurrence's own definition, read recursively with no cache: the oracle the engines are
    // checked against. The graphs are acyclic by construction, so the recursion terminates.
    private static long PlainValue(SumRecurrence recurrence, int state)
    {
        var total = recurrence.BaseOf(state);

        foreach (var child in recurrence.ChildrenOf(state))
        {
            total += PlainValue(recurrence, child);
        }

        return total;
    }

    private static SumRecurrence RandomRecurrence(Random random)
    {
        var stateCount = random.Next(3, 9);
        var bases = new long[stateCount];
        var children = new int[stateCount][];

        for (var state = 0; state < stateCount; state++)
        {
            bases[state] = random.Next(1, 10);

            var ofState = new List<int>();

            for (var earlier = 0; earlier < state; earlier++)
            {
                if (random.Next(3) == 0)
                {
                    ofState.Add(earlier);
                }
            }

            children[state] = [.. ofState];
        }

        return new SumRecurrence(bases, children);
    }

    // Sum of a state's base value and its children's results, recursing only through the recursion it
    // is handed, as the contract requires.
    private readonly struct SumRecurrence(long[] bases, int[][] children) : IRecurrence<int, long>
    {
        public int StateCount => bases.Length;

        public long BaseOf(int state) => bases[state];

        public int[] ChildrenOf(int state) => children[state];

        public long Replay(int state, IRecurrence<int, long> rest)
        {
            var total = bases[state];

            foreach (var child in children[state])
            {
                total += rest.Replay(child, rest);
            }

            return total;
        }
    }
}

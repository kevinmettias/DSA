using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;
using BoundedAlways = DSAExperimentation.Algorithms.Search.GameSearch.BoundedTranspositionTable<(int, int), int, DSAExperimentation.DataStructures.Graphs.Properties.StructuralIdentity<(int, int)>, DSAExperimentation.Algorithms.Search.GameSearch.AlwaysReplace>;
using BoundedDeeper = DSAExperimentation.Algorithms.Search.GameSearch.BoundedTranspositionTable<(int, int), int, DSAExperimentation.DataStructures.Graphs.Properties.StructuralIdentity<(int, int)>, DSAExperimentation.Algorithms.Search.GameSearch.DeeperReplaces>;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The bounded table (program S, R5) of four slots, so that positions evict one another constantly: under
// both replacement policies and both cutoff rules the depth-limited search finds plain negamax's value at
// every depth, as it does with no table, and iterative deepening reaches the same value - a policy decides
// only what is remembered.
public sealed partial class GameTreeSearchTests
{
    private const int TinySlotBits = 2;

    [Fact]
    public void ABoundedTable_UnderEitherReplacement_FindsPlainNegamaxsValue_AtEveryDepth()
    {
        var random = new Random(Seed + 3);

        for (var trial = 0; trial < Rows; trial++)
        {
            var (game, start, length) = RandomRow(random);

            for (var depth = 0; depth <= length; depth++)
            {
                var expected = Negamax.ValueToDepth<EndPickGame, ZeroEvaluation<(int, int)>, (int, int), int>(game, Evaluation, start, depth);

                Assert.Equal(expected, Value<AlphaBetaCutoff<int>, BoundedAlways>(game, new(TinySlotBits), start, depth));
                Assert.Equal(expected, Value<AlphaBetaCutoff<int>, BoundedDeeper>(game, new(TinySlotBits), start, depth));
                Assert.Equal(expected, Value<NoCutoff<int>, BoundedAlways>(game, new(TinySlotBits), start, depth));
            }
        }
    }

    [Fact]
    public void IterativeDeepening_WithABoundedTable_ReachesTheSameValue()
    {
        var random = new Random(Seed + 4);

        for (var trial = 0; trial < Rows; trial++)
        {
            var (game, start, length) = RandomRow(random, shortest: 1);
            var expected = Negamax.ValueToDepth<EndPickGame, ZeroEvaluation<(int, int)>, (int, int), int>(game, Evaluation, start, length);

            Assert.Equal(expected, Deepen<AlphaBetaCutoff<int>, BoundedDeeper>(game, new(TinySlotBits), start, length));
        }
    }
}

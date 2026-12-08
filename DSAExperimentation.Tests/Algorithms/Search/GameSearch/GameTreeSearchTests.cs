using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Domain.Mathematics.GameTheory;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The depth-limited search as a public strategy surface (program S, S6). On random end-pick rows, at every
// depth from none to the row's length, every combination of cutoff rule (none, alpha-beta) and transposition
// table (none, a dictionary, a property map) finds the value plain negamax finds to that depth - including
// the combinations no public entry point reached before, plain negamax with a table and alpha-beta with a
// property-map table - and iterative deepening reaches the same value under each. A property-map table
// cleared between games is reused across them.
public sealed partial class GameTreeSearchTests
{
    private const int Seed = 2026;
    private const int Rows = 60;
    private const int LongestRow = 9;

    private static readonly ZeroEvaluation<(int, int)> Evaluation = default;
    private static readonly MoveNumberOrder<(int, int)> Ordering = default;

    [Fact]
    public void EveryCutoffAndTable_FindsPlainNegamaxsValue_AtEveryDepth()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Rows; trial++)
        {
            var (game, start, length) = RandomRow(random);

            for (var depth = 0; depth <= length; depth++)
            {
                var expected = Negamax.ValueToDepth<EndPickGame, ZeroEvaluation<(int, int)>, (int, int), int>(game, Evaluation, start, depth);

                Assert.Equal(expected, Value<NoCutoff<int>, NoTranspositions<(int, int), int>>(game, default, start, depth));
                Assert.Equal(expected, Value<NoCutoff<int>, TranspositionTable<(int, int), int>>(game, new(), start, depth));
                Assert.Equal(expected, Value<NoCutoff<int>, MapTable>(game, new(new()), start, depth));
                Assert.Equal(expected, Value<AlphaBetaCutoff<int>, NoTranspositions<(int, int), int>>(game, default, start, depth));
                Assert.Equal(expected, Value<AlphaBetaCutoff<int>, TranspositionTable<(int, int), int>>(game, new(), start, depth));
                Assert.Equal(expected, Value<AlphaBetaCutoff<int>, MapTable>(game, new(new()), start, depth));
            }
        }
    }

    [Fact]
    public void IterativeDeepening_UnderEveryCutoffAndTable_ReachesTheSameValue()
    {
        var random = new Random(Seed + 1);

        for (var trial = 0; trial < Rows; trial++)
        {
            var (game, start, length) = RandomRow(random, shortest: 1);
            var depth = length;
            var expected = Negamax.ValueToDepth<EndPickGame, ZeroEvaluation<(int, int)>, (int, int), int>(game, Evaluation, start, depth);

            Assert.Equal(expected, Deepen<NoCutoff<int>, NoTranspositions<(int, int), int>>(game, default, start, depth));
            Assert.Equal(expected, Deepen<NoCutoff<int>, MapTable>(game, new(new()), start, depth));
            Assert.Equal(expected, Deepen<AlphaBetaCutoff<int>, TranspositionTable<(int, int), int>>(game, new(), start, depth));
        }
    }

    [Fact]
    public void APropertyMapTable_ClearedBetweenGames_IsReusedAcrossThem()
    {
        var random = new Random(Seed + 2);
        var entries = new HashVertexMap<(int, int), TableEntry<int>>();
        var table = new MapTable(entries);

        for (var trial = 0; trial < Rows; trial++)
        {
            var (game, start, length) = RandomRow(random);
            entries.Clear();

            Assert.Equal(
                Negamax.ValueToDepth<EndPickGame, ZeroEvaluation<(int, int)>, (int, int), int>(game, Evaluation, start, length),
                Value<AlphaBetaCutoff<int>, MapTable>(game, table, start, length));
        }
    }

    [Fact]
    public void Deepening_FromAFinishedGame_OrToNoDepth_IsRefused()
    {
        var game = new EndPickGame([]);

        Assert.Throws<ArgumentException>(() => Deepen<AlphaBetaCutoff<int>, NoTranspositions<(int, int), int>>(game, default, (0, -1), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Deepen<AlphaBetaCutoff<int>, NoTranspositions<(int, int), int>>(new EndPickGame([1]), default, (0, 0), 0));
    }

    private static int Value<TCutoff, TTable>(EndPickGame game, TTable table, (int, int) start, int depth)
        where TCutoff : struct, ICutoffRule<int>
        where TTable : struct, ITranspositionTable<(int, int), int> =>
        GameTreeSearch.Value<EndPickGame, ZeroEvaluation<(int, int)>, MoveNumberOrder<(int, int)>, TCutoff, TTable, (int, int), int>(
            game, Evaluation, Ordering, table, start, depth);

    private static int Deepen<TCutoff, TTable>(EndPickGame game, TTable table, (int, int) start, int depth)
        where TCutoff : struct, ICutoffRule<int>
        where TTable : struct, ITranspositionTable<(int, int), int> =>
        GameTreeSearch.BestMoveByDeepening<EndPickGame, ZeroEvaluation<(int, int)>, MoveNumberOrder<(int, int)>, TCutoff, TTable, (int, int), int>(
            game, Evaluation, Ordering, table, start, depth).Value;

    private static (EndPickGame Game, (int, int) Start, int Length) RandomRow(Random random, int shortest = 0)
    {
        var row = Enumerable.Range(0, random.Next(shortest, LongestRow + 1)).Select(_ => random.Next(-20, 21)).ToArray();
        return (new EndPickGame(row), (0, row.Length - 1), row.Length);
    }

    private readonly struct MapTable(HashVertexMap<(int, int), TableEntry<int>> entries)
        : ITranspositionTable<(int, int), int>
    {
        private readonly PropertyMapTranspositionTable<(int, int), int, HashVertexMap<(int, int), TableEntry<int>>> _table = new(entries);

        public bool TryRecall((int, int) state, out TableEntry<int> entry) => _table.TryRecall(state, out entry);

        public void Remember((int, int) state, TableEntry<int> entry) => _table.Remember(state, entry);
    }
}

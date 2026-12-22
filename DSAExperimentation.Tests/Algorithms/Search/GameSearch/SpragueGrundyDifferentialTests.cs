using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The review's impartial-game capability checked on seeded acyclic games: positions 0..n-1 with random
// edges strictly upward, so the options form a DAG and Grundy numbers are well defined. The engine,
// which finds each position's number once through its memo, must equal the reference computed in
// reverse order as the mex of the successors' numbers - the definition itself, with its own mex and no
// recursion.
public sealed partial class SpragueGrundyDifferentialTests
{
    private const int TrialCount = 200;

    [Fact]
    public void Number_AgreesWithTheReverseOrderMexOnRandomAcyclicGames()
    {
        var random = new Random(975310);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var edges = RandomDag(random);
            var game = new DagGame(edges);
            var expected = ReverseOrderGrundy(edges);

            for (var start = 0; start < edges.Length; start++)
            {
                Assert.Equal(expected[start], SpragueGrundy.Number(game, start));
            }
        }
    }

    private static int[][] RandomDag(Random random)
    {
        var edges = new int[random.Next(1, 9)][];

        for (var position = 0; position < edges.Length; position++)
        {
            edges[position] =
            [
                .. Enumerable.Range(position + 1, edges.Length - position - 1)
                    .Where(_ => random.Next(3) == 0),
            ];
        }

        return edges;
    }

    // The definition applied from the leaves backward: the mex of each position's successors' numbers.
    private static int[] ReverseOrderGrundy(int[][] edges)
    {
        var numbers = new int[edges.Length];

        for (var position = edges.Length - 1; position >= 0; position--)
        {
            var seen = new bool[edges[position].Length + 1];

            foreach (var successor in edges[position])
            {
                // A successor's number can exceed this position's move count; only numbers a mex can
                // be below matter here, and none of them is above the move count.
                if (numbers[successor] < seen.Length)
                {
                    seen[numbers[successor]] = true;
                }
            }

            numbers[position] = Array.IndexOf(seen, false);
        }

        return numbers;
    }

    private readonly struct DagGame(int[][] edges) : IImpartialGame<int>
    {
        public int MoveCount(int state) => edges[state].Length;

        public int Next(int state, int move) => edges[state][move];
    }
}

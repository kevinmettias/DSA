using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Algorithms.Search.GameSearch;

using Moves = DSAExperimentation.Algorithms.Search.GameSearch.TransitionChildren<int, DSAExperimentation.Tests.Algorithms.Search.GameSearch.TransitionSuccessorsTests.StepOrDouble>;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The adapter's claim is reuse: graph algorithms run over game positions unchanged. The fewest moves to
// every position of a step-or-double game come from the library's breadth-first reduce over the adapter
// and must match a breadth-first search written against the game directly; Tarjan over a modular game
// whose "add one" move cycles through every position finds a single component.
public sealed class TransitionSuccessorsTests
{
    private const int Limit = 100;
    private const int Modulus = 12;

    [Fact]
    public void BreadthFirstReduce_OverAGame_GivesTheFewestMovesToEveryPosition()
    {
        var game = new StepOrDouble();
        var distances = new HashVertexMap<int, int>();

        _ = Reduce.Graph<
            TransitionSuccessors<int, StepOrDouble>, int, Moves, NaturalChildOrder<int, Moves>, Moves,
            BreadthFirstReduceOrder<int>, VertexMapDistanceAlgebra<int, HashVertexMap<int, int>>,
            HashVertexMap<int, int>, HashVertexSet<int>>(
            new TransitionSuccessors<int, StepOrDouble>(game), 1, distances, new HashVertexSet<int>());

        Assert.Equal(DirectBreadthFirst(game, 1), distances.Values);
    }

    [Fact]
    public void Tarjan_OverACyclingGame_FindsOneComponent()
    {
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, Modulus)]);

        var components = StronglyConnectedComponents.Tarjan<
            TransitionSuccessors<int, AddOrDoubleModulo>, ArrayVertices<int>, int, TransitionChildren<int, AddOrDoubleModulo>>(
            new TransitionSuccessors<int, AddOrDoubleModulo>(new AddOrDoubleModulo()), universe);

        Assert.Single(components);
        Assert.Equal(Enumerable.Range(0, Modulus), components[0].Order());
    }

    private static Dictionary<int, int> DirectBreadthFirst(StepOrDouble game, int start)
    {
        var distances = new Dictionary<int, int> { [start] = 0 };
        var pending = new Queue<int>([start]);

        while (pending.TryDequeue(out var position))
        {
            for (var move = 0; move < game.MoveCount(position); move++)
            {
                var next = game.Next(position, move);
                if (distances.TryAdd(next, distances[position] + 1))
                {
                    pending.Enqueue(next);
                }
            }
        }

        return distances;
    }

    // From n: step to n + 1 or double to 2n, never past the limit.
    internal readonly struct StepOrDouble : ITransition<int>
    {
        public int MoveCount(int state) => state * 2 <= Limit ? 2 : state + 1 <= Limit ? 1 : 0;

        public int Next(int state, int move) => move == 0 ? state + 1 : state * 2;
    }

    // Modulo the modulus: add one or double; adding one alone visits every residue.
    internal readonly struct AddOrDoubleModulo : ITransition<int>
    {
        public int MoveCount(int state) => 2;

        public int Next(int state, int move) => move == 0 ? (state + 1) % Modulus : state * 2 % Modulus;
    }
}

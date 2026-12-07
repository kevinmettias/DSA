using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.States;

namespace DSAExperimentation.Tests.DataStructures.Graphs.States;

// The state space split by what its readers need (round 7, G4). A space that states only its moves is
// searched through StateSpaceSuccessors with no numbering, and reaches exactly what a hand-written
// breadth-first search over the same moves reaches; a space that only numbers its states is ranked
// through StateSpaceVertices with no moves. IStateSpace is both, as StateGraph needs.
public sealed class StateSpaceCapabilitiesTests
{
    private const long Modulus = 1009;
    private const long Start = 1;

    [Fact]
    public void MovesOnlySpace_IsSearchedWithoutANumbering()
    {
        var successors = new StateSpaceSuccessors<long, DoubleOrStep, EveryState<long>>(default, default);

        var entered = Reduce.Graph<
            StateSpaceSuccessors<long, DoubleOrStep, EveryState<long>>, long, StateChildren<long>,
            BreadthFirstReduceOrder<long>, Recording, List<long>, HashVertexSet<long>>(
            successors, Start, [], new HashVertexSet<long>());

        var expected = HandBreadthFirst(Start);

        Assert.Equal(expected.Count, entered.Count);
        Assert.Equal(expected.Order(), entered.Order());
    }

    [Fact]
    public void MovesOnlySpace_SuccessorsAreItsMovesInOrder()
    {
        var children = new StateSpaceSuccessors<long, DoubleOrStep, EveryState<long>>(default, default).Successors(600);

        Assert.Equal(2, children.Count);
        Assert.Equal(1200 % Modulus, children.Get(0));
        Assert.Equal(607, children.Get(1));
    }

    [Fact]
    public void NumberingOnlySpace_IsRankedWithoutMoves()
    {
        var vertices = new StateSpaceVertices<string, Named, EveryState<string>>(default, default);

        Assert.Equal(Named.Count, vertices.Count);
        Assert.Equal(3, vertices.IndexOf("s3"));
        Assert.Equal("s4", vertices.VertexAt(4));
        Assert.Equal(-1, vertices.IndexOf("absent"));
    }

    private static List<long> HandBreadthFirst(long start)
    {
        var seen = new HashSet<long> { start };
        var queue = new Queue<long>([start]);
        var order = new List<long>();

        while (queue.TryDequeue(out var state))
        {
            order.Add(state);

            foreach (var next in new[] { state * 2 % Modulus, (state + 7) % Modulus })
            {
                if (seen.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return order;
    }

    // Moves only: double it or add seven, modulo a prime. It never says how many states it has.
    private readonly struct DoubleOrStep : IStateTransitions<long>
    {
        public int MaxSuccessors => 2;

        public int WriteSuccessors(long state, Span<long> successors)
        {
            successors[0] = state * 2 % Modulus;
            successors[1] = (state + 7) % Modulus;

            return 2;
        }
    }

    // A numbering only: five named states and no moves.
    private readonly struct Named : IStateUniverse<string>
    {
        public const int Count = 5;

        public int StateCount => Count;

        public string StateAt(int index) => $"s{index}";
    }

    private readonly struct Recording : IReduceAlgebra<long, List<long>>
    {
        public static List<long> Seed => [];

        public static List<long> Enter(List<long> state, long node, int depth)
        {
            state.Add(node);
            return state;
        }
    }
}

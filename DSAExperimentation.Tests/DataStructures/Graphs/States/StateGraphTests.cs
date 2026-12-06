using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.States;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.DataStructures.Graphs.States;

// The state graph over a six-state ring, where a move steps one place either way, with and without
// a filter that leaves state 3 out.
public sealed partial class StateGraphTests
{
    private const int RingSize = 6;
    private const int LeftOut = 3;

    [Fact]
    public void Count_IsEveryStateTheFilterKeeps()
        => Assert.Equal(RingSize - 1, StateGraph<int>.Build(new Ring(), new AllBut(LeftOut)).Count);

    [Fact]
    public void Count_WithEveryState_IsTheWholeSpace()
        => Assert.Equal(RingSize, StateGraph<int>.Build(new Ring(), new EveryState<int>()).Count);

    [Fact]
    public void TryGetNode_StateTheFilterLeftOut_FindsNothing()
        => Assert.False(StateGraph<int>.Build(new Ring(), new AllBut(LeftOut)).TryGetNode(LeftOut, out _));

    [Fact]
    public void TryGetNode_StateOutsideTheSpace_FindsNothing()
        => Assert.False(StateGraph<int>.Build(new Ring(), new EveryState<int>()).TryGetNode(RingSize, out _));

    // State 0's moves are 1 and 5, in the order the ring writes them.
    [Fact]
    public void Build_JoinsAStateToItsSuccessorsInTheSpacesOrder()
    {
        var graph = StateGraph<int>.Build(new Ring(), new EveryState<int>());

        Assert.True(graph.TryGetNode(0, out var zero));
        Assert.Equal([1, 5], zero.Successors.Select(successor => successor.State));
    }

    // State 2's moves are 3, which the filter left out, and 1.
    [Fact]
    public void Build_LeavesOutASuccessorTheFilterLeftOut()
    {
        var graph = StateGraph<int>.Build(new Ring(), new AllBut(LeftOut));

        Assert.True(graph.TryGetNode(2, out var two));
        Assert.Equal([1], two.Successors.Select(successor => successor.State));
    }

    // The comparer a caller passes is the identity the map files states under; with an
    // identity-equivalent comparer the graph answers what the default build answers.
    [Fact]
    public void Build_WithAComparer_AnswersWhatTheDefaultBuildAnswers()
    {
        var graph = StateGraph<int>.Build(new Ring(), new AllBut(LeftOut), EqualityComparer<int>.Default);

        Assert.Equal(RingSize - 1, graph.Count);
        Assert.True(graph.TryGetNode(0, out var zero));
        Assert.Equal([1, 5], zero.Successors.Select(successor => successor.State));
    }

    // Successors are nodes of the same graph, so a walk reaches the state it left from.
    [Fact]
    public void Build_JoinsNodesToEachOtherNotToCopies()
    {
        var graph = StateGraph<int>.Build(new Ring(), new EveryState<int>());

        Assert.True(graph.TryGetNode(0, out var zero));
        Assert.Same(zero, zero.Successors[0].Successors.Single(successor => successor.State == 0));
    }

    // The value-vertex arm answers the same questions the graph does, over the same ring and filter:
    // StateSpaceVertices numbers exactly the states the filter keeps, StateSpaceSuccessors writes a
    // state's kept moves into the one buffer the space sizes, and DenseVertexSet keys its visited set
    // by each state's rank. The node walk's answers are the control.
    [Fact]
    public void StateSpaceVertices_RankEveryKeptStateAndNoOther()
    {
        var universe = new StateSpaceVertices<int, Ring, AllBut>(new Ring(), new AllBut(LeftOut));

        Assert.Equal(RingSize - 1, universe.Count);
        Assert.Equal([0, 1, 2, 4, 5], Enumerable.Range(0, universe.Count).Select(universe.VertexAt));
        Assert.Equal(-1, universe.IndexOf(LeftOut));
        Assert.All(Enumerable.Range(0, universe.Count), rank => Assert.Equal(rank, universe.IndexOf(universe.VertexAt(rank))));
    }

    [Fact]
    public void StateSpaceVertices_WithAComparer_RanksEveryKeptState()
    {
        var universe = new StateSpaceVertices<int, Ring, AllBut>(
            new Ring(), new AllBut(LeftOut), EqualityComparer<int>.Default);

        Assert.Equal(RingSize - 1, universe.Count);
        Assert.Equal(-1, universe.IndexOf(LeftOut));
        Assert.All(Enumerable.Range(0, universe.Count), rank => Assert.Equal(rank, universe.IndexOf(universe.VertexAt(rank))));
    }

    [Fact]
    public void StateSpaceVertices_WithEveryState_IsTheWholeSpace()
        => Assert.Equal(RingSize, new StateSpaceVertices<int, Ring, EveryState<int>>(new Ring(), new EveryState<int>()).Count);

    // State 2's moves are 3, which the filter left out, and 1: the value-vertex view drops the same
    // successor StateGraph leaves out, in the order the space writes them.
    [Fact]
    public void StateSpaceSuccessors_LeavesOutASuccessorTheFilterLeftOut()
    {
        var children = new StateSpaceSuccessors<int, Ring, AllBut>(new Ring(), new AllBut(LeftOut)).Successors(2);

        Assert.Equal([1], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void StateSpaceSuccessors_AreTheKeptSuccessorsInTheSpacesOrder()
    {
        var children = new StateSpaceSuccessors<int, Ring, EveryState<int>>(new Ring(), new EveryState<int>()).Successors(0);

        Assert.Equal([1, 5], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    // The early-stopping search over the universe answers what the node walk answers on the ring, and
    // the map search agrees state by state; the state the filter left out is in neither map, since a
    // walk that read it would leave the dense universe at rank -1 rather than answer.
    [Fact]
    public void StateSpaceTo_AnswersWhatTheNodeWalkAnswers() => Assert.Equal(NodeWalkTo(), UniverseWalkTo());

    [Fact]
    public void StateSpaceFrom_AnswersWhatTheNodeWalkAnswers() => Assert.Equal(NodeWalkFrom(), UniverseWalkFrom());

    private static int? NodeWalkTo()
    {
        var graph = StateGraph<int>.Build(new Ring(), new EveryState<int>());

        return BreadthFirstDistances.To<StateNode<int>, StateTopology<int>, ListChildren<StateNode<int>>>(
            NodeOf(graph, 0), NodeOf(graph, LeftOut));
    }

    private static int? UniverseWalkTo() =>
        BreadthFirstDistances.To<StateSpaceSuccessors<int, Ring, EveryState<int>>, StateSpaceVertices<int, Ring, EveryState<int>>, int, StateChildren<int>>(
            new StateSpaceSuccessors<int, Ring, EveryState<int>>(new Ring(), new EveryState<int>()),
            new StateSpaceVertices<int, Ring, EveryState<int>>(new Ring(), new EveryState<int>()),
            0,
            LeftOut);

    private static SortedDictionary<int, int> NodeWalkFrom()
    {
        var graph = StateGraph<int>.Build(new Ring(), new AllBut(LeftOut));
        var distances = BreadthFirstDistances.From<StateNode<int>, StateTopology<int>, ListChildren<StateNode<int>>>(NodeOf(graph, 0));

        return new SortedDictionary<int, int>(distances.ToDictionary(pair => pair.Key.State, pair => pair.Value));
    }

    private static SortedDictionary<int, int> UniverseWalkFrom() =>
        new(BreadthFirstDistances.From<StateSpaceSuccessors<int, Ring, AllBut>, StateSpaceVertices<int, Ring, AllBut>, int, StateChildren<int>>(
            new StateSpaceSuccessors<int, Ring, AllBut>(new Ring(), new AllBut(LeftOut)),
            new StateSpaceVertices<int, Ring, AllBut>(new Ring(), new AllBut(LeftOut)),
            0));

    private static StateNode<int> NodeOf(StateGraph<int> graph, int state)
    {
        if (graph.TryGetNode(state, out var node))
        {
            return node;
        }

        throw new InvalidOperationException($"The ring graph keeps no node for state {state}.");
    }

    // States 0 to RingSize - 1 around a ring, each one move from its two neighbours.
    private readonly struct Ring : IStateSpace<int>
    {
        public int StateCount => RingSize;

        public int MaxSuccessors => 2;

        public int StateAt(int index) => index;

        public int WriteSuccessors(int state, Span<int> successors)
        {
            successors[0] = (state + 1) % RingSize;
            successors[1] = (state + RingSize - 1) % RingSize;

            return 2;
        }
    }

    private readonly struct AllBut(int excluded) : IStateFilter<int>
    {
        public bool IsKept(int state) => state != excluded;
    }
}

using DSAExperimentation.DataStructures.Graphs.States;

namespace DSAExperimentation.Tests.DataStructures.Graphs.States;

public sealed partial class StateTopologyTests
{
    [Fact]
    public void GetChildren_AreTheNodesSuccessors()
    {
        var node = new StateNode<int>(0);
        var next = new StateNode<int>(1);
        node.Successors.Add(next);

        var children = StateTopology<int>.GetChildren(node);

        Assert.Equal(1, children.Count);
        Assert.Same(next, children.Get(0));
    }

    // The value-vertex successor witness answers the same children in the same order: the topology
    // lists a node's built successor list and the witness writes the space's own moves, and both read
    // the order IStateSpace.WriteSuccessors gives.
    [Fact]
    public void StateSpaceSuccessors_AnswersTheNodesChildrenInTheSpacesOrder() =>
        Assert.Equal(TopologyChildren(1), SpaceChildren(1));

    private static IEnumerable<int> TopologyChildren(int state)
    {
        var graph = StateGraph<int>.Build(new Increments(), new EveryState<int>());

        if (!graph.TryGetNode(state, out var node))
        {
            throw new InvalidOperationException($"The graph keeps no node for state {state}.");
        }

        var children = StateTopology<int>.GetChildren(node);

        return Enumerable.Range(0, children.Count).Select(index => children.Get(index).State);
    }

    private static IEnumerable<int> SpaceChildren(int state)
    {
        var children = new StateSpaceSuccessors<int, Increments, EveryState<int>>(new Increments(), new EveryState<int>()).Successors(state);

        return Enumerable.Range(0, children.Count).Select(children.Get);
    }

    // States 0, 1 and 2 on a line; a state moves to the next state and, from the first, the one after.
    private readonly struct Increments : IStateSpace<int>
    {
        public int StateCount => 3;

        public int MaxSuccessors => 2;

        public int StateAt(int index) => index;

        public int WriteSuccessors(int state, Span<int> successors)
        {
            if (state >= 2)
            {
                return 0;
            }

            successors[0] = state + 1;

            if (state > 0)
            {
                return 1;
            }

            successors[1] = state + 2;

            return 2;
        }
    }
}

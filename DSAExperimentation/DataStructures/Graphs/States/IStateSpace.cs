namespace DSAExperimentation.DataStructures.Graphs.States;

// A finite set of states and the moves between them, as a struct so StateGraph.Build's calls on it
// are direct and inline: a combination lock's wheel turns, a sliding puzzle's slides, a car's
// accelerate-and-reverse. The space numbers its states so the graph can enumerate them, and writes
// a state's successors into a buffer the builder owns, so no move allocates a list.
//
// This is the bounded, enumerable specialization of a state space, and since round 7 (G4) it is the
// two capabilities its readers need, named apart: IStateUniverse, the numbering, and
// IStateTransitions, the moves with their bound. StateGraph, which builds every node and every edge,
// needs both; StateSpaceSuccessors asks only for the moves and StateSpaceVertices only for the
// numbering. A search that needs the states one move away with no bound runs over a computed
// ISuccessors.
/// <summary>A finite set of states, numbered, and the moves that lead from one state to others.</summary>
/// <typeparam name="TState">One state of the space.</typeparam>
public interface IStateSpace<TState> : IStateUniverse<TState>, IStateTransitions<TState>
{
}

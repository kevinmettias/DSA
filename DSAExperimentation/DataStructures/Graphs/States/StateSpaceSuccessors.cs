namespace DSAExperimentation.DataStructures.Graphs.States;

// The state graph's value-vertex counterpart: the space's own WriteSuccessors answers what one state
// is one move from, written into one buffer sized from the space's MaxSuccessors and filtered by the
// same IStateFilter the graph keeps its nodes with, so the successors of a state are exactly the kept
// states the graph joins it to. No StateNode per state and no per-state successor list exist, and the
// successors are computed as the walk asks for them rather than read from a graph built beforehand.
//
// The view Successors returns reads the witness's one buffer, so it stays valid only until the next
// Successors call on the same witness: the breadth-first engine asks for one state's children, reads
// them, and only then asks the next state, which is the shape the buffer is for.
//
// It reads only the space's moves, so it takes any IStateTransitions, numbered or not.
/// <summary>The kept states one move away, read from a state space into the one buffer it sizes.</summary>
/// <typeparam name="TState">One state of the space.</typeparam>
/// <typeparam name="TSpace">The space, as a struct so its calls are direct.</typeparam>
/// <typeparam name="TFilter">The filter, as a struct so its calls are direct.</typeparam>
public readonly struct StateSpaceSuccessors<TState, TSpace, TFilter> : ISuccessors<TState, StateChildren<TState>>
    where TState : notnull
    where TSpace : struct, IStateTransitions<TState>
    where TFilter : struct, IStateFilter<TState>
{
    private readonly TSpace _space;

    private readonly TFilter _filter;

    private readonly TState[] _buffer;

    /// <summary>Witnesses a space's moves, keeping the buffer every state's successors are written into.</summary>
    /// <param name="space">The states and their moves.</param>
    /// <param name="filter">Which successor states the graph keeps.</param>
    public StateSpaceSuccessors(TSpace space, TFilter filter)
    {
        _space = space;
        _filter = filter;
        _buffer = new TState[space.MaxSuccessors];
    }

    /// <inheritdoc/>
    /// <remarks>The view reads this witness's one buffer, so it is valid until the next call on this witness.</remarks>
    public StateChildren<TState> Successors(TState vertex)
    {
        var count = _space.WriteSuccessors(vertex, _buffer);
        var kept = 0;

        for (var index = 0; index < count; index++)
        {
            if (_filter.IsKept(_buffer[index]))
            {
                _buffer[kept++] = _buffer[index];
            }
        }

        return new StateChildren<TState>(_buffer, kept);
    }
}

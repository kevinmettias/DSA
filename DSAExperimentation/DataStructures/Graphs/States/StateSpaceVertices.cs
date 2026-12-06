using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.States;

// The state graph's dense universe: the states a filter keeps, numbered once in the space's own order,
// so a walk's visited set is a bool array keyed by a state's rank and no node stands for a state. The
// space numbers its states (StateAt) without naming a state's index, so the rank table is built once
// here and a state's rank is then one lookup. A state the filter leaves out is not a vertex, exactly
// as StateGraph keeps no node for it, so IndexOf answers -1 for one.
/// <summary>The states a filter keeps, numbered once as a dense vertex universe.</summary>
/// <typeparam name="TState">One state of the space.</typeparam>
/// <typeparam name="TSpace">The space, as a struct so its calls are direct.</typeparam>
/// <typeparam name="TFilter">The filter, as a struct so its calls are direct.</typeparam>
public readonly struct StateSpaceVertices<TState, TSpace, TFilter> : IDenseVertices<TState>
    where TState : notnull
    where TSpace : struct, IStateSpace<TState>
    where TFilter : struct, IStateFilter<TState>
{
    private readonly TState[] _states;

    private readonly HashMap<TState, int> _ranks;

    /// <inheritdoc/>
    public int Count => _states.Length;

    /// <summary>Numbers the states of a space that a filter keeps, in the space's order.</summary>
    /// <param name="space">The states and their moves.</param>
    /// <param name="filter">Which states become vertices.</param>
    public StateSpaceVertices(TSpace space, TFilter filter)
        : this(space, filter, EqualityComparer<TState>.Default)
    {
    }

    /// <summary>
    /// Numbers the states of a space that a filter keeps, filing them under a caller-chosen state identity.
    /// </summary>
    /// <param name="space">The states and their moves.</param>
    /// <param name="filter">Which states become vertices.</param>
    /// <param name="comparer">The state identity the rank table files states under.</param>
    public StateSpaceVertices(TSpace space, TFilter filter, IEqualityComparer<TState> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);

        _ranks = new HashMap<TState, int>(comparer);
        var states = new List<TState>();

        for (var index = 0; index < space.StateCount; index++)
        {
            var state = space.StateAt(index);

            if (filter.IsKept(state))
            {
                _ranks.Set(state, states.Count);
                states.Add(state);
            }
        }

        _states = states.ToArray();
    }

    /// <inheritdoc/>
    public TState VertexAt(int index) => _states[index];

    /// <inheritdoc/>
    /// <remarks>A state the filter left out is not a vertex of the universe; this answers -1 for it.</remarks>
    public int IndexOf(TState vertex) => _ranks.TryGetValue(vertex, out var rank) ? rank : -1;
}

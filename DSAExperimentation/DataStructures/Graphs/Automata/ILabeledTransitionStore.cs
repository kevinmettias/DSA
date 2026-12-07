namespace DSAExperimentation.DataStructures.Graphs.Automata;

// The review's automata discussion (the architecture review of 2026-12-04) asks the structures to
// "share transition-store capabilities" while keeping their node layouts. P2.31 stated the lookup; this
// adds the construction half: the state a label leads to, created when it is absent. A builder generic
// over it can grow a trie and an automaton's trie portion through one loop, with each node class's own
// payload and links staying its own. States are notnull, as the lookup's are (round 8, H4).
/// <summary>A labeled-transition store: look a target up, or create it when the label leads nowhere.</summary>
/// <typeparam name="TState">A state, identified by value or by reference.</typeparam>
/// <typeparam name="TLabel">The label on a transition.</typeparam>
public interface ILabeledTransitionStore<TState, TLabel> : ILabeledTransitionLookup<TState, TLabel>
    where TState : notnull
{
    /// <summary>Finds the state a label leads to, adding a new state when the label leads nowhere.</summary>
    /// <param name="state">The state the transition starts at.</param>
    /// <param name="label">The label on the transition.</param>
    /// <returns>The existing or newly added target state.</returns>
    TState GetOrAddTargetFrom(TState state, TLabel label);
}

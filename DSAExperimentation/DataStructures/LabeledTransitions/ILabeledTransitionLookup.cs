namespace DSAExperimentation.DataStructures.LabeledTransitions;

// The review's automata discussion (the architecture review of 2026-12-04, its trie discussion)
// observes that a trie, a radix tree, Aho-Corasick, a suffix automaton and a DFA share
// labeled-transition capabilities while imposing different structural constraints, and asks for the
// shared capability rather than a shared node layout. This is the weakest one: from a state, the
// state a label leads to, or none. It promises no tree, no ordering, no fail links and no
// determinism beyond "one target per label or none".
//
// A walker that only steps labels takes this contract, so it runs over a trie's slot store and an
// automaton's map alike without naming either node class's other links.
/// <summary>A state machine's labeled transitions: the state a label leads to, or none.</summary>
/// <typeparam name="TState">A state, identified by its reference.</typeparam>
/// <typeparam name="TLabel">The label on a transition.</typeparam>
public interface ILabeledTransitionLookup<TState, TLabel>
    where TState : class
{
    /// <summary>Finds the state a label leads to from a state.</summary>
    /// <param name="state">The state the transition starts at.</param>
    /// <param name="label">The label on the transition.</param>
    /// <returns>The state reached, or null when the label leaves nothing.</returns>
    TState? TargetFrom(TState state, TLabel label);
}

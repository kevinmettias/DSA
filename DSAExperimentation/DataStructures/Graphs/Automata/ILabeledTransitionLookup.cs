using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Automata;

// The review's automata discussion (the architecture review of 2026-12-04, its trie discussion)
// observes that a trie, a radix tree, Aho-Corasick, a suffix automaton and a DFA share
// labeled-transition capabilities while imposing different structural constraints, and asks for the
// shared capability rather than a shared node layout. This is the weakest one: from a state, the
// state a label leads to, or none. It promises no tree, no ordering, no fail links and no
// determinism beyond "one target per label or none".
//
// A state is identified by value or by reference (round 8, H4; the ledger's RQ5, option (a)): a trie
// node and an Aho-Corasick node are references, a suffix automaton's state is an index into its state
// list, and a table-driven DFA's would be too. Hence the Try form - a nullable return cannot say "none"
// for an int state - and TState : notnull rather than class. Until round 8 the contract asked for a
// class, which kept the suffix automaton out although its walk was the trie's loop.
//
// A walker that only steps labels takes this contract (LabeledWalk), so it runs over a trie's slot
// store, an automaton's map and an index-identified automaton alike without naming any node class.
/// <summary>A state machine's labeled transitions: the state a label leads to, or none.</summary>
/// <typeparam name="TState">A state, identified by value or by reference.</typeparam>
/// <typeparam name="TLabel">The label on a transition.</typeparam>
public interface ILabeledTransitionLookup<TState, TLabel>
    where TState : notnull
{
    /// <summary>Finds the state a label leads to from a state.</summary>
    /// <param name="state">The state the transition starts at.</param>
    /// <param name="label">The label on the transition.</param>
    /// <param name="target">The state reached, when there is one.</param>
    /// <returns>True when the label leads somewhere; false when it leaves nothing.</returns>
    bool TryTargetFrom(TState state, TLabel label, [MaybeNullWhen(false)] out TState target);
}

namespace DSAExperimentation.DataStructures.Graphs.Automata;

// The algebraic-automata contracts: a regular language is a word-membership predicate; a regular
// expression is an AST over empty, epsilon, literals, union, concatenation and star; finite
// automata expose states, start, acceptance and symbol transitions, deterministically or not.
/// <summary>A language over finite words, tested by membership.</summary>
public interface IRegularLanguage
{
    /// <summary>Says whether a word belongs to the language.</summary>
    /// <param name="word">The candidate word.</param>
    /// <returns>True when accepted.</returns>
    bool Contains(string word);
}

/// <summary>A regular-expression matcher.</summary>
public interface IRegex
{
    /// <summary>Says whether a word matches the expression.</summary>
    /// <param name="input">The candidate word.</param>
    /// <returns>True when matched.</returns>
    bool Matches(string input);
}

/// <summary>Common structure of a finite automaton.</summary>
public interface IFiniteAutomaton
{
    /// <summary>The number of states.</summary>
    int StateCount { get; }

    /// <summary>The start state index.</summary>
    int StartState { get; }

    /// <summary>Says whether a state is accepting.</summary>
    /// <param name="state">The state index.</param>
    /// <returns>True when accepting.</returns>
    bool IsAccepting(int state);
}

/// <summary>A deterministic finite automaton with total symbol transitions.</summary>
public interface IDeterministicFiniteAutomaton : IFiniteAutomaton
{
    /// <summary>The input alphabet.</summary>
    IReadOnlyList<char> Alphabet { get; }

    /// <summary>The transition from a state on a symbol.</summary>
    /// <param name="state">The source state.</param>
    /// <param name="symbol">The input symbol.</param>
    /// <returns>The target state.</returns>
    int Transition(int state, char symbol);
}

/// <summary>A nondeterministic finite automaton without epsilon transitions.</summary>
public interface INondeterministicFiniteAutomaton : IFiniteAutomaton
{
    /// <summary>The input alphabet.</summary>
    IReadOnlyList<char> Alphabet { get; }

    /// <summary>The possible targets from a state on a symbol.</summary>
    /// <param name="state">The source state.</param>
    /// <param name="symbol">The input symbol.</param>
    /// <returns>The target states.</returns>
    IReadOnlyList<int> Transitions(int state, char symbol);
}

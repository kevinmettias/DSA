using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A pushdown automaton transition rule.</summary>
/// <param name="State">The current state.</param>
/// <param name="Input">The consumed input symbol, or null for an epsilon transition.</param>
/// <param name="Top">The stack top symbol popped.</param>
/// <param name="NextState">The next state.</param>
/// <param name="Push">The reversed symbols pushed onto the stack.</param>
public sealed record PushdownTransition(
    int State, char? Input, char Top, int NextState, string Push);

/// <summary>A nondeterministic pushdown automaton accepting by final state.</summary>
public sealed class PushdownAutomaton
{
    private readonly IReadOnlyList<PushdownTransition> _transitions;

    /// <summary>Creates a pushdown automaton.</summary>
    /// <param name="transitions">The transition rules.</param>
    /// <param name="startState">The start state.</param>
    /// <param name="accepting">The accepting states.</param>
    public PushdownAutomaton(
        IReadOnlyList<PushdownTransition> transitions, int startState, IReadOnlySet<int> accepting)
    {
        _transitions = transitions;
        StartState = startState;
        Accepting = accepting;
    }

    /// <summary>The start state.</summary>
    public int StartState { get; }

    /// <summary>The accepting states.</summary>
    public IReadOnlySet<int> Accepting { get; }

    /// <summary>Decides membership by breadth-first search over configurations.</summary>
    /// <param name="input">The input string.</param>
    /// <returns>True when the automaton accepts the input.</returns>
    public bool Accepts(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var startStack = "Z";
        var visited = new HashSet<string>();
        var queue = new Queue<(int State, int Position, string Stack)>();
        queue.Enqueue((StartState, 0, startStack));
        visited.Add($"{StartState}|0|{startStack}");

        while (queue.Count > 0)
        {
            var (state, position, stack) = queue.Dequeue();
            if (position == input.Length && Accepting.Contains(state))
            {
                return true;
            }

            if (stack.Length == 0)
            {
                continue;
            }

            var top = stack[0];
            foreach (var transition in _transitions)
            {
                if (transition.State != state || transition.Top != top)
                {
                    continue;
                }

                var nextPosition = position;
                if (transition.Input.HasValue)
                {
                    if (position >= input.Length || input[position] != transition.Input.Value)
                    {
                        continue;
                    }

                    nextPosition++;
                }

                var nextStack = transition.Push + stack[1..];
                var key = $"{transition.NextState}|{nextPosition}|{nextStack}";
                if (visited.Add(key))
                {
                    queue.Enqueue((transition.NextState, nextPosition, nextStack));
                }
            }
        }

        return false;
    }
}

/// <summary>A deterministic Büchi automaton evaluated on ultimately periodic words.</summary>
public sealed class BuchiAutomaton(int stateCount, int start, IReadOnlySet<int> accepting, Func<int, char, int> transition)
{
    /// <summary>The number of states.</summary>
    public int StateCount => stateCount;

    /// <summary>Accepts when the accepting states recur along the periodic cycle.</summary>
    /// <param name="prefix">The finite prefix.</param>
    /// <param name="cycle">The repeating cycle.</param>
    /// <returns>True when an accepting state is visited infinitely often.</returns>
    public bool AcceptsUltimatelyPeriodic(string prefix, string cycle)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentNullException.ThrowIfNull(cycle);
        var state = start;
        foreach (var symbol in prefix)
        {
            state = transition(state, symbol);
        }

        foreach (var symbol in cycle)
        {
            state = transition(state, symbol);
            if (accepting.Contains(state))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>A semiring-weighted automaton over a finite alphabet.</summary>
/// <typeparam name="TWeight">The weight type.</typeparam>
/// <typeparam name="TSemiring">The semiring witness.</typeparam>
public sealed class WeightedAutomaton<TWeight, TSemiring>
    where TSemiring : struct, ISemiring<TWeight>
{
    private readonly IReadOnlyList<(int From, char Symbol, int To, TWeight Weight)> _edges;
    private readonly int _stateCount;

    /// <summary>Creates a weighted automaton from its edges.</summary>
    /// <param name="stateCount">The number of states.</param>
    /// <param name="edges">The weighted transitions.</param>
    public WeightedAutomaton(int stateCount, IReadOnlyList<(int From, char Symbol, int To, TWeight Weight)> edges)
    {
        _stateCount = stateCount;
        _edges = edges;
    }

    /// <summary>Evaluates the total weight of all accepting paths for an input word.</summary>
    /// <param name="input">The input word.</param>
    /// <param name="initial">The start state.</param>
    /// <param name="finalWeights">Final weights per state; absent states contribute Zero.</param>
    /// <returns>The semiring sum of weighted path products.</returns>
    public TWeight Evaluate(string input, int initial, IReadOnlyDictionary<int, TWeight> finalWeights)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(finalWeights);
        var current = new TWeight[_stateCount];
        for (var state = 0; state < _stateCount; state++)
        {
            current[state] = TSemiring.Zero;
        }

        current[initial] = TSemiring.One;

        foreach (var symbol in input)
        {
            var next = new TWeight[_stateCount];
            for (var state = 0; state < _stateCount; state++)
            {
                next[state] = TSemiring.Zero;
            }

            foreach (var (from, edgeSymbol, to, weight) in _edges)
            {
                if (edgeSymbol != symbol)
                {
                    continue;
                }

                var product = TSemiring.Multiply(current[from], weight);
                next[to] = TSemiring.Add(next[to], product);
            }

            current = next;
        }

        var total = TSemiring.Zero;
        foreach (var (state, finalWeight) in finalWeights)
        {
            total = TSemiring.Add(total, TSemiring.Multiply(current[state], finalWeight));
        }

        return total;
    }
}

/// <summary>A labelled finite tree term for bottom-up tree-automaton checking.</summary>
/// <param name="Label">The node label.</param>
/// <param name="Children">The child subtrees, in order.</param>
public sealed record TreeTerm(string Label, IReadOnlyList<TreeTerm> Children);

/// <summary>A deterministic bottom-up tree automaton over ranked labels.</summary>
/// <param name="transitions">The label and child-state transition function.</param>
/// <param name="accepting">The accepting root states.</param>
public sealed class TreeAutomaton(
    Func<string, IReadOnlyList<string>, string?> transitions,
    IReadOnlySet<string> accepting)
{
    /// <summary>Decides whether a tree evaluates to an accepting root state.</summary>
    /// <param name="tree">The labelled tree.</param>
    /// <returns>True when the automaton accepts.</returns>
    public bool Accepts(TreeTerm tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var state = Evaluate(tree);
        return state is not null && accepting.Contains(state);
    }

    private string? Evaluate(TreeTerm tree)
    {
        var childStates = new List<string>();
        foreach (var child in tree.Children)
        {
            var childState = Evaluate(child);
            if (childState is null)
            {
                return null;
            }

            childStates.Add(childState);
        }

        return transitions(tree.Label, childStates);
    }
}

/// <summary>The Chomsky hierarchy levels and their inclusion order.</summary>
public enum ChomskyClass
{
    /// <summary>Regular languages (type 3).</summary>
    Regular = 0,

    /// <summary>Context-free languages (type 2).</summary>
    ContextFree = 1,

    /// <summary>Context-sensitive languages (type 1).</summary>
    ContextSensitive = 2,

    /// <summary>Recursively enumerable languages (type 0).</summary>
    RecursivelyEnumerable = 3,
}

/// <summary>Closure properties, pumping and decidability facts for formal languages.</summary>
public static class FormalLanguageFacts
{
    /// <summary>Whether one Chomsky class is contained in another.</summary>
    /// <param name="smaller">The candidate subset class.</param>
    /// <param name="larger">The candidate superset class.</param>
    /// <returns>True when smaller ⊆ larger.</returns>
    public static bool IsContainedIn(ChomskyClass smaller, ChomskyClass larger) =>
        (int)smaller <= (int)larger;

    /// <summary>Tests the pumping property for a finite word and pumping length.</summary>
    /// <param name="language">The language membership predicate.</param>
    /// <param name="word">The word to pump.</param>
    /// <param name="pumpingLength">The pumping length p.</param>
    /// <returns>True when some split xyz satisfies the pumping condition.</returns>
    public static bool IsPumpable(Func<string, bool> language, string word, int pumpingLength)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(word);
        if (word.Length < pumpingLength)
        {
            return false;
        }

        for (var yLength = 1; yLength <= pumpingLength; yLength++)
        {
            for (var split = 0; split + yLength <= Math.Min(word.Length, pumpingLength); split++)
            {
                var prefix = word[..split];
                var middle = word.Substring(split, yLength);
                var suffix = word[(split + yLength)..];
                var pumped = true;

                for (var repetition = 2; repetition <= 4 && pumped; repetition++)
                {
                    var candidate = prefix + string.Concat(Enumerable.Repeat(middle, repetition)) + suffix;
                    pumped = language(candidate);
                }

                if (pumped)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Decidability facts for formal languages.</summary>
    public static class Decidability
    {
        /// <summary>Equivalence of regular languages is decidable.</summary>
        public const string RegularEquivalence = "Equivalence of regular languages is decidable.";

        /// <summary>Equivalence of context-free grammars is undecidable.</summary>
        public const string ContextFreeEquivalence = "Equivalence of context-free grammars is undecidable.";

        /// <summary>Regular languages are closed under Boolean operations; context-free languages are not closed under intersection.</summary>
        public const string Closure = "Regular languages are closed under Boolean operations; context-free languages are not closed under intersection.";

        /// <summary>Rule 110 is Turing-complete; the Wolfram classification is qualitative.</summary>
        public const string Wolfram = "Rule 110 is Turing-complete; Wolfram's four classes are qualitative.";
    }
}

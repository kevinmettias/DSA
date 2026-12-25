namespace DSAExperimentation.DataStructures.Graphs.Automata;

// Concrete automaton and regular-expression witnesses. Dfa rejects at a missing transition (-1) and provides
// IRegularLanguage membership; Nfa gives a nondeterministic transition witness; RegexNode's AST is
// matched directly by structural recursion with memoization-free finite splitting, small enough for
// law fixtures and generating the NFA used by the determinization/minimization engines.
/// <summary>A deterministic finite automaton over a fixed alphabet.</summary>
/// <param name="alphabet">The ordered symbol alphabet.</param>
/// <param name="transitions">The transition table [state][symbol index], with -1 for a missing transition.</param>
/// <param name="accepting">Whether each state is accepting.</param>
/// <param name="startState">The start state.</param>
public sealed class Dfa(
    IReadOnlyList<char> alphabet,
    int[][] transitions,
    bool[] accepting,
    int startState) : IDeterministicFiniteAutomaton, IRegularLanguage
{
    /// <inheritdoc/>
    public IReadOnlyList<char> Alphabet { get; } = alphabet;

    /// <inheritdoc/>
    public int StateCount => accepting.Length;

    /// <inheritdoc/>
    public int StartState { get; } = startState;

    /// <inheritdoc/>
    public bool IsAccepting(int state) => accepting[state];

    /// <inheritdoc/>
    public int Transition(int state, char symbol)
    {
        var index = SymbolIndex(symbol);
        return index < 0 ? -1 : transitions[state][index];
    }

    /// <inheritdoc/>
    public bool Contains(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        var state = StartState;

        foreach (var symbol in word)
        {
            state = Transition(state, symbol);

            if (state < 0)
            {
                return false;
            }
        }

        return IsAccepting(state);
    }

    /// <summary>The same language with every transition present, missing ones leading to one more rejecting state.</summary>
    /// <returns>This automaton when nothing is missing.</returns>
    public Dfa Completed()
    {
        if (transitions.All(row => row.All(target => target >= 0)))
        {
            return this;
        }

        var sink = StateCount;
        return new Dfa(
            Alphabet,
            [
                .. transitions.Select(row => row.Select(target => target < 0 ? sink : target).ToArray()),
                [.. Alphabet.Select(_ => sink)],
            ],
            [.. accepting, false],
            StartState);
    }

    private int SymbolIndex(char symbol)
    {
        for (var index = 0; index < Alphabet.Count; index++)
        {
            if (Alphabet[index] == symbol)
            {
                return index;
            }
        }

        return -1;
    }
}

/// <summary>A nondeterministic finite automaton without epsilon transitions.</summary>
/// <param name="alphabet">The ordered symbol alphabet.</param>
/// <param name="transitions">For each state and symbol index, the target states.</param>
/// <param name="accepting">Whether each state is accepting.</param>
/// <param name="startState">The start state.</param>
public sealed class Nfa(
    IReadOnlyList<char> alphabet,
    IReadOnlyList<int>[][] transitions,
    bool[] accepting,
    int startState) : INondeterministicFiniteAutomaton, IRegularLanguage
{
    /// <inheritdoc/>
    public IReadOnlyList<char> Alphabet { get; } = alphabet;

    /// <inheritdoc/>
    public int StateCount => accepting.Length;

    /// <inheritdoc/>
    public int StartState { get; } = startState;

    /// <inheritdoc/>
    public bool IsAccepting(int state) => accepting[state];

    /// <inheritdoc/>
    public IReadOnlyList<int> Transitions(int state, char symbol)
    {
        var index = SymbolIndex(symbol);
        return index < 0 ? [] : transitions[state][index];
    }

    /// <inheritdoc/>
    public bool Contains(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        HashSet<int> current = [StartState];

        foreach (var symbol in word)
        {
            var next = new HashSet<int>();

            foreach (var state in current)
            {
                foreach (var target in Transitions(state, symbol))
                {
                    next.Add(target);
                }
            }

            if (next.Count == 0)
            {
                return false;
            }

            current = next;
        }

        return current.Any(IsAccepting);
    }

    private int SymbolIndex(char symbol)
    {
        for (var index = 0; index < Alphabet.Count; index++)
        {
            if (Alphabet[index] == symbol)
            {
                return index;
            }
        }

        return -1;
    }
}

/// <summary>A regular-expression AST node.</summary>
public abstract class RegexNode : IRegex, IRegularLanguage
{
    /// <inheritdoc/>
    public abstract bool Matches(string input);

    /// <inheritdoc/>
    public bool Contains(string word) => Matches(word);

    /// <summary>The empty language.</summary>
    public static RegexNode Empty { get; } = new EmptyRegex();

    /// <summary>The epsilon language, matching only the empty word.</summary>
    public static RegexNode Epsilon { get; } = new EpsilonRegex();

    /// <summary>A single-symbol language.</summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>The literal expression.</returns>
    public static RegexNode Literal(char symbol) => new LiteralRegex(symbol);

    /// <summary>The union of two expressions.</summary>
    /// <param name="left">One expression.</param>
    /// <param name="right">The other expression.</param>
    /// <returns>Their union.</returns>
    public static RegexNode Union(RegexNode left, RegexNode right) => new UnionRegex(left, right);

    /// <summary>The concatenation of two expressions.</summary>
    /// <param name="left">The prefix expression.</param>
    /// <param name="right">The suffix expression.</param>
    /// <returns>Their concatenation.</returns>
    public static RegexNode Concat(RegexNode left, RegexNode right) => new ConcatRegex(left, right);

    /// <summary>The Kleene star of an expression.</summary>
    /// <param name="inner">The repeated expression.</param>
    /// <returns>inner*.</returns>
    public static RegexNode Star(RegexNode inner) => new StarRegex(inner);
}

/// <summary>The empty language node.</summary>
public sealed class EmptyRegex : RegexNode
{
    /// <inheritdoc/>
    public override bool Matches(string input) => false;
}

/// <summary>The epsilon language node.</summary>
public sealed class EpsilonRegex : RegexNode
{
    /// <inheritdoc/>
    public override bool Matches(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Length == 0;
    }
}

/// <summary>A literal symbol node.</summary>
/// <param name="symbol">The literal symbol.</param>
public sealed class LiteralRegex(char symbol) : RegexNode
{
    /// <summary>The literal symbol.</summary>
    public char Symbol { get; } = symbol;

    /// <inheritdoc/>
    public override bool Matches(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Length == 1 && input[0] == Symbol;
    }
}

/// <summary>A union node.</summary>
/// <param name="left">One branch.</param>
/// <param name="right">The other branch.</param>
public sealed class UnionRegex(RegexNode left, RegexNode right) : RegexNode
{
    /// <summary>The left branch.</summary>
    public RegexNode Left { get; } = left;

    /// <summary>The right branch.</summary>
    public RegexNode Right { get; } = right;

    /// <inheritdoc/>
    public override bool Matches(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return Left.Matches(input) || Right.Matches(input);
    }
}

/// <summary>A concatenation node.</summary>
/// <param name="left">The prefix.</param>
/// <param name="right">The suffix.</param>
public sealed class ConcatRegex(RegexNode left, RegexNode right) : RegexNode
{
    /// <summary>The prefix expression.</summary>
    public RegexNode Left { get; } = left;

    /// <summary>The suffix expression.</summary>
    public RegexNode Right { get; } = right;

    /// <inheritdoc/>
    public override bool Matches(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        for (var split = 0; split <= input.Length; split++)
        {
            if (Left.Matches(input[..split]) && Right.Matches(input[split..]))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>A Kleene star node.</summary>
/// <param name="inner">The repeated expression.</param>
public sealed class StarRegex(RegexNode inner) : RegexNode
{
    /// <summary>The repeated expression.</summary>
    public RegexNode Inner { get; } = inner;

    /// <inheritdoc/>
    public override bool Matches(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.Length == 0)
        {
            return true;
        }

        for (var split = 1; split <= input.Length; split++)
        {
            if (Inner.Matches(input[..split]) && Matches(input[split..]))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>The language Kleene algebra over regular-expression nodes.</summary>
public readonly struct RegexKleeneAlgebra : DSAExperimentation.Domain.Mathematics.Algebra.Semirings.IKleeneAlgebra<RegexNode>
{
    /// <inheritdoc/>
    public static RegexNode Zero => RegexNode.Empty;

    /// <inheritdoc/>
    public static RegexNode One => RegexNode.Epsilon;

    /// <summary>0: extending is exact.</summary>
    public static double MultiplyRoundoff => 0;

    /// <inheritdoc/>
    public static RegexNode Add(RegexNode left, RegexNode right) => RegexNode.Union(left, right);

    /// <inheritdoc/>
    public static RegexNode Multiply(RegexNode left, RegexNode right) => RegexNode.Concat(left, right);

    /// <inheritdoc/>
    public static RegexNode Star(RegexNode value) => RegexNode.Star(value);
}

using DSAExperimentation.DataStructures.Graphs.Automata;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Closure of regular languages under the Boolean operations via product DFAs.</summary>
public static class RegularLanguageClosure
{
    /// <summary>The union of two DFAs over the same alphabet.</summary>
    /// <param name="left">The first automaton.</param>
    /// <param name="right">The second automaton.</param>
    /// <returns>A DFA accepting the union.</returns>
    public static Dfa Union(Dfa left, Dfa right) => Product(left, right, (first, second) => first || second);

    /// <summary>The intersection of two DFAs over the same alphabet.</summary>
    /// <param name="left">The first automaton.</param>
    /// <param name="right">The second automaton.</param>
    /// <returns>A DFA accepting the intersection.</returns>
    public static Dfa Intersection(Dfa left, Dfa right) => Product(left, right, (first, second) => first && second);

    /// <summary>The complement of a complete DFA over its alphabet.</summary>
    /// <param name="dfa">The automaton.</param>
    /// <returns>A DFA accepting the complement language.</returns>
    public static Dfa Complement(Dfa dfa)
    {
        ArgumentNullException.ThrowIfNull(dfa);
        var transitions = new int[dfa.StateCount][];
        var accepting = new bool[dfa.StateCount];

        for (var state = 0; state < dfa.StateCount; state++)
        {
            transitions[state] = new int[dfa.Alphabet.Count];
            for (var symbol = 0; symbol < dfa.Alphabet.Count; symbol++)
            {
                var target = dfa.Transition(state, dfa.Alphabet[symbol]);
                transitions[state][symbol] = target < 0 ? state : target;
            }

            accepting[state] = !dfa.IsAccepting(state);
        }

        return new Dfa(dfa.Alphabet, transitions, accepting, dfa.StartState);
    }

    private static Dfa Product(Dfa left, Dfa right, Func<bool, bool, bool> acceptingRule)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (!left.Alphabet.SequenceEqual(right.Alphabet))
        {
            throw new ArgumentException("Product automata need the same alphabet.", nameof(right));
        }

        var stateCount = left.StateCount * right.StateCount;
        var transitions = new int[stateCount][];
        var accepting = new bool[stateCount];

        for (var first = 0; first < left.StateCount; first++)
        {
            for (var second = 0; second < right.StateCount; second++)
            {
                var state = (first * right.StateCount) + second;
                transitions[state] = new int[left.Alphabet.Count];
                for (var symbol = 0; symbol < left.Alphabet.Count; symbol++)
                {
                    var firstTarget = left.Transition(first, left.Alphabet[symbol]);
                    var secondTarget = right.Transition(second, right.Alphabet[symbol]);
                    transitions[state][symbol] = firstTarget < 0 || secondTarget < 0
                        ? -1
                        : (firstTarget * right.StateCount) + secondTarget;
                }

                accepting[state] = acceptingRule(left.IsAccepting(first), right.IsAccepting(second));
            }
        }

        return new Dfa(
            left.Alphabet,
            transitions,
            accepting,
            (left.StartState * right.StateCount) + right.StartState);
    }
}

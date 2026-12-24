using DSAExperimentation.DataStructures.Graphs.Automata;

namespace DSAExperimentation.Domain.Mathematics.Category;

// A word can leave one automaton and still be accepted by the other, or by the complement, so every operation starts
// from complete automata.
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

    /// <summary>The complement of a DFA's language among the words over its alphabet.</summary>
    /// <param name="dfa">The automaton.</param>
    /// <returns>A DFA accepting the complement language.</returns>
    public static Dfa Complement(Dfa dfa)
    {
        ArgumentNullException.ThrowIfNull(dfa);
        var complete = dfa.Completed();

        return new Dfa(
            complete.Alphabet,
            [.. Enumerable.Range(0, complete.StateCount).Select(state =>
                complete.Alphabet.Select(symbol => complete.Transition(state, symbol)).ToArray())],
            [.. Enumerable.Range(0, complete.StateCount).Select(state => !complete.IsAccepting(state))],
            complete.StartState);
    }

    private static Dfa Product(Dfa left, Dfa right, Func<bool, bool, bool> acceptingRule)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (!left.Alphabet.SequenceEqual(right.Alphabet))
        {
            throw new ArgumentException("Product automata need the same alphabet.", nameof(right));
        }

        (left, right) = (left.Completed(), right.Completed());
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
                    transitions[state][symbol] = (firstTarget * right.StateCount) + secondTarget;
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

namespace DSAExperimentation.Domain.Mathematics.Category;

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

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A deterministic Büchi automaton evaluated on ultimately periodic words.</summary>
public sealed class BuchiAutomaton(int stateCount, int start, IReadOnlySet<int> accepting, Func<int, char, int> transition)
{
    /// <summary>The number of states.</summary>
    public int StateCount => stateCount;

    /// <summary>Accepts when the accepting states recur along the periodic cycle.</summary>
    /// <param name="prefix">The finite prefix.</param>
    /// <param name="cycle">The repeating cycle, nonempty.</param>
    /// <returns>True when an accepting state is visited infinitely often.</returns>
    /// <exception cref="ArgumentException">The cycle is empty, so the word is not infinite.</exception>
    public bool AcceptsUltimatelyPeriodic(string prefix, string cycle)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentException.ThrowIfNullOrEmpty(cycle);
        var state = start;
        foreach (var symbol in prefix)
        {
            state = transition(state, symbol);
        }

        // The run repeats from the first state that starts a second round, so what recurs is what the rounds since that
        // state's first one visit.
        var firstRound = new Dictionary<int, int>();
        var lastAcceptingRound = -1;
        for (var round = 0; firstRound.TryAdd(state, round); round++)
        {
            foreach (var symbol in cycle)
            {
                state = transition(state, symbol);
                if (accepting.Contains(state))
                {
                    lastAcceptingRound = round;
                }
            }
        }

        return lastAcceptingRound >= firstRound[state];
    }
}

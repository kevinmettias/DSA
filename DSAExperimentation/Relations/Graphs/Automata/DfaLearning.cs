namespace DSAExperimentation.Relations.Graphs.Automata;

/// <summary>A deterministic finite automaton learned from membership queries.</summary>
/// <param name="StateCount">The number of states.</param>
/// <param name="Start">The start state index.</param>
/// <param name="Accepting">Whether each state is accepting.</param>
/// <param name="Transitions">Transition rows: state by alphabet symbol.</param>
public sealed record LearnedDfa(int StateCount, int Start, bool[] Accepting, int[][] Transitions)
{
    /// <summary>Runs the automaton on an input string.</summary>
    /// <param name="input">The input symbols.</param>
    /// <param name="alphabet">The alphabet indexing the transition columns.</param>
    /// <returns>True when the final state accepts.</returns>
    public bool Accepts(string input, string alphabet)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(alphabet);
        var state = Start;

        foreach (var symbol in input)
        {
            var column = alphabet.IndexOf(symbol);
            if (column < 0)
            {
                throw new ArgumentException("Input contains a symbol outside the alphabet.", nameof(input));
            }

            state = Transitions[state][column];
        }

        return Accepting[state];
    }
}

/// <summary>Angluin's L* observation-table learner for a deterministic finite automaton.</summary>
public static class LStar
{
    private const int MaxRounds = 1000;

    /// <summary>Learns a DFA over the alphabet using membership and equivalence oracles.</summary>
    /// <param name="alphabet">The input alphabet symbols.</param>
    /// <param name="membership">Answers whether a string belongs to the target language.</param>
    /// <param name="equivalenceOracle">Returns a counterexample to a candidate automaton, or null when equivalent.</param>
    /// <returns>The learned automaton.</returns>
    public static LearnedDfa Learn(
        string alphabet,
        Func<string, bool> membership,
        Func<LearnedDfa, string?> equivalenceOracle)
    {
        ArgumentNullException.ThrowIfNull(alphabet);
        ArgumentNullException.ThrowIfNull(membership);
        ArgumentNullException.ThrowIfNull(equivalenceOracle);
        ArgumentOutOfRangeException.ThrowIfZero(alphabet.Length);

        var rows = new List<string> { string.Empty };
        var suffixes = new List<string> { string.Empty };

        for (var round = 0; round < MaxRounds; round++)
        {
            if (Close(rows, suffixes, alphabet, membership))
            {
                continue;
            }

            if (MakeConsistent(rows, suffixes, alphabet, membership))
            {
                continue;
            }

            var candidate = Build(rows, suffixes, alphabet, membership);
            var counterexample = equivalenceOracle(candidate);

            if (counterexample is null)
            {
                return candidate;
            }

            for (var length = 0; length <= counterexample.Length; length++)
            {
                var prefix = counterexample[..length];
                if (!rows.Contains(prefix, StringComparer.Ordinal))
                {
                    rows.Add(prefix);
                }
            }
        }

        throw new InvalidOperationException("L* did not converge within the round limit.");
    }

    private static bool Close(
        List<string> rows,
        List<string> suffixes,
        string alphabet,
        Func<string, bool> membership)
    {
        var changed = false;

        foreach (var row in rows.ToArray())
        {
            foreach (var symbol in alphabet)
            {
                var extended = row + symbol;
                if (rows.Contains(extended, StringComparer.Ordinal))
                {
                    continue;
                }

                if (!rows.Any(existing => SameRow(existing, extended, suffixes, membership)))
                {
                    rows.Add(extended);
                    changed = true;
                }
            }
        }

        return changed;
    }

    private static bool MakeConsistent(
        List<string> rows,
        List<string> suffixes,
        string alphabet,
        Func<string, bool> membership)
    {
        for (var first = 0; first < rows.Count; first++)
        {
            for (var second = first + 1; second < rows.Count; second++)
            {
                if (!SameRow(rows[first], rows[second], suffixes, membership))
                {
                    continue;
                }

                foreach (var symbol in alphabet)
                {
                    foreach (var suffix in suffixes)
                    {
                        var left = membership(rows[first] + symbol + suffix);
                        var right = membership(rows[second] + symbol + suffix);

                        if (left != right)
                        {
                            var newSuffix = symbol + suffix;
                            if (!suffixes.Contains(newSuffix, StringComparer.Ordinal))
                            {
                                suffixes.Add(newSuffix);
                                return true;
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    private static LearnedDfa Build(
        List<string> rows,
        List<string> suffixes,
        string alphabet,
        Func<string, bool> membership)
    {
        var classes = new List<string>();
        var classOf = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var row in rows)
        {
            if (classOf.ContainsKey(row))
            {
                continue;
            }

            var index = classes.Count;
            classes.Add(row);

            foreach (var other in rows)
            {
                if (!classOf.ContainsKey(other) && SameRow(row, other, suffixes, membership))
                {
                    classOf[other] = index;
                }
            }
        }

        var transitions = new int[classes.Count][];
        for (var stateIndex = 0; stateIndex < classes.Count; stateIndex++)
        {
            transitions[stateIndex] = new int[alphabet.Length];

            for (var symbolIndex = 0; symbolIndex < alphabet.Length; symbolIndex++)
            {
                var extended = classes[stateIndex] + alphabet[symbolIndex];
                var match = classes.FindIndex(existing => SameRow(existing, extended, suffixes, membership));
                transitions[stateIndex][symbolIndex] = match >= 0
                    ? classOf[classes[match]]
                    : classOf[rows.First(existing => SameRow(existing, extended, suffixes, membership))];
            }
        }

        var accepting = classes.Select(row => membership(row)).ToArray();
        return new LearnedDfa(classes.Count, classOf[string.Empty], accepting, transitions);
    }

    private static bool SameRow(
        string first,
        string second,
        List<string> suffixes,
        Func<string, bool> membership)
    {
        foreach (var suffix in suffixes)
        {
            if (membership(first + suffix) != membership(second + suffix))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>Finite candidate elimination shadowing Gold's identification in the limit.</summary>
public sealed class GoldCandidateElimination
{
    private readonly bool[] _consistent;

    /// <summary>Creates the learner over a finite family of candidate languages.</summary>
    /// <param name="candidates">Each candidate language predicate.</param>
    public GoldCandidateElimination(IReadOnlyList<Func<string, bool>> candidates)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        _consistent = [.. Enumerable.Repeat(true, candidates.Count)];
        Candidates = candidates;
    }

    private IReadOnlyList<Func<string, bool>> Candidates { get; }

    /// <summary>The number of candidates still matching every observation.</summary>
    public int Remaining => _consistent.Count(value => value);

    /// <summary>Eliminates candidates that disagree with a membership observation.</summary>
    /// <param name="input">The observed string.</param>
    /// <param name="isMember">Whether the string belongs to the target language.</param>
    public void Observe(string input, bool isMember)
    {
        for (var index = 0; index < _consistent.Length; index++)
        {
            if (_consistent[index] && Candidates[index](input) != isMember)
            {
                _consistent[index] = false;
            }
        }
    }

    /// <summary>The uniquely identified candidate, or null while the version space is not a singleton.</summary>
    /// <returns>The identified predicate when unique.</returns>
    public Func<string, bool>? Identified()
    {
        var remaining = _consistent.Count(value => value);
        if (remaining != 1)
        {
            return null;
        }

        var index = Array.IndexOf(_consistent, true);
        return Candidates[index];
    }
}

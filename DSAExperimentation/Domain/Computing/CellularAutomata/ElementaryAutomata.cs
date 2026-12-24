namespace DSAExperimentation.Domain.Computing.CellularAutomata;

/// <summary>The four Wolfram qualitative behavior classes.</summary>
public enum WolframClass
{
    /// <summary>Homogeneous fixed points.</summary>
    Homogeneous,

    /// <summary>Periodic structures.</summary>
    Periodic,

    /// <summary>Chaotic aperiodic behavior.</summary>
    Chaotic,

    /// <summary>Complex localized structures.</summary>
    Complex,
}

/// <summary>An elementary cellular automaton under one of the 256 Wolfram rules.</summary>
/// <param name="Rule">The rule number from 0 to 255.</param>
public readonly record struct ElementaryAutomaton(int Rule)
{
    /// <summary>The next cell from the three-cell neighbourhood left, centre, right.</summary>
    /// <param name="left">The left neighbour.</param>
    /// <param name="centre">The centre cell.</param>
    /// <param name="right">The right neighbour.</param>
    /// <returns>The next centre cell.</returns>
    public bool Next(bool left, bool centre, bool right)
    {
        if (Rule is < 0 or > 255)
        {
            throw new ArgumentOutOfRangeException(nameof(Rule), Rule, "An elementary rule is 0..255.");
        }

        var pattern = (left ? 4 : 0) | (centre ? 2 : 0) | (right ? 1 : 0);
        return ((Rule >> pattern) & 1) != 0;
    }

    /// <summary>Applies the rule synchronously to a row with fixed false boundary cells.</summary>
    /// <param name="row">The current row.</param>
    /// <returns>The next row.</returns>
    public bool[] Step(bool[] row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var next = new bool[row.Length];

        for (var index = 0; index < row.Length; index++)
        {
            var left = index > 0 && row[index - 1];
            var right = index + 1 < row.Length && row[index + 1];
            next[index] = Next(left, row[index], right);
        }

        return next;
    }

    // Reflecting the row or exchanging the two colours does not change how a rule behaves, so the table lists one rule,
    // the lowest, of each of the 88 families. It is table 2 of Martinez, "A Note on Elementary Cellular Automata
    // Classification" (2013); the 65 families it does not name here are class II.
    /// <summary>The qualitative class Wolfram gave the rule from its behaviour on random rows.</summary>
    /// <returns>The class.</returns>
    public WolframClass Classification => FamilyRule() switch
    {
        0 or 8 or 32 or 40 or 128 or 136 or 160 or 168 => WolframClass.Homogeneous,
        18 or 22 or 30 or 45 or 60 or 90 or 105 or 122 or 126 or 146 or 150 => WolframClass.Chaotic,
        41 or 54 or 106 or 110 => WolframClass.Complex,
        _ => WolframClass.Periodic,
    };

    private int FamilyRule() => Math.Min(
        Math.Min(Equivalent(reflect: false, exchange: false), Equivalent(reflect: true, exchange: false)),
        Math.Min(Equivalent(reflect: false, exchange: true), Equivalent(reflect: true, exchange: true)));

    // The rule that does to the reflected or recoloured row what this one does to the row itself.
    private int Equivalent(bool reflect, bool exchange)
    {
        var rule = 0;
        for (var pattern = 0; pattern < 8; pattern++)
        {
            var (left, centre, right) = ((pattern & 4) != 0, (pattern & 2) != 0, (pattern & 1) != 0);
            if (reflect)
            {
                (left, right) = (right, left);
            }

            if (Next(left ^ exchange, centre ^ exchange, right ^ exchange) ^ exchange)
            {
                rule |= 1 << pattern;
            }
        }

        return rule;
    }
}

/// <summary>Reversibility of an elementary cellular automaton on a finite cyclic row.</summary>
public static class ReversibleAutomaton
{
    /// <summary>Whether the global map on cyclic rows of the given length is a permutation.</summary>
    /// <param name="rule">The elementary rule.</param>
    /// <param name="length">The cycle length, at most 12.</param>
    /// <returns>True when every configuration has a distinct image.</returns>
    public static bool IsReversibleOnCycle(int rule, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, 12);
        var states = 1 << length;
        var seen = new bool[states];

        for (var state = 0; state < states; state++)
        {
            var image = 0;
            for (var cell = 0; cell < length; cell++)
            {
                var left = ((state >> ((cell + length - 1) % length)) & 1) != 0;
                var centre = ((state >> cell) & 1) != 0;
                var right = ((state >> ((cell + 1) % length)) & 1) != 0;
                if (new ElementaryAutomaton(rule).Next(left, centre, right))
                {
                    image |= 1 << cell;
                }
            }

            if (seen[image])
            {
                return false;
            }

            seen[image] = true;
        }

        return true;
    }
}

/// <summary>A shift of finite type given by forbidden two-symbol words.</summary>
public static class SubshiftOfFiniteType
{
    /// <summary>Whether a finite sequence avoids the forbidden adjacent pairs.</summary>
    /// <param name="sequence">The binary sequence.</param>
    /// <param name="forbiddenPairs">The forbidden pairs as bit encodings 0..3.</param>
    /// <returns>True when no adjacent pair is forbidden.</returns>
    public static bool IsAllowed(IReadOnlyList<bool> sequence, IReadOnlySet<int> forbiddenPairs)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        ArgumentNullException.ThrowIfNull(forbiddenPairs);

        for (var index = 0; index + 1 < sequence.Count; index++)
        {
            var pair = (sequence[index] ? 2 : 0) | (sequence[index + 1] ? 1 : 0);
            if (forbiddenPairs.Contains(pair))
            {
                return false;
            }
        }

        return true;
    }
}

using DSAExperimentation.Products.Sequences.Synchronous;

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
public readonly record struct ElementaryAutomaton(int Rule) : ISynchronousStep<bool>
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

    /// <summary>Applies the rule to every cell of a row at once. Beyond the ends all cells are dead.</summary>
    /// <param name="current">The row.</param>
    /// <param name="next">Receives the next row.</param>
    public void Step(ReadOnlySpan<bool> current, Span<bool> next)
    {
        for (var index = 0; index < current.Length; index++)
        {
            next[index] = Next(index > 0 && current[index - 1], current[index], index + 1 < current.Length && current[index + 1]);
        }
    }

    /// <summary>Applies the rule a number of times.</summary>
    /// <param name="row">The first row. It is left as it is.</param>
    /// <param name="generations">How many times, zero or more.</param>
    /// <returns>The last row.</returns>
    public bool[] After(ReadOnlySpan<bool> row, int generations) => SynchronousSteps.After(this, row, generations);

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

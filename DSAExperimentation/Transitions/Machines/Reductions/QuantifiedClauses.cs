namespace DSAExperimentation.Transitions.Machines.Reductions;

/// <summary>A statement "for all or for some x1, for all or for some x2, …: all these clauses hold".</summary>
public sealed class QuantifiedClauses
{
    private readonly bool[] _isUniversal;
    private readonly int[][] _clauses;

    /// <summary>Creates a statement.</summary>
    /// <param name="isUniversal">For each variable, from the outermost, whether it is quantified by "for all" and not by "for some".</param>
    /// <param name="clauses">The clauses: n stands for the variable n, from 1, and -n for its opposite.</param>
    /// <exception cref="ArgumentException">A clause names a variable that is not quantified.</exception>
    public QuantifiedClauses(IReadOnlyList<bool> isUniversal, IReadOnlyList<int[]> clauses)
    {
        ArgumentNullException.ThrowIfNull(isUniversal);
        ArgumentNullException.ThrowIfNull(clauses);

        if (clauses.Any(clause => clause.Any(literal => literal == 0 || Math.Abs((long)literal) > isUniversal.Count)))
        {
            throw new ArgumentException("Every literal must name a quantified variable.", nameof(clauses));
        }

        (_isUniversal, _clauses) = ([.. isUniversal], [.. clauses]);
    }

    /// <summary>For each variable, from the outermost, whether it is quantified by "for all".</summary>
    public IReadOnlyList<bool> IsUniversal => _isUniversal;

    /// <summary>The clauses.</summary>
    public IReadOnlyList<int[]> Clauses => _clauses;

    /// <summary>Decides the statement, given values for the outermost variables.</summary>
    /// <param name="values">Their values. Without any, the whole statement is decided.</param>
    /// <returns>True when it holds.</returns>
    public bool Holds(params IReadOnlyList<bool> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count >= _isUniversal.Length)
        {
            return _clauses.All(clause => clause.Any(literal => values[Math.Abs(literal) - 1] == literal > 0));
        }

        return _isUniversal[values.Count]
            ? Holds([.. values, false]) && Holds([.. values, true])
            : Holds([.. values, false]) || Holds([.. values, true]);
    }
}

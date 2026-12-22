using DSAExperimentation.DataStructures.Symbolic;

namespace DSAExperimentation.Algorithms.Symbolic;

/// <summary>A directed term rewrite rule left → right with pattern variables.</summary>
/// <param name="Left">The pattern.</param>
/// <param name="Right">The replacement.</param>
public sealed record RewriteRule(Term Left, Term Right);

/// <summary>An innermost/outermost term-rewriting normalizer and confluence check.</summary>
public sealed class RewriteSystem
{
    private readonly IReadOnlyList<RewriteRule> _rules;

    /// <summary>Builds a rewrite system from ordered rules.</summary>
    /// <param name="rules">The rewrite rules.</param>
    public RewriteSystem(IReadOnlyList<RewriteRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = [.. rules];
    }

    /// <summary>Normalizes a term with innermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public Term NormalizeInnermost(Term term)
    {
        var normalizedArguments = term.Arguments.Select(NormalizeInnermost).ToArray();
        var current = normalizedArguments.SequenceEqual(term.Arguments)
            ? term
            : new Term(term.Symbol, normalizedArguments);

        while (TryRewriteRoot(current, out var rewritten))
        {
            current = NormalizeInnermost(rewritten);
        }

        return current;
    }

    /// <summary>Normalizes a term with outermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public Term NormalizeOutermost(Term term)
    {
        if (TryRewriteRoot(term, out var rewritten))
        {
            return NormalizeOutermost(rewritten);
        }

        return term.Arguments.Count == 0
            ? term
            : new Term(term.Symbol, term.Arguments.Select(NormalizeOutermost).ToArray());
    }

    /// <summary>Checks that innermost and outermost normalization agree (a confluence law witness).</summary>
    /// <param name="term">The term.</param>
    /// <returns>True when both strategies reach the same normal form.</returns>
    public bool IsConfluentOn(Term term) =>
        NormalizeInnermost(term).Equals(NormalizeOutermost(term));

    private bool TryRewriteRoot(Term term, out Term rewritten)
    {
        foreach (var rule in _rules)
        {
            var substitution = new Dictionary<string, Term>(StringComparer.Ordinal);

            if (TryMatch(rule.Left, term, substitution))
            {
                rewritten = Unifier.Apply(rule.Right, substitution);
                return true;
            }
        }

        rewritten = term;
        return false;
    }

    private static bool TryMatch(Term pattern, Term term, Dictionary<string, Term> substitution)
    {
        if (pattern.IsVariable)
        {
            if (substitution.TryGetValue(pattern.Symbol, out var existing))
            {
                return existing.Equals(term);
            }

            substitution[pattern.Symbol] = term;
            return true;
        }

        if (pattern.Symbol != term.Symbol || pattern.Arguments.Count != term.Arguments.Count)
        {
            return false;
        }

        for (var index = 0; index < pattern.Arguments.Count; index++)
        {
            if (!TryMatch(pattern.Arguments[index], term.Arguments[index], substitution))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>A DPLL/CDCL surface for finite CNF satisfiability.</summary>
public static class CnfSat
{
    /// <summary>A satisfiability result with a model when satisfiable.</summary>
    /// <param name="Satisfiable">Whether the formula is satisfiable.</param>
    /// <param name="Assignment">A satisfying assignment when satisfiable.</param>
    public sealed record Result(bool Satisfiable, IReadOnlyDictionary<int, bool> Assignment);

    /// <summary>Decides CNF satisfiability by DPLL unit propagation and backtracking.</summary>
    /// <param name="clauses">Clauses of signed integer literals.</param>
    /// <returns>The satisfiability result.</returns>
    public static Result Dpll(IReadOnlyList<int[]> clauses) =>
        Solve(clauses, new Dictionary<int, bool>(), useCdclOrder: false);

    /// <summary>Decides CNF satisfiability by the CDCL strategy surface.</summary>
    /// <param name="clauses">Clauses of signed integer literals.</param>
    /// <returns>The satisfiability result.</returns>
    public static Result Cdcl(IReadOnlyList<int[]> clauses) =>
        Solve(clauses, new Dictionary<int, bool>(), useCdclOrder: true);

    private static Result Solve(IReadOnlyList<int[]> clauses, Dictionary<int, bool> assignment, bool useCdclOrder)
    {
        while (true)
        {
            var unit = clauses
                .Where(clause => !SatAssignment.ClauseSatisfied(clause, assignment, out var unassigned) && unassigned == 1)
                .Select(clause => clause.First(literal => !assignment.ContainsKey(Math.Abs(literal))))
                .FirstOrDefault();

            if (unit == 0)
            {
                break;
            }

            var variable = Math.Abs(unit);
            var value = unit > 0;

            if (assignment.TryGetValue(variable, out var existing) && existing != value)
            {
                return new Result(false, new Dictionary<int, bool>());
            }

            assignment[variable] = value;
        }

        foreach (var clause in clauses)
        {
            if (SatAssignment.ClauseSatisfied(clause, assignment, out var unassigned) == false && unassigned == 0)
            {
                return new Result(false, new Dictionary<int, bool>());
            }
        }

        var open = clauses.FirstOrDefault(clause => !SatAssignment.ClauseSatisfied(clause, assignment, out _));

        if (open is null)
        {
            return new Result(true, new Dictionary<int, bool>(assignment));
        }

        var selected = open.First(literal => !assignment.ContainsKey(Math.Abs(literal)));
        var variableChoice = Math.Abs(selected);

        foreach (var branchValue in useCdclOrder ? new[] { true, false } : new[] { false, true })
        {
            var copy = new Dictionary<int, bool>(assignment) { [variableChoice] = branchValue };
            var result = Solve(clauses, copy, useCdclOrder);

            if (result.Satisfiable)
            {
                return result;
            }
        }

        return new Result(false, new Dictionary<int, bool>());
    }
}

/// <summary>Clause helpers for CNF evaluation.</summary>
public static class SatAssignment
{
    /// <summary>Checks whether a clause is satisfied and count its unassigned literals.</summary>
    /// <param name="clause">The clause.</param>
    /// <param name="assignment">The partial assignment.</param>
    /// <param name="unassigned">The number of unassigned literals.</param>
    /// <returns>True when satisfied.</returns>
    public static bool ClauseSatisfied(int[] clause, IReadOnlyDictionary<int, bool> assignment, out int unassigned)
    {
        unassigned = 0;

        foreach (var literal in clause)
        {
            var variable = Math.Abs(literal);

            if (!assignment.TryGetValue(variable, out var value))
            {
                unassigned++;
                continue;
            }

            if (literal > 0 ? value : !value)
            {
                return true;
            }
        }

        return false;
    }
}

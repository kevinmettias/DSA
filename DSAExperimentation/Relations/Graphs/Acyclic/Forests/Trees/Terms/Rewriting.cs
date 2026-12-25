namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>A directed term rewrite rule left → right with pattern variables.</summary>
/// <param name="Left">The pattern.</param>
/// <param name="Right">The replacement.</param>
public sealed record RewriteRule(Term Left, Term Right);

// A term can have many reducts: any rule may apply at any subterm. The two normalizers follow one path through them and
// so return only when that path ends. Confluence is a statement about all of them.
/// <summary>An innermost/outermost term-rewriting normalizer and confluence check.</summary>
public sealed class RewriteSystem
{
    private readonly IReadOnlyList<RewriteRule> _rules;

    /// <summary>Builds a rewrite system from ordered rules.</summary>
    /// <param name="rules">
    /// The rewrite rules. A left side is not a bare variable and contains every variable of its right side.
    /// </param>
    public RewriteSystem(IReadOnlyList<RewriteRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        if (rules.Any(rule => rule.Left.IsVariable || Variables(rule.Right).Except(Variables(rule.Left)).Any()))
        {
            throw new ArgumentException(
                "A left side must not be a variable and must contain every variable of its right side.", nameof(rules));
        }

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

        return RootReducts(current).FirstOrDefault() is { } rewritten ? NormalizeInnermost(rewritten) : current;
    }

    /// <summary>Normalizes a term with outermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public Term NormalizeOutermost(Term term)
    {
        while (Reducts(term).FirstOrDefault() is { } rewritten)
        {
            term = rewritten;
        }

        return term;
    }

    /// <summary>
    /// Decides whether any two terms that this one rewrites to can be rewritten to a common term, by any rules at any
    /// subterms.
    /// </summary>
    /// <param name="term">The term.</param>
    /// <param name="maximumTerms">The number of terms to visit before giving up.</param>
    /// <returns>True when the system is confluent on the term.</returns>
    /// <exception cref="InvalidOperationException">The term rewrites to more terms than the maximum.</exception>
    public bool IsConfluentOn(Term term, int maximumTerms = 10_000)
    {
        ArgumentNullException.ThrowIfNull(term);
        var sources = new Dictionary<Term, List<Term>> { [term] = [] };
        var pending = new Queue<Term>([term]);

        while (pending.TryDequeue(out var current))
        {
            foreach (var reduct in Reducts(current))
            {
                if (!sources.TryGetValue(reduct, out var known))
                {
                    if (sources.Count >= maximumTerms)
                    {
                        throw new InvalidOperationException($"The term rewrites to more than {maximumTerms} terms.");
                    }

                    sources[reduct] = known = [];
                    pending.Enqueue(reduct);
                }

                known.Add(current);
            }
        }

        // Among finitely many terms, any two can meet exactly when all can reach one and the same term. Suppose there
        // is such a term. The walk backwards that first finds it started at a term it rewrites to, which all can
        // reach as well. That walk covers everything, so it is the last one.
        var walked = new HashSet<Term>();
        var last = term;
        foreach (var start in sources.Keys.Where(start => !walked.Contains(start)))
        {
            WalkBack(start, walked);
            last = start;
        }

        return WalkBack(last, []).Count == sources.Count;

        HashSet<Term> WalkBack(Term start, HashSet<Term> seen)
        {
            var open = new Stack<Term>([start]);
            while (open.TryPop(out var current))
            {
                if (seen.Add(current))
                {
                    foreach (var source in sources[current])
                    {
                        open.Push(source);
                    }
                }
            }

            return seen;
        }
    }

    // Every result of one step, the outermost and leftmost first.
    private IEnumerable<Term> Reducts(Term term)
    {
        foreach (var rewritten in RootReducts(term))
        {
            yield return rewritten;
        }

        for (var index = 0; index < term.Arguments.Count; index++)
        {
            foreach (var argument in Reducts(term.Arguments[index]))
            {
                yield return new Term(term.Symbol, [.. term.Arguments.Take(index), argument, .. term.Arguments.Skip(index + 1)]);
            }
        }
    }

    private IEnumerable<Term> RootReducts(Term term)
    {
        foreach (var rule in _rules)
        {
            var substitution = new Dictionary<string, Term>(StringComparer.Ordinal);

            if (TryMatch(rule.Left, term, substitution))
            {
                yield return Instantiate(rule.Right, substitution);
            }
        }
    }

    // Replaces the rule's variables once. The terms put in their place may have variables of the same names, which
    // belong to the rewritten term and stay as they are.
    private static Term Instantiate(Term pattern, Dictionary<string, Term> substitution) =>
        pattern.IsVariable
            ? substitution[pattern.Symbol]
            : new Term(pattern.Symbol, [.. pattern.Arguments.Select(argument => Instantiate(argument, substitution))]);

    private static IEnumerable<string> Variables(Term term) =>
        term.IsVariable ? [term.Symbol] : term.Arguments.SelectMany(Variables);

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

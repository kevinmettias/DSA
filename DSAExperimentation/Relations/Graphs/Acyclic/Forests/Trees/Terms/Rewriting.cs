namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>A directed rewrite rule left → right, whose names stand for any terms.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
/// <param name="Left">The pattern.</param>
/// <param name="Right">The replacement.</param>
public record RewriteRule<TTerm>(TTerm Left, TTerm Right);

/// <summary>A term that rewriting reached, with the step that reached it first.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
/// <param name="Term">The term.</param>
/// <param name="Rule">The rule of that step, or <see langword="null"/> for the term that was started from.</param>
/// <param name="From">What the step was taken from, or <see langword="null"/> for the term that was started from.</param>
public sealed record RewrittenTerm<TTerm>(TTerm Term, RewriteRule<TTerm>? Rule, RewrittenTerm<TTerm>? From);

// A term can have many reducts: any rule may apply at any subterm. The two normalizers follow one path through them and
// so return only when that path ends. Confluence is a statement about all of them, and so is a search for the best.
/// <summary>An innermost/outermost term-rewriting normalizer, a search and a confluence check, for any family of terms.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
/// <typeparam name="TName">The type of its names, which are the rules' variables.</typeparam>
public sealed class RewriteSystem<TTerm, TName>
    where TTerm : class, INamedTerm<TTerm, TName>, IEquatable<TTerm>
    where TName : notnull
{
    private readonly IReadOnlyList<RewriteRule<TTerm>> _rules;

    /// <summary>Builds a rewrite system from ordered rules.</summary>
    /// <param name="rules">
    /// The rewrite rules. A left side is not a bare variable, contains every variable of its right side, and binds no name.
    /// </param>
    public RewriteSystem(IReadOnlyList<RewriteRule<TTerm>> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        if (rules.Any(rule => rule.Left.TryGetOccurrence(out _)
            || TermNames.Free<TTerm, TName>(rule.Right).Except(TermNames.Free<TTerm, TName>(rule.Left)).Any()))
        {
            throw new ArgumentException(
                "A left side must not be a variable and must contain every variable of its right side.", nameof(rules));
        }

        if (rules.Any(rule => TermPosition<TTerm>.In(rule.Left).Any(position => position.Node.TryGetBinder(out _))))
        {
            throw new ArgumentException("A left side must not bind a name.", nameof(rules));
        }

        _rules = [.. rules];
    }

    /// <summary>Normalizes a term with innermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public TTerm NormalizeInnermost(TTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        var parts = new TTerm[term.PartCount];
        var isChanged = false;
        for (var index = 0; index < parts.Length; index++)
        {
            parts[index] = NormalizeInnermost(term.Part(index));
            isChanged |= !ReferenceEquals(parts[index], term.Part(index));
        }

        var current = isChanged ? term.WithParts(parts) : term;
        return RootReducts(current).FirstOrDefault() is { } step ? NormalizeInnermost(step.Result) : current;
    }

    /// <summary>Normalizes a term with outermost-leftmost rewriting.</summary>
    /// <param name="term">The input term.</param>
    /// <returns>The normal form.</returns>
    public TTerm NormalizeOutermost(TTerm term)
    {
        while (Reducts(term).FirstOrDefault() is { } step)
        {
            term = step.Result;
        }

        return term;
    }

    /// <summary>Lists the terms that a term rewrites to, by any rules at any subterms, those of fewer steps first.</summary>
    /// <param name="term">The term.</param>
    /// <returns>Each term once, beginning with the given one. The list has no end when rewriting reaches no end of terms.</returns>
    public IEnumerable<RewrittenTerm<TTerm>> Reachable(TTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return Walk(term, (_, _) => { });
    }

    /// <summary>
    /// Decides whether any two terms that this one rewrites to can be rewritten to a common term, by any rules at any
    /// subterms.
    /// </summary>
    /// <param name="term">The term.</param>
    /// <param name="maximumTerms">The number of terms to visit before giving up.</param>
    /// <returns>True when the system is confluent on the term.</returns>
    /// <exception cref="InvalidOperationException">The term rewrites to more terms than the maximum.</exception>
    public bool IsConfluentOn(TTerm term, int maximumTerms = 10_000)
    {
        ArgumentNullException.ThrowIfNull(term);
        var sources = new Dictionary<TTerm, List<TTerm>>();
        var count = 0;
        foreach (var _ in Walk(term, AddSource))
        {
            if (count++ == maximumTerms)
            {
                throw new InvalidOperationException($"The term rewrites to more than {maximumTerms} terms.");
            }
        }

        // Among finitely many terms, any two can meet exactly when all can reach one and the same term. Suppose there
        // is such a term. The walk backwards that first finds it started at a term it rewrites to, which all can
        // reach as well. That walk covers everything, so it is the last one.
        var walked = new HashSet<TTerm>();
        var last = term;
        foreach (var start in sources.Keys.Prepend(term).Where(start => !walked.Contains(start)))
        {
            WalkBack(start, walked);
            last = start;
        }

        return WalkBack(last, []).Count == count;

        void AddSource(TTerm source, TTerm reduct)
        {
            if (!sources.TryGetValue(reduct, out var known))
            {
                sources[reduct] = known = [];
            }

            known.Add(source);
        }

        HashSet<TTerm> WalkBack(TTerm start, HashSet<TTerm> seen)
        {
            var open = new Stack<TTerm>([start]);
            while (open.TryPop(out var current))
            {
                if (seen.Add(current))
                {
                    foreach (var source in sources.GetValueOrDefault(current, []))
                    {
                        open.Push(source);
                    }
                }
            }

            return seen;
        }
    }

    // Breadth first over everything the term rewrites to, telling of each step as it is found.
    private IEnumerable<RewrittenTerm<TTerm>> Walk(TTerm term, Action<TTerm, TTerm> onStep)
    {
        var first = new RewrittenTerm<TTerm>(term, null, null);
        var seen = new HashSet<TTerm> { term };
        var pending = new Queue<RewrittenTerm<TTerm>>([first]);

        while (pending.TryDequeue(out var current))
        {
            yield return current;
            foreach (var step in Reducts(current.Term))
            {
                onStep(current.Term, step.Result);
                if (seen.Add(step.Result))
                {
                    pending.Enqueue(new(step.Result, step.Rule, current));
                }
            }
        }
    }

    // Every result of one step, the outermost and leftmost first. A right side has no names of its own, so putting it below
    // a node that binds a name binds nothing that was free there.
    private IEnumerable<Step> Reducts(TTerm term) =>
        from position in TermPosition<TTerm>.In(term)
        from step in RootReducts(position.Node)
        select step with { Result = position.Replace(step.Result) };

    private IEnumerable<Step> RootReducts(TTerm term)
    {
        foreach (var rule in _rules)
        {
            // The terms put in may have variables of the same names. Those belong to the rewritten term and stay.
            if (TermMatching.Match<TTerm, TName>(rule.Left, term) is { } found)
            {
                yield return new(TermNames.Substitute(rule.Right, found), rule);
            }
        }
    }

    private sealed record Step(TTerm Result, RewriteRule<TTerm> Rule);
}

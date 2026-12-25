using DSAExperimentation.DataStructures.Symbolic;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Algorithms.Symbolic;

/// <summary>The result of unifying two terms.</summary>
/// <param name="Success">Whether unification succeeded.</param>
/// <param name="Substitution">The most-general substitution when successful.</param>
public sealed record UnificationResult(bool Success, IReadOnlyDictionary<string, Term> Substitution);

/// <summary>Robinson unification with occurs check and substitution composition.</summary>
public static class Unifier
{
    /// <summary>Computes the most-general unifier of two terms.</summary>
    /// <param name="first">The first term.</param>
    /// <param name="second">The second term.</param>
    /// <returns>The result.</returns>
    public static UnificationResult Unify(Term first, Term second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var substitution = new Dictionary<string, Term>(StringComparer.Ordinal);
        return UnifyInternal(first, second, substitution)
            ? new UnificationResult(true, substitution)
            : new UnificationResult(false, new Dictionary<string, Term>());
    }

    /// <summary>Applies a substitution to a term.</summary>
    /// <param name="term">The term.</param>
    /// <param name="substitution">The substitution.</param>
    /// <returns>The substituted term.</returns>
    public static Term Apply(Term term, IReadOnlyDictionary<string, Term> substitution)
    {
        ArgumentNullException.ThrowIfNull(term);
        ArgumentNullException.ThrowIfNull(substitution);

        if (term.IsVariable && substitution.TryGetValue(term.Symbol, out var replacement))
        {
            return Apply(replacement, substitution);
        }

        return term.Arguments.Count == 0
            ? term
            : new Term(term.Symbol, term.Arguments.Select(argument => Apply(argument, substitution)).ToArray());
    }

    /// <summary>Checks that applying the substitution to its values changes nothing.</summary>
    /// <param name="substitution">The substitution.</param>
    /// <returns>True when the substitution is idempotent.</returns>
    public static bool IsIdempotent(IReadOnlyDictionary<string, Term> substitution) =>
        substitution.All(pair => Apply(pair.Value, substitution).Equals(pair.Value));

    private static bool UnifyInternal(Term first, Term second, Dictionary<string, Term> substitution)
    {
        first = Apply(first, substitution);
        second = Apply(second, substitution);

        if (first.Equals(second))
        {
            return true;
        }

        if (first.IsVariable)
        {
            return Bind(first.Symbol, second, substitution);
        }

        if (second.IsVariable)
        {
            return Bind(second.Symbol, first, substitution);
        }

        if (first.Symbol != second.Symbol || first.Arguments.Count != second.Arguments.Count)
        {
            return false;
        }

        for (var index = 0; index < first.Arguments.Count; index++)
        {
            if (!UnifyInternal(first.Arguments[index], second.Arguments[index], substitution))
            {
                return false;
            }
        }

        return true;
    }

    private static bool Bind(string variable, Term term, Dictionary<string, Term> substitution)
    {
        if (term.IsVariable && term.Symbol == variable)
        {
            return true;
        }

        if (Occurs(variable, term, substitution))
        {
            return false;
        }

        substitution[variable] = term;
        return true;
    }

    private static bool Occurs(string variable, Term term, IReadOnlyDictionary<string, Term> substitution)
    {
        if (term.IsVariable)
        {
            if (term.Symbol == variable)
            {
                return true;
            }

            return substitution.TryGetValue(term.Symbol, out var replacement)
                && Occurs(variable, replacement, substitution);
        }

        return term.Arguments.Any(argument => Occurs(variable, argument, substitution));
    }
}

// Without function symbols, terms are equal exactly when the equations connect them, so the classes of a disjoint set
// are the whole answer. They fail to be a solution only when one class holds two constants.
/// <summary>Union-find unification over flat variable/constant terms using the existing DisjointSet.</summary>
public static class UnionFindUnifier
{
    /// <summary>Unifies flat terms by merging their equivalence classes with a DisjointSet.</summary>
    /// <param name="pairs">The pairs of variables or constants to unify.</param>
    /// <returns>The representative substitution, or failure.</returns>
    public static UnificationResult Unify(IReadOnlyList<(Term First, Term Second)> pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);
        var terms = pairs.SelectMany(pair => new[] { pair.First, pair.Second }).Distinct().ToList();
        if (terms.Any(term => term.Arguments.Count > 0))
        {
            throw new ArgumentException("Only variables and constants can be unified by their classes.", nameof(pairs));
        }

        var ids = Enumerable.Range(0, terms.Count).ToDictionary(id => terms[id]);
        var sets = new DisjointSet(terms.Count);
        foreach (var (first, second) in pairs)
        {
            sets.Union(ids[first], ids[second]);
        }

        // A class is represented by its constant, or by its first variable when it has none.
        var representatives = new Dictionary<int, Term>();
        foreach (var term in terms)
        {
            var root = sets.Find(ids[term]);
            if (!representatives.TryGetValue(root, out var current) || (current.IsVariable && !term.IsVariable))
            {
                representatives[root] = term;
            }
            else if (!term.IsVariable)
            {
                return new UnificationResult(false, new Dictionary<string, Term>());
            }
        }

        var substitution = new Dictionary<string, Term>(StringComparer.Ordinal);
        foreach (var term in terms.Where(term => term.IsVariable))
        {
            var representative = representatives[sets.Find(ids[term])];
            if (!representative.Equals(term))
            {
                substitution[term.Symbol] = representative;
            }
        }

        return new UnificationResult(true, substitution);
    }
}

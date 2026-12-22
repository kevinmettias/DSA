using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Symbolic;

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

/// <summary>Union-find unification over flat variable/constant terms using the existing DisjointSet.</summary>
public static class UnionFindUnifier
{
    /// <summary>Unifies flat terms by merging variable equivalence classes with a DisjointSet.</summary>
    /// <param name="pairs">The term pairs to unify.</param>
    /// <returns>The representative substitution, or failure.</returns>
    public static UnificationResult Unify(IReadOnlyList<(Term First, Term Second)> pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);
        var variables = new List<string>();
        var variableIds = new Dictionary<string, int>(StringComparer.Ordinal);
        var constants = new Dictionary<int, string>();

        foreach (var (first, second) in pairs)
        {
            AddTerm(first);
            AddTerm(second);
        }

        if (variables.Count == 0)
        {
            return new UnificationResult(true, new Dictionary<string, Term>());
        }

        var sets = new DisjointSet(variables.Count);

        foreach (var (first, second) in pairs)
        {
            if (first.IsVariable)
            {
                var id = variableIds[first.Symbol];

                if (second.IsVariable)
                {
                    sets.Union(id, variableIds[second.Symbol]);
                }
                else
                {
                    var root = sets.Find(id);

                    if (constants.TryGetValue(root, out var existing) && existing != second.Symbol)
                    {
                        return new UnificationResult(false, new Dictionary<string, Term>());
                    }

                    constants[root] = second.Symbol;
                }
            }
            else if (second.IsVariable)
            {
                var id = variableIds[second.Symbol];
                var root = sets.Find(id);

                if (constants.TryGetValue(root, out var existing) && existing != first.Symbol)
                {
                    return new UnificationResult(false, new Dictionary<string, Term>());
                }

                constants[root] = first.Symbol;
            }
            else if (first.Symbol != second.Symbol)
            {
                return new UnificationResult(false, new Dictionary<string, Term>());
            }
        }

        for (var id = 0; id < variables.Count; id++)
        {
            var root = sets.Find(id);

            if (constants.TryGetValue(root, out var constant))
            {
                constants[ConstantsOwner(root, variables, variableIds, sets)] = constant;
            }
        }

        var substitution = new Dictionary<string, Term>(StringComparer.Ordinal);

        for (var index = 0; index < variables.Count; index++)
        {
            var root = sets.Find(index);

            if (constants.TryGetValue(root, out var constant))
            {
                substitution[variables[index]] = Term.Constant(constant);
            }
            else if (root != index)
            {
                substitution[variables[index]] = Term.Variable(variables[root]);
            }
        }

        return new UnificationResult(true, substitution);

        void AddTerm(Term term)
        {
            if (term.IsVariable && !variableIds.ContainsKey(term.Symbol))
            {
                variableIds[term.Symbol] = variables.Count;
                variables.Add(term.Symbol);
            }
        }
    }

    private static int ConstantsOwner(
        int root,
        List<string> variables,
        Dictionary<string, int> variableIds,
        DisjointSet sets)
    {
        for (var index = 0; index < variables.Count; index++)
        {
            if (sets.Find(index) == root)
            {
                return index;
            }
        }

        return root;
    }
}

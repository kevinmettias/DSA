namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// A pattern is a term of the same family whose names are holes. A hole takes any term, and the same one each time it
// occurs. This is the half of unification where only one side has holes, so nothing has to be solved: every hole is met
// with the term it must take. Unification (UnionFindUnifier) is for two sides with holes.
/// <summary>Matching a term against a pattern, for every family of terms with names.</summary>
public static class TermMatching
{
    /// <summary>Finds what each name of a pattern has to stand for to make the pattern a given term.</summary>
    /// <typeparam name="TTerm">The family of terms.</typeparam>
    /// <typeparam name="TName">The type of the names.</typeparam>
    /// <param name="pattern">The pattern. No node of it binds a name.</param>
    /// <param name="term">The term.</param>
    /// <returns>The term for each name, or <see langword="null"/> when the term is not of the pattern's shape.</returns>
    public static IReadOnlyDictionary<TName, TTerm>? Match<TTerm, TName>(TTerm pattern, TTerm term)
        where TTerm : class, INamedTerm<TTerm, TName>, IEquatable<TTerm>
        where TName : notnull
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(term);
        var found = new Dictionary<TName, TTerm>();
        var open = new Stack<(TTerm Pattern, TTerm Term)>([(pattern, term)]);

        while (open.TryPop(out var pair))
        {
            if (pair.Pattern.TryGetOccurrence(out var name))
            {
                if (!found.TryAdd(name, pair.Term) && !found[name].Equals(pair.Term))
                {
                    return null;
                }

                continue;
            }

            // A name in the term is a name like any other constant, and no node of the pattern but a hole takes it.
            if (pair.Term.TryGetOccurrence(out _) || !pair.Pattern.HasSameLabel(pair.Term))
            {
                return null;
            }

            for (var index = 0; index < pair.Pattern.PartCount; index++)
            {
                open.Push((pair.Pattern.Part(index), pair.Term.Part(index)));
            }
        }

        return found;
    }
}

namespace DSAExperimentation.Domain.Mathematics.Category;

// A horn is a simplex of dimension n without its inside and without one of its faces: an (n - 1)-simplex for each of the
// other faces, which fit together along the faces that they share. Filling it means to find an n-simplex with those faces. In
// the nerve of a category, two arrows in a row are a horn of dimension 2 without its face 1, and what fills it is their
// composite, so horns without an inner face, one that is neither the first nor the last, all have a filler and only one; that
// tells nerves from other simplicial sets. When every horn has a filler, the set is a Kan complex, the simplicial form of a
// space; a nerve is one exactly when every arrow has an inverse. With fillers for the inner horns only, but not one for each,
// it is a category in which composition is settled up to deformation.
/// <summary>Horns in a finite simplicial set and the simplices that fill them.</summary>
public static class HornFilling
{
    /// <summary>All horns of a dimension without a given face.</summary>
    /// <param name="set">The simplicial set.</param>
    /// <param name="degree">The dimension n of the simplices that could fill them, from 1.</param>
    /// <param name="missing">The face that is left out, from 0 to n.</param>
    /// <returns>For each horn the simplex at every face, with -1 at the one left out.</returns>
    public static IEnumerable<int[]> Horns(ISimplicialSet set, int degree, int missing)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(degree, set.Degree);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)missing, (uint)degree, nameof(missing));
        return From([.. Enumerable.Repeat(-1, degree + 1)], 0);

        IEnumerable<int[]> From(int[] horn, int face)
        {
            if (face > degree)
            {
                return [[.. horn]];
            }

            if (face == missing)
            {
                return From(horn, face + 1);
            }

            return Enumerable.Range(0, set.Count(degree - 1)).Where(simplex => Fits(horn, face, simplex)).SelectMany(simplex =>
            {
                horn[face] = simplex;
                return From([.. horn], face + 1);
            });
        }

        // For i < j, face i of the simplex at j is face j - 1 of the one at i.
        bool Fits(int[] horn, int face, int simplex) => degree == 1 || Enumerable.Range(0, face).All(earlier =>
            earlier == missing || set.Face(degree - 1, simplex, earlier) == set.Face(degree - 1, horn[earlier], face - 1));
    }

    /// <summary>The simplices that fill a horn.</summary>
    /// <param name="set">The simplicial set.</param>
    /// <param name="horn">The simplex at every face, with -1 at the one left out.</param>
    /// <returns>The simplices with those faces.</returns>
    public static IReadOnlyList<int> Fillers(ISimplicialSet set, IReadOnlyList<int> horn)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentNullException.ThrowIfNull(horn);
        var degree = horn.Count - 1;
        return [.. Enumerable.Range(0, set.Count(degree)).Where(simplex =>
            Enumerable.Range(0, horn.Count).All(face => horn[face] < 0 || set.Face(degree, simplex, face) == horn[face]))];
    }

    /// <summary>Whether every horn has a filler, up to the highest dimension that the set holds.</summary>
    /// <param name="set">The simplicial set.</param>
    /// <returns>True when no horn shows that it is not a Kan complex.</returns>
    public static bool IsKan(ISimplicialSet set) => All(set, false, count => count > 0);

    /// <summary>Whether every inner horn has a filler, up to the highest dimension that the set holds.</summary>
    /// <param name="set">The simplicial set.</param>
    /// <returns>True when no inner horn shows that arrows cannot be composed.</returns>
    public static bool HasInnerFillers(ISimplicialSet set) => All(set, true, count => count > 0);

    /// <summary>Whether every inner horn has just one filler, up to the highest dimension that the set holds.</summary>
    /// <param name="set">The simplicial set.</param>
    /// <returns>True when no inner horn shows that the set is not the nerve of a category.</returns>
    public static bool HasUniqueInnerFillers(ISimplicialSet set) => All(set, true, count => count == 1);

    private static bool All(ISimplicialSet set, bool inner, Func<int, bool> isEnough)
    {
        ArgumentNullException.ThrowIfNull(set);
        return Enumerable.Range(1, set.Degree).All(degree => Enumerable.Range(0, degree + 1)
            .Where(missing => !inner || (missing > 0 && missing < degree))
            .All(missing => All(degree, missing)));

        // Counted for all simplices at once, so that a horn does not have to be compared with each of them.
        bool All(int degree, int missing)
        {
            var fillers = Enumerable.Range(0, set.Count(degree))
                .CountBy(simplex => string.Join(",", Enumerable.Range(0, degree + 1).Select(face => face == missing ? -1 : set.Face(degree, simplex, face))))
                .ToDictionary(StringComparer.Ordinal);
            return Horns(set, degree, missing).All(horn => isEnough(fillers.GetValueOrDefault(string.Join(",", horn))));
        }
    }
}

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

// Preserving a relation R means that R(a, b) implies R(f(a), f(b)). A relation is the union of its pairs, and a
// union of preserved relations is preserved, so f preserves every relation exactly when it preserves every
// relation of one pair: size² of them instead of 2^(size²).
/// <summary>Reynolds parametricity: a relation-preserving function on a finite type.</summary>
public static class Parametricity
{
    /// <summary>Checks that a unary function preserves every binary relation on the finite type.</summary>
    /// <param name="function">The function table f(x).</param>
    /// <param name="size">The finite type size.</param>
    /// <returns>True when f preserves every relation, which forces identity.</returns>
    public static bool PreservesAllRelations(Func<int, int> function, int size)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        for (var first = 0; first < size; first++)
        {
            for (var second = 0; second < size; second++)
            {
                if ((function(first), function(second)) != (first, second))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // A program of a type ∀X.T cannot look into X, so it does the same whatever X is: its values over any two sets are related by
    // every relation between them. Asking that for small sets leaves few candidates, and for simple types exactly the programs.
    /// <summary>Lists the families, one value over each set of 1, 2, … elements, that every relation between the sets respects.</summary>
    /// <param name="type">The type of the values.</param>
    /// <param name="largest">The number of elements of the largest set.</param>
    /// <returns>The families, each by the numbers of its values.</returns>
    public static IReadOnlyList<int[]> Families(PolymorphicType type, int largest)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(largest);
        IEnumerable<int[]> families = [[]];

        for (var size = 1; size <= largest; size++)
        {
            int[] alone = [.. Enumerable.Range(0, type.Count(size)).Where(value => Relations(size, size).All(relation => type.AreRelated(relation, value, value)))];
            families = [.. families.SelectMany(family => alone.Select(value => (int[])[.. family, value])).Where(FitsTheSmallerSets)];
        }

        return [.. families];

        bool FitsTheSmallerSets(int[] family) => Enumerable.Range(1, family.Length - 1)
            .All(smaller => Relations(smaller, family.Length).All(relation => type.AreRelated(relation, family[smaller - 1], family[^1])));
    }

    private static IEnumerable<bool[,]> Relations(int rows, int columns) => Enumerable.Range(0, 1 << (rows * columns)).Select(mask =>
    {
        var relation = new bool[rows, columns];

        for (var pair = 0; pair < rows * columns; pair++)
        {
            relation[pair / columns, pair % columns] = ((mask >> pair) & 1) != 0;
        }

        return relation;
    });
}

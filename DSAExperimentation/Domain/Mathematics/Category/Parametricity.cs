namespace DSAExperimentation.Domain.Mathematics.Category;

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
}

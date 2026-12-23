namespace DSAExperimentation.Domain.Mathematics.Category;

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
        var relationCount = 1 << (size * size);

        for (var mask = 0; mask < relationCount; mask++)
        {
            for (var first = 0; first < size; first++)
            {
                for (var second = 0; second < size; second++)
                {
                    if ((mask & (1 << ((first * size) + second))) == 0)
                    {
                        continue;
                    }

                    var mappedPair = (function(first) * size) + function(second);
                    if ((mask & (1 << mappedPair)) == 0)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}

using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Measure;

// Rejecting at an outcome costs its chance under the first law and gains its chance under the second. So the outcomes are taken
// in the order of gain for cost until the allowed size is used up, and the last ones are taken in part. No other test of that
// size has more power: it would have to give up some outcomes for others that gain less for the same cost.
/// <summary>The most powerful test of one law of the outcomes against another.</summary>
public static class NeymanPearson
{
    /// <summary>Finds the test with the most power among those that are wrong no more often than allowed.</summary>
    /// <param name="first">The chance of each outcome under the law that is to be rejected.</param>
    /// <param name="second">The chance of each outcome under the other law.</param>
    /// <param name="size">The largest chance, from 0 to 1, of rejecting the first law when it holds.</param>
    /// <returns>The test, which treats outcomes with the same ratio of the two chances alike.</returns>
    public static RandomizedTest MostPowerful(IReadOnlyList<Rational> first, IReadOnlyList<Rational> second, Rational size)
    {
        FiniteLaw.Require(first, nameof(first));
        FiniteLaw.Require(second, nameof(second));
        ArgumentOutOfRangeException.ThrowIfLessThan(size, Rational.Identity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, Rational.One);

        if (first.Count != second.Count)
        {
            throw new ArgumentException("Both laws must give a chance to each outcome.", nameof(second));
        }

        var rejections = new Rational[first.Count];
        var left = size;

        // An outcome that the second law never gives is worth nothing, whatever it costs.
        foreach (var alike in Enumerable.Range(0, first.Count)
            .Where(outcome => second[outcome].Sign > 0)
            .GroupBy(outcome => first[outcome] / second[outcome])
            .OrderBy(group => group.Key))
        {
            var cost = FiniteLaw.Sum(alike.Select(outcome => first[outcome]));
            var share = cost <= left ? Rational.One : left / cost;

            foreach (var outcome in alike)
            {
                rejections[outcome] = share;
            }

            left -= share * cost;
        }

        return new(rejections, size - left, FiniteLaw.Sum(rejections.Zip(second, Rational.Multiply)));
    }
}

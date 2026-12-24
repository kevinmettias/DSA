using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>What a list of chances must meet to be a law of finitely many outcomes.</summary>
internal static class FiniteLaw
{
    private const double SumTolerance = 1e-9;

    public static void Require(IReadOnlyList<double> chances, string name)
    {
        ArgumentNullException.ThrowIfNull(chances, name);

        if (chances.Any(chance => !(chance >= 0)) || !(Math.Abs(chances.Sum() - 1) <= SumTolerance))
        {
            throw new ArgumentException("The chances must not be negative and must add up to 1.", name);
        }
    }

    public static void Require(IReadOnlyList<Rational> chances, string name)
    {
        ArgumentNullException.ThrowIfNull(chances, name);

        if (chances.Any(chance => chance.Sign < 0) || Sum(chances) != Rational.One)
        {
            throw new ArgumentException("The chances must not be negative and must add up to 1.", name);
        }
    }

    public static Rational Sum(IEnumerable<Rational> terms) => terms.Aggregate(Rational.Identity, Rational.Combine);
}

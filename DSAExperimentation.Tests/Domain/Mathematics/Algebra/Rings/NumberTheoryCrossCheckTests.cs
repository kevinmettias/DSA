using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

// The review's contract-testing posture applied to the number-theory family: each fast routine is
// checked on seeded inputs against an independent slow reference - divisors searched by trial, the
// least common multiple built from that divisor, modular power by repeated multiplication, the
// integer root corrected from the floating estimate, primality by trial division, and a factorization
// whose product must return the number and whose factors must all be prime. None of the references
// reuse the routine under test.
public sealed partial class NumberTheoryCrossCheckTests
{
    private const int SampleCount = 200;

    [Fact]
    public void Gcd_MatchesTheDivisorSearch()
    {
        var random = new Random(11111);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var first = random.Next(-10_000, 10_001);
            var second = random.Next(-10_000, 10_001);

            Assert.Equal(DivisorSearch(first, second), GreatestCommonDivisor.Of(first, second));
            Assert.Equal(GreatestCommonDivisor.Of(first, second), GreatestCommonDivisor.Of(second, first));
        }
    }

    [Fact]
    public void Lcm_MatchesTheMultipleOfTheDivisorSearch()
    {
        var random = new Random(22222);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var first = random.Next(1, 2_001);
            var second = random.Next(1, 2_001);
            var expected = (long)first / DivisorSearch(first, second) * second;

            Assert.Equal(expected, LeastCommonMultiple.Of(first, second));
        }
    }

    // The reference divisor: searched downward from the smaller magnitude, handling zero inputs.
    private static int DivisorSearch(int first, int second)
    {
        var left = Math.Abs(first);
        var right = Math.Abs(second);

        if (left == 0)
        {
            return right;
        }

        if (right == 0)
        {
            return left;
        }

        for (var candidate = Math.Min(left, right); candidate > 1; candidate--)
        {
            if (left % candidate == 0 && right % candidate == 0)
            {
                return candidate;
            }
        }

        return 1;
    }
}

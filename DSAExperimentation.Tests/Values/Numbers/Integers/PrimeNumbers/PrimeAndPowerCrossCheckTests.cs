using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;
using DSAExperimentation.Values.Numbers.Integers.Roots;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.PrimeNumbers;

// The power, root and prime half of the number-theory family's cross-check: modular power against
// repeated multiplication, the integer root against a corrected floating estimate, primality against
// trial division, and the distinct factors against the primes that divide the number and the
// remainder that dividing them all out leaves.
public sealed partial class PrimeAndPowerCrossCheckTests
{
    private const int SampleCount = 200;

    [Fact]
    public void ModularPower_MatchesRepeatedMultiplication()
    {
        var random = new Random(33333);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var value = random.Next(-50, 51);
            var exponent = random.Next(0, 21);
            var modulus = random.Next(1, 98);
            var expected = 1 % modulus;

            for (var step = 0; step < exponent; step++)
            {
                expected = expected * value % modulus;
            }

            Assert.Equal(expected, ModularPower.Of(value, exponent, modulus));
        }
    }

    [Fact]
    public void IntegerSquareRoot_MatchesTheCorrectedFloat()
    {
        var random = new Random(44444);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var value = random.Next(0, 100_001);
            var expected = (int)Math.Sqrt(value);

            while ((long)(expected + 1) * (expected + 1) <= value)
            {
                expected++;
            }

            while ((long)expected * expected > value)
            {
                expected--;
            }

            Assert.Equal(expected, IntegerSquareRoot.Floor(value));
        }
    }

    [Fact]
    public void Primality_MatchesTrialDivision()
    {
        var random = new Random(55555);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var value = random.Next(0, 100_001);

            Assert.Equal(IsPrimeByTrialDivision(value), Primality.IsPrime(value));
        }
    }

    [Fact]
    public void DistinctPrimeFactors_MultiplyBackToTheNumber()
    {
        var random = new Random(66666);

        for (var sample = 0; sample < SampleCount; sample++)
        {
            var value = random.Next(2, 100_001);
            var factors = PrimeFactorization.Distinct(value).ToList();
            var reduced = value;

            Assert.All(factors, factor => Assert.True(IsPrimeByTrialDivision(factor)));
            Assert.Equal(factors.Order(), factors);
            Assert.Equal(factors.Count, factors.Distinct().Count());

            foreach (var factor in factors)
            {
                Assert.Equal(0, value % factor);

                while (reduced % factor == 0)
                {
                    reduced /= factor;
                }
            }

            // The distinct factors each once: dividing them all out leaves nothing but their powers,
            // so the remainder is one exactly when the list is the value's whole prime support.
            Assert.Equal(1, reduced);
        }
    }

    private static bool IsPrimeByTrialDivision(int value)
    {
        if (value < 2)
        {
            return false;
        }

        for (var divisor = 2; (long)divisor * divisor <= value; divisor++)
        {
            if (value % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }
}

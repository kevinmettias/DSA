namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Classical multiplicative order finding used as Shor's period-finding witness.</summary>
public static class ShorPeriodFinding
{
    /// <summary>Finds the multiplicative order of a modulo a positive modulus by repeated multiplication.</summary>
    /// <param name="a">The base, coprime to the modulus.</param>
    /// <param name="modulus">The modulus greater than one.</param>
    /// <returns>The least positive order r with a^r ≡ 1 (mod modulus).</returns>
    public static int FindOrder(int a, int modulus)
    {
        if (modulus <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(modulus));
        }

        if (a <= 0 || a >= modulus)
        {
            throw new ArgumentOutOfRangeException(nameof(a));
        }

        if (GreatestCommonDivisor(a, modulus) != 1)
        {
            throw new ArgumentException("The base must be coprime to the modulus.", nameof(a));
        }

        var value = a % modulus;
        for (var order = 1; order <= modulus; order++)
        {
            if (value == 1)
            {
                return order;
            }

            value = (int)(((long)value * a) % modulus);
        }

        throw new InvalidOperationException("No multiplicative order found.");
    }

    /// <summary>Factors a small odd composite by the order-finding reduction.</summary>
    /// <param name="composite">The integer to factor.</param>
    /// <returns>A nontrivial factor pair, or null when no base yields one.</returns>
    public static (int First, int Second)? Factor(int composite)
    {
        if (composite < 4)
        {
            throw new ArgumentOutOfRangeException(nameof(composite));
        }

        for (var a = 2; a < composite; a++)
        {
            if (GreatestCommonDivisor(a, composite) != 1)
            {
                var factor = GreatestCommonDivisor(a, composite);
                if (factor > 1 && factor < composite)
                {
                    return (factor, composite / factor);
                }

                continue;
            }

            var order = FindOrder(a, composite);
            if (order % 2 != 0)
            {
                continue;
            }

            var root = PowModulo(a, order / 2, composite);
            if (root == 1 || root == composite - 1)
            {
                continue;
            }

            var first = GreatestCommonDivisor(root - 1, composite);
            if (first > 1 && first < composite)
            {
                return (first, composite / first);
            }

            var second = GreatestCommonDivisor(root + 1, composite);
            if (second > 1 && second < composite)
            {
                return (second, composite / second);
            }
        }

        return null;
    }

    private static int PowModulo(int baseValue, int exponent, int modulus)
    {
        long result = 1;
        long value = baseValue % modulus;
        var power = exponent;
        while (power > 0)
        {
            if ((power & 1) == 1)
            {
                result = (result * value) % modulus;
            }

            value = (value * value) % modulus;
            power >>= 1;
        }

        return (int)result;
    }

    private static int GreatestCommonDivisor(int left, int right)
    {
        var first = Math.Abs(left);
        var second = Math.Abs(right);
        while (second != 0)
        {
            (first, second) = (second, first % second);
        }

        return first;
    }
}

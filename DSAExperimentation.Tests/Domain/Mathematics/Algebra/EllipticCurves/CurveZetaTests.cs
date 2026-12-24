using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.EllipticCurves;

public sealed class CurveZetaTests
{
    // The first counts of a curve foretell the later ones, which are counted here by trying every x of the larger field.
    [Theory]
    [InlineData(3, new[] { 1, 2, 0, 1 }, 1, 5)]
    [InlineData(3, new[] { 1, 2, 0, 0, 0, 1 }, 2, 6)]
    [InlineData(5, new[] { 1, 1, 0, 0, 0, 1 }, 2, 4)]
    [InlineData(5, new[] { 2, 0, 1, 0, 0, 0, 0, 1 }, 3, 4)]
    [InlineData(3, new[] { 1, 0, 0, 0, 1, 0, 0, 1 }, 3, 6)]
    public void PointCount_HyperellipticCurves_AreThoseCounted(int prime, int[] right, int genus, int maxDegree)
    {
        Assert.True(IsSmooth(prime, right));
        BigInteger[] counts = [.. Enumerable.Range(1, maxDegree).Select(degree => (BigInteger)Count(prime, right, degree))];
        var zeta = new CurveZeta(prime, counts[..genus]);

        Assert.Equal(counts, Enumerable.Range(1, maxDegree).Select(zeta.PointCount));
        Assert.All(Enumerable.Range(1, 40), degree => Assert.True(zeta.SatisfiesHasseWeilBound(degree)));
    }

    // The Klein quartic over the field with 2 elements has 3, 5 and 24 points over the first extensions, and the numerator
    // 1 + 5T³ + 8T⁶. The projective line has no numerator. Over F₅, y² = x³ − x has 8 points and so the numerator 1 + 2T + 5T².
    [Fact]
    public void Numerator_KnownCurves_IsTheKnownOne()
    {
        var klein = new CurveZeta(2, [3, 5, 24]);
        Assert.Equal([1, 0, 0, 5, 0, 0, 8], klein.Numerator);
        Assert.Equal(14, klein.JacobianOrder);

        var line = new CurveZeta(7, []);
        Assert.Equal([8, 50, 344], Enumerable.Range(1, 3).Select(line.PointCount));

        var elliptic = new CurveZeta(5, [8]);
        Assert.Equal([1, 2, 5], elliptic.Numerator);
        Assert.Equal(8, elliptic.JacobianOrder);
    }

    [Fact]
    public void Constructor_CountsOfNoCurve_AreRefusedOrBreakTheBound()
    {
        Assert.Throws<ArgumentException>(() => new CurveZeta(3, [4, 9]));
        Assert.False(new CurveZeta(5, [12]).SatisfiesHasseWeilBound(1));
        Assert.True(new CurveZeta(5, [10]).SatisfiesHasseWeilBound(1));
    }

    // y² = f(x) with f of odd degree has one point at infinity, and over x as many points as f(x) has square roots.
    private static int Count(int prime, int[] right, int degree)
    {
        var modulus = Irreducible(prime, degree);
        var size = (int)Math.Pow(prime, degree);
        var roots = Enumerable.Range(0, size).Select(y => Times(y, y, prime, modulus)).CountBy(square => square).ToDictionary();
        return 1 + Enumerable.Range(0, size).Sum(x => roots.GetValueOrDefault(
            right.Reverse().Aggregate(0, (value, coefficient) => Plus(Times(value, x, prime, modulus), coefficient, prime))));
    }

    // An element of the extension is a polynomial below the modulus, written as a number whose digits are the coefficients.
    private static int[] Digits(int value, int prime, int count) => [.. Enumerable.Range(0, count).Select(place => value / (int)Math.Pow(prime, place) % prime)];

    private static int Number(int[] digits, int prime) => digits.Reverse().Aggregate(0, (value, digit) => (value * prime) + digit);

    private static int Plus(int left, int right, int prime) =>
        Number([.. Digits(left, prime, 12).Zip(Digits(right, prime, 12), (x, y) => (x + y) % prime)], prime);

    private static int Times(int left, int right, int prime, int[] modulus)
    {
        var degree = modulus.Length - 1;
        var (first, second, product) = (Digits(left, prime, degree), Digits(right, prime, degree), new int[2 * degree]);

        for (var place = 0; place < degree * degree; place++)
        {
            product[(place / degree) + (place % degree)] += first[place / degree] * second[place % degree];
        }

        for (var top = product.Length - 1; top >= degree; top--)
        {
            var factor = product[top] % prime;

            for (var place = 0; place <= degree; place++)
            {
                product[top - degree + place] = (((product[top - degree + place] - (factor * modulus[place])) % prime) + prime) % prime;
            }
        }

        return Number([.. product[..degree].Select(digit => digit % prime)], prime);
    }

    // The first polynomial with leading coefficient 1 that no smaller one divides.
    private static int[] Irreducible(int prime, int degree) => Enumerable.Range(0, (int)Math.Pow(prime, degree))
        .Select(lower => (int[])[.. Digits(lower, prime, degree), 1])
        .First(candidate => Enumerable.Range(1, degree / 2).All(small => Enumerable.Range(0, (int)Math.Pow(prime, small))
            .All(lower => Remainder(candidate, [.. Digits(lower, prime, small), 1], prime).Any(digit => digit != 0))));

    private static int[] Remainder(int[] dividend, int[] divisor, int prime)
    {
        var rest = (int[])dividend.Clone();
        var inverse = Enumerable.Range(1, prime - 1).First(value => value * divisor[^1] % prime == 1);

        for (var top = rest.Length - 1; top >= divisor.Length - 1; top--)
        {
            var factor = rest[top] * inverse % prime;

            for (var place = 0; place < divisor.Length; place++)
            {
                ref var digit = ref rest[top - divisor.Length + 1 + place];
                digit = (((digit - (factor * divisor[place])) % prime) + prime) % prime;
            }
        }

        return rest[..Math.Min(rest.Length, divisor.Length - 1)];
    }

    // The curve is smooth when f and its derivative have no common factor.
    private static bool IsSmooth(int prime, int[] right)
    {
        static int[] Trimmed(int[] digits) => digits[..(Array.FindLastIndex(digits, digit => digit != 0) + 1)];
        var (first, second) = (Trimmed(right), Trimmed([.. right.Skip(1).Select((coefficient, place) => (place + 1) * coefficient % prime)]));

        while (second.Length > 0)
        {
            (first, second) = (second, Trimmed(Remainder(first, second, prime)));
        }

        return first.Length == 1;
    }
}

using DSAExperimentation.Algorithms.Sequences.Scans;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Scans;

// The monoid scans (Domain/Mathematics/Algebra/Monoids/Scan) and ExceptSelf over them: every scan against a naive fold of the prefix or suffix it stands for, under a commutative monoid
// (addition, maximum) and a non-commutative one (concatenation, which exposes any reordering), and
// ExceptSelf against folding all but one value - products with zeros among them, since no division is
// involved.
public sealed class ScanTests
{
    private const int RunCount = 100;
    private const int MaxLength = 12;
    private const int Seed = 2026;

    [Fact]
    public void Scans_UnderAdditionMaximumAndConcatenation_MatchNaiveFolds()
    {
        var random = new Random(Seed);

        for (var run = 0; run < RunCount; run++)
        {
            int[] numbers = [.. Enumerable.Range(0, random.Next(MaxLength)).Select(_ => random.Next(-9, 10))];
            string[] words = [.. numbers.Select(number => ((char)('a' + Math.Abs(number))).ToString())];

            AssertScans<Addition<int>, int>(numbers);
            AssertScans<Maximum<int>, int>(numbers);
            AssertScans<Concatenation, string>(words);
        }
    }

    [Fact]
    public void ExceptSelf_ProductsWithZerosAndConcatenation_MatchFoldingAllButOne()
    {
        var random = new Random(Seed);

        for (var run = 0; run < RunCount; run++)
        {
            long[] numbers = [.. Enumerable.Range(0, random.Next(MaxLength)).Select(_ => (long)random.Next(-3, 4))];
            string[] words = [.. numbers.Select(number => ((char)('a' + Math.Abs(number))).ToString())];

            AssertExceptSelf<Multiplication<long>, long>(numbers);
            AssertExceptSelf<Concatenation, string>(words);
        }
    }

    [Fact]
    public void Scans_WithAMisSizedDestination_Throw()
    {
        Assert.Throws<ArgumentException>(() => Scan.Inclusive<Addition<int>, int>([1, 2], new int[3]));
        Assert.Throws<ArgumentException>(() => Scan.Exclusive<Addition<int>, int>([1, 2], new int[2]));
        Assert.Throws<ArgumentException>(() => Scan.ExclusiveFromRight<Addition<int>, int>([1, 2], new int[2]));
        Assert.Throws<ArgumentException>(() => ExceptSelf.Combine<Addition<int>, int>([1, 2], new int[1]));
    }

    private static void AssertScans<TMonoid, Element>(Element[] values)
        where TMonoid : struct, IMonoid<Element>
    {
        var inclusive = new Element[values.Length];
        var exclusive = new Element[values.Length + 1];
        var fromRight = new Element[values.Length + 1];

        Scan.Inclusive<TMonoid, Element>(values, inclusive);
        Scan.Exclusive<TMonoid, Element>(values, exclusive);
        Scan.ExclusiveFromRight<TMonoid, Element>(values, fromRight);

        Assert.Equal(Enumerable.Range(0, values.Length).Select(end => Fold<TMonoid, Element>(values[..(end + 1)])), inclusive);
        Assert.Equal(Enumerable.Range(0, values.Length + 1).Select(end => Fold<TMonoid, Element>(values[..end])), exclusive);
        Assert.Equal(Enumerable.Range(0, values.Length + 1).Select(start => Fold<TMonoid, Element>(values[start..])), fromRight);
    }

    private static void AssertExceptSelf<TMonoid, Element>(Element[] values)
        where TMonoid : struct, IMonoid<Element>
    {
        var combined = new Element[values.Length];
        ExceptSelf.Combine<TMonoid, Element>(values, combined);

        Assert.Equal(
            Enumerable.Range(0, values.Length).Select(skip => Fold<TMonoid, Element>([.. values[..skip], .. values[(skip + 1)..]])),
            combined);
    }

    private static Element Fold<TMonoid, Element>(Element[] values)
        where TMonoid : struct, IMonoid<Element>
        => values.Aggregate(TMonoid.Identity, TMonoid.Combine);

    // String concatenation: associative with the empty identity, and not commutative.
    private readonly struct Concatenation : IMonoid<string>
    {
        public static string Identity => string.Empty;

        public static string Combine(string left, string right) => left + right;
    }
}

using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids;

// The semigroup law every monoid inherits: associativity, with no identity required. Existing monoid
// witnesses are held to it through the weaker contract, and a non-commutative witness proves the law
// does not assume order.
public sealed class SemigroupLawTests
{
    private static readonly int[] Integers = [-3, -1, 0, 1, 2, 5];
    private static readonly string[] Words = ["", "a", "ab", "ba", "abc"];

    [Fact]
    public void Addition_HoldsTheSemigroupLaw() => AssertAssociative<int, Addition<int>>(Integers);

    [Fact]
    public void Multiplication_HoldsTheSemigroupLaw() => AssertAssociative<int, Multiplication<int>>(Integers);

    [Fact]
    public void Concatenation_HoldsTheSemigroupLawWithoutCommuting() => AssertAssociative<string, Concatenation>(Words);

    [Fact]
    public void Concatenation_DoesNotCommute() => Assert.NotEqual(Concatenation.Combine("ab", "ba"), Concatenation.Combine("ba", "ab"));

    private static void AssertAssociative<TElement, TOperation>(IReadOnlyList<TElement> sample)
        where TOperation : ISemigroup<TElement>
    {
        foreach (var first in sample)
        {
            foreach (var second in sample)
            {
                foreach (var third in sample)
                {
                    Assert.Equal(
                        TOperation.Combine(TOperation.Combine(first, second), third),
                        TOperation.Combine(first, TOperation.Combine(second, third)));
                }
            }
        }
    }

    private readonly struct Concatenation : ISemigroup<string>
    {
        public static string Combine(string left, string right) => left + right;
    }
}

using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids;

// The review's law-based contract tests (the architecture review of 2026-12-04, its contract-testing
// passage): every shipped algebra witness is held to the laws its contract states - associativity
// and identity for a monoid, an inverse on both sides for a group, a commuting combine where the
// contract claims one, an idempotent repeat where it claims that, and the integer module's Scale
// equal to repeated Combine. The samples are fixed, so a failure reproduces, and the helpers are
// generic over the contract, so a new witness is tested by naming it here.
public sealed partial class AlgebraLawTests
{
    private static readonly int[] Integers = [-4, -1, 0, 1, 2, 7];

    private static readonly int[] Bits = [0, 1, 2, 5, 255];

    // The gcd's domain is the non-negative integers, where 0 is its identity and it is idempotent.
    private static readonly int[] NonNegatives = [0, 1, 2, 6, 12, 18, 35];

    [Fact]
    public void Addition_HoldsTheIntegerModuleLaws()
    {
        AssertMonoidLaws<int, Addition<int>>(Integers);
        AssertGroupLaws<int, Addition<int>>(Integers);
        AssertCommutativeLaws<int, Addition<int>>(Integers);
        AssertScaleEqualsRepeatedCombine(Integers);
    }

    [Fact]
    public void BitwiseXor_HoldsTheAbelianGroupLaws()
    {
        AssertMonoidLaws<int, BitwiseXor<int>>(Bits);
        AssertGroupLaws<int, BitwiseXor<int>>(Bits);
        AssertCommutativeLaws<int, BitwiseXor<int>>(Bits);
    }

    [Fact]
    public void Minimum_HoldsTheIdempotentCommutativeMonoidLaws()
    {
        AssertMonoidLaws<int, Minimum<int>>(Integers);
        AssertCommutativeLaws<int, Minimum<int>>(Integers);
        AssertIdempotentLaws<int, Minimum<int>>(Integers);
    }

    [Fact]
    public void Maximum_HoldsTheIdempotentCommutativeMonoidLaws()
    {
        AssertMonoidLaws<int, Maximum<int>>(Integers);
        AssertCommutativeLaws<int, Maximum<int>>(Integers);
        AssertIdempotentLaws<int, Maximum<int>>(Integers);
    }

    [Fact]
    public void Gcd_HoldsTheIdempotentCommutativeMonoidLaws()
    {
        AssertMonoidLaws<int, GcdOperation<int>>(NonNegatives);
        AssertCommutativeLaws<int, GcdOperation<int>>(NonNegatives);
        AssertIdempotentLaws<int, GcdOperation<int>>(NonNegatives);
    }

    [Fact]
    public void Multiplication_HoldsTheCommutativeMonoidLaws()
    {
        var factors = new[] { -3, -1, 1, 2, 4 };

        AssertMonoidLaws<int, Multiplication<int>>(factors);
        AssertCommutativeLaws<int, Multiplication<int>>(factors);
    }

    // The review's dual-of example: the minimum and the maximum are one order seen from two sides,
    // min(x, y) = -max(-x, -y). The sample stays away from int's extremes, where negation overflows.
    [Fact]
    public void MinimumAndMaximum_AreDualUnderNegation()
    {
        foreach (var left in Integers)
        {
            foreach (var right in Integers)
            {
                Assert.Equal(
                    Minimum<int>.Combine(left, right),
                    -Maximum<int>.Combine(-left, -right));
            }
        }
    }

    [Fact]
    public void DirectProduct_HoldsTheAbelianGroupLaws()
    {
        var pairs = Integers
            .SelectMany(first => Integers.Select(second => (First: first, Second: second)))
            .ToList();

        AssertMonoidLaws<(int First, int Second), DirectProduct<int, int, Addition<int>, BitwiseXor<int>>>(pairs);
        AssertGroupLaws<(int First, int Second), DirectProduct<int, int, Addition<int>, BitwiseXor<int>>>(pairs);
        AssertCommutativeLaws<(int First, int Second), DirectProduct<int, int, Addition<int>, BitwiseXor<int>>>(pairs);
    }

    private static void AssertMonoidLaws<TElement, TOperation>(IReadOnlyList<TElement> sample)
        where TOperation : IMonoid<TElement>
    {
        foreach (var element in sample)
        {
            Assert.Equal(element, TOperation.Combine(element, TOperation.Identity));
            Assert.Equal(element, TOperation.Combine(TOperation.Identity, element));
        }

        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                foreach (var third in sample)
                {
                    Assert.Equal(
                        TOperation.Combine(TOperation.Combine(left, right), third),
                        TOperation.Combine(left, TOperation.Combine(right, third)));
                }
            }
        }
    }

    private static void AssertGroupLaws<TElement, TOperation>(IReadOnlyList<TElement> sample)
        where TOperation : IGroup<TElement>
    {
        foreach (var element in sample)
        {
            Assert.Equal(TOperation.Identity, TOperation.Combine(element, TOperation.Invert(element)));
            Assert.Equal(TOperation.Identity, TOperation.Combine(TOperation.Invert(element), element));
        }
    }

    private static void AssertCommutativeLaws<TElement, TOperation>(IReadOnlyList<TElement> sample)
        where TOperation : ICommutativeMonoid<TElement>
    {
        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.Equal(TOperation.Combine(left, right), TOperation.Combine(right, left));
            }
        }
    }

    private static void AssertIdempotentLaws<TElement, TOperation>(IReadOnlyList<TElement> sample)
        where TOperation : IIdempotentMonoid<TElement>
    {
        foreach (var element in sample)
        {
            Assert.Equal(element, TOperation.Combine(element, element));
        }
    }

    // The integer module's O(1) claim is a law, not an implementation note: a scaled element must
    // equal the same count of repeated combinations, the identity standing for none.
    private static void AssertScaleEqualsRepeatedCombine(IReadOnlyList<int> sample)
    {
        foreach (var value in sample)
        {
            for (var count = 0; count <= 3; count++)
            {
                var repeated = Addition<int>.Identity;

                for (var copy = 0; copy < count; copy++)
                {
                    repeated = Addition<int>.Combine(repeated, value);
                }

                Assert.Equal(repeated, Addition<int>.Scale(value, count));
            }
        }
    }
}

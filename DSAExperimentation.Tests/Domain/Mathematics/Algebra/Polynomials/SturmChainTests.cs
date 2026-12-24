using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Polynomials;

// Every polynomial here is built from its roots, so the expected counts are known without the chain.
public sealed class SturmChainTests
{
    [Theory]
    [InlineData(3, -6, 11, -6, 1)] // (x-1)(x-2)(x-3)
    [InlineData(1, -1, 1, -1, 1)] // (x-1)(x^2+1)
    [InlineData(0, 1, 0, 1)] // x^2+1
    [InlineData(2, 0, 0, 1, -2, 1)] // x^2(x-1)^2
    [InlineData(1, -1, 3, -3, 1)] // (x-1)^3
    [InlineData(0, 7)]
    public void DistinctRealRoots_CountsEachRootOnce(int expected, params int[] coefficients) =>
        Assert.Equal(expected, SturmChain.DistinctRealRoots(Exact(coefficients)));

    // 1/x jumps up at 0 and -1/x jumps down; 1/x^2 returns to the infinity it left. x/(x^2-1) is the sum
    // of 1/2(x-1) and 1/2(x+1), which both jump up; 2/(x^2-1) is their difference.
    [Theory]
    [InlineData(1, new[] { 0, 1 }, new[] { 1 })]
    [InlineData(-1, new[] { 0, 1 }, new[] { -1 })]
    [InlineData(0, new[] { 0, 0, 1 }, new[] { 1 })]
    [InlineData(2, new[] { -1, 0, 1 }, new[] { 0, 1 })]
    [InlineData(0, new[] { -1, 0, 1 }, new[] { 2 })]
    [InlineData(1, new[] { 0, 1 }, new[] { 1, 0, 0, 5 })]
    [InlineData(0, new[] { 3 }, new int[0])]
    public void CauchyIndex_CountsSignedJumps(int expected, int[] denominator, int[] numerator) =>
        Assert.Equal(expected, SturmChain.Of(Exact(denominator), Exact(numerator)).CauchyIndex);

    // (x-1)(x-2) and (x-1)(x+5) share x-1.
    [Fact]
    public void CommonDivisor_VanishesAtTheSharedRootOnly()
    {
        var divisor = SturmChain.Of(Exact(2, -3, 1), Exact(-5, 4, 1)).CommonDivisor;

        Assert.Equal(2, divisor.Count);
        Assert.Equal(-divisor[1], divisor[0]);
    }

    [Fact]
    public void Of_RefusesTheZeroPolynomial() =>
        Assert.Throws<ArgumentException>(() => SturmChain.Of(Exact(0, 0), Exact(1)));

    private static BigInteger[] Exact(params int[] coefficients) =>
        Array.ConvertAll(coefficients, coefficient => new BigInteger(coefficient));
}

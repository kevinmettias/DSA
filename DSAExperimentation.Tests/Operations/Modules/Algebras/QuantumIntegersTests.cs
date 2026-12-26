using DSAExperimentation.Operations.Modules.Algebras;

namespace DSAExperimentation.Tests.Operations.Modules.Algebras;

public sealed class QuantumIntegersTests
{
    [Fact]
    public void QuantumIntegers_AndGaussianBinomials_MatchKnownValues()
    {
        Assert.Equal(7.0, QuantumIntegers.Of(3, 2.0), 12);
        Assert.Equal(35.0, QuantumIntegers.GaussianBinomial(4, 2, 2.0), 12);
        Assert.Equal(6.0, QuantumIntegers.GaussianBinomial(4, 2, 1.0), 12);
        Assert.Equal(0.0, QuantumIntegers.GaussianBinomial(2, 3, 2.0), 12);
    }

    // The coefficient is a polynomial in q, so it has a value where the quotient of products is 0 over 0: at q = -1
    // it counts the subsets that a perfect matching fixes, and close to 1 it is close to the ordinary coefficient.
    [Fact]
    public void GaussianBinomial_WhereAFactorOfTheQuotientVanishes_IsThePolynomialsValue()
    {
        Assert.Equal(2.0, QuantumIntegers.GaussianBinomial(4, 2, -1.0), 12);
        Assert.Equal(0.0, QuantumIntegers.GaussianBinomial(6, 3, -1.0), 12);
        Assert.Equal(10.0, QuantumIntegers.GaussianBinomial(10, 4, -1.0), 12);
        Assert.Equal(184_756.0, QuantumIntegers.GaussianBinomial(20, 10, 1.0 + 1e-11), 3);
        Assert.Equal(10.0, QuantumIntegers.Of(10, 1.0 + 1e-11), 8);
    }
}

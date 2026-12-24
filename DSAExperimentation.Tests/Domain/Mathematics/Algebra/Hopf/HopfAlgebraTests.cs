using DSAExperimentation.Domain.Mathematics.Algebra.Hopf;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Hopf;

// The integral group algebra Z[C_2] is a Hopf algebra: the antipode formula
// μ(S⊗id)Δ(x) = ε(x)·1 holds, (id⊗ε)Δ(x) = x, ε is an algebra homomorphism, and the antipode
// fixes C_2. Quantum integers give [4 choose 2]_2 = 35 and the classical 6 at q = 1.
public sealed class HopfAlgebraTests
{
    [Fact]
    public void C2HopfAlgebra_SatisfiesAntipodeAndCounitAxioms()
    {
        C2HopfElement[] elements = [new(1, 0), new(0, 1), new(1, 1), new(2, -1)];

        foreach (var element in elements)
        {
            var coproduct = C2HopfAlgebra.Coproduct(element);
            var antipodeProduct = C2HopfAlgebra.AntipodeLeftProduct(coproduct);
            var expected = C2HopfElement.Scale(C2HopfAlgebra.Identity, (int)C2HopfAlgebra.Counit(element));

            Assert.Equal(expected, antipodeProduct);
            Assert.Equal(element, C2HopfAlgebra.ApplyCounitRight(coproduct));
            Assert.Equal(element, C2HopfAlgebra.Antipode(C2HopfAlgebra.Antipode(element)));

            foreach (var other in elements)
            {
                var product = C2HopfAlgebra.Combine(element, other);
                Assert.Equal(
                    C2HopfAlgebra.Counit(element) * C2HopfAlgebra.Counit(other),
                    C2HopfAlgebra.Counit(product));
                Assert.Equal(
                    C2HopfAlgebra.Combine(C2HopfAlgebra.Antipode(other), C2HopfAlgebra.Antipode(element)),
                    C2HopfAlgebra.Antipode(product));
            }
        }

        Assert.Equal(1, C2HopfAlgebra.Counit(C2HopfAlgebra.Identity));
    }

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

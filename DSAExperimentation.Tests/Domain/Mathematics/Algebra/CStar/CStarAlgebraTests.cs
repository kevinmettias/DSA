using DSAExperimentation.Domain.Mathematics.Algebra.CStar;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.CStar;

// C is a C*-algebra with conjugation adjoint and modulus norm; C² pointwise is a finite-dimensional
// commutative von Neumann algebra. Both satisfy the C*-identity ||a* a|| = ||a||², involution,
// anti-homomorphism of the adjoint and submultiplicativity on complex samples.
public sealed class CStarAlgebraTests
{
    [Fact]
    public void ComplexNumbers_SatisfyCStarLaws()
    {
        Complex[] samples = [new(1, 2), new(-3, 1), new(0, 1), Complex.One, Complex.Zero];

        Assert.Equal(new Complex(1, -2), ComplexNumbersCStar.Adjoint(new Complex(1, 2)));

        foreach (var sample in samples)
        {
            var norm = ComplexNumbersCStar.Norm(sample);
            var positive = ComplexNumbersCStar.Multiply(ComplexNumbersCStar.Adjoint(sample), sample);

            Assert.Equal(norm * norm, ComplexNumbersCStar.Norm(positive), 12);
            Assert.Equal(sample, ComplexNumbersCStar.Adjoint(ComplexNumbersCStar.Adjoint(sample)));

            foreach (var other in samples)
            {
                Assert.Equal(
                    ComplexNumbersCStar.Adjoint(ComplexNumbersCStar.Multiply(sample, other)),
                    ComplexNumbersCStar.Multiply(
                        ComplexNumbersCStar.Adjoint(other),
                        ComplexNumbersCStar.Adjoint(sample)));
                Assert.True(
                    ComplexNumbersCStar.Norm(ComplexNumbersCStar.Multiply(sample, other))
                    <= (norm * ComplexNumbersCStar.Norm(other)) + 1e-9);
            }
        }
    }

    [Fact]
    public void ComplexPairCStar_IsAVonNeumannAlgebraWithCStarIdentity()
    {
        ComplexPair[] samples =
        [
            new(new Complex(1, 1), new Complex(2, -1)),
            new(new Complex(0, 3), new Complex(-2, 0)),
            new(new Complex(1, 0), new Complex(0, 2)),
        ];

        Assert.Equal(new Complex(1, -1), ComplexPairCStar.Adjoint(samples[0]).First);

        foreach (var sample in samples)
        {
            var norm = ComplexPairCStar.Norm(sample);
            var positive = ComplexPairCStar.Multiply(ComplexPairCStar.Adjoint(sample), sample);
            Assert.Equal(norm * norm, ComplexPairCStar.Norm(positive), 12);
            Assert.Equal(sample, ComplexPairCStar.Adjoint(ComplexPairCStar.Adjoint(sample)));
            Assert.Equal(1.0, ComplexPairCStar.Norm(ComplexPairCStar.One), 12);
        }
    }
}

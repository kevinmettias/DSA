using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class DensityMatrixOperationsTests
{
    [Fact]
    public void VonNeumannEntropy_IsZeroOnPureAndOneOnMaximallyMixed()
    {
        Assert.Equal(0.0, DensityMatrixOperations.VonNeumannEntropy(DensityMatrixOperations.PureZero), 12);
        Assert.Equal(1.0, DensityMatrixOperations.VonNeumannEntropy(DensityMatrixOperations.MaximallyMixed), 12);

        var depolarized = DensityMatrixOperations.Depolarizing(DensityMatrixOperations.PureZero, 1.0);
        Assert.Equal(1.0, DensityMatrixOperations.VonNeumannEntropy(depolarized), 12);
        Assert.Equal(1.0, depolarized[0][0].Real + depolarized[1][1].Real, 12);
    }

    // A pure state of d levels, replaced by noise with probability p, keeps one level of 1 - p + p/d and has d - 1 of p/d.
    [Theory]
    [InlineData(3, 0.25)]
    [InlineData(4, 0.6)]
    public void Depolarizing_SpreadsOverAllLevels(int levels, double probability)
    {
        var state = DensityMatrix.FromPure(DensityMatrixTests.RandomVector(new Random(levels), levels));
        var small = probability / levels;
        var large = 1 - probability + small;
        var expected = -(large * Math.Log2(large)) - ((levels - 1) * small * Math.Log2(small));

        Assert.Equal(expected, DensityMatrixOperations.VonNeumannEntropy(DensityMatrixOperations.Depolarizing(state, probability)), 12);
    }

    // Entropies of parts that have nothing to do with one another add up. In general the entropies of two overlapping pairs make up
    // for the whole and what they share (Lieb and Ruskai's strong subadditivity).
    [Fact]
    public void Entropy_AddsUpOverPartsAndIsStronglySubadditive()
    {
        var random = new Random(11);

        for (var trial = 0; trial < 30; trial++)
        {
            var (left, right) = (DensityMatrixTests.RandomState(random, 2), DensityMatrixTests.RandomState(random, 3));
            Assert.Equal(
                DensityMatrixOperations.VonNeumannEntropy(left) + DensityMatrixOperations.VonNeumannEntropy(right),
                DensityMatrixOperations.VonNeumannEntropy(DensityMatrixTests.Product(left, right)),
                11);

            var whole = DensityMatrixTests.RandomState(random, 8);
            Assert.True(EntropyOf(whole, 0, 1) + EntropyOf(whole, 1, 2) >= EntropyOf(whole, 0, 1, 2) + EntropyOf(whole, 1) - 1e-11);
        }

        static double EntropyOf(Complex[][] whole, params int[] kept) =>
            DensityMatrixOperations.VonNeumannEntropy(DensityMatrix.PartialTrace(whole, [2, 2, 2], kept));
    }

    [Fact]
    public void WhatIsNoState_HasNoEntropy()
    {
        Assert.Throws<ArgumentException>(() => DensityMatrixOperations.VonNeumannEntropy([[Complex.One, Complex.Zero], [Complex.Zero, Complex.One]]));
        Assert.Throws<ArgumentException>(() => DensityMatrixOperations.VonNeumannEntropy([[new(1.5, 0), Complex.Zero], [Complex.Zero, new(-0.5, 0)]]));
        Assert.Throws<ArgumentException>(() => DensityMatrixOperations.VonNeumannEntropy([[Complex.One, Complex.One], [Complex.Zero, Complex.Zero]]));
    }
}

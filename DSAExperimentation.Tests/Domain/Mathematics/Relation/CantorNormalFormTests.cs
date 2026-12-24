using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// Cantor-normal-form ordinals below epsilon-zero: comparison and arithmetic match known ordinal
// identities (1+ω=ω, (ω+1)+(ω+2)=ω*2+2, 2*ω=ω, ω*2>ω+5), and fundamental sequences of ω, ω² and
// ω^ω give the expected approximants 1, ω, ω^2.
public sealed class CantorNormalFormTests
{
    [Fact]
    public void ComparisonAndArithmetic_MatchKnownValues()
    {
        var omega = OrdinalCnF.Omega;
        var twoOmega = OrdinalCnF.Add(omega, omega);
        var omegaPlusOne = OrdinalCnF.Add(omega, OrdinalCnF.Finite(1));
        var omegaPlusFive = OrdinalCnF.Add(omega, OrdinalCnF.Finite(5));
        var omegaSquared = OrdinalCnF.OmegaPower(OrdinalCnF.Finite(2));

        Assert.Equal(0, omega.CompareTo(omega));
        Assert.True(omegaPlusOne.CompareTo(omega) > 0);
        Assert.True(omegaPlusOne.CompareTo(omegaPlusFive) < 0);
        Assert.True(twoOmega.CompareTo(omegaPlusFive) > 0);
        Assert.True(omegaSquared.CompareTo(twoOmega) > 0);
        Assert.Equal(0, omega.CompareTo(OrdinalCnF.Add(OrdinalCnF.Finite(1), omega)));
        Assert.Equal(
            0,
            OrdinalCnF.Add(omegaPlusOne, OrdinalCnF.Add(omega, OrdinalCnF.Finite(2)))
                .CompareTo(OrdinalCnF.Add(twoOmega, OrdinalCnF.Finite(2))));
        Assert.Equal(0, omega.CompareTo(OrdinalCnF.Multiply(OrdinalCnF.Finite(2), omega)));
        Assert.Equal(0, twoOmega.CompareTo(OrdinalCnF.Multiply(omega, OrdinalCnF.Finite(2))));
    }

    [Fact]
    public void FundamentalSequences_MatchKnownOrdinals()
    {
        Assert.Equal(0, OrdinalCnF.Omega.FundamentalSequence(0).CompareTo(OrdinalCnF.Finite(1)));
        Assert.Equal(0, OrdinalCnF.Omega.FundamentalSequence(1).CompareTo(OrdinalCnF.Finite(2)));

        var omegaSquared = OrdinalCnF.OmegaPower(OrdinalCnF.Finite(2));
        Assert.Equal(0, omegaSquared.FundamentalSequence(0).CompareTo(OrdinalCnF.Omega));
        Assert.Equal(
            0,
            omegaSquared.FundamentalSequence(1)
                .CompareTo(OrdinalCnF.Multiply(OrdinalCnF.Omega, OrdinalCnF.Finite(2))));

        var omegaToOmega = OrdinalCnF.OmegaPower(OrdinalCnF.Omega);
        Assert.Equal(0, omegaToOmega.FundamentalSequence(0).CompareTo(OrdinalCnF.Omega));
        Assert.Equal(0, omegaToOmega.FundamentalSequence(1).CompareTo(omegaSquared));
    }

    [Fact]
    public void VeblenPhiZero_IsOmegaPower()
    {
        Assert.Equal(0, VeblenHierarchy.PhiZero(OrdinalCnF.Finite(1)).CompareTo(OrdinalCnF.Omega));
        Assert.Equal(
            0,
            VeblenHierarchy.PhiZero(OrdinalCnF.Omega)
                .CompareTo(OrdinalCnF.OmegaPower(OrdinalCnF.Omega)));
    }

    [Fact]
    public void Arithmetic_PastTheLargestCoefficient_IsRefused()
    {
        var large = OrdinalCnF.Finite(int.MaxValue);

        Assert.Throws<OverflowException>(() => OrdinalCnF.Add(large, OrdinalCnF.Finite(1)));
        Assert.Throws<OverflowException>(() => OrdinalCnF.Multiply(OrdinalCnF.Finite(65_536), OrdinalCnF.Finite(65_536)));
    }
}

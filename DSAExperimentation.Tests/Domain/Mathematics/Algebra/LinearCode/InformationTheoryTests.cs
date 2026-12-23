using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

// Mutual information, the data-processing inequality, BSC capacity and binary rate-distortion.
public sealed class InformationTheoryTests
{
    [Fact]
    public void MutualInformation_AgreesWithEntropyOnTheDiagonalAndDataProcessing()
    {
        double[,] diagonal = { { 0.5, 0.0 }, { 0.0, 0.5 } };
        Assert.Equal(InformationTheory.MarginalEntropy(diagonal), InformationTheory.MutualInformation(diagonal), 12);

        double[,] noisyIdentity = { { 0.45, 0.05 }, { 0.05, 0.45 } };
        double[][] lossyChannel = { [0.5, 0.5], [0.5, 0.5] };
        double[][] identityChannel = { [1.0, 0.0], [0.0, 1.0] };

        var before = InformationTheory.MutualInformation(noisyIdentity);
        Assert.Equal(before, InformationTheory.MutualInformationThroughChannel(noisyIdentity, identityChannel), 12);
        Assert.True(InformationTheory.MutualInformationThroughChannel(noisyIdentity, lossyChannel) <= before + 1e-12);
    }

    [Fact]
    public void CapacityAndRateDistortion_HaveTheirKnownValues()
    {
        Assert.Equal(1.0, InformationTheory.BinarySymmetricCapacity(0.0), 12);
        Assert.Equal(0.0, InformationTheory.BinarySymmetricCapacity(0.5), 12);
        Assert.Equal(1.0 - InformationTheory.BinaryEntropy(0.1), InformationTheory.BinarySymmetricCapacity(0.1), 12);
        Assert.Equal(1.0, InformationTheory.BinaryRateDistortion(0.0), 12);
        Assert.Equal(0.0, InformationTheory.BinaryRateDistortion(0.5), 12);
        Assert.Equal(0.75, InformationTheory.BinaryErasureCapacity(0.25), 12);
    }
}

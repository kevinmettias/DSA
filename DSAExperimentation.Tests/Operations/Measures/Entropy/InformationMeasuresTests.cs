using DSAExperimentation.Operations.Measures.Entropy;

namespace DSAExperimentation.Tests.Operations.Measures.Entropy;

// Mutual information, the data-processing inequality, BSC capacity and binary rate-distortion.
public sealed class InformationMeasuresTests
{
    [Fact]
    public void MutualInformation_AgreesWithEntropyOnTheDiagonalAndDataProcessing()
    {
        double[,] diagonal = { { 0.5, 0.0 }, { 0.0, 0.5 } };
        Assert.Equal(InformationMeasures.MarginalEntropy(diagonal), InformationMeasures.MutualInformation(diagonal), 12);

        double[,] noisyIdentity = { { 0.45, 0.05 }, { 0.05, 0.45 } };
        double[][] lossyChannel = { [0.5, 0.5], [0.5, 0.5] };
        double[][] identityChannel = { [1.0, 0.0], [0.0, 1.0] };

        var before = InformationMeasures.MutualInformation(noisyIdentity);
        Assert.Equal(before, InformationMeasures.MutualInformationThroughChannel(noisyIdentity, identityChannel), 12);
        Assert.True(InformationMeasures.MutualInformationThroughChannel(noisyIdentity, lossyChannel) <= before + 1e-12);
    }

    [Fact]
    public void CapacityAndRateDistortion_HaveTheirKnownValues()
    {
        Assert.Equal(1.0, InformationMeasures.BinarySymmetricCapacity(new(0.0)), 12);
        Assert.Equal(0.0, InformationMeasures.BinarySymmetricCapacity(new(0.5)), 12);
        Assert.Equal(1.0 - InformationMeasures.BinaryEntropy(new(0.1)), InformationMeasures.BinarySymmetricCapacity(new(0.1)), 12);
        Assert.Equal(1.0, InformationMeasures.BinaryRateDistortion(0.0), 12);
        Assert.Equal(0.0, InformationMeasures.BinaryRateDistortion(0.5), 12);
        Assert.Equal(0.75, InformationMeasures.BinaryErasureCapacity(new(0.25)), 12);
    }
}

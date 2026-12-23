using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class ModulationTests
{
    [Fact]
    public void Bpsk_MapsBitsToOppositeAxisPoints()
    {
        Assert.Equal(new ConstellationPoint(1, 0), Modulation.Bpsk(0));
        Assert.Equal(new ConstellationPoint(-1, 0), Modulation.Bpsk(1));
    }

    [Fact]
    public void Qpsk_GrayLabelsHaveConstantPowerAndUnitBitNeighbours()
    {
        var constellation = Enumerable.Range(0, 4).Select(Modulation.Qpsk).ToArray();

        Assert.All(constellation, point => Assert.Equal(2, point.Power, 12));
        Assert.Equal(4, constellation.Distinct().Count());
        for (var index = 0; index < 4; index++)
        {
            var next = constellation[(index + 1) % 4];
            Assert.Equal(2, constellation[index].DistanceTo(next), 12);
        }
    }

    [Fact]
    public void SquareQam16_HasSixteenOddLevelPointsAndExpectedAveragePower()
    {
        var constellation = Modulation.SquareQamConstellation(4);

        Assert.Equal(16, constellation.Count);
        Assert.Equal(16, constellation.Distinct().Count());
        Assert.All(constellation, point =>
        {
            Assert.Contains(Math.Abs(point.InPhase), new[] { 1.0, 3.0 });
            Assert.Contains(Math.Abs(point.Quadrature), new[] { 1.0, 3.0 });
        });
        Assert.Equal(10, constellation.Average(point => point.Power), 12);
    }

    [Fact]
    public void NearestSymbol_RecoversQpskAndQamSymbols()
    {
        var qpsk = Enumerable.Range(0, 4).Select(Modulation.Qpsk).ToArray();
        var receivedQpsk = new ConstellationPoint(qpsk[2].InPhase + 0.1, qpsk[2].Quadrature - 0.1);
        Assert.Equal(2, Modulation.NearestSymbol(qpsk, receivedQpsk));

        var qam = Modulation.SquareQamConstellation(4);
        var receivedQam = Modulation.SquareQam(4, 11);
        Assert.Equal(11, Modulation.NearestSymbol(qam, new ConstellationPoint(receivedQam.InPhase + 0.2, receivedQam.Quadrature + 0.2)));
    }

    [Fact]
    public void BpskErrorProbability_MatchesErfcAndDecreasesWithSnr()
    {
        Assert.Equal(0.00233886749, Modulation.BpskErrorProbability(4), 6);
        Assert.True(Modulation.BpskErrorProbability(9) < Modulation.BpskErrorProbability(4));
        Assert.Equal(4, Modulation.SpectralEfficiency(4));
    }
}

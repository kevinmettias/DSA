using DSAExperimentation.Domain.Science.Biology;

namespace DSAExperimentation.Tests.Domain.Science.Biology;

public sealed class MathematicalBiologyTests
{
    [Fact]
    public void SubstitutionAndWalshModels_HaveStochasticAndInvertibleLaws()
    {
        var transition = SubstitutionModels.JukesCantor(4, 0.3);
        for (var row = 0; row < 4; row++)
        {
            var sum = 0.0;
            for (var column = 0; column < 4; column++)
            {
                sum += transition[row, column];
                Assert.Equal(transition[row, column], transition[column, row], 12);
            }

            Assert.Equal(1.0, sum, 12);
        }

        double[] fitness = [1, 2, 3, 5];
        var coefficients = WalshFourier.Transform(fitness);
        Assert.Equal(11, coefficients[0], 12);
        Assert.Equal(fitness, WalshFourier.Inverse(coefficients).Select(value => Math.Round(value, 12)).ToArray());
    }

    [Fact]
    public void CrownLaws_HoldForRnaPriceEquationAndTreeMetric()
    {
        Assert.Equal(1, RnaSecondaryStructure.Catalan(1));
        Assert.Equal(5, RnaSecondaryStructure.Catalan(3));
        Assert.Equal(42, RnaSecondaryStructure.Catalan(5));
        Assert.Equal(2, RnaSecondaryStructure.MaxPairs("GCGC"));
        Assert.Equal(0, RnaSecondaryStructure.MaxPairs("AAAA"));
        Assert.Equal(1, Supercoiling.Writhing(10, 9));
        Assert.Equal(1.5, PriceEquation.Change(2.0, 3.0), 12);
        Assert.Equal(2.0, PriceEquation.Change(2.0, 3.0, 0.5), 12);

        double[,] tree =
        {
            { 0, 2, 3, 3 },
            { 2, 0, 3, 3 },
            { 3, 3, 0, 2 },
            { 3, 3, 2, 0 },
        };
        double[,] nonTree =
        {
            { 0, 2, 3, 2 },
            { 2, 0, 2, 3 },
            { 3, 2, 0, 2 },
            { 2, 3, 2, 0 },
        };
        Assert.True(TreeMetric.SatisfiesFourPointCondition(tree));
        Assert.False(TreeMetric.SatisfiesFourPointCondition(nonTree));
    }

    [Fact]
    public void HiddenMarkovAndPhylogeneticLikelihood_ComputeDecodingAndTreeLikelihood()
    {
        double[] initial = [0.5, 0.5];
        double[,] transition = { { 0.9, 0.1 }, { 0.1, 0.9 } };
        double[,] emission = { { 0.8, 0.2 }, { 0.2, 0.8 } };
        var decoded = HiddenMarkov.Viterbi(initial, transition, emission, [0, 0, 1, 1, 1]);

        Assert.Equal([0, 0, 1, 1, 1], decoded.Path);
        Assert.True(decoded.LogLikelihood < 0);
        Assert.True(double.IsFinite(decoded.LogLikelihood));

        var identical = PhylogeneticLikelihood.BalancedFourTaxonLogLikelihood([0, 0, 0, 0], 0.2);
        var mixed = PhylogeneticLikelihood.BalancedFourTaxonLogLikelihood([0, 1, 2, 3], 0.2);
        Assert.True(double.IsFinite(identical));
        Assert.True(identical > mixed);
    }
}

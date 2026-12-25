using DSAExperimentation.Domain.Science.Biology;
using DSAExperimentation.Transformations.LinearMaps.Groups;

namespace DSAExperimentation.Tests.Domain.Science.Biology;

public sealed class MathematicalBiologyTests
{
    private const double Branch = 0.2;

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
        Assert.Equal(3116285494907301262, RnaSecondaryStructure.Catalan(35));
        Assert.Throws<OverflowException>(() => RnaSecondaryStructure.Catalan(36));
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

    [Fact]
    public void MaxPairs_TheWobblePair_BondsEitherWayRound()
    {
        Assert.Equal(1, RnaSecondaryStructure.MaxPairs("GU"));
        Assert.Equal(1, RnaSecondaryStructure.MaxPairs("UG"));
        Assert.Equal(0, RnaSecondaryStructure.MaxPairs("GA"));
    }

    // Alone, the observation favors the first state; the start favors the second by more.
    [Fact]
    public void Viterbi_ASkewedStart_OutweighsTheFirstObservation()
    {
        var decoded = HiddenMarkov.Viterbi([0.1, 0.9], new[,] { { 0.5, 0.5 }, { 0.5, 0.5 } }, new[,] { { 0.8, 0.2 }, { 0.2, 0.8 } }, [0]);

        Assert.Equal([1], decoded.Path);
        Assert.Equal(Math.Log(0.9 * 0.2), decoded.LogLikelihood, 12);
    }

    // The two inner nodes are two branches apart, and two branches in a row are one of twice the length.
    [Fact]
    public void BalancedFourTaxonLogLikelihood_IsTheSumOverBothInnerNodes()
    {
        int[] leaves = [0, 0, 1, 3];
        var (one, two) = (SubstitutionModels.JukesCantor(4, Branch), SubstitutionModels.JukesCantor(4, 2 * Branch));
        var likelihood = 0.0;

        for (var left = 0; left < 4; left++)
        {
            for (var right = 0; right < 4; right++)
            {
                likelihood += 0.25 * one[left, leaves[0]] * one[left, leaves[1]] * two[left, right] * one[right, leaves[2]] * one[right, leaves[3]];
            }
        }

        Assert.Equal(Math.Log(likelihood), PhylogeneticLikelihood.BalancedFourTaxonLogLikelihood(leaves, Branch), 12);
    }

    [Fact]
    public void SubstitutionExponentialsAndPopulationModels_Hold()
    {
        var generator = SubstitutionModels.JukesCantorGenerator(4);
        var exponential = MatrixExponential.Of(generator, 0.3);
        var direct = SubstitutionModels.JukesCantor(4, 0.3);
        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 4; column++)
            {
                Assert.Equal(direct[row, column], exponential[row, column], 9);
            }
        }

        var kimura = SubstitutionModels.KimuraTransition(0.2, 2.0);
        Assert.Equal(1.0, kimura.GetLength(0) == 4 ? kimura[0, 0] + kimura[0, 1] + kimura[0, 2] + kimura[0, 3] : 0, 12);

        var felsenstein = SubstitutionModels.FelsensteinTransition([0.4, 0.3, 0.2, 0.1], 0.5);
        Assert.Equal(1.0, felsenstein[2, 0] + felsenstein[2, 1] + felsenstein[2, 2] + felsenstein[2, 3], 12);

        // Selection takes 0.2 to 0.3 / 1.1 = 3/11, of which one in a hundred changes and as many of the others change back.
        Assert.Equal(
            ((0.99 * 3.0) + (0.01 * 8.0)) / 11.0,
            PopulationGeneticsModels.SelectionMutationBalance(new(0.2), 0.5, new(0.01), steps: 1).Value,
            12);

        var balance = PopulationGeneticsModels.SelectionMutationBalance(new(0.2), 0.5, new(0.01));
        // The balance p solves s·p² - (s - u·(2 + s))·p - u = 0 for the coefficient s and the rate u.
        Assert.Equal(0.475 + Math.Sqrt((0.475 * 0.475) + 0.02), balance.Value, 10);
        Assert.InRange(balance, 0.0, 1.0);
        Assert.InRange(PopulationGeneticsModels.SelectionMutationBalance(balance, 0.5, new(0.01)), balance - 1e-6, balance + 1e-6);

        var wrightFisher = PopulationGeneticsModels.WrightFisherTransition(10, 3);
        Assert.Equal(11, wrightFisher.Length);
        Assert.Equal(1.0, wrightFisher.Sum(), 9);
        var fixedState = PopulationGeneticsModels.WrightFisherTransition(5, 5);
        Assert.Equal(1.0, fixedState[5], 12);

        Assert.Equal(0.5, Coalescent.PairwiseCoalescenceProbability(1), 12);
        Assert.Equal(200.0, Coalescent.PairwiseExpectedGenerations(100), 12);
        Assert.Equal(1, TopologicalLinking.LinkingNumber([(0, 1, 1), (0, 1, 1)]));
        Assert.Equal(0, TopologicalLinking.LinkingNumber([(0, 1, 1), (0, 1, -1)]));
    }

    [Fact]
    public void CavenderFarrisNeyman_QuartetHasToricBinomialInvariants()
    {
        var probabilities = CavenderFarrisNeyman.QuartetPatternProbabilities(0.3, 0.5, 0.2, 0.6, 0.4);
        Assert.Equal(1.0, probabilities.Sum(), 9);
        Assert.True(CavenderFarrisNeyman.FourierCoordinates(probabilities)[3] > 0);
        Assert.True(CavenderFarrisNeyman.QuartetInvariantsHold(0.3, 0.5, 0.2, 0.6, 0.4));
        Assert.True(CavenderFarrisNeyman.QuartetInvariantsHold(-0.2, 0.1, 0.7, -0.4, 0.3));
    }
}

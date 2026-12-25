using DSAExperimentation.Operations.Measures.Entropy;

namespace DSAExperimentation.Tests.Operations.Measures.Entropy;

public sealed class InformationInequalitiesTests
{
    // Two independent fair bits and their parity: any two of the three determine the third.
    [Fact]
    public void Entropies_TwoBitsAndTheirParity_AreOneAndTwoBits() =>
        Assert.Equal([0, 1, 1, 2, 1, 2, 2, 2], InformationInequalities.Entropies(Bits(2, bits => [bits & 1, bits >> 1, (bits & 1) ^ (bits >> 1)])));

    // n inequalities for one variable given all others, and one for each pair and each collection of the other n − 2.
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 9)]
    [InlineData(4, 28)]
    [InlineData(5, 85)]
    public void Shannon_HasTheKnownNumberOfInequalities(int variables, int count) =>
        Assert.Equal(count, InformationInequalities.Shannon(variables).Count());

    [Fact]
    public void Shannon_RejectsNumbersThatAreNotEntropies()
    {
        static bool AllHold(double[] entropies) => InformationInequalities.Shannon(2).All(form => InformationInequalities.Holds(form, entropies));

        Assert.True(AllHold([0, 1, 1, 2]));
        Assert.True(AllHold([0, 1, 1, 1]));
        Assert.False(AllHold([0, 1, 1, 3]));
        Assert.False(AllHold([0, 2, 1, 1]));
        Assert.False(AllHold([0, -1, 1, 0]));
    }

    [Fact]
    public void Inequalities_HoldForTheEntropiesOfRandomLaws()
    {
        var random = new Random(41);
        double[][] forms = [.. InformationInequalities.Shannon(4), [.. InformationInequalities.ZhangYeung]];

        for (var trial = 0; trial < 300; trial++)
        {
            // Few outcomes make the variables depend on each other in many ways.
            double[] weights = [.. Enumerable.Range(0, random.Next(1, 9)).Select(_ => random.NextDouble())];
            var entropies = InformationInequalities.Entropies(
                [.. weights.Select(weight => (Enumerable.Range(0, 4).Select(_ => random.Next(2)).ToArray(), weight / weights.Sum()))]);

            Assert.All(forms, form => Assert.True(InformationInequalities.Holds(form, entropies)));
        }
    }

    // Two independent fair bits with their AND and OR violate Ingleton's inequality (Hammer, Romashchenko, Shen and
    // Vereshchagin, 2000): given either bit one of AND and OR is constant, and the bits are independent, so the right side is 0.
    // The left side is 2·H(1/4) − 3/2.
    [Fact]
    public void Ingleton_IsViolatedByTheAndAndOrOfIndependentBits()
    {
        var entropies = InformationInequalities.Entropies(Bits(2, bits => [bits == 3 ? 1 : 0, bits == 0 ? 0 : 1, bits & 1, bits >> 1]));
        var quarter = 2 - (0.75 * Math.Log2(3));

        Assert.Equal((2 * quarter) - 1.5, -InformationInequalities.Value(InformationInequalities.Ingleton, entropies), 12);
        Assert.True(InformationInequalities.Holds(InformationInequalities.ZhangYeung, entropies));
    }

    // Each variable is made of two parities of four independent bits.
    [Fact]
    public void Ingleton_HoldsForLinearFunctionsOfIndependentBits()
    {
        var random = new Random(8);

        for (var trial = 0; trial < 300; trial++)
        {
            int[] masks = [.. Enumerable.Range(0, 8).Select(_ => random.Next(16))];
            int Parity(int mask, int bits) => System.Numerics.BitOperations.PopCount((uint)(mask & bits)) & 1;
            var entropies = InformationInequalities.Entropies(Bits(4, bits =>
                [.. Enumerable.Range(0, 4).Select(variable => (2 * Parity(masks[2 * variable], bits)) + Parity(masks[(2 * variable) + 1], bits))]));

            Assert.True(InformationInequalities.Holds(InformationInequalities.Ingleton, entropies));
        }
    }

    // Han's inequality (1978) and Shearer's for three variables follow from Shannon's. Those of Ingleton and of Zhang and Yeung
    // do not, and what is found instead shows it.
    [Fact]
    public void Counterexample_ExistsOnlyForWhatDoesNotFollowFromShannon()
    {
        var han = new double[16];
        (han[7], han[11], han[13], han[14], han[15]) = (1, 1, 1, 1, -3);

        Assert.Null(InformationInequalities.Counterexample(4, han));
        Assert.Null(InformationInequalities.Counterexample(3, [0, 0, 0, 1, 0, 1, 1, -2]));
        Assert.Null(InformationInequalities.Counterexample(3, InformationInequalities.MutualInformation(3, 1, 6)));
        Assert.NotNull(InformationInequalities.Counterexample(3, [0, 0, 0, 1, 0, 1, 1, -2.1]));

        foreach (var form in (IReadOnlyList<double>[])[InformationInequalities.Ingleton, InformationInequalities.ZhangYeung])
        {
            var found = InformationInequalities.Counterexample(4, form);

            Assert.NotNull(found);
            Assert.False(InformationInequalities.Holds(form, found));
            Assert.All(InformationInequalities.Shannon(4), shannon => Assert.True(InformationInequalities.Holds(shannon, found)));
        }
    }

    // Variables that are functions of independent fair bits.
    private static (int[] Values, double Probability)[] Bits(int count, Func<int, int[]> values) =>
        [.. Enumerable.Range(0, 1 << count).Select(bits => (values(bits), 1.0 / (1 << count)))];
}

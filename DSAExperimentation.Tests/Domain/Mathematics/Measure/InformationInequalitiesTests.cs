using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The Shannon and Ingleton linear inequalities accept known valid tuples and reject violations.
public sealed class InformationInequalitiesTests
{
    [Fact]
    public void InformationInequalities_AcceptKnownValuesAndRejectViolations()
    {
        Assert.True(InformationInequalities.Shannon(1.0, 1.0, 2.0));
        Assert.True(InformationInequalities.Shannon(1.0, 1.0, 1.0));
        Assert.False(InformationInequalities.Shannon(1.0, 1.0, 3.0));

        Assert.True(InformationInequalities.Ingleton(0.0, 0.0, 0.0, 0.0));
        Assert.True(InformationInequalities.Ingleton(1.0, 0.0, 0.0, 1.0));
        Assert.False(InformationInequalities.Ingleton(2.0, 0.5, 0.5, 0.5));
    }

    // Two independent fair bits with their AND and OR violate Ingleton's inequality (Hammer,
    // Romashchenko, Shen and Vereshchagin, 2000): given either bit one of AND and OR is constant, and
    // the bits are independent, so the right side is 0 while I(AND;OR) is about 0.123 bits.
    [Fact]
    public void Ingleton_IsViolatedByTheAndAndOrOfIndependentBits()
    {
        (int A, int B, int C, int D)[] outcomes =
            [.. from c in new[] { 0, 1 } from d in new[] { 0, 1 } select (c & d, c | d, c, d)];

        Assert.False(HoldsFor(outcomes));
    }

    // Entropies of linear functions of uniform bits always satisfy it.
    [Fact]
    public void Ingleton_HoldsForLinearFunctionsOfIndependentBits()
    {
        (int A, int B, int C, int D)[] parity =
            [.. from c in new[] { 0, 1 } from d in new[] { 0, 1 } select (c ^ d, d, c, d)];
        (int A, int B, int C, int D)[] copies = [(0, 0, 0, 0), (1, 1, 1, 1)];

        Assert.True(HoldsFor(parity));
        Assert.True(HoldsFor(copies));
    }

    private static bool HoldsFor((int A, int B, int C, int D)[] outcomes)
    {
        double Entropy(Func<(int A, int B, int C, int D), object> variable) => outcomes
            .GroupBy(variable)
            .Select(group => (double)group.Count() / outcomes.Length)
            .Sum(probability => -probability * Math.Log2(probability));

        var givenC = Entropy(x => (x.A, x.C)) + Entropy(x => (x.B, x.C)) - Entropy(x => (x.A, x.B, x.C)) - Entropy(x => x.C);
        var givenD = Entropy(x => (x.A, x.D)) + Entropy(x => (x.B, x.D)) - Entropy(x => (x.A, x.B, x.D)) - Entropy(x => x.D);
        var pair = Entropy(x => x.A) + Entropy(x => x.B) - Entropy(x => (x.A, x.B));
        var conditions = Entropy(x => x.C) + Entropy(x => x.D) - Entropy(x => (x.C, x.D));

        return InformationInequalities.Ingleton(pair, givenC, givenD, conditions);
    }
}

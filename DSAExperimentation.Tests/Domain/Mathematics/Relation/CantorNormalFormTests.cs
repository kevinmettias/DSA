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

    private static readonly OrdinalCnF One = OrdinalCnF.Finite(1);
    private static readonly OrdinalCnF EpsilonZero = VeblenHierarchy.Epsilon(OrdinalCnF.Zero);

    // Below ω^ω an ordinal is a polynomial in ω: adding drops what is below the leading term that comes, and multiplying by
    // ω^k raises the degree. Worked out on coefficients, without the normal form.
    [Fact]
    public void Arithmetic_BelowOmegaToTheOmega_IsThatOfPolynomials()
    {
        var random = new Random(3);
        int[] Some() => [.. Enumerable.Range(0, 4).Select(_ => random.Next(3))];
        static OrdinalCnF Of(int[] c) => Enumerable.Range(0, c.Length).Reverse().Aggregate(OrdinalCnF.Zero, (sum, power) => OrdinalCnF.Add(
            sum, OrdinalCnF.Multiply(OrdinalCnF.OmegaPower(OrdinalCnF.Finite(power)), OrdinalCnF.Finite(c[power]))));
        static int[] Plus(int[] a, int[] b)
        {
            var top = Array.FindLastIndex(b, coefficient => coefficient > 0);
            return [.. Enumerable.Range(0, Math.Max(a.Length, b.Length)).Select(power =>
                (power < top ? 0 : a.ElementAtOrDefault(power)) + b.ElementAtOrDefault(power))];
        }

        static int[] Times(int[] a, int[] b)
        {
            var top = Array.FindLastIndex(a, coefficient => coefficient > 0);
            return top < 0 ? [] : Enumerable.Range(0, b.Length).Reverse().Aggregate(Array.Empty<int>(), (sum, power) => Enumerable.Range(0, b[power])
                .Aggregate(sum, (total, _) => Plus(total, power == 0 ? a : [.. Enumerable.Repeat(0, top + power), 1])));
        }

        for (var trial = 0; trial < 500; trial++)
        {
            var (a, b) = (Some(), Some());

            Assert.Equal(Of(Plus(a, b)), OrdinalCnF.Add(Of(a), Of(b)));
            Assert.Equal(Of(Times(a, b)), OrdinalCnF.Multiply(Of(a), Of(b)));
            Assert.Equal(
                a.Zip(b, (x, y) => x.CompareTo(y)).LastOrDefault(order => order != 0),
                Math.Sign(Of(a).CompareTo(Of(b))));
        }
    }

    // Veblen's functions: each lists the ordinals that no earlier one moves, in order.
    [Fact]
    public void Veblen_ListsTheCommonFixedPointsOfTheEarlierFunctions()
    {
        Assert.Equal(EpsilonZero, OrdinalCnF.OmegaPower(EpsilonZero));
        Assert.True(OrdinalCnF.OmegaPower(EpsilonZero.Successor()).CompareTo(VeblenHierarchy.Epsilon(One)) < 0);
        var zeta = OrdinalCnF.Veblen(OrdinalCnF.Finite(2), OrdinalCnF.Zero);
        Assert.Equal(zeta, VeblenHierarchy.Epsilon(zeta));
        Assert.True(VeblenHierarchy.Epsilon(EpsilonZero).CompareTo(zeta) < 0);

        // ε₀·ω = ω^(ε₀ + 1), ε₀² = ω^(ε₀·2) and ω + ε₀ = ω·ε₀ = ε₀.
        Assert.Equal(OrdinalCnF.OmegaPower(EpsilonZero.Successor()), OrdinalCnF.Multiply(EpsilonZero, OrdinalCnF.Omega));
        Assert.Equal(OrdinalCnF.OmegaPower(OrdinalCnF.Add(EpsilonZero, EpsilonZero)), OrdinalCnF.Multiply(EpsilonZero, EpsilonZero));
        Assert.Equal(EpsilonZero, OrdinalCnF.Add(OrdinalCnF.Omega, EpsilonZero));
        Assert.Equal(EpsilonZero, OrdinalCnF.Multiply(OrdinalCnF.Omega, EpsilonZero));

        var ordinals = Sample();
        foreach (var level in ordinals.Take(12))
        {
            Assert.All(ordinals.Zip(ordinals.Skip(1)), pair =>
                Assert.True(OrdinalCnF.Veblen(level, pair.First).CompareTo(OrdinalCnF.Veblen(level, pair.Second)) < 0));
            Assert.All(ordinals, ordinal => Assert.True(OrdinalCnF.Veblen(level, ordinal).CompareTo(ordinal) >= 0));
            Assert.All(ordinals.TakeWhile(earlier => earlier.CompareTo(level) < 0), earlier => Assert.All(ordinals.Take(20), ordinal =>
                Assert.Equal(OrdinalCnF.Veblen(level, ordinal), OrdinalCnF.Veblen(earlier, OrdinalCnF.Veblen(level, ordinal)))));
        }
    }

    [Fact]
    public void Arithmetic_KeepsTheLawsOfOrdinalsPastEpsilonZero()
    {
        OrdinalCnF[] ordinals = [.. Sample().Where((_, place) => place % 6 == 0)];

        foreach (var x in ordinals)
        {
            foreach (var (y, next) in ordinals.Zip(ordinals.Skip(1)))
            {
                Assert.True(OrdinalCnF.Add(x, y).CompareTo(OrdinalCnF.Add(x, next)) < 0);
                Assert.True(OrdinalCnF.Add(y, x).CompareTo(OrdinalCnF.Add(next, x)) <= 0);
                Assert.True(x.IsZero || OrdinalCnF.Multiply(x, y).CompareTo(OrdinalCnF.Multiply(x, next)) < 0);

                foreach (var z in ordinals)
                {
                    Assert.Equal(OrdinalCnF.Add(OrdinalCnF.Add(x, y), z), OrdinalCnF.Add(x, OrdinalCnF.Add(y, z)));
                    Assert.Equal(OrdinalCnF.Multiply(OrdinalCnF.Multiply(x, y), z), OrdinalCnF.Multiply(x, OrdinalCnF.Multiply(y, z)));
                    Assert.Equal(
                        OrdinalCnF.Multiply(x, OrdinalCnF.Add(y, z)),
                        OrdinalCnF.Add(OrdinalCnF.Multiply(x, y), OrdinalCnF.Multiply(x, z)));
                }
            }
        }
    }

    // What makes a sequence fundamental: it goes up, stays below the limit, and passes everything that is below the limit.
    // This also tests the comparison, which it does not use.
    [Fact]
    public void FundamentalSequence_ClimbsPastEverythingBelowTheLimit()
    {
        var ordinals = Sample();
        var limits = 0;

        for (var place = 0; place < ordinals.Length; place++)
        {
            var limit = ordinals[place];

            if (!limit.IsLimit)
            {
                Assert.Throws<InvalidOperationException>(() => limit.FundamentalSequence(0));
                continue;
            }

            limits++;
            OrdinalCnF[] sequence = [.. Enumerable.Range(0, 9).Select(limit.FundamentalSequence)];
            Assert.All(sequence.Zip(sequence.Skip(1)), pair => Assert.True(pair.First.CompareTo(pair.Second) < 0));
            Assert.True(sequence[^1].CompareTo(limit) < 0);
            Assert.True(place == 0 || ordinals[place - 1].CompareTo(sequence[^1]) < 0, $"{limit}: {ordinals[place - 1]} is not below {sequence[^1]}.");
        }

        Assert.True(limits > 25);
        Assert.Equal([One, OrdinalCnF.Omega, OrdinalCnF.OmegaPower(OrdinalCnF.Omega)], Enumerable.Range(0, 3).Select(EpsilonZero.FundamentalSequence));
    }

    [Fact]
    public void TowardsGammaZero_StartsWithOneAndEpsilonZero()
    {
        Assert.Equal(One, VeblenHierarchy.TowardsGammaZero(0));
        Assert.Equal(EpsilonZero, VeblenHierarchy.TowardsGammaZero(1));
        Assert.Equal(OrdinalCnF.Veblen(EpsilonZero, OrdinalCnF.Zero), VeblenHierarchy.TowardsGammaZero(2));
        Assert.All(Sample(), ordinal => Assert.True(ordinal.CompareTo(VeblenHierarchy.TowardsGammaZero(4)) < 0));
    }

    // Different ordinals in increasing order, made by two rounds of sums and of all functions up to level ω.
    private static OrdinalCnF[] Sample()
    {
        OrdinalCnF[] all = [OrdinalCnF.Zero, One];

        for (var round = 0; round < 2; round++)
        {
            all = [.. all.SelectMany(left => all.SelectMany(right => (OrdinalCnF[])[OrdinalCnF.Add(left, right), OrdinalCnF.Veblen(left, right)]))
                .Concat(all).Append(OrdinalCnF.Omega).Distinct().Order()];
        }

        return all;
    }
}

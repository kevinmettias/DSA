using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// Cardinal addition commutes, so 1 + ℵ0 = ℵ0 + 1 = ℵ0, where ordinal addition does not
// (OrdinalTests). An infinite sum or product is the larger size, and a power set is a size larger.
public sealed partial class CardinalTests
{
    [Fact]
    public void Plus_OneAndAlephNull_IsAlephNullEitherWay()
    {
        Assert.Equal(Cardinal.AlephNull, Cardinal.Finite(1).Plus(Cardinal.AlephNull));
        Assert.Equal(Cardinal.AlephNull, Cardinal.AlephNull.Plus(Cardinal.Finite(1)));
    }

    [Fact]
    public void Plus_AlephNullTwice_IsAlephNull() =>
        Assert.Equal(Cardinal.AlephNull, Cardinal.AlephNull.Plus(Cardinal.AlephNull));

    [Fact]
    public void Plus_ContinuumAndAlephNull_IsTheContinuum() =>
        Assert.Equal(Cardinal.Continuum, Cardinal.AlephNull.Plus(Cardinal.Continuum));

    [Fact]
    public void Plus_FiniteCounts_AddAsNumbers() =>
        Assert.Equal(Cardinal.Finite(7), Cardinal.Finite(3).Plus(Cardinal.Finite(4)));

    [Fact]
    public void Times_AlephNullSquared_IsAlephNull() =>
        Assert.Equal(Cardinal.AlephNull, Cardinal.AlephNull.Times(Cardinal.AlephNull));

    [Fact]
    public void Times_ZeroAndAnInfiniteSize_IsZero() =>
        Assert.Equal(Cardinal.Finite(0), Cardinal.Continuum.Times(Cardinal.Finite(0)));

    [Fact]
    public void Times_FiniteAndInfinite_IsTheInfinite() =>
        Assert.Equal(Cardinal.Continuum, Cardinal.Finite(5).Times(Cardinal.Continuum));

    [Fact]
    public void Times_FiniteCounts_MultiplyAsNumbers() =>
        Assert.Equal(Cardinal.Finite(12), Cardinal.Finite(3).Times(Cardinal.Finite(4)));

    [Fact]
    public void PowerSet_OfAlephNull_IsTheContinuumAndLarger()
    {
        Assert.Equal(Cardinal.Continuum, Cardinal.AlephNull.PowerSet());
        Assert.True(Cardinal.Continuum.CompareTo(Cardinal.AlephNull) > 0);
    }

    [Fact]
    public void PowerSet_OfTheContinuum_IsBethTwo() => Assert.Equal(Cardinal.Beth(2), Cardinal.Continuum.PowerSet());

    [Fact]
    public void PowerSet_OfAFiniteCount_IsTwoToIt() => Assert.Equal(Cardinal.Finite(8), Cardinal.Finite(3).PowerSet());

    [Fact]
    public void PowerSet_PastALong_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Cardinal.Finite(63).PowerSet());

    [Fact]
    public void PowerSet_OfTheLargestThatFits_IsTwoToTheSixtySecond() =>
        Assert.Equal(Cardinal.Finite(1L << 62), Cardinal.Finite(62).PowerSet());

    [Fact]
    public void AlephNull_IsBethZeroAndInfinite()
    {
        Assert.True(Cardinal.AlephNull.TryGetBethIndex(out var index));
        Assert.Equal(Ordinal.Zero, index);
        Assert.False(Cardinal.AlephNull.IsFinite);
    }

    [Fact]
    public void TryGetCount_OfAFiniteCardinal_IsItsCount()
    {
        Assert.True(Cardinal.Finite(9).TryGetCount(out var count));
        Assert.Equal(9, count);
    }

    [Fact]
    public void TryGetCount_OfAnInfiniteCardinal_IsNoCount()
    {
        Assert.False(Cardinal.AlephNull.TryGetCount(out var count));
        Assert.Equal(0, count);
    }

    [Fact]
    public void TryGetBethIndex_OfAFiniteCardinal_IsNoBeth()
    {
        Assert.False(Cardinal.Finite(1).TryGetBethIndex(out var index));
        Assert.Equal(Ordinal.Zero, index);
    }

    // The index of a beth is an ordinal, so beth omega stands above every beth of a finite index,
    // and its own power set above it.
    [Fact]
    public void Beth_OfOmega_IsAboveEveryBethOfAFiniteIndex()
    {
        var bethOmega = Cardinal.Beth(Ordinal.Omega);

        Assert.All(Enumerable.Range(0, 40), index => Assert.True(Cardinal.Beth(index).CompareTo(bethOmega) < 0));
        Assert.True(bethOmega.TryGetBethIndex(out var omega));
        Assert.Equal(Ordinal.Omega, omega);
        Assert.False(bethOmega.IsFinite);
        Assert.Equal(bethOmega, Cardinal.Beth(Ordinal.Omega));
    }

    [Fact]
    public void PowerSet_OfBethOmega_IsTheBethOfOmegaPlusOne()
    {
        var bethOmega = Cardinal.Beth(Ordinal.Omega);

        Assert.Equal(Cardinal.Beth(Ordinal.Omega.Successor()), bethOmega.PowerSet());
        Assert.True(bethOmega.PowerSet().CompareTo(bethOmega) > 0);
        Assert.Equal(bethOmega, bethOmega.Plus(Cardinal.Finite(1)));
        Assert.Equal(bethOmega, bethOmega.Times(Cardinal.Continuum));
        Assert.Equal(Cardinal.Finite(0), bethOmega.Times(Cardinal.Finite(0)));
    }

    [Fact]
    public void Finite_NegativeCount_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => Cardinal.Finite(-1));

    [Fact]
    public void Beth_NegativeIndex_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => Cardinal.Beth(-1));

    [Fact]
    public void CompareTo_EveryFiniteCountIsBelowAlephNull() =>
        Assert.True(Cardinal.Finite(long.MaxValue).CompareTo(Cardinal.AlephNull) < 0);

    // Every position the storage can hold is a size, so the value C# makes without a constructor is one.
    [Fact]
    public void Default_IsTheEmptySetsSize()
    {
        Assert.Equal(Cardinal.Finite(0), default);
        Assert.True(default(Cardinal).TryGetCount(out var count));
        Assert.Equal(0, count);
        Assert.Equal(Cardinal.Finite(1), default(Cardinal).PowerSet());
        Assert.True(default(Cardinal).CompareTo(Cardinal.Finite(1)) < 0);
    }

    [Fact]
    public void ToString_PrintsTheCountOrTheBethIndexThatHolds()
    {
        Assert.Equal("Cardinal { Count = 5 }", Cardinal.Finite(5).ToString());
        Assert.Equal("Cardinal { BethIndex = 1 }", Cardinal.Continuum.ToString());
        Assert.Equal("Cardinal { BethIndex = \u03c9\u00b71 }", Cardinal.Beth(Ordinal.Omega).ToString());
        Assert.Equal("Cardinal { BethIndex = \u03c9\u00b71+2 }", Cardinal.Beth(Ordinal.Of(1, 2)).ToString());
    }
}

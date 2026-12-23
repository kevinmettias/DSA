using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class PhilosophicalLogicsTests
{
    [Fact]
    public void ParaconsistentLogic_HasNoExplosionFromAContradiction()
    {
        var contradiction = ParaconsistentLogic.Conjunction(BelnapValue.Both, BelnapValue.Both);
        Assert.True(contradiction.IsDesignated);
        Assert.False(ParaconsistentLogic.Entails(contradiction, BelnapValue.False));
        Assert.Equal(BelnapValue.False, BelnapValue.True.Negate());
        Assert.Equal(BelnapValue.Both, BelnapValue.Both.Negate());
    }

    [Fact]
    public void DeonticDoxasticAndDynamicLogic_EvaluateFiniteModels()
    {
        bool[][] accessibility =
        [
            [false, true],
            [true, false],
        ];
        bool[] valuation = [true, false];

        Assert.True(DeonticDoxasticLogic.IsSerial(accessibility));
        Assert.False(DeonticDoxasticLogic.Obligatory(accessibility, valuation, 0));
        Assert.True(DeonticDoxasticLogic.Permitted(accessibility, valuation, 1));
        Assert.False(DeonticDoxasticLogic.Believes(accessibility, valuation, 0));
        Assert.True(DynamicLogic.Diamond(accessibility, valuation, 1));
        Assert.False(DynamicLogic.Box(accessibility, valuation, 0));
    }

    [Fact]
    public void CounterfactualDefaultInfinitaryAndFreeLogic_HoldTheirLaws()
    {
        Assert.True(CounterfactualLogic.Holds([true, true], [false, true], [1, 1], 0));
        Assert.False(CounterfactualLogic.Holds([true, true], [false, false], [1, 1], 0));

        var defaults = new[] { new DefaultRule("bird", "penguin", "flies") };
        Assert.Contains("flies", DefaultLogic.Extension(["bird"], defaults));
        Assert.DoesNotContain("flies", DefaultLogic.Extension(["bird", "penguin"], defaults));

        Assert.True(InfinitaryLogic.CountableConjunction([true, true]));
        Assert.False(InfinitaryLogic.CountableConjunction([true, false]));
        Assert.True(InfinitaryLogic.OmegaRule([true, true], true));
        Assert.False(InfinitaryLogic.OmegaRule([true, true], false));

        Assert.False(FreeLogic.UniversalImpliesExistential(0, _ => true));
        Assert.True(FreeLogic.UniversalImpliesExistential(1, _ => true));
    }

    [Fact]
    public void SpatialFuzzyAndIndependenceFriendlyLogic_ProvideFiniteWitnesses()
    {
        int[] opens = [0, 0b01, 0b11];
        Assert.True(SpatialLogic.IsTopology(0b11, opens));
        Assert.Equal(0b01, SpatialLogic.Interior(0b01, opens));
        Assert.Equal(0b11, SpatialLogic.Closure(0b01, 0b11, opens));

        Assert.Equal(0.25, FuzzyLogic.TNorm(0.5, 0.75), 12);
        Assert.Equal(1.0, FuzzyLogic.TCoNorm(0.5, 0.75), 12);
        Assert.Equal(0.25, FuzzyLogic.Negation(0.75), 12);

        Assert.True(IndependenceFriendlyLogic.ExistsForall(false, (x, y) => x == y, 3));
        Assert.False(IndependenceFriendlyLogic.ExistsForall(true, (x, y) => x == y, 3));

        Assert.True(TemporalLogic.Next([false, true], 0));
        Assert.True(TemporalLogic.Eventually([false, true, false], 0));
        Assert.False(TemporalLogic.Always([true, false, true], 0));
        Assert.True(TemporalLogic.Until([true, true, false], [false, false, true], 0));
        Assert.False(TemporalLogic.Until([true, false, false], [false, false, true], 0));
    }
}

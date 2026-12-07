using DSAExperimentation.Domain.Games.Life;

namespace DSAExperimentation.Tests.Domain.Games.Life;

// Golly's notation read and written back: Bosco's rule's parts, canonical rules written as they were
// read, C2 written back as C0, and malformed rules refused, one for each way a part can be wrong. The
// box of range r holds (2r + 1)^2 - 1 cells and the diamond 2r(r + 1). A dead cell is born within the
// birth interval, a live cell survives within the survival interval or else starts to die, a dying cell
// ages whatever its count until it is dead, and with two states a cell that fails to survive is dead.
public sealed partial class LargerThanLifeRuleTests
{
    private const string FourStateDiamond = "R2,C4,M0,S3..6,B4..5,NN";

    [Fact]
    public void Parse_BoscosRule_ReadsEveryPart()
    {
        var bosco = LargerThanLifeRule.BoscosRule;

        Assert.Equal(
            (5, 2, true, new CountInterval(34, 58), new CountInterval(34, 45), NeighborhoodShape.Moore),
            (bosco.Range, bosco.States, bosco.CountsMiddle, bosco.Survival, bosco.Birth, bosco.Shape));
    }

    [Theory]
    [InlineData("R5,C0,M1,S34..58,B34..45,NM")]
    [InlineData(FourStateDiamond)]
    [InlineData("R1,C0,M0,S2..3,B3..3,NM")]
    public void ToString_ACanonicalRule_IsItsRulestring(string rulestring) =>
        Assert.Equal(rulestring, LargerThanLifeRule.Parse(rulestring).ToString());

    [Fact]
    public void Parse_TwoStatesWrittenAsCTwo_IsTheRuleWrittenAsCZero() =>
        Assert.Equal(LargerThanLifeRule.Parse("R1,C0,M0,S2..3,B3..3,NM"), LargerThanLifeRule.Parse("R1,C2,M0,S2..3,B3..3,NM"));

    [Theory]
    [InlineData("R5,C0,M1,S34..58,B34..45")]
    [InlineData("R0,C0,M1,S34..58,B34..45,NM")]
    [InlineData("R5,C1,M1,S34..58,B34..45,NM")]
    [InlineData("R5,C0,M2,S34..58,B34..45,NM")]
    [InlineData("R5,C0,M1,S34-58,B34..45,NM")]
    [InlineData("R5,C0,M1,S..58,B34..45,NM")]
    [InlineData("R5,C0,M1,S34..58,B34..45,NC")]
    [InlineData("C5,R2,M1,S34..58,B34..45,NM")]
    [InlineData("R5,C0,M1,B34..45,S34..58,NM")]
    [InlineData("R-5,C0,M1,S34..58,B34..45,NM")]
    [InlineData("R,C0,M1,S34..58,B34..45,NM")]
    public void Parse_AMalformedRule_Throws(string rulestring) =>
        Assert.Throws<FormatException>(() => LargerThanLifeRule.Parse(rulestring));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    public void Neighborhood_TheBoxAndTheDiamond_HoldTheirCells(int range)
    {
        var box = LargerThanLifeRule.Parse($"R{range},C0,M0,S0..0,B0..0,NM").Neighborhood(2);
        var diamond = LargerThanLifeRule.Parse($"R{range},C0,M0,S0..0,B0..0,NN").Neighborhood(2);

        Assert.Equal((((2 * range) + 1) * ((2 * range) + 1)) - 1, box.Length);
        Assert.Equal(2 * range * (range + 1), diamond.Length);
    }

    // State and count now, the state next: born, not born, surviving, starting to die, ageing, dead.
    [Theory]
    [InlineData(0, 4, 1)]
    [InlineData(0, 6, 0)]
    [InlineData(1, 3, 1)]
    [InlineData(1, 2, 2)]
    [InlineData(2, 5, 3)]
    [InlineData(3, 5, 0)]
    public void Next_AFourStateRule_BirthsSurvivesAndAges(int state, int liveNeighbors, int next) =>
        Assert.Equal(next, LargerThanLifeRule.Parse(FourStateDiamond).Next(state, liveNeighbors));

    [Fact]
    public void Next_TwoStates_ALiveCellThatFailsToSurviveIsDead() =>
        Assert.Equal(0, LargerThanLifeRule.BoscosRule.Next(1, 33));

    [Fact]
    public void Survival_AnIntervalWhoseLowEndPassesItsHigh_HoldsNoCount() =>
        Assert.DoesNotContain(Enumerable.Range(0, 9), LargerThanLifeRule.Parse("R1,C0,M0,S5..3,B3..3,NM").Survival.Contains);
}

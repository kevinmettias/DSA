using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// AGM revision over finite worlds and one-variable Presburger satisfiability.
public sealed class AgmAndPresburgerTests
{
    [Fact]
    public void AgmRevision_KeepsEvidenceWorldsAndTheMostPlausibleBelief()
    {
        int[] ranks = [0, 1, 2];
        bool[] evidence = [false, true, true];
        var revised = AgmBeliefRevision.Revise(ranks, evidence);

        Assert.Equal(int.MaxValue, revised[0]);
        Assert.Equal([1], AgmBeliefRevision.BeliefWorlds(revised));
        Assert.Equal([0], AgmBeliefRevision.BeliefWorlds(ranks));
    }

    [Fact]
    public void AgmContraction_RemovesAnEntailedBelief()
    {
        int[] ranks = [0, 0, 1];
        bool[] formula = [true, true, false];
        Assert.True(AgmBeliefRevision.Entails(ranks, formula));

        var contracted = AgmBeliefRevision.Contract(ranks, formula);
        Assert.False(AgmBeliefRevision.Entails(contracted, formula));
        Assert.Contains(2, AgmBeliefRevision.BeliefWorlds(contracted));
    }

    [Fact]
    public void AgmLexicographicRevision_PlacesAllEvidenceWorldsFirst()
    {
        var revised = AgmBeliefRevision.LexicographicRevise([2, 0, 1], [true, false, true]);

        Assert.Equal([1, 2, 0], revised);
        Assert.Equal([2], AgmBeliefRevision.BeliefWorlds(revised));
    }

    [Fact]
    public void Presburger_DecidesLinearIntegerInequalities()
    {
        Assert.True(PresburgerArithmetic.Satisfiable([(2, 5), (-2, -3)]));
        Assert.False(PresburgerArithmetic.Satisfiable([(1, 1), (-1, -2)]));
        Assert.False(PresburgerArithmetic.Satisfiable([(0, -1)]));
        Assert.True(PresburgerArithmetic.Satisfiable([(0, 1), (1, 1)]));
    }
}

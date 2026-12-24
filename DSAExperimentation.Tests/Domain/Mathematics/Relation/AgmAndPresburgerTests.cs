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

        Assert.Equal([1, 0, 1], revised);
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

    [Fact]
    public void Revise_EvidenceContradictsEveryWorldStillPossible_BelievesTheEvidence()
    {
        bool[] formula = [true, true, false, false];
        bool[] negation = [false, false, true, true];

        var revised = AgmBeliefRevision.Revise(AgmBeliefRevision.Revise([0, 1, 1, 2], formula), negation);

        Assert.True(AgmBeliefRevision.Entails(revised, negation));
        Assert.False(AgmBeliefRevision.Entails(revised, formula));
    }

    // Two of the AGM postulates, at every step of a revision sequence. Success: the evidence is believed. Vacuity with
    // inclusion: evidence some believed world satisfies only narrows the beliefs to those worlds.
    [Fact]
    public void Revise_RandomSequences_MeetsSuccessAndVacuity()
    {
        var random = new Random(20261223);
        for (var round = 0; round < 500; round++)
        {
            var ranks = Enumerable.Range(0, 5).Select(_ => random.Next(4)).ToArray();
            for (var step = 0; step < 5; step++)
            {
                var evidence = ranks.Select(_ => random.Next(2) == 0).ToArray();
                evidence[random.Next(evidence.Length)] = true;
                int[] agreeing = [.. AgmBeliefRevision.BeliefWorlds(ranks).Where(world => evidence[world])];

                ranks = AgmBeliefRevision.Revise(ranks, evidence);

                Assert.True(AgmBeliefRevision.Entails(ranks, evidence));
                if (agreeing.Length > 0)
                {
                    Assert.Equal(agreeing, AgmBeliefRevision.BeliefWorlds(ranks));
                }
            }
        }
    }
}

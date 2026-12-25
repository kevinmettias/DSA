using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

// The postulates themselves, on every ranking of four worlds by three ranks and all evidence. A belief set is the worlds it
// leaves possible, so believing more means fewer worlds, and "and" is the intersection.
public sealed class AgmBeliefRevisionTests
{
    private const int Worlds = 4;
    private static readonly int[][] Rankings = [.. Enumerable.Range(0, 81).Select(code => new[] { code % 3, code / 3 % 3, code / 9 % 3, code / 27 })];
    private static readonly bool[][] Sentences = [.. Enumerable.Range(1, 15).Select(set => Enumerable.Range(0, Worlds).Select(world => ((set >> world) & 1) != 0).ToArray())];

    public static TheoryData<string> Operators => ["shift", "lexicographic"];

    // Alchourrón, Gärdenfors and Makinson 1985. K*7 and K*8 together say that revising by both sentences is the same as revising
    // by one and adding the other, whenever the other is still possible then.
    [Theory]
    [MemberData(nameof(Operators))]
    public void Revise_MeetsThePostulatesOfAgm(string kind)
    {
        foreach (var ranking in Rankings)
        {
            var believed = Believed(ranking);

            foreach (var evidence in Sentences)
            {
                var revised = Believed(Revise(kind, ranking, evidence));
                Assert.NotEmpty(revised);
                Assert.All(revised, world => Assert.True(evidence[world]));
                AssertAddsWhenPossible(believed, evidence, revised);

                foreach (var further in Sentences)
                {
                    bool[] both = [.. evidence.Zip(further, (first, second) => first && second)];

                    if (both.Contains(true))
                    {
                        AssertAddsWhenPossible(revised, further, Believed(Revise(kind, ranking, both)));
                    }
                }
            }
        }
    }

    // Darwiche and Pearl's four postulates on revising twice, and independence (Jin and Thielscher 2007), which makes the second
    // step keep the first evidence whenever it can.
    [Theory]
    [MemberData(nameof(Operators))]
    public void Revise_Twice_MeetsThePostulatesOfDarwicheAndPearl(string kind)
    {
        foreach (var ranking in Rankings)
        {
            foreach (var first in Sentences)
            {
                var once = Revise(kind, ranking, first);

                foreach (var second in Sentences)
                {
                    var direct = Believed(Revise(kind, ranking, second));
                    var twice = Believed(Revise(kind, once, second));
                    int[] inside = [.. Enumerable.Range(0, Worlds).Where(world => second[world])];

                    if (inside.All(world => first[world]) || inside.All(world => !first[world]))
                    {
                        Assert.Equal(direct, twice);
                    }

                    if (direct.Any(world => first[world]))
                    {
                        Assert.All(twice, world => Assert.True(first[world]));
                    }
                }
            }
        }
    }

    // Contraction gives up a sentence and nothing it need not: what it leaves possible are the worlds that were possible and those
    // that revising by the opposite would leave (Harper's identity). Adding the sentence again restores the old beliefs.
    [Fact]
    public void Contract_MeetsThePostulatesOfAgm()
    {
        foreach (var ranking in Rankings)
        {
            var believed = Believed(ranking);

            foreach (var sentence in Sentences.Where(sentence => sentence.Contains(false)))
            {
                var contracted = Believed(AgmBeliefRevision.Contract(ranking, sentence));
                bool[] opposite = [.. sentence.Select(holds => !holds)];

                Assert.Contains(contracted, world => !sentence[world]);
                Assert.Equal(believed.Union(Believed(AgmBeliefRevision.Revise(ranking, opposite))).Order(), contracted);
                Assert.Equal(believed.Where(world => sentence[world]), contracted.Where(world => sentence[world]));
            }

            Assert.Equal(ranking, AgmBeliefRevision.Contract(ranking, [true, true, true, true]));
        }
    }

    private static void AssertAddsWhenPossible(int[] believed, bool[] evidence, int[] revised)
    {
        int[] agreeing = [.. believed.Where(world => evidence[world])];

        if (agreeing.Length > 0)
        {
            Assert.Equal(agreeing, revised);
        }
    }

    private static int[] Believed(int[] ranking) => AgmBeliefRevision.BeliefWorlds(ranking);

    private static int[] Revise(string kind, int[] ranking, bool[] evidence) =>
        kind == "shift" ? AgmBeliefRevision.Revise(ranking, evidence) : AgmBeliefRevision.LexicographicRevise(ranking, evidence);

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

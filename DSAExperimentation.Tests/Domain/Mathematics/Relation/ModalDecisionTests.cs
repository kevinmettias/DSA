using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// Each answer is checked without the search: a model against a formula by evaluating it there, a theorem by evaluating it on all
// frames of the kind with up to three worlds.
public sealed class ModalDecisionTests
{
    private const FrameProperties S4 = FrameProperties.Reflexive | FrameProperties.Transitive;
    private static readonly ModalFormula P = ModalFormula.Atom("p");
    private static readonly ModalFormula Q = ModalFormula.Atom("q");

    public static TheoryData<FrameProperties> Kinds =>
    [
        FrameProperties.None, FrameProperties.Serial, FrameProperties.Reflexive, FrameProperties.Transitive,
        FrameProperties.Serial | FrameProperties.Transitive, S4, FrameProperties.Transitive | FrameProperties.WellFounded,
    ];

    // The axioms by the kinds of frames on which they hold: K, D, T, 4, Löb's, and two that hold on none of these.
    [Theory]
    [MemberData(nameof(Kinds))]
    public void IsTheorem_NamedAxioms_HoldExactlyOnTheirFrames(FrameProperties frames)
    {
        var box = ModalFormula.Box(P);
        var isReflexive = frames.HasFlag(FrameProperties.Reflexive);

        Assert.True(ModalDecision.IsTheorem(KripkeSemantics.DistributionAxiom(), frames));
        Assert.Equal(isReflexive || frames.HasFlag(FrameProperties.Serial), ModalDecision.IsTheorem(ModalFormula.Imply(box, ModalFormula.Diamond(P)), frames));
        Assert.Equal(isReflexive, ModalDecision.IsTheorem(ModalFormula.Imply(box, P), frames));
        Assert.Equal(frames.HasFlag(FrameProperties.Transitive), ModalDecision.IsTheorem(ModalFormula.Imply(box, ModalFormula.Box(box)), frames));
        Assert.Equal(
            frames.HasFlag(FrameProperties.WellFounded),
            ModalDecision.IsTheorem(ModalFormula.Imply(ModalFormula.Box(ModalFormula.Imply(box, P)), box), frames));
        Assert.False(ModalDecision.IsTheorem(ModalFormula.Imply(P, ModalFormula.Box(ModalFormula.Diamond(P))), frames));
        Assert.False(ModalDecision.IsTheorem(ModalFormula.Imply(ModalFormula.Diamond(P), box), frames));
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Countermodel_RandomFormulas_RefutesOrNoSmallModelDoes(FrameProperties frames)
    {
        var random = new Random(20261224);
        var small = Enumerable.Range(1, 3).SelectMany(Frames).Where(frame => Has(frame, frames)).ToArray();
        var (theorems, refuted) = (0, 0);

        for (var round = 0; round < 1200; round++)
        {
            var formula = RandomFormula(random, 5);

            if (ModalDecision.Countermodel(formula, frames) is { } model)
            {
                refuted++;
                Assert.False(model.Forces(0, formula));
                Assert.True(Has(model.Accessibility, frames));
            }
            else
            {
                theorems++;
                Assert.All(small, frame => Assert.All(Enumerable.Range(0, 1 << frame.Count), valuation =>
                    Assert.True(new KripkeModel(frame, (state, _) => ((valuation >> state) & 1) != 0).IsValid(formula))));
            }
        }

        Assert.True(theorems > 100 && refuted > 100, $"{theorems} and {refuted}");
    }

    // A formula is a theorem of S5, whose worlds all reach each other, exactly when ◇□ of it is one of S4.
    [Fact]
    public void IsTheorem_OfS5_ThroughS4()
    {
        bool IsS5Theorem(ModalFormula formula) => ModalDecision.IsTheorem(ModalFormula.Diamond(ModalFormula.Box(formula)), S4);
        var random = new Random(5);
        var theorems = 0;

        Assert.True(IsS5Theorem(ModalFormula.Imply(ModalFormula.Diamond(P), ModalFormula.Box(ModalFormula.Diamond(P)))));
        Assert.True(IsS5Theorem(ModalFormula.Imply(P, ModalFormula.Box(ModalFormula.Diamond(P)))));

        for (var round = 0; round < 300; round++)
        {
            // With one atom two worlds decide S5, because only the set of the valuations that occur matters.
            var formula = RandomFormula(random, 5);
            var expected = new[] { 1, 2 }.All(size => Enumerable.Range(0, 1 << size).All(valuation => new KripkeModel(
                [.. Enumerable.Repeat(Enumerable.Range(0, size).ToArray(), size)], (state, _) => ((valuation >> state) & 1) != 0).IsValid(formula)));

            Assert.Equal(expected, IsS5Theorem(formula));
            theorems += expected ? 1 : 0;
        }

        Assert.InRange(theorems, 30, 270);
    }

    [Fact]
    public void Countermodel_FramesThatDoNotExist_AreRefused() =>
        Assert.Throws<ArgumentException>(() => ModalDecision.Countermodel(P, FrameProperties.WellFounded | S4));

    // The unfolding of a loop has as many worlds as steps, and all of them say the same. Merging keeps every formula's truth.
    [Fact]
    public void Quotient_RandomModels_KeepsTruthAndMergesAllThatAgree()
    {
        var random = new Random(9);
        var merged = 0;

        for (var round = 0; round < 200; round++)
        {
            var size = random.Next(1, 8);
            int[][] accessibility = [.. Enumerable.Range(0, size).Select(_ => Enumerable.Range(0, size).Where(_ => random.Next(4) == 0).ToArray())];
            var facts = Enumerable.Range(0, size).Select(_ => random.Next(2) == 0).ToArray();
            var model = new KripkeModel(accessibility, (state, _) => facts[state]);
            var (quotient, classes) = model.Quotient(["p"]);
            merged += size - quotient.StateCount;

            for (var trial = 0; trial < 10; trial++)
            {
                var formula = RandomFormula(random, 5);
                Assert.All(Enumerable.Range(0, size), state => Assert.Equal(model.Forces(state, formula), quotient.Forces(classes[state], formula)));
            }

            // The largest relation in which related worlds agree on p and match each other's steps, by striking out pairs.
            var related = Enumerable.Range(0, size * size).Select(pair => facts[pair / size] == facts[pair % size]).ToArray();
            bool Matches(int left, int right) => accessibility[left].All(next => accessibility[right].Any(other => related[(next * size) + other]));
            while (Array.FindIndex(related, pair => pair) >= 0
                && Enumerable.Range(0, size * size).FirstOrDefault(pair => related[pair] && !(Matches(pair / size, pair % size) && Matches(pair % size, pair / size)), -1) is >= 0 and var struck)
            {
                related[struck] = false;
            }

            Assert.All(Enumerable.Range(0, size * size), pair => Assert.Equal(related[pair], classes[pair / size] == classes[pair % size]));
        }

        Assert.True(merged > 50);

        var wheel = new KripkeModel([.. Enumerable.Range(0, 12).Select(state => (int[])[(state + 1) % 12])], (state, _) => state % 3 == 0);
        Assert.Equal(3, wheel.Quotient(["p"]).Model.StateCount);
        Assert.Equal(1, wheel.Quotient([]).Model.StateCount);
        Assert.NotEqual(Q, P);
    }

    private static IEnumerable<IReadOnlyList<int[]>> Frames(int size) => Enumerable.Range(0, 1 << (size * size)).Select(relation =>
        (IReadOnlyList<int[]>)[.. Enumerable.Range(0, size).Select(state => Enumerable.Range(0, size).Where(next => ((relation >> ((state * size) + next)) & 1) != 0).ToArray())]);

    private static bool Has(IReadOnlyList<int[]> frame, FrameProperties properties)
    {
        var worlds = Enumerable.Range(0, frame.Count).ToArray();
        return (!properties.HasFlag(FrameProperties.Serial) || frame.All(next => next.Length > 0))
            && (!properties.HasFlag(FrameProperties.Reflexive) || worlds.All(world => frame[world].Contains(world)))
            && (!properties.HasFlag(FrameProperties.Transitive)
                || worlds.All(world => frame[world].All(middle => frame[middle].All(last => frame[world].Contains(last)))))
            && (!properties.HasFlag(FrameProperties.WellFounded) || worlds.All(world => !frame[world].Contains(world)));
    }

    private static ModalFormula RandomFormula(Random random, int depth) => (depth == 0 ? 0 : random.Next(9)) switch
    {
        0 => random.Next(6) == 0 ? ModalFormula.True : P,
        1 or 2 => ModalFormula.Not(RandomFormula(random, depth - 1)),
        3 => ModalFormula.And(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
        4 or 5 or 6 => ModalFormula.Imply(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
        _ => ModalFormula.Box(RandomFormula(random, depth - 1)),
    };
}

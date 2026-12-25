using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Structures;

namespace DSAExperimentation.Tests.Relations.Structures;

// In a Boolean-valued model over two assignments, p ∧ ¬p denotes 0 and p ∨ ¬p denotes Top.
// On the two-condition forcing poset where q strengthens p and only q puts A in, every generic filter through p
// contains q, so p forces A too, as it forces ¬¬A; nothing forces ¬A, and every condition forces A → A.
public sealed class ForcingTests
{
    private static readonly BooleanFormula P = BooleanFormula.Atom("p");
    private static readonly BooleanFormula A = BooleanFormula.Atom("A");

    [Fact]
    public void BooleanValuedSemantics_MatchesKnownDenotations()
    {
        var model = new BooleanValuedModel(0b11, new Dictionary<string, int> { ["p"] = 0b01 });

        Assert.Equal(0, BooleanValuedSemantics.Evaluate(BooleanFormula.And(P, BooleanFormula.Not(P)), model));
        Assert.Equal(0b11, BooleanValuedSemantics.Evaluate(BooleanFormula.Or(P, BooleanFormula.Not(P)), model));
        Assert.Equal(0b01, BooleanValuedSemantics.Evaluate(P, model));
    }

    [Fact]
    public void ForcingRelation_HoldsOnSmallPoset()
    {
        var poset = new ForcingPoset(2, (1, 0));
        Dictionary<string, Func<int, bool>> atomic = new()
        {
            ["A"] = condition => condition == 1,
        };

        Assert.True(poset.IsPartialOrder());
        Assert.True(ForcingRelation.Forces(A, 0, poset, atomic));
        Assert.True(ForcingRelation.Forces(A, 1, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Not(BooleanFormula.Not(A)), 0, poset, atomic));
        Assert.False(ForcingRelation.Forces(BooleanFormula.Not(A), 0, poset, atomic));
        Assert.False(ForcingRelation.Forces(BooleanFormula.Not(A), 1, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Imply(A, A), 0, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Imply(A, A), 1, poset, atomic));
    }

    // Deciding A is dense: below every condition some condition forces A or forces its negation.
    [Fact]
    public void Forces_TheLawOfExcludedMiddle_AtEveryCondition()
    {
        var poset = new ForcingPoset(3, (1, 0), (2, 0));
        Dictionary<string, Func<int, bool>> atomic = new() { ["A"] = condition => condition == 1 };

        Assert.False(ForcingRelation.Forces(A, 0, poset, atomic));
        Assert.False(ForcingRelation.Forces(BooleanFormula.Not(A), 0, poset, atomic));
        Assert.True(ForcingRelation.Forces(BooleanFormula.Or(A, BooleanFormula.Not(A)), 0, poset, atomic));
    }

    // The forcing theorem on a finite poset: a generic filter through p is everything above one minimal condition
    // m below p, an atom is true there when the filter holds a condition that puts it in, and p forces a formula
    // exactly when it is true, in the ordinary two-valued sense, for every such m.
    [Fact]
    public void Forces_OnRandomFinitePosets_MatchesTruthInEveryGenericFilter()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 300; round++)
        {
            var count = random.Next(1, 7);
            var below = new bool[count, count];

            for (var stronger = 0; stronger < count; stronger++)
            {
                for (var weaker = 0; weaker < stronger; weaker++)
                {
                    below[stronger, weaker] = random.Next(3) == 0;
                }
            }

            Close(below, count);
            var poset = new ForcingPoset(
                count,
                [.. from stronger in Enumerable.Range(0, count) from weaker in Enumerable.Range(0, count) where below[stronger, weaker] select (stronger, weaker)]);
            var putsIn = new[] { "A", "p" }.ToDictionary(name => name, _ => Enumerable.Range(0, count).Select(_ => random.Next(3) == 0).ToArray());
            var atomic = putsIn.ToDictionary(pair => pair.Key, pair => (Func<int, bool>)(condition => pair.Value[condition]));
            var formula = RandomFormula(random, 3);
            var minimal = Enumerable.Range(0, count).Where(low => !Enumerable.Range(0, count).Any(lower => below[lower, low])).ToArray();

            for (var condition = 0; condition < count; condition++)
            {
                var expected = minimal.Where(low => low == condition || below[low, condition]).All(low =>
                    IsTrue(formula, name => Enumerable.Range(0, count).Any(above => (above == low || below[low, above]) && putsIn[name][above])));

                Assert.Equal(expected, ForcingRelation.Forces(formula, condition, poset, atomic));
            }
        }
    }

    private static void Close(bool[,] below, int count)
    {
        for (var middle = 0; middle < count; middle++)
        {
            for (var stronger = 0; stronger < count; stronger++)
            {
                for (var weaker = 0; weaker < count; weaker++)
                {
                    below[stronger, weaker] |= below[stronger, middle] && below[middle, weaker];
                }
            }
        }
    }

    private static BooleanFormula RandomFormula(Random random, int depth) =>
        depth == 0
            ? random.Next(2) == 0 ? A : P
            : random.Next(5) switch
            {
                0 => random.Next(2) == 0 ? A : P,
                1 => BooleanFormula.Not(RandomFormula(random, depth - 1)),
                2 => BooleanFormula.And(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
                3 => BooleanFormula.Or(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
                _ => BooleanFormula.Imply(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
            };

    private static bool IsTrue(BooleanFormula formula, Func<string, bool> atoms) => formula switch
    {
        BooleanAtom atom => atoms(atom.Name),
        BooleanNot negation => !IsTrue(negation.Inner, atoms),
        BooleanAnd conjunction => IsTrue(conjunction.Left, atoms) && IsTrue(conjunction.Right, atoms),
        BooleanOr disjunction => IsTrue(disjunction.Left, atoms) || IsTrue(disjunction.Right, atoms),
        BooleanImply implication => !IsTrue(implication.Left, atoms) || IsTrue(implication.Right, atoms),
        _ => throw new InvalidOperationException("Unknown formula."),
    };
}

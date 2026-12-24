using DSAExperimentation.Domain.Mathematics.Relation;
using DSAExperimentation.Domain.Mathematics.Relation.Provability;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Provability;

// Boolos's table of fixed points (The Logic of Provability, chapter 8): Gödel's sentence is equivalent to the
// theory's consistency, Henkin's is provable, and Löb's theorem is the fixed point of □p → q.
public sealed class ModalFixedPointTests
{
    private static readonly ModalFormula P = ModalFormula.Atom("p");
    private static readonly ModalFormula Q = ModalFormula.Atom("q");

    public static TheoryData<ModalFormula, ModalFormula> KnownFixedPoints() => new()
    {
        { ModalFormula.Box(P), ModalFormula.True },
        { ModalFormula.Not(ModalFormula.Box(P)), ModalFormula.Not(ModalFormula.Box(ModalFormula.False)) },
        { ModalFormula.Box(ModalFormula.Not(P)), ModalFormula.Box(ModalFormula.False) },
        { ModalFormula.Not(ModalFormula.Box(ModalFormula.Not(P))), ModalFormula.False },
        { ModalFormula.Imply(ModalFormula.Box(P), Q), ModalFormula.Imply(ModalFormula.Box(Q), Q) },
        { ModalFormula.Box(ModalFormula.Imply(P, Q)), ModalFormula.Box(Q) },
        { ModalFormula.And(Q, ModalFormula.Box(P)), ModalFormula.And(Q, ModalFormula.Box(Q)) },
        { Q, Q },
    };

    [Theory]
    [MemberData(nameof(KnownFixedPoints))]
    public void Of_AFormulaFromBoolossTable_IsEquivalentToItsKnownFixedPoint(ModalFormula formula, ModalFormula expected)
        => Assert.True(GlDecision.IsTheorem(ModalFormula.Equivalent(expected, ModalFixedPoint.Of(formula, "p"))));

    // H says of itself what A says, and it is the only formula that does: a proof that p is equivalent to A(p)
    // makes p equivalent to H (Bernardi).
    [Fact]
    public void Of_RandomFormulas_SolvesTheEquationAndIsUnique()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 150; round++)
        {
            var formula = RandomFormula(random, 4, isUnderBox: false);
            var solution = ModalFixedPoint.Of(formula, "p");
            var solves = ModalFormula.Equivalent(P, formula);

            Assert.False(solution.Mentions("p"));
            Assert.True(GlDecision.IsTheorem(ModalFormula.Equivalent(solution, formula.Substitute("p", solution))));
            Assert.True(GlDecision.IsTheorem(ModalFormula.Imply(
                ModalFormula.And(solves, ModalFormula.Box(solves)),
                ModalFormula.Equivalent(P, solution))));
        }
    }

    // p ↔ ¬p has no solution.
    [Fact]
    public void Of_AnAtomOutsideEveryBox_IsRefused()
        => Assert.Throws<ArgumentException>(() => ModalFixedPoint.Of(ModalFormula.Not(P), "p"));

    private static ModalFormula RandomFormula(Random random, int depth, bool isUnderBox)
    {
        if (depth == 0)
        {
            return isUnderBox && random.Next(2) == 0 ? P : Q;
        }

        return random.Next(4) switch
        {
            0 => ModalFormula.Not(RandomFormula(random, depth - 1, isUnderBox)),
            1 => ModalFormula.And(RandomFormula(random, depth - 1, isUnderBox), RandomFormula(random, depth - 1, isUnderBox)),
            2 => ModalFormula.Box(RandomFormula(random, depth - 1, isUnderBox: true)),
            _ => isUnderBox && random.Next(2) == 0 ? P : Q,
        };
    }
}

using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class CutEliminationTests
{
    private static readonly string[] Names = ["A", "B", "C"];

    // Proofs that use random lemmas at every depth, for sequents that hold. What comes out has to be a proof of the same
    // sequent without cuts, made of parts of its formulas only.
    [Fact]
    public void Of_ProofsWithRandomLemmas_LeavesNoCutAndTheSameSequent()
    {
        var random = new Random(77);
        var (proofs, removed) = (0, 0);

        while (proofs < 400)
        {
            var sequent = SequentSearchTests.Some(random, Names, 2);

            if (SequentSearch.Prove(sequent) is null)
            {
                continue;
            }

            var proof = WithLemmas(random, sequent, 3);
            Assert.True(ProofChecker.Check(proof));
            var direct = CutElimination.Of(proof);
            var parts = sequent.Antecedents.Concat(sequent.Succedents).SelectMany(Parts).ToHashSet();

            Assert.True(ProofChecker.Check(direct));
            Assert.False(ProofChecker.ContainsCut(direct));
            Assert.Equal(sequent, direct.Conclusion);
            Assert.All(Formulas(direct), formula => Assert.Contains(formula, parts));
            removed += Cuts(proof);
            proofs++;
        }

        Assert.True(removed > 1000);
    }

    // The lemma is proved and used once each: B ∨ A follows from A ∨ B by way of A ∨ B itself.
    [Fact]
    public void Of_ACutOnAFormulaThatBothSidesBuildAndUse_CutsItsParts()
    {
        var (a, b) = (BooleanFormula.Atom("A"), BooleanFormula.Atom("B"));
        var lemma = BooleanFormula.Or(a, b);
        SequentProof Identity(BooleanFormula formula) => new(SequentRule.Identity, formula, new([formula], [formula]));
        var proving = new SequentProof(SequentRule.RightOr, lemma, new([a], [lemma]), Identity(a));
        var spending = new SequentProof(SequentRule.LeftOr, lemma, new([lemma], [a, b]), Identity(a), Identity(b));

        var direct = CutElimination.Of(new(SequentRule.Cut, lemma, new([a], [a, b]), proving, spending));

        Assert.Equal(SequentRule.Identity, direct.Rule);
        Assert.Equal(a, direct.Formula);
        Assert.Throws<ArgumentException>(() => CutElimination.Of(new(SequentRule.Cut, lemma, new([b], [a]), proving, spending)));
    }

    private static SequentProof WithLemmas(Random random, Sequent sequent, int depth)
    {
        if (depth > 0 && random.Next(4) > 0)
        {
            var lemma = SequentSearchTests.Formula(random, Names, 2);
            return new(
                SequentRule.Cut, lemma, sequent,
                WithLemmas(random, sequent.With([], [lemma]), depth - 1), WithLemmas(random, sequent.With([lemma], []), depth - 1));
        }

        var proof = SequentSearch.Prove(sequent)!;

        // Lemmas inside, too: below the last rule the premises are proved anew.
        return depth == 0 ? proof : proof with { Premises = [.. proof.Premises.Select(premise => WithLemmas(random, premise.Conclusion, depth - 1))] };
    }

    private static int Cuts(SequentProof proof) => (proof.Rule == SequentRule.Cut ? 1 : 0) + proof.Premises.Sum(Cuts);

    private static IEnumerable<BooleanFormula> Formulas(SequentProof proof) =>
        proof.Conclusion.Antecedents.Concat(proof.Conclusion.Succedents).Concat(proof.Premises.SelectMany(Formulas));

    private static IEnumerable<BooleanFormula> Parts(BooleanFormula formula) => formula switch
    {
        BooleanNot(var inner) => [formula, .. Parts(inner)],
        BooleanAnd(var left, var right) => [formula, .. Parts(left), .. Parts(right)],
        BooleanOr(var left, var right) => [formula, .. Parts(left), .. Parts(right)],
        BooleanImply(var left, var right) => [formula, .. Parts(left), .. Parts(right)],
        _ => [formula],
    };
}

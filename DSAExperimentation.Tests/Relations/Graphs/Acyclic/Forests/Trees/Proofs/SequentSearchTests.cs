using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Structures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class SequentSearchTests
{
    private static readonly string[] Names = ["A", "B", "C"];

    // Sound and complete: there is a proof exactly when no row of the truth table refutes the sequent. The eight rows are the
    // bits of a number, and an atom is the rows that make it true.
    [Fact]
    public void Prove_FindsAProofExactlyForTheSequentsThatHold()
    {
        var random = new Random(12);
        var model = new BooleanValuedModel(0xFF, new Dictionary<string, int> { ["A"] = 0xAA, ["B"] = 0xCC, ["C"] = 0xF0 });
        var (holding, refuted) = (0, 0);

        for (var trial = 0; trial < 2000; trial++)
        {
            var sequent = Some(random, Names, 3);
            var all = sequent.Antecedents.Aggregate(0xFF, (rows, formula) => rows & BooleanValuedSemantics.Evaluate(formula, model));
            var any = sequent.Succedents.Aggregate(0, (rows, formula) => rows | BooleanValuedSemantics.Evaluate(formula, model));
            var holds = (all & ~any) == 0;
            var proof = SequentSearch.Prove(sequent);

            Assert.Equal(holds, proof is not null);
            (holding, refuted) = holds ? (holding + 1, refuted) : (holding, refuted + 1);

            if (proof is not null)
            {
                Assert.True(ProofChecker.Check(proof));
                Assert.False(ProofChecker.ContainsCut(proof));
                Assert.Equal(sequent, proof.Conclusion);
            }
        }

        Assert.True(holding > 300 && refuted > 300);
    }

    // Peirce's law needs more than one formula on the right, which intuitionistic logic does not allow.
    [Fact]
    public void Prove_PeircesLaw_IsProvable()
    {
        var (a, b) = (BooleanFormula.Atom("A"), BooleanFormula.Atom("B"));
        var peirce = BooleanFormula.Imply(BooleanFormula.Imply(BooleanFormula.Imply(a, b), a), a);

        Assert.NotNull(SequentSearch.Prove(new([], [peirce])));
        Assert.Null(SequentSearch.Prove(new([], [])));
        Assert.Null(SequentSearch.Prove(new([a], [b])));
    }

    internal static Sequent Some(Random random, string[] names, int depth) => new(
        Enumerable.Range(0, random.Next(3)).Select(_ => Formula(random, names, depth)),
        Enumerable.Range(0, random.Next(1, 3)).Select(_ => Formula(random, names, depth)));

    internal static BooleanFormula Formula(Random random, string[] names, int depth) => (depth == 0 ? 0 : random.Next(5)) switch
    {
        0 => BooleanFormula.Atom(names[random.Next(names.Length)]),
        1 => BooleanFormula.Not(Formula(random, names, depth - 1)),
        2 => BooleanFormula.And(Formula(random, names, depth - 1), Formula(random, names, depth - 1)),
        3 => BooleanFormula.Or(Formula(random, names, depth - 1), Formula(random, names, depth - 1)),
        _ => BooleanFormula.Imply(Formula(random, names, depth - 1), Formula(random, names, depth - 1)),
    };
}

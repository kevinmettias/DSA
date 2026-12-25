using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// Natural-deduction checking for the implicational fragment.
public sealed class NaturalDeductionTests
{
    private const int Seed = 20261223;
    private static readonly PropositionalFormula P = new PropositionalAtom("P");
    private static readonly PropositionalFormula Q = new PropositionalAtom("Q");

    [Fact]
    public void NaturalDeduction_AcceptsIdentityAndRejectsBadIntroduction()
    {
        var a = new PropositionalAtom("A");
        var b = new PropositionalAtom("B");

        NaturalDeductionLine[] identity =
        [
            new("assume", a, []),
            new("impIntro", new PropositionalImplies(a, a), [0], Discharged: 0),
        ];
        Assert.True(NaturalDeduction.Verify(identity));

        NaturalDeductionLine[] invalid =
        [
            new("assume", a, []),
            new("impIntro", new PropositionalImplies(b, a), [0], Discharged: 0),
        ];
        Assert.False(NaturalDeduction.Verify(invalid));
    }

    [Fact]
    public void Verify_ABareAssumption_IsNoProof()
    {
        Assert.False(NaturalDeduction.Verify([new("assume", P, [])]));
        Assert.False(NaturalDeduction.Verify([]));
    }

    [Fact]
    public void Verify_ADischargedAssumptionUsedAgain_IsOpenAgain()
    {
        NaturalDeductionLine[] lines =
        [
            new("assume", P, []),
            new("impIntro", new PropositionalImplies(P, P), [0], Discharged: 0),
            new("impElim", P, [1, 0]),
        ];

        Assert.False(NaturalDeduction.Verify(lines));
    }

    [Fact]
    public void Verify_AnAssumptionTheConclusionNeverUsed_MayBeDischarged()
    {
        NaturalDeductionLine[] weakening =
        [
            new("assume", P, []),
            new("assume", Q, []),
            new("impIntro", new PropositionalImplies(Q, P), [0], Discharged: 1),
            new("impIntro", new PropositionalImplies(P, new PropositionalImplies(Q, P)), [2], Discharged: 0),
        ];

        Assert.True(NaturalDeduction.Verify(weakening));
        Assert.False(NaturalDeduction.Verify(weakening[..3]));
    }

    [Fact]
    public void OpenAssumptions_AnElimination_RestsOnWhatBothPremisesDo()
    {
        NaturalDeductionLine[] lines =
        [
            new("assume", new PropositionalImplies(P, Q), []),
            new("assume", P, []),
            new("impElim", Q, [0, 1]),
            new("impIntro", new PropositionalImplies(P, Q), [2], Discharged: 1),
        ];

        Assert.Equal([0, 1], NaturalDeduction.OpenAssumptions(lines[..3])!.Order());
        Assert.Equal([0], NaturalDeduction.OpenAssumptions(lines)!);
        Assert.Null(NaturalDeduction.OpenAssumptions([new("impIntro", new PropositionalImplies(P, P), [], Discharged: -1)]));
        Assert.Null(NaturalDeduction.OpenAssumptions([.. lines[..2], new("impIntro", new PropositionalImplies(P, P), [1], Discharged: -1)]));
    }

    // Every formula the checker calls proved is true under all four truth assignments.
    [Fact]
    public void Verify_RandomDerivations_ProvesOnlyTautologies()
    {
        var random = new Random(Seed);
        var proved = 0;
        for (var round = 0; round < 20_000; round++)
        {
            var lines = RandomDerivation(random);
            if (NaturalDeduction.Verify(lines))
            {
                proved++;
                Assert.All(Enumerable.Range(0, 4), assignment => Assert.True(Holds(lines[^1].Formula, assignment)));
            }
        }

        Assert.True(proved > 100);
    }

    private static NaturalDeductionLine[] RandomDerivation(Random random)
    {
        List<NaturalDeductionLine> lines = [new("assume", random.Next(2) == 0 ? P : Q, [])];
        var length = random.Next(2, 9);
        while (lines.Count < length)
        {
            var premise = random.Next(lines.Count);
            var other = random.Next(lines.Count);
            if (random.Next(4) == 0)
            {
                lines.Add(new("assume", random.Next(3) switch { 0 => P, 1 => Q, _ => new PropositionalImplies(P, Q) }, []));
            }
            else if (lines[premise].Formula is PropositionalImplies implication && implication.Left.Equals(lines[other].Formula))
            {
                lines.Add(new("impElim", implication.Right, [premise, other]));
            }
            else if (lines[other].Rule == "assume")
            {
                lines.Add(new("impIntro", new PropositionalImplies(lines[other].Formula, lines[premise].Formula), [premise], other));
            }
        }

        return [.. lines];
    }

    private static bool Holds(PropositionalFormula formula, int assignment) => formula switch
    {
        PropositionalImplies implication => !Holds(implication.Left, assignment) || Holds(implication.Right, assignment),
        _ => ((assignment >> (formula.Equals(P) ? 0 : 1)) & 1) == 1,
    };
}

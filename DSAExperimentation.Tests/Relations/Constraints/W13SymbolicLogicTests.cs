using DSAExperimentation.Relations.Constraints;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Tests.Relations.Constraints;

// W13: Robinson unification returns an idempotent MGU and rejects occurs-check cycles; the
// union-find unifier agrees on shared flat terms; innermost/outermost rewriting agree on the plus
// system; DPLL and CDCL agree on small SAT/UNSAT CNF formulas.
public sealed class W13SymbolicLogicTests
{
    [Fact]
    public void RobinsonUnifier_FindsMguAndRejectsOccursCycle()
    {
        var x = Term.Variable("x");
        var y = Term.Variable("y");
        var a = Term.Constant("a");
        var b = Term.Constant("b");
        var left = Term.Function("f", x, b);
        var right = Term.Function("f", a, y);
        var result = Unifier.Unify(left, right);

        Assert.True(result.Success);
        Assert.Equal(a, Unifier.Apply(x, result.Substitution));
        Assert.Equal(b, Unifier.Apply(y, result.Substitution));
        Assert.True(Unifier.IsIdempotent(result.Substitution));
        Assert.False(Unifier.Unify(x, Term.Function("f", x)).Success);
    }

    [Fact]
    public void UnionFindUnifier_AgreesOnFlatTerms()
    {
        var x = Term.Variable("x");
        var y = Term.Variable("y");
        var a = Term.Constant("a");
        var robinson = Unifier.Unify(Term.Function("f", x, y), Term.Function("f", a, a));
        var unionFind = UnionFindUnifier.Unify([(x, a), (y, a)]);

        Assert.True(robinson.Success);
        Assert.True(unionFind.Success);
        Assert.Equal(Unifier.Apply(x, robinson.Substitution), Unifier.Apply(x, unionFind.Substitution));
        Assert.Equal(Unifier.Apply(y, robinson.Substitution), Unifier.Apply(y, unionFind.Substitution));
    }

    [Fact]
    public void RewriteSystem_NormalizesAndChecksConfluence()
    {
        var x = Term.Variable("x");
        var y = Term.Variable("y");
        var zero = Term.Constant("0");
        var system = new RewriteSystem<Term, string>(
        [
            new RewriteRule<Term>(Term.Function("plus", zero, x), x),
            new RewriteRule<Term>(Term.Function("plus", Term.Function("s", x), y), Term.Function("s", Term.Function("plus", x, y))),
        ]);
        var term = Term.Function("plus", Term.Function("s", zero), Term.Function("s", zero));

        Assert.Equal("s(s(0))", system.NormalizeInnermost(term).ToString());
        Assert.True(system.IsConfluentOn(term));
    }

    [Fact]
    public void DpllAndCdcl_AgreeOnSatAndUnsat()
    {
        int[][] satisfiable = [[1, 2], [-1, 2], [1, -2]];
        int[][] unsatisfiable = [[1], [-1]];

        Assert.True(CnfSat.Dpll(satisfiable).Satisfiable);
        Assert.True(CnfSat.Cdcl(satisfiable).Satisfiable);
        Assert.False(CnfSat.Dpll(unsatisfiable).Satisfiable);
        Assert.False(CnfSat.Cdcl(unsatisfiable).Satisfiable);
    }

    [Fact]
    public void Cdcl_LearnsClausesOnPigeonholeConflict()
    {
        // Three pigeons, two holes: variables p*2+h+1.
        int[][] clauses =
        [
            [1, 2], [3, 4], [5, 6],
            [-1, -3], [-1, -5], [-3, -5],
            [-2, -4], [-2, -6], [-4, -6],
        ];
        var result = CnfSat.Cdcl(clauses);

        Assert.False(result.Satisfiable);
        Assert.True(result.Conflicts > 0);
        Assert.True(result.LearnedClauses > 0);

        // The first decision already leads to the conflict, so there is no second one to skip.
        Assert.Equal(0, result.Backjumps);

        var satisfiable = CnfSat.Cdcl([[1, 2], [-1, 2], [1, -2], [3]]);
        Assert.True(satisfiable.Satisfiable);
        Assert.True(satisfiable.Assignment[2]);
        Assert.True(satisfiable.Assignment[3]);
    }

    // The solver sets 1 and 3 and then finds that 4 can be neither true nor false. When it set 2 in between, which has
    // nothing to do with that, it goes back past 2 to the choice of 1. Without the clause for 2 there is nothing to skip.
    [Fact]
    public void Cdcl_CountsABackjumpOnlyWhenItSkipsADecision()
    {
        var skipping = CnfSat.Cdcl([[7, 1], [8, 2], [9, 3], [-1, -3, 4], [-1, -3, -4]]);
        var stepping = CnfSat.Cdcl([[7, 1], [9, 3], [-1, -3, 4], [-1, -3, -4]]);

        Assert.True(skipping.Satisfiable);
        Assert.True(stepping.Satisfiable);
        Assert.False(skipping.Assignment[3]);
        Assert.Equal((1, 1, 1), (skipping.Conflicts, skipping.LearnedClauses, skipping.Backjumps));
        Assert.Equal((1, 1, 0), (stepping.Conflicts, stepping.LearnedClauses, stepping.Backjumps));
    }
}

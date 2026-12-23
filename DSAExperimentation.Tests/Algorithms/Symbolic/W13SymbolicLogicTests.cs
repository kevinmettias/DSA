using DSAExperimentation.Algorithms.Symbolic;
using DSAExperimentation.DataStructures.Symbolic;

namespace DSAExperimentation.Tests.Algorithms.Symbolic;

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
        var system = new RewriteSystem(
        [
            new RewriteRule(Term.Function("plus", zero, x), x),
            new RewriteRule(Term.Function("plus", Term.Function("s", x), y), Term.Function("s", Term.Function("plus", x, y))),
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
    public void Cdcl_LearnsClausesAndBackjumpsOnPigeonholeConflict()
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
        Assert.True(result.Backjumps > 0);

        var satisfiable = CnfSat.Cdcl([[1, 2], [-1, 2], [1, -2], [3]]);
        Assert.True(satisfiable.Satisfiable);
        Assert.True(satisfiable.Assignment[2]);
        Assert.True(satisfiable.Assignment[3]);
    }
}

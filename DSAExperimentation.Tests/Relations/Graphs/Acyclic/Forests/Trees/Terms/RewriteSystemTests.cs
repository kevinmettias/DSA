using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

public sealed class RewriteSystemTests
{
    private static readonly Term A = Term.Constant("a");
    private static readonly Term B = Term.Constant("b");
    private static readonly Term C = Term.Constant("c");
    private static readonly Term X = Term.Variable("x");
    private static readonly Term Y = Term.Variable("y");

    // f(a) has no redex at the root until its argument has become b.
    [Fact]
    public void NormalizeOutermost_ReturnsToTheRootAfterAnArgumentChanges()
    {
        var system = new RewriteSystem<Term, string>([new RewriteRule<Term>(Term.Function("f", B), C), new RewriteRule<Term>(A, B)]);

        Assert.Equal(C, system.NormalizeOutermost(Term.Function("f", A)));
        Assert.Equal(C, system.NormalizeInnermost(Term.Function("f", A)));
        Assert.True(system.IsConfluentOn(Term.Function("f", A)));
    }

    // k(a, loop) rewrites to a at the root, although its second argument rewrites for ever.
    [Fact]
    public void NormalizeOutermost_FindsTheNormalFormPastAnEndlessArgument()
    {
        var loop = Term.Constant("loop");
        var system = new RewriteSystem<Term, string>(
            [new RewriteRule<Term>(Term.Function("k", X, Y), X), new RewriteRule<Term>(loop, loop)]);

        Assert.Equal(A, system.NormalizeOutermost(Term.Function("k", A, loop)));
        Assert.True(system.IsConfluentOn(Term.Function("k", A, loop)));
    }

    // The variable of the rule and the variable of the term only share a name.
    [Fact]
    public void Rules_DoNotShareVariablesWithTheTerm()
    {
        var system = new RewriteSystem<Term, string>(
        [
            new RewriteRule<Term>(Term.Function("f", X), Term.Function("g", X)),
            new RewriteRule<Term>(Term.Function("swap", X, Y), Term.Function("pair", Y, X)),
        ]);

        Assert.Equal(Term.Function("g", X), system.NormalizeInnermost(Term.Function("f", X)));
        Assert.Equal(
            Term.Function("g", Term.Function("h", X)),
            system.NormalizeOutermost(Term.Function("f", Term.Function("h", X))));
        Assert.Equal(Term.Function("pair", X, Y), system.NormalizeOutermost(Term.Function("swap", Y, X)));
    }

    // Both strategies take the first rule, so they agree on b although a also rewrites to c.
    [Fact]
    public void IsConfluentOn_SeesTheRulesThatNormalizationPassesOver()
    {
        var system = new RewriteSystem<Term, string>([new RewriteRule<Term>(A, B), new RewriteRule<Term>(A, C)]);

        Assert.Equal(system.NormalizeInnermost(A), system.NormalizeOutermost(A));
        Assert.False(system.IsConfluentOn(A));
        Assert.True(system.IsConfluentOn(B));
    }

    [Fact]
    public void IsConfluentOn_RefusesATermWithTooManyReducts()
    {
        var system = new RewriteSystem<Term, string>([new RewriteRule<Term>(A, Term.Function("s", A))]);

        Assert.Throws<InvalidOperationException>(() => system.IsConfluentOn(A, 100));
    }

    [Fact]
    public void Constructor_RefusesRulesThatAreNotRewriteRules()
    {
        Assert.Throws<ArgumentException>(() => new RewriteSystem<Term, string>([new RewriteRule<Term>(X, A)]));
        Assert.Throws<ArgumentException>(() => new RewriteSystem<Term, string>([new RewriteRule<Term>(A, Term.Function("f", X))]));
    }

    // Rules between constants are the edges of a graph, so confluence is that every two vertices reachable from the
    // first have a common descendant. Cycles are allowed.
    [Fact]
    public void IsConfluentOn_MatchesJoinabilityOnRandomGraphs()
    {
        var random = new Random(20261223);
        var confluent = 0;

        for (var graph = 0; graph < 500; graph++)
        {
            const int Count = 6;
            var reaches = new bool[Count, Count];
            var rules = new List<RewriteRule<Term>>();
            for (var vertex = 0; vertex < Count; vertex++)
            {
                reaches[vertex, vertex] = true;
            }

            for (var edge = random.Next(4, 10); edge > 0; edge--)
            {
                var (from, to) = (random.Next(Count), random.Next(Count));
                reaches[from, to] = true;
                rules.Add(new RewriteRule<Term>(Term.Constant($"v{from}"), Term.Constant($"v{to}")));
            }

            for (var middle = 0; middle < Count; middle++)
            {
                for (var pair = 0; pair < Count * Count; pair++)
                {
                    reaches[pair / Count, pair % Count] |= reaches[pair / Count, middle] && reaches[middle, pair % Count];
                }
            }

            var reducts = Enumerable.Range(0, Count).Where(vertex => reaches[0, vertex]).ToArray();
            var expected = reducts.All(first => reducts.All(second =>
                Enumerable.Range(0, Count).Any(common => reaches[first, common] && reaches[second, common])));
            confluent += expected ? 1 : 0;

            Assert.Equal(expected, new RewriteSystem<Term, string>(rules).IsConfluentOn(Term.Constant("v0")));
        }

        Assert.InRange(confluent, 100, 450);
    }
}

using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

public sealed class TermMatchingTests
{
    private static readonly ArithmeticExpression X = ArithmeticFormulas.X;
    private static readonly ArithmeticExpression Y = ArithmeticFormulas.Y;

    // What a hole stands for is a part of the term, so trying every part for every hole finds every match there is.
    [Fact]
    public void Match_AgreesWithTryingEveryPartForEveryHole()
    {
        var number = ArithmeticFormulas.Number(2);
        var patterns = ArithmeticFormulas.WithOperations(1, X, Y, number)
            .Concat([X, number, (X + Y) * X, (X * number) - Y, X / (X + X)]).ToList();
        var terms = ArithmeticFormulas.WithOperations(1, X, number).Concat(ArithmeticFormulas.WithOperations(2, X, number)).ToList();
        var matches = 0;

        foreach (var pattern in patterns)
        {
            foreach (var term in terms)
            {
                var parts = TermPosition<ArithmeticExpression>.In(term).Select(position => position.Node).Distinct().ToList();
                var isExpected = parts.Any(first => parts.Any(second => term == TermNames.Substitute(
                    pattern, new Dictionary<int, ArithmeticExpression> { [0] = first, [1] = second })));
                var found = TermMatching.Match<ArithmeticExpression, int>(pattern, term);

                Assert.Equal(isExpected, found is not null);
                if (found is not null)
                {
                    matches++;
                    Assert.Equal(pattern.FreeNames().Order(), found.Keys.Order());
                    Assert.Equal(term, TermNames.Substitute(pattern, found));
                }
            }
        }

        Assert.InRange(matches, 100, (patterns.Count * terms.Count) - 100);
    }

    // The names in the term are not holes.
    [Fact]
    public void Match_ANameInTheTerm_IsNotFilledIn()
    {
        Assert.Null(TermMatching.Match<ArithmeticExpression, int>(ArithmeticFormulas.Number(2), X));
        Assert.Null(TermMatching.Match<Term, string>(Term.Constant("a"), Term.Variable("x")));
        Assert.Equal(Y, TermMatching.Match<ArithmeticExpression, int>(X, Y)![0]);
    }
}

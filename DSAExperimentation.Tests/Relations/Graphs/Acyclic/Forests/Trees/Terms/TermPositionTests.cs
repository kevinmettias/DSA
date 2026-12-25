using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

public sealed class TermPositionTests
{
    private static readonly ArithmeticExpression X = ArithmeticFormulas.X;
    private static readonly ArithmeticExpression Y = ArithmeticFormulas.Y;

    [Fact]
    public void In_ListsAPositionBeforeThoseInsideItAndFromLeftToRight()
    {
        var product = X * Y;

        Assert.Equal(
            [product - X, product, X, Y, X],
            TermPosition<ArithmeticExpression>.In(product - X).Select(position => position.Node));
    }

    [Fact]
    public void Replace_AtEveryPositionOfEveryFormula_ChangesThatOneOnly()
    {
        var other = ArithmeticFormulas.Number(7);
        foreach (var formula in ArithmeticFormulas.WithOperations(3, X, Y))
        {
            var positions = TermPosition<ArithmeticExpression>.In(formula).ToList();
            for (var index = 0; index < positions.Count; index++)
            {
                Assert.Equal(formula, positions[index].Replace(positions[index].Node));

                var changed = TermPosition<ArithmeticExpression>.In(positions[index].Replace(other)).ElementAt(index);
                Assert.Equal(other, changed.Node);
                Assert.Equal(formula, changed.Replace(positions[index].Node));
            }
        }
    }

    // The two parts are one object at two positions.
    [Fact]
    public void Replace_WhereOneObjectStandsAtTwoPositions_ChangesOneOfThem()
    {
        var shared = X * Y;
        var positions = TermPosition<ArithmeticExpression>.In(shared + shared).ToList();

        Assert.Equal(Y + (X * Y), positions[1].Replace(Y));
        Assert.Equal((X * Y) + Y, positions[4].Replace(Y));
    }

    [Fact]
    public void Replace_KeepsTheObjectsOfTheOtherParts()
    {
        var kept = X * Y;
        var changed = (ArithmeticExpression.Sum)TermPosition<ArithmeticExpression>.In(X + kept).ElementAt(1).Replace(Y);

        Assert.Same(kept, changed.Right);
    }

    [Fact]
    public void Replace_InATermWithAnyNumberOfArguments_FindsItsPosition()
    {
        var term = Term.Function("f", Term.Constant("a"), Term.Function("g", Term.Constant("b")), Term.Constant("c"));

        Assert.Equal(
            Term.Function("f", Term.Constant("a"), Term.Function("g", Term.Variable("x")), Term.Constant("c")),
            TermPosition<Term>.In(term).Single(position => position.Node.Symbol == "b").Replace(Term.Variable("x")));
    }
}

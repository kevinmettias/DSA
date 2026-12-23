using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class FiniteModelTheoryTests
{
    private static readonly bool[][] Triangle =
    [
        [false, true, true],
        [true, false, true],
        [true, true, false],
    ];

    private static readonly bool[][] Path =
    [
        [false, true, false],
        [true, false, true],
        [false, true, false],
    ];

    [Fact]
    public void FirstOrderFormula_DetectsATriangle()
    {
        var vertex = new ExistsFormula("x",
            new ExistsFormula("y",
                new ExistsFormula("z",
                    new AndFormula(
                        new AndFormula(new EdgeFormula("x", "y"), new EdgeFormula("y", "z")),
                        new AndFormula(
                            new EdgeFormula("z", "x"),
                            new AndFormula(
                                new NotFormula(new EqualFormula("x", "y")),
                                new NotFormula(new EqualFormula("y", "z"))))))));

        Assert.True(FiniteModelTheory.Satisfies(Triangle, vertex));
        Assert.False(FiniteModelTheory.Satisfies(Path, vertex));
    }

    [Fact]
    public void ExistentialSecondOrder_DefinesThreeColourability()
    {
        static FiniteFormula Colour(string name) => new MemberFormula(name, "x");
        static FiniteFormula NotBoth(string first, string second) =>
            new NotFormula(new AndFormula(new MemberFormula(first, "x"), new MemberFormula(second, "x")));
        var formula = new ExistsSetFormula("R",
            new ExistsSetFormula("G",
                new ExistsSetFormula("B",
                    new AndFormula(
                        new ForallFormula("x",
                            new AndFormula(
                                new OrFormula(Colour("R"), new OrFormula(Colour("G"), Colour("B"))),
                                new AndFormula(NotBoth("R", "G"), new AndFormula(NotBoth("R", "B"), NotBoth("G", "B"))))),
                        new ForallFormula("x",
                            new ForallFormula("y",
                                new OrFormula(
                                    new NotFormula(new EdgeFormula("x", "y")),
                                    new NotFormula(new OrFormula(
                                        new AndFormula(new MemberFormula("R", "x"), new MemberFormula("R", "y")),
                                        new OrFormula(
                                            new AndFormula(new MemberFormula("G", "x"), new MemberFormula("G", "y")),
                                            new AndFormula(new MemberFormula("B", "x"), new MemberFormula("B", "y"))))))))))) );

        bool[][] clique4 =
        [
            [false, true, true, true],
            [true, false, true, true],
            [true, true, false, true],
            [true, true, true, false],
        ];

        Assert.True(FiniteModelTheory.Satisfies(Triangle, formula));
        Assert.False(FiniteModelTheory.Satisfies(clique4, formula));
        Assert.True(FiniteLogicCapture.IsThreeColourable(Triangle));
        Assert.False(FiniteLogicCapture.IsThreeColourable(clique4));
        Assert.True(FiniteLogicCapture.IsThreeColourable(Triangle) == DescriptiveColouring.IsThreeColorable(Triangle));
    }
}

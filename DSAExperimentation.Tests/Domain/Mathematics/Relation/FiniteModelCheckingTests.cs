using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class FiniteModelCheckingTests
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
        var vertex = new FiniteExistsFormula("x",
            new FiniteExistsFormula("y",
                new FiniteExistsFormula("z",
                    new FiniteAndFormula(
                        new FiniteAndFormula(new FiniteEdgeFormula("x", "y"), new FiniteEdgeFormula("y", "z")),
                        new FiniteAndFormula(
                            new FiniteEdgeFormula("z", "x"),
                            new FiniteAndFormula(
                                new FiniteNotFormula(new FiniteEqualFormula("x", "y")),
                                new FiniteNotFormula(new FiniteEqualFormula("y", "z"))))))));

        Assert.True(FiniteModelChecking.Satisfies(Triangle, vertex));
        Assert.False(FiniteModelChecking.Satisfies(Path, vertex));
    }

    [Fact]
    public void ExistentialSecondOrder_DefinesThreeColourability()
    {
        static FiniteFormula Colour(string name) => new FiniteMemberFormula(name, "x");
        static FiniteFormula NotBoth(string first, string second) =>
            new FiniteNotFormula(new FiniteAndFormula(new FiniteMemberFormula(first, "x"), new FiniteMemberFormula(second, "x")));
        var formula = new FiniteExistsSetFormula("R",
            new FiniteExistsSetFormula("G",
                new FiniteExistsSetFormula("B",
                    new FiniteAndFormula(
                        new FiniteForallFormula("x",
                            new FiniteAndFormula(
                                new FiniteOrFormula(Colour("R"), new FiniteOrFormula(Colour("G"), Colour("B"))),
                                new FiniteAndFormula(NotBoth("R", "G"), new FiniteAndFormula(NotBoth("R", "B"), NotBoth("G", "B"))))),
                        new FiniteForallFormula("x",
                            new FiniteForallFormula("y",
                                new FiniteOrFormula(
                                    new FiniteNotFormula(new FiniteEdgeFormula("x", "y")),
                                    new FiniteNotFormula(new FiniteOrFormula(
                                        new FiniteAndFormula(new FiniteMemberFormula("R", "x"), new FiniteMemberFormula("R", "y")),
                                        new FiniteOrFormula(
                                            new FiniteAndFormula(new FiniteMemberFormula("G", "x"), new FiniteMemberFormula("G", "y")),
                                            new FiniteAndFormula(new FiniteMemberFormula("B", "x"), new FiniteMemberFormula("B", "y"))))))))))) );

        bool[][] clique4 =
        [
            [false, true, true, true],
            [true, false, true, true],
            [true, true, false, true],
            [true, true, true, false],
        ];

        Assert.True(FiniteModelChecking.Satisfies(Triangle, formula));
        Assert.False(FiniteModelChecking.Satisfies(clique4, formula));
        Assert.True(FiniteLogicCapture.IsThreeColourable(Triangle));
        Assert.False(FiniteLogicCapture.IsThreeColourable(clique4));
        Assert.True(FiniteLogicCapture.IsThreeColourable(Triangle) == DescriptiveColouring.IsThreeColorable(Triangle));
    }
}

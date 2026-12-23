namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite ESO logic-capture witness for graph 3-colourability.</summary>
public static class FiniteLogicCapture
{
    /// <summary>The existential monadic second-order formula defining proper 3-colouring.</summary>
    /// <returns>The finite formula.</returns>
    public static FiniteFormula ThreeColouringFormula()
    {
        static FiniteFormula Member(string set, string variable) => new FiniteMemberFormula(set, variable);
        static FiniteFormula NotBoth(string first, string second) =>
            new FiniteNotFormula(new FiniteAndFormula(new FiniteMemberFormula(first, "x"), new FiniteMemberFormula(second, "x")));

        return new FiniteExistsSetFormula("R",
            new FiniteExistsSetFormula("G",
                new FiniteExistsSetFormula("B",
                    new FiniteAndFormula(
                        new FiniteForallFormula("x",
                            new FiniteAndFormula(
                                new FiniteOrFormula(Member("R", "x"), new FiniteOrFormula(Member("G", "x"), Member("B", "x"))),
                                new FiniteAndFormula(NotBoth("R", "G"),
                                    new FiniteAndFormula(NotBoth("R", "B"), NotBoth("G", "B"))))),
                        new FiniteForallFormula("x",
                            new FiniteForallFormula("y",
                                new FiniteOrFormula(
                                    new FiniteNotFormula(new FiniteEdgeFormula("x", "y")),
                                    new FiniteNotFormula(new FiniteOrFormula(
                                        new FiniteAndFormula(new FiniteMemberFormula("R", "x"), new FiniteMemberFormula("R", "y")),
                                        new FiniteOrFormula(
                                            new FiniteAndFormula(new FiniteMemberFormula("G", "x"), new FiniteMemberFormula("G", "y")),
                                            new FiniteAndFormula(new FiniteMemberFormula("B", "x"), new FiniteMemberFormula("B", "y"))))))))))));
    }

    /// <summary>Evaluates the ESO 3-colourability capture formula on a finite graph.</summary>
    /// <param name="graph">The graph adjacency matrix.</param>
    /// <returns>True when the graph is 3-colourable under the capture formula.</returns>
    public static bool IsThreeColourable(bool[][] graph) =>
        FiniteModelChecking.Satisfies(graph, ThreeColouringFormula());
}

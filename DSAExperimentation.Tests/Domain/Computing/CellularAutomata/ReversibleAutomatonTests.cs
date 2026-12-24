using DSAExperimentation.Domain.Computing.CellularAutomata;

namespace DSAExperimentation.Tests.Domain.Computing.CellularAutomata;

public sealed class ReversibleAutomatonTests
{
    // Only shifting the row by at most one cell, with or without exchanging the colours, can be undone (Wolfram, "A New Kind of
    // Science", 2002, section 9.2).
    [Fact]
    public void IsReversible_OfTheElementaryRules_IsTrueForSix() =>
        Assert.Equal([15, 51, 85, 170, 204, 240], Enumerable.Range(0, 256).Where(ReversibleAutomaton.IsReversible));

    // The thirty surjective elementary rules, among them the ones that add two neighbours modulo two.
    [Fact]
    public void IsSurjective_OfTheElementaryRules_IsTrueForThirty() => Assert.Equal(
        [
            15, 30, 45, 51, 60, 75, 85, 86, 89, 90, 101, 102, 105, 106, 120,
            135, 149, 150, 153, 154, 165, 166, 169, 170, 180, 195, 204, 210, 225, 240,
        ],
        Enumerable.Range(0, 256).Where(ReversibleAutomaton.IsSurjective));

    [Fact]
    public void IsReversibleOnCycle_AgreesWithListingTheRows()
    {
        for (var rule = 0; rule < 256; rule++)
        {
            for (var length = 1; length <= 6; length++)
            {
                var images = Enumerable.Range(0, 1 << length).Select(row => NextOnRing(rule, row, length)).Distinct().Count();

                Assert.Equal(images == 1 << length, ReversibleAutomaton.IsReversibleOnCycle(rule, length));
            }
        }
    }

    // Rule 150 adds a cell and its two neighbours modulo two, and 1 + x + x² divides x^n - 1 over two elements when 3 divides n.
    [Fact]
    public void Rule150_IsReversibleOnTheRingsWhoseLengthThreeDoesNotDivide() =>
        Assert.All(Enumerable.Range(1, 40), length => Assert.Equal(length % 3 != 0, ReversibleAutomaton.IsReversibleOnCycle(150, length)));

    private static int NextOnRing(int rule, int row, int length)
    {
        var automaton = new ElementaryAutomaton(rule);
        return Enumerable.Range(0, length).Where(cell => automaton.Next(Cell(cell - 1), Cell(cell), Cell(cell + 1))).Sum(cell => 1 << cell);

        bool Cell(int index) => ((row >> ((index + length) % length)) & 1) != 0;
    }
}

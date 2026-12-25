using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using DSAExperimentation.Products.Places;
using Xunit.Sdk;

namespace DSAExperimentation.Tests.Products.Places;

public sealed class PlaceTests
{
    private static readonly Place<Line, Point> Start = new(line => line.Start, (line, start) => line with { Start = start });
    private static readonly Place<Line, Point> End = new(line => line.End, (line, end) => line with { End = end });
    private static readonly Place<Point, int> Row = new(point => point.Row, (point, row) => point with { Row = row });

    // The digit after the point, which a text without a point does not have.
    private static readonly OptionalPlace<Line, string> Fraction = new(
        (Line line, [MaybeNullWhen(false)] out string part) =>
        {
            part = line.Label.Contains('.') ? line.Label[(line.Label.IndexOf('.') + 1)..] : string.Empty;
            return line.Label.Contains('.');
        },
        (line, part) => line with { Label = line.Label[..(line.Label.IndexOf('.') + 1)] + part });

    private static readonly Point[] Points = [new(0, 0), new(0, 1), new(3, -2)];
    private static readonly int[] Rows = [0, 3, 8];

    private static readonly Line[] Lines =
        [.. from start in Points from end in Points from label in (string[])["a", "1.5", "2."] select new Line(start, end, label)];

    [Fact]
    public void Laws_HoldForAParameterAndForAWayThroughTwo()
    {
        PlaceLaws.AssertAll(Start, Lines, Points);
        PlaceLaws.AssertAll(End, Lines, Points);
        PlaceLaws.AssertAll(Row, Points, Rows);
        PlaceLaws.AssertAll(Start.Then(Row), Lines, Rows);
    }

    [Fact]
    public void Laws_HoldForAPlaceThatMayBeAbsent()
    {
        Assert.Equal(18, PlaceLaws.AssertAll(Fraction, Lines, ["", "25"]));
        Assert.Equal(18, PlaceLaws.AssertAll(new Place<Page, Line>(page => page.Top, (page, top) => page with { Top = top }).Then(Fraction),
            [.. Lines.Select(line => new Page(line))], ["", "25"]));
    }

    [Fact]
    public void Then_ChangesTheInnerPartAndNothingElse()
    {
        var line = new Line(new(1, 2), new(3, 4), "a");

        Assert.Equal(new Line(new(1, 2), new(30, 4), "a"), End.Then(Row).Change(line, row => row * 10));
        Assert.Equal(3, End.Then(Row).Read(line));
    }

    // Going through more places in another grouping is the same way.
    [Fact]
    public void Then_GroupedEitherWay_IsTheSamePlace()
    {
        var top = new Place<Page, Line>(page => page.Top, (page, line) => page with { Top = line });
        var (left, right) = (top.Then(Start).Then(Row), top.Then(Start.Then(Row)));

        foreach (var page in Lines.Select(line => new Page(line)))
        {
            Assert.Equal(left.Read(page), right.Read(page));
            Assert.All(Rows, row => Assert.Equal(left.Replace(page, row), right.Replace(page, row)));
        }
    }

    // The start is undone after the end was changed as well, and the end keeps its change. Keeping the earlier line and
    // going back to it would lose that.
    [Fact]
    public void Undo_AfterAChangeElsewhere_LeavesThatChange()
    {
        var line = new Line(new(1, 2), new(3, 4), "a");
        var moved = Start.Then(Row).Replace(line, 100, out var undo);
        moved = End.Then(Row).Replace(moved, 300);

        Assert.Equal(new Line(new(1, 2), new(300, 4), "a"), undo(moved));
    }

    // Five levels are read once each on the way down, however they were put together.
    [Fact]
    public void Change_ThroughManyPlaces_ReadsEachLevelOnce()
    {
        var reads = 0;
        var inner = new Place<Nest, Nest>(
            nest =>
            {
                reads++;
                return nest.Inner!;
            },
            (nest, part) => nest with { Inner = part });
        var nest = Enumerable.Range(0, 6).Aggregate((Nest?)null, (inside, depth) => new Nest(depth.ToString(CultureInfo.InvariantCulture), inside))!;

        var changed = inner.Then(inner).Then(inner).Then(inner).Then(inner).Change(nest, last => last with { Name = "changed" });

        Assert.Equal(5, reads);
        Assert.Equal("changed", changed.Inner!.Inner!.Inner!.Inner!.Inner!.Name);
    }

    // A place that rounds what it stores: reading does not give back what was put.
    [Fact]
    public void Laws_APlaceThatDoesNotKeepWhatIsPut_Fail()
    {
        var even = new Place<Point, int>(point => point.Row, (point, row) => point with { Row = row / 2 * 2 });

        Assert.ThrowsAny<XunitException>(() => PlaceLaws.AssertAll(even, [new Point(0, 0)], Rows));
    }

    private sealed record Point(int Row, int Column);

    private sealed record Line(Point Start, Point End, string Label);

    private sealed record Page(Line Top);

    private sealed record Nest(string Name, Nest? Inner);
}

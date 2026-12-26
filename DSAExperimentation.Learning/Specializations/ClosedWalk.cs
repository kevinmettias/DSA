using System.Collections.Immutable;
using System.Globalization;

namespace DSAExperimentation.Learning.Specializations;

// The last step: the semiring is named and so is every weight, and nothing is left to choose.
/// <summary>A sum over the walks along a line with every choice made.</summary>
/// <param name="Name">The method.</param>
/// <param name="Gives">What it gives.</param>
/// <param name="Sum">The general sum it is.</param>
/// <param name="Program">What the general recurrence does at each place.</param>
/// <param name="Words">The semiring.</param>
/// <param name="Parameter">What the method is given.</param>
/// <param name="Place">The place the walks lead to.</param>
/// <param name="Nearest">The first place that can be asked for.</param>
internal sealed record ClosedWalk(
    string Name, string Gives, string Sum, LineWalkProgram Program, SemiringWords Words, string Parameter, string Place, int Nearest)
{
    private const int Two = 2;
    private const int Three = 3;

    /// <summary>All of them.</summary>
    public static ImmutableArray<ClosedWalk> All { get; } =
    [
        new("WaysInStepsOfUpToTwo", "The number of ways to a place in steps of one or two.", "the sum over the walks, in plus and times, where every step weighs 1",
            LineWalkProgram.Of(Two, _ => true), SemiringWords.PlusTimes, "int place", "place", 0),
        new("WaysInStepsOfUpToThree", "The number of ways to a place in steps of one, two or three.", "the sum over the walks, in plus and times, where every step weighs 1",
            LineWalkProgram.Of(Three, _ => true), SemiringWords.PlusTimes, "int place", "place", 0),
        new("GreatestSumWithoutNeighbors", "The greatest sum of values no two of which stand side by side.",
            "the sum over the walks, in maximum and plus, where a step of one passes over a value and weighs 0, and a step of two takes a value and passes over the next",
            LineWalkProgram.Of(Two, length => length == 1), SemiringWords.MaxPlus, "ReadOnlySpan<int> values", "values.Length + 1", 1),
    ];

    /// <summary>The file with all of them.</summary>
    public static string Source() =>
        $$"""
        namespace DSAExperimentation.Experiments.Families.Folding;

        // Not written by hand: {{SpecializedSources.RefreshCommand}}
        //
        // What is left of the general recurrence over the walks of a graph when every choice is made: the graph is a line, the
        // longest step is known, and so are the semiring and the weights. The steps in between are on the page
        // DSAExperimentation.Learning/Generated/{{LineWalkPage.LinkFromGeneratedRoot}}. No sum may leave the type.
        /// <summary>Sums over the walks along a line, written out for int.</summary>
        internal static class WrittenOutWalks
        {

        """ + string.Join("\n", All.Select(walk => walk.Method())) + "}\n";

    /// <summary>The method.</summary>
    public string Method() =>
        $"    /// <summary>{Gives}</summary>\n    public static int {Name}({Parameter})\n    {{\n"
        + new LineWalkText(Program, Words, ValueTaken, Place, Nearest).Write() + "    }\n";

    // A step that leads to a place begins so many places before it, and the value there is the one it takes.
    private static string ValueTaken(string at, int length) =>
        int.TryParse(at, NumberStyles.None, CultureInfo.InvariantCulture, out var place)
            ? string.Create(CultureInfo.InvariantCulture, $"values[{place - length}]")
            : string.Create(CultureInfo.InvariantCulture, $"values[{at} - {length}]");
}

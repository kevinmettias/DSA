using System.Globalization;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Corpus.Sync;

// The Manifold Page of Frank H. Lutz, kept in an archive on Zenodo: its list of the surfaces with up to
// 15 vertices that look the same from every vertex. Three text files hold the triangles, the homology
// and the type of each, under one label:
//
//   manifold_2_4_5_1=[[1,2,3],[1,2,4],[1,3,4],[2,3,4]]
//   manifold_2_6_12_1:  (1, 0 + Z_2, 0)
//   manifold_2_7_4_1:   ( + ; 1 ) = T^2
internal static partial class ManifoldPageSource
{
    internal const string Citation =
        "Frank H. Lutz, The Manifold Page, archived by Bastian Rieck, https://doi.org/10.5281/zenodo.17495553";

    internal const string License = "CC BY 4.0";

    private const string Files = "https://zenodo.org/api/records/17495553/files/";
    private const string OrientableSign = "+";

    // The triangles, the homology and the types, in this order.
    internal static IReadOnlyList<Uri> Requests { get; } =
    [
        new($"{Files}2_manifolds.txt/content"),
        new($"{Files}2_manifolds_hom.txt/content"),
        new($"{Files}2_manifolds_type.txt/content"),
    ];

    internal static IReadOnlyList<TriangulatedSurface> Surfaces(string triangles, string homology, string types)
    {
        var homologyOf = Homology().Matches(homology).ToDictionary(LabelOf, StringComparer.Ordinal);
        var typeOf = Type().Matches(types).ToDictionary(LabelOf, StringComparer.Ordinal);
        var surfaces = Triangulation().Matches(triangles);

        if (surfaces.Count == 0 || surfaces.Count != homologyOf.Count || surfaces.Count != typeOf.Count)
        {
            throw new InvalidOperationException(
                $"The Manifold Page's files disagree: {surfaces.Count} surfaces, {homologyOf.Count} homologies, {typeOf.Count} types.");
        }

        return [.. surfaces.Select(surface => SurfaceOf(surface, homologyOf[LabelOf(surface)], typeOf[LabelOf(surface)]))];
    }

    private static TriangulatedSurface SurfaceOf(Match surface, Match homology, Match type) => new(
        LabelOf(surface),
        [.. Triangle().Matches(surface.Groups["triangles"].Value)
            .Select(triangle => (IReadOnlyList<int>)[.. Number().Matches(triangle.Value).Select(NumberOf)])],
        [.. homology.Groups["groups"].Value.Split(',').Select(GroupOf)],
        type.Groups["sign"].Value == OrientableSign,
        int.Parse(type.Groups["genus"].Value, CultureInfo.InvariantCulture),
        type.Groups["name"] is { Success: true, Value: var name } ? name.Trim() : null);

    // A group is written as its rank and its finite parts, such as "4 + Z_2".
    private static HomologyGroup GroupOf(string text)
    {
        var numbers = Number().Matches(text).Select(NumberOf).ToArray();
        return new(numbers[0], numbers[1..]);
    }

    private static string LabelOf(Match match) => match.Groups["label"].Value;

    private static int NumberOf(Match match) => int.Parse(match.Value, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"(?<label>manifold_\w+)=\[(?<triangles>[\[\]\d,\s]+)\]")]
    private static partial Regex Triangulation();

    [GeneratedRegex(@"(?<label>manifold_\w+):\s*\((?<groups>[^)]*)\)")]
    private static partial Regex Homology();

    [GeneratedRegex(@"(?<label>manifold_\w+):\s*\(\s*(?<sign>[+-])\s*;\s*(?<genus>\d+)\s*\)(?:[ \t]*=[ \t]*(?<name>[^\r\n]+))?")]
    private static partial Regex Type();

    [GeneratedRegex(@"\[[\d,\s]+\]")]
    private static partial Regex Triangle();

    [GeneratedRegex(@"\d+")]
    private static partial Regex Number();
}

using System.Globalization;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Learning.Corpus.Grading;

// Two exercises on surfaces made of triangles. The corpus holds only closed ones in one piece, so the
// learner has to make the others.
internal static class SurfaceExercises
{
    private const string Closed = "closed";
    private const string Connected = "connected";
    private const string Orientable = "orientable";
    private const string CornerCount = "v";
    private const string EdgeCount = "e";
    private const string TriangleCount = "f";
    private const string FirstBetti = "b1";
    private const string HowToWrite = "its triangles, three corners each, with commas between them: `1 2 3, 1 2 4, 1 3 4`";

    private static readonly (string, string)[] Counts =
        [(CornerCount, "the number of corners"), (EdgeCount, "the number of edges"), (TriangleCount, "the number of triangles")];

    private static readonly (string, string) IsClosed =
        (Closed, "every edge lies in two triangles, and the triangles around every corner form one ring");

    internal static CorpusExercise Edges()
    {
        const string Asked = "manifold_2_7_4_1";

        return new(
            "edges-of-a-surface",
            "Find the number of edges of the surface made of these triangles.",
            ShownOf(Asked),
            Counts,
            EdgeCount,
            [IsClosed],
            HowToWrite,
            Asked,
            [.. InvariantCatalog.Surfaces.Records.Select(SpecimenOf)],
            StatedLaw.Parse("2*e = 3*f"),
            text => Read(text, [Closed]));
    }

    internal static CorpusExercise FirstBettiNumber()
    {
        const string Asked = "manifold_2_12_3_3";

        return new(
            "first-betti-number",
            "Find the first Betti number of the orientable surface made of these triangles: how many loops it has that are independent and bound nothing.",
            ShownOf(Asked),
            [.. Counts, (FirstBetti, "the first Betti number, with rational coefficients")],
            FirstBetti,
            [IsClosed, (Connected, "one can walk from every corner to every other along edges"), (Orientable, "the triangles can be turned the same way round")],
            HowToWrite,
            Asked,
            [.. InvariantCatalog.Surfaces.Records.Where(surface => surface.IsOrientable).Select(SpecimenOf)],
            StatedLaw.Parse("b1 = 2 - v + e - f"),
            text => Read(text, [Closed, Connected, Orientable]));
    }

    private static string ShownOf(string label) => string.Join(
        ", ",
        InvariantCatalog.Surfaces.Records.Single(surface => surface.Label == label).Triangles.Select(triangle => string.Join(' ', triangle)));

    // The first Betti number is the recorded one, and the counts are made from the recorded triangles.
    private static Specimen SpecimenOf(TriangulatedSurface surface) => Of(
        surface.Label,
        new GluedTriangles([.. surface.Triangles.Select(triangle => (triangle[0], triangle[1], triangle[2]))]),
        surface.Homology[1].Rank);

    private static Specimen Read(string text, string[] hypotheses)
    {
        var triangles = text.Split(',').Select(TriangleOf).ToArray();

        try
        {
            var surface = new GluedTriangles([.. triangles.Select(triangle => (triangle[0], triangle[1], triangle[2]))]);

            // Modulo this prime the Betti numbers are the rational ones, unless the homology has a finite part
            // whose order it divides, which no space of a few triangles has.
            var numbers = SimplicialHomology.BettiNumbers<Large>(FiniteSimplicialComplex.FromMaximalFaces(triangles));
            var specimen = Of(text, surface, numbers[1]);

            return specimen with { Hypotheses = specimen.Hypotheses.Where(hypotheses.Contains).ToHashSet(StringComparer.Ordinal) };
        }
        catch (ArgumentException fault)
        {
            throw new FormatException($"'{text}' is no list of triangles: {fault.Message}", fault);
        }
    }

    private static int[] TriangleOf(string text)
    {
        var corners = text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(corner => int.TryParse(corner, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : -1)
            .ToArray();

        return corners.Length == 3 && corners.All(corner => corner >= 0)
            ? corners
            : throw new FormatException($"'{text.Trim()}' is no triangle written as 1 2 3.");
    }

    private static Specimen Of(string name, GluedTriangles surface, int firstBetti) => new(
        name,
        new Dictionary<string, long>(StringComparer.Ordinal)
        {
            [CornerCount] = surface.Corners,
            [EdgeCount] = surface.Edges,
            [TriangleCount] = surface.Triangles,
            [FirstBetti] = firstBetti,
        },
        new[] { (Closed, surface.IsClosed), (Connected, surface.IsConnected), (Orientable, surface.IsOrientable) }
            .Where(trait => trait.Item2)
            .Select(trait => trait.Item1)
            .ToHashSet(StringComparer.Ordinal));

    private readonly struct Large : IPrimeModulus
    {
        public static long Value => 1_000_003;
    }
}

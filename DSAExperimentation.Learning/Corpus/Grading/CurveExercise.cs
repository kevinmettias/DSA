using System.Globalization;

namespace DSAExperimentation.Learning.Corpus.Grading;

// The number of points of a curve over the field with q elements settles the number over the field with q^2.
internal static class CurveExercise
{
    private const string Smooth = "smooth";
    private const string FieldSize = "q";
    private const string Points = "n1";
    private const string PointsOverTheLarger = "n2";
    private const string Asked = "1.7.c";
    private const string Over = " over ";

    internal static CorpusExercise PointsOverTheLargerField()
    {
        var asked = InvariantCatalog.IsogenyClasses.Records.Single(record => record.Label == Asked);

        return new(
            "points-over-the-larger-field",
            "Find the number of points of this curve over the field with q^2 elements, the point at infinity included.",
            $"{asked.Curves[0]}{Over}{asked.FieldSize}",
            [
                (FieldSize, "the number of elements of the field"),
                (Points, "the number of points over that field, the point at infinity included"),
                (PointsOverTheLarger, "the number of points over the field with q^2 elements"),
            ],
            PointsOverTheLarger,
            [(Smooth, "the curve has a tangent in every point, so x^3 + a x + b has no double root")],
            "an equation over a prime field, 5 to 97: `y^2=x^3+2*x+1 over 7`",
            Asked,
            [.. InvariantCatalog.IsogenyClasses.Records.Select(record => Of(record.Label, record.FieldSize, record.PointCounts[0], record.PointCounts[1], isSmooth: true))],
            StatedLaw.Parse("n2 = n1*(2*q + 2 - n1)"),
            Read);
    }

    private static Specimen Read(string text)
    {
        var parts = text.Split(Over);

        if (parts.Length != 2 || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var prime))
        {
            throw new FormatException($"'{text}' is no curve written as y^2=x^3+2*x+1 over 7.");
        }

        var curve = CurveEquation.Parse(parts[0], prime);

        return Of(text, prime, curve.PointsOverTheField(), curve.PointsOverTheQuadraticExtension(), curve.IsSmooth);
    }

    private static Specimen Of(string name, long size, long points, long more, bool isSmooth) => new(
        name,
        new Dictionary<string, long>(StringComparer.Ordinal) { [FieldSize] = size, [Points] = points, [PointsOverTheLarger] = more },
        isSmooth ? new HashSet<string>(StringComparer.Ordinal) { Smooth } : new HashSet<string>(StringComparer.Ordinal));
}

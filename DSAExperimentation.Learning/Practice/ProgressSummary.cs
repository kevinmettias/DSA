using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Practice;

// The practice log summarized per concept and family (ARCHITECTURE 21.7, P1.6). A row's concept is the
// one its model names by simple type name, and the row counts under every family that concept
// declares; a model that names no concept is reported with its line number rather than grouped or
// dropped. Progress is never ranked by a count of problems solved: the measures are medians and
// shares, and the attempt count is stated only so a reader knows what a share is a share of.
internal sealed record ProgressSummary(
    IReadOnlyList<FamilyProgress> Families,
    IReadOnlyList<ConceptProgress> Concepts,
    IReadOnlyList<UnrecognizedModel> Unrecognized)
{
    private const int EvenDivisor = 2;

    private const double PairAverage = 2.0;

    internal static ProgressSummary Of(IReadOnlyList<ProgressAttempt> attempts, IReadOnlyList<Type> conceptTypes)
    {
        var conceptByName = conceptTypes.ToDictionary(type => type.Name, StringComparer.Ordinal);
        var concepts = conceptTypes.ToDictionary(type => type, _ => new List<ProgressAttempt>());
        var unrecognized = new List<UnrecognizedModel>();

        foreach (var attempt in attempts)
        {
            if (conceptByName.TryGetValue(attempt.Model, out var conceptType))
            {
                concepts[conceptType].Add(attempt);
            }
            else
            {
                unrecognized.Add(new UnrecognizedModel(attempt.LineNumber, attempt.Model));
            }
        }

        return new ProgressSummary(
            FamilyProgressOf(conceptTypes, concepts),
            ConceptProgressOf(conceptTypes, concepts),
            unrecognized);
    }

    private static IReadOnlyList<FamilyProgress> FamilyProgressOf(
        IReadOnlyList<Type> conceptTypes,
        IReadOnlyDictionary<Type, List<ProgressAttempt>> concepts) =>
        [.. Enum.GetValues<ConceptFamily>().Select(family => new FamilyProgress(
            family,
            MeasuresOf(
                [.. conceptTypes
                    .Where(type => ConceptSet.InstanceOf(type).Families.Contains(family))
                    .SelectMany(type => concepts[type])])))];

    private static IReadOnlyList<ConceptProgress> ConceptProgressOf(
        IReadOnlyList<Type> conceptTypes,
        IReadOnlyDictionary<Type, List<ProgressAttempt>> concepts) =>
        [.. conceptTypes
            .Select(type => new ConceptProgress(type, MeasuresOf(concepts[type])))
            .OrderBy(progress => ConceptSet.InstanceOf(progress.ConceptType).Title, StringComparer.Ordinal)];

    internal static ProgressMeasures MeasuresOf(IReadOnlyList<ProgressAttempt> attempts) =>
        new(
            attempts.Count,
            Median(attempts.Select(attempt => attempt.MinutesToName).OfType<int>()),
            Share(attempts.Count(attempt => attempt.ModelCorrect), attempts.Count),
            Share(attempts.Count(attempt => attempt.SolvedUnaided), attempts.Count),
            Median(attempts.Select(attempt => attempt.MinutesToSolve).OfType<int>()),
            Share(attempts.Count(attempt => attempt.StatedInvariant), attempts.Count),
            Share(attempts.Count(attempt => attempt.ExplainedGenerality), attempts.Count),
            Share(attempts.Count(attempt => attempt.PredictedComplexity), attempts.Count),
            Share(attempts.Count(attempt => attempt.Transfer), attempts.Count));

    private static double? Median(IEnumerable<int> values)
    {
        var sorted = values.OrderBy(value => value).ToList();

        if (sorted.Count == 0)
        {
            return null;
        }

        var middle = sorted.Count / EvenDivisor;

        if (sorted.Count % EvenDivisor == 1)
        {
            return sorted[middle];
        }

        return (sorted[middle - 1] + sorted[middle]) / PairAverage;
    }

    private static double? Share(int part, int whole)
    {
        if (whole == 0)
        {
            return null;
        }

        return part / (double)whole;
    }
}

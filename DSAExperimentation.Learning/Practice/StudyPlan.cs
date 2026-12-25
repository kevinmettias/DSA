using DSAExperimentation.Learning.Model;
using DSAExperimentation.Transitions.Scheduling;
using DSAExperimentation.Transitions.Scheduling.Deadlines;

namespace DSAExperimentation.Learning.Practice;

// What to study next, from what the practice log shows (ARCHITECTURE 21.7): a concept is ready once the
// concepts it needs are mastered, and one that was practised comes back when the review rule says so.
// A failed review takes mastery away again, and with it the concepts that waited for this one.
//
// A day counts once for a concept, with its weakest attempt, because reviews are days apart. A pass
// before the concept is due shows no longer memory than the last review did, so it moves no date; a
// failure counts whenever it happens. The plan holds dates and never asks for today's, so it is the
// same whenever it is worked out.
internal sealed class StudyPlan
{
    private readonly IReadOnlyDictionary<Type, ConceptStanding> _standings;

    private StudyPlan(
        IReadOnlyDictionary<Type, ConceptStanding> standings,
        IReadOnlyList<FamilyStep> families,
        ConceptStanding? start,
        IReadOnlyList<int> undatedLines)
    {
        _standings = standings;
        Families = families;
        Start = start;
        UndatedLines = undatedLines;
    }

    // One step per family, in the families' order.
    internal IReadOnlyList<FamilyStep> Families { get; }

    // The ready concept that the most others wait for, the earlier one in the families' order among
    // equals; null when everything is mastered.
    internal ConceptStanding? Start { get; }

    // The lines of the log that name a concept but no date. They cannot be placed, so the plan leaves
    // them out.
    internal IReadOnlyList<int> UndatedLines { get; }

    internal static StudyPlan Of(
        IReadOnlyList<ProgressAttempt> attempts,
        IReadOnlyList<FamilyDefinition> families,
        ConceptPrerequisites prerequisites)
    {
        var ordered = families.OrderBy(family => family.Family).ToList();
        var concepts = ordered.SelectMany(family => family.StudyOrder).Distinct().ToList();
        var known = concepts.Select(concept => concept.Name).ToHashSet(StringComparer.Ordinal);
        var named = attempts.Where(attempt => known.Contains(attempt.Model)).ToList();
        var practised = concepts.ToDictionary(
            concept => concept,
            concept => AfterPractice(concept, [.. named.Where(attempt => attempt.Model == concept.Name)]));
        var standings = practised.ToDictionary(
            entry => entry.Key,
            entry => entry.Value with
            {
                WaitsFor = [.. prerequisites.Of(entry.Key).Where(earlier => !practised[earlier].IsMastered)],
            });

        // The sort keeps equals in the families' order.
        var start = concepts
            .Select(concept => standings[concept])
            .Where(standing => standing.IsReady)
            .OrderByDescending(standing => prerequisites.NeededBy(standing.Concept).Count(later => !standings[later].IsMastered))
            .FirstOrDefault();

        return new(
            standings,
            [.. ordered.Select(family => StepOf(family, standings))],
            start,
            [.. named.Where(attempt => attempt.Date is null).Select(attempt => attempt.LineNumber)]);
    }

    internal ConceptStanding StandingOf(Type concept) => _standings[concept];

    // The practised concepts in the order they are due.
    internal IReadOnlyList<ConceptStanding> Reviews() => DueBy(DateOnly.MaxValue);

    // The concepts due on a day or before it, the longest overdue first.
    internal IReadOnlyList<ConceptStanding> DueBy(DateOnly day)
    {
        var waiting = new DeadlineQueue<ConceptStanding>();

        foreach (var standing in _standings.Values)
        {
            if (standing.Due is { } due)
            {
                waiting.Schedule(standing, due.DayNumber, now: 0);
            }
        }

        var taken = new List<ConceptStanding>();

        while (waiting.TryTake(day.DayNumber, out var next))
        {
            taken.Add(next);
        }

        return taken;
    }

    private static ConceptStanding AfterPractice(Type concept, IReadOnlyList<ProgressAttempt> attempts)
    {
        var rule = default(SuperMemoTwo);
        var standing = new ConceptStanding(
            concept, rule.Fresh, LastGrade: null, Due: null, LadderRung.FirstMissingFrom([]), WaitsFor: []);

        foreach (var day in attempts.Where(attempt => attempt.Date is not null).GroupBy(attempt => attempt.Date!.Value).OrderBy(day => day.Key))
        {
            var grade = day.Min(AttemptGrade.Of);
            standing = standing with { LastGrade = grade, NextRung = LadderRung.FirstMissingFrom([.. day]) };

            if (day.Key >= standing.Due || standing.Due is null || SuperMemoTwo.IsFailure(grade))
            {
                var memory = rule.After(standing.Memory, grade);
                standing = standing with { Memory = memory, Due = DaysLater(day.Key, rule.IntervalOf(memory)) };
            }
        }

        return standing;
    }

    // A wait that runs past the calendar's last day ends on it.
    private static DateOnly DaysLater(DateOnly day, int wait) =>
        DateOnly.FromDayNumber((int)Math.Min(DateOnly.MaxValue.DayNumber, (long)day.DayNumber + wait));

    // The first concept of the family that is ready, or else the first that is not mastered.
    private static FamilyStep StepOf(FamilyDefinition family, Dictionary<Type, ConceptStanding> standings)
    {
        var open = family.StudyOrder.Select(concept => standings[concept]).Where(standing => !standing.IsMastered).ToList();
        return new(family, open.Find(standing => standing.IsReady) ?? open.FirstOrDefault());
    }
}

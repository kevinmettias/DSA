namespace DSAExperimentation.Learning.Practice;

// The learning ladder's six rungs (ARCHITECTURE 21.7), each with the column of the practice log that
// shows it was climbed. The ladder page takes its titles from here, and the study plan its advice on
// what to work on within a concept.
internal sealed record LadderRung(int Number, string Title, Func<ProgressAttempt, bool> IsShownBy)
{
    internal static IReadOnlyList<LadderRung> All { get; } =
    [
        new(1, "Understand the general structure", attempt => attempt.StatedInvariant),
        new(2, "Derive the algorithm", attempt => attempt.PredictedComplexity),
        new(3, "Explore the variation space", attempt => attempt.ExplainedGenerality),
        new(4, "Compare problem reductions", attempt => attempt.ModelCorrect),
        new(5, "Implement without the library", attempt => attempt.SolvedUnaided),
        new(6, "Solve unseen, unclassified problems", attempt => attempt.Transfer),
    ];

    internal string Label => $"{Number:00} {Title}";

    // The lowest rung none of these attempts shows; null when they show all six.
    internal static LadderRung? FirstMissingFrom(IReadOnlyList<ProgressAttempt> attempts) =>
        All.FirstOrDefault(rung => !attempts.Any(rung.IsShownBy));
}

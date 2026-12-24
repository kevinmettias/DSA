namespace DSAExperimentation.Learning.Practice;

// An attempt as an answer on the review rule's scale of 0 to 5 (ARCHITECTURE 21.7). What is recalled is
// the concept, so naming the wrong model fails, however the problem ended. Naming the right one and
// solving the problem alone passes, and saying why it works is what makes the pass a good one.
internal static class AttemptGrade
{
    private const int NothingRight = 0;
    private const int SolvedAnotherWay = 1;
    private const int NamedButNotSolved = 2;
    private const int Solved = 3;

    internal static int Of(ProgressAttempt attempt) => attempt switch
    {
        { ModelCorrect: false } => attempt.SolvedUnaided ? SolvedAnotherWay : NothingRight,
        { SolvedUnaided: false } => NamedButNotSolved,
        _ => Solved
            + (attempt.StatedInvariant ? 1 : 0)
            + (attempt is { ExplainedGenerality: true, PredictedComplexity: true } ? 1 : 0),
    };
}

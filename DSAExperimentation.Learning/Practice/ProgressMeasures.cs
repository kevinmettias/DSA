namespace DSAExperimentation.Learning.Practice;

// The measures one concept or family's attempts support (ARCHITECTURE 21.7, P1.6). A median is taken
// over the non-empty values of its column, so a not-yet-named model or an unsolved problem does not
// count as zero minutes; a share is null when no attempt was drawn from, which is distinct from a
// share of zero. The log's generality, complexity and transfer columns each give their own share.
internal sealed record ProgressMeasures(
    int Attempts,
    double? MedianMinutesToName,
    double? ModelCorrectShare,
    double? SolvedUnaidedShare,
    double? MedianMinutesToSolve,
    double? StatedInvariantShare,
    double? ExplainedGeneralityShare,
    double? PredictedComplexityShare,
    double? TransferShare);

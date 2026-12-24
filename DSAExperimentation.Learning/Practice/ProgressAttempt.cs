namespace DSAExperimentation.Learning.Practice;

// One practice attempt read from the owner's log (ARCHITECTURE 21.7, P1.6). The columns answer the
// questions the study views ask, as far as one row can: how long the model took to name, whether the
// model was right, whether the problem was solved unaided, how long that took, whether the invariant
// was stated, whether generality and alternatives were explained, whether complexity and performance
// were predicted, and whether an unfamiliar application transferred a studied concept. LineNumber is
// the row's line in the log, so an unrecognized model is reported where the owner can find it. Date is
// the day of the attempt, null when the cell holds no date written as 2026-12-24.
internal sealed record ProgressAttempt(
    int LineNumber,
    DateOnly? Date,
    string Model,
    int? MinutesToName,
    bool ModelCorrect,
    bool SolvedUnaided,
    int? MinutesToSolve,
    bool StatedInvariant,
    bool ExplainedGenerality,
    bool PredictedComplexity,
    bool Transfer);

namespace DSAExperimentation.Learning.Practice;

// One practice attempt read from the owner's log (ARCHITECTURE 21.7, P1.6). The columns are the five
// questions the family's views support, as far as one row can answer them: how long the model took to
// name, whether the model was right, whether the problem was solved unaided, how long that took, and
// whether the invariant was stated. LineNumber is the row's line in the log, so an unrecognized model
// is reported where the owner can find it.
internal sealed record ProgressAttempt(
    int LineNumber,
    string Model,
    int? MinutesToName,
    bool ModelCorrect,
    bool SolvedUnaided,
    int? MinutesToSolve,
    bool StatedInvariant);

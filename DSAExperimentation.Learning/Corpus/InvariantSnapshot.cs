namespace DSAExperimentation.Learning.Corpus;

// One file of the math problem corpus: what one source said about a family of objects on one day, with
// the terms it said it under. CorpusSync writes it; nobody edits it by hand.
internal sealed record InvariantSnapshot<TRecord>(
    string Source,
    string License,
    IReadOnlyList<string> Requests,
    DateOnly Retrieved,
    IReadOnlyList<TRecord> Records);

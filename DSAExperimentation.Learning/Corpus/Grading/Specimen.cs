namespace DSAExperimentation.Learning.Corpus.Grading;

// One object as an exercise sees it: the quantities a law can speak of, and which of the exercise's
// hypotheses hold for it.
internal sealed record Specimen(
    string Name,
    IReadOnlyDictionary<string, long> Quantities,
    IReadOnlySet<string> Hypotheses);

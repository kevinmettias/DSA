namespace DSAExperimentation.Learning.Corpus.Grading;

// The three grades of an answer. Each is null when the part is right, and otherwise says what is wrong
// with it, without giving the answer away.
internal sealed record CorpusGrade(string Exercise, string? Value, string? Law, string? Reason)
{
    internal const int Parts = 3;

    internal int Right => new[] { Value, Law, Reason }.Count(fault => fault is null);
}

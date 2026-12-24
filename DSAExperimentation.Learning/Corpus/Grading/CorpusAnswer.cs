namespace DSAExperimentation.Learning.Corpus.Grading;

// What a learner wrote for one exercise. A part that is missing is empty. Hypothesis and Without are the
// two halves of the reason: which hypothesis the law needs, and an object that lacks only that one.
internal sealed record CorpusAnswer(string Exercise, string Value, string Law, string Hypothesis, string Without)
{
    private const string ExerciseKey = "exercise";
    private const string ValueKey = "value";
    private const string LawKey = "law";
    private const string HypothesisKey = "hypothesis";
    private const string WithoutKey = "without";
    private const char KeyEnd = ':';
    private const char Comment = '#';

    // Reads a file of lines "key: text". Each exercise line starts a new answer.
    internal static IReadOnlyList<CorpusAnswer> Parse(string text)
    {
        var answers = new List<CorpusAnswer>();

        foreach (var line in text.ReplaceLineEndings("\n").Split('\n').Select(line => line.Trim()))
        {
            if (line.Length == 0 || line[0] == Comment)
            {
                continue;
            }

            var end = line.IndexOf(KeyEnd, StringComparison.Ordinal);
            var (key, content) = end < 0 ? (line, string.Empty) : (line[..end].Trim(), line[(end + 1)..].Trim());

            if (key == ExerciseKey)
            {
                answers.Add(new CorpusAnswer(content, string.Empty, string.Empty, string.Empty, string.Empty));
                continue;
            }

            if (answers.Count == 0)
            {
                throw new FormatException($"'{line}' stands before the first line 'exercise: ...'.");
            }

            answers[^1] = key switch
            {
                ValueKey => answers[^1] with { Value = content },
                LawKey => answers[^1] with { Law = content },
                HypothesisKey => answers[^1] with { Hypothesis = content },
                WithoutKey => answers[^1] with { Without = content },
                _ => throw new FormatException($"'{line}' starts with none of exercise, value, law, hypothesis and without."),
            };
        }

        return answers;
    }
}

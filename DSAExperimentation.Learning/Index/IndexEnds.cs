namespace DSAExperimentation.Learning.Index;

// The two ends of one index row, by stable identity (ARCHITECTURE 21.4): a library type or Domain
// model's full name, a strategy's solution type and method, a question's solution type, or a
// benchmark arm's class and method. They travel together in every row, which keeps a row's
// constructor inside the four-parameter limit.
internal readonly record struct IndexEnds
{
    private const string EmptyEndMessage = "A relationship row names both of its ends.";

    public string From { get; }

    public string To { get; }

    public IndexEnds(string from, string to)
    {
        From = Require(from, nameof(from));
        To = Require(to, nameof(to));
    }

    private static string Require(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(EmptyEndMessage, parameterName);
        }

        return value;
    }
}

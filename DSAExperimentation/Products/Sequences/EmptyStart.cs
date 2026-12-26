namespace DSAExperimentation.Products.Sequences;

// A structure that keeps its state in a container the caller made can promise something about every entry only when it put
// each of them there itself, so the container has to be empty when it is handed over.
internal static class EmptyStart
{
    private const string NotEmptyMessage = "A container handed over to hold a structure's or a search's entries must start empty.";

    // Refuses a caller's container that already holds entries.
    public static void Require(int count, string parameterName)
    {
        if (count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, parameterName);
        }
    }
}

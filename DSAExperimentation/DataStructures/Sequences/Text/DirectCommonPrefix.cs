using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.DataStructures.Sequences.Text;

// The longest common prefix by comparison (program S, rung 7; the problem-minimal arm of ICommonPrefixQueries):
// the two suffixes read a character at a time until they differ or one ends. No preparation at all, O(n) a query -
// what an interview writes, and what wins when the queries are few and the shared prefixes short.
/// <summary>The longest common prefix of two suffixes, found by comparing their characters.</summary>
/// <param name="text">The text.</param>
public sealed class DirectCommonPrefix(string text) : ICommonPrefixQueries
{
    /// <inheritdoc/>
    public int Length => text.Length;

    /// <inheritdoc/>
    public int LongestCommonPrefix(int firstSuffix, int secondSuffix)
    {
        RangeBounds.ValidateIndex(firstSuffix, text.Length, CommonPrefixConstants.PositionMessage);
        RangeBounds.ValidateIndex(secondSuffix, text.Length, CommonPrefixConstants.PositionMessage);
        var shared = 0;

        while (IsSharedAt(firstSuffix, secondSuffix, shared))
        {
            shared++;
        }

        return shared;
    }

    // Whether both suffixes reach an offset and share the character there.
    private bool IsSharedAt(int firstSuffix, int secondSuffix, int offset)
    {
        var bothReach = Math.Max(firstSuffix, secondSuffix) + offset < text.Length;

        return bothReach && text[firstSuffix + offset] == text[secondSuffix + offset];
    }
}

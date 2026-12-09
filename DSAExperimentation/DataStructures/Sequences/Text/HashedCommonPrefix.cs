using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.DataStructures.Sequences.Text;

// The longest common prefix by hashing (program S; the probabilistic arm of ICommonPrefixQueries): two substrings
// of one length are equal when their rolling hashes are, so the longest common prefix is the longest length whose
// hashes agree, found by binary search - O(log n) a query after O(n) preparation, with no suffix array and no
// range minimum. Equal hashes of unequal substrings would make it answer long; the rolling hash's two independent
// lanes make that a probability the library accepts, not a law it proves.
/// <summary>The longest common prefix of two suffixes, found by binary search over rolling hashes.</summary>
public sealed class HashedCommonPrefix : ICommonPrefixQueries
{
    private readonly RollingHash _hash;

    /// <inheritdoc/>
    public int Length { get; }

    /// <summary>Hashes the text's prefixes.</summary>
    /// <param name="text">The text.</param>
    public HashedCommonPrefix(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        _hash = new RollingHash(text);
        Length = text.Length;
    }

    /// <inheritdoc/>
    public int LongestCommonPrefix(int firstSuffix, int secondSuffix)
    {
        RangeBounds.ValidateIndex(firstSuffix, Length, CommonPrefixConstants.PositionMessage);
        RangeBounds.ValidateIndex(secondSuffix, Length, CommonPrefixConstants.PositionMessage);
        var (shared, unshared) = (0, Length - Math.Max(firstSuffix, secondSuffix) + 1);

        while (unshared - shared > 1)
        {
            var middle = shared + ((unshared - shared) / AlgorithmConstants.HalvingFactor);

            if (_hash.Hash(firstSuffix, middle) == _hash.Hash(secondSuffix, middle))
            {
                shared = middle;
            }
            else
            {
                unshared = middle;
            }
        }

        return shared;
    }
}

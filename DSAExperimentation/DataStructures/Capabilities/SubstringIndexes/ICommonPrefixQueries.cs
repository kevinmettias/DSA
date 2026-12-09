namespace DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

// The longest-common-prefix question over one text (program S; the owner's direction that every structure have
// many implementations): how many characters the suffixes starting at two positions share. Substring equality
// follows from it - text[i..i+k) equals text[j..j+k) exactly when the two suffixes share k characters - and so
// does a text's period. Its implementations run from the suffix array with its range minimum injected, through a
// rolling hash searched by length, to a direct comparison.
//
// Laws: a suffix shares all of itself with itself; the answer is symmetric, never longer than the shorter suffix,
// and the characters it counts are equal while the next pair, if any, differs; a position outside the text is
// refused.
/// <summary>The longest common prefix of any two suffixes of one text.</summary>
public interface ICommonPrefixQueries
{
    /// <summary>The text's length.</summary>
    int Length { get; }

    /// <summary>How many leading characters the suffixes starting at two positions share.</summary>
    /// <param name="firstSuffix">Where the first suffix starts, 0 to Length - 1.</param>
    /// <param name="secondSuffix">Where the second suffix starts, 0 to Length - 1.</param>
    /// <returns>The length of their longest common prefix.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A position is outside the text.</exception>
    int LongestCommonPrefix(int firstSuffix, int secondSuffix);
}

namespace DSAExperimentation.DataStructures.Capabilities.PatternSets;

// The multi-pattern question (program S): a fixed set of patterns, prepared once, asked for every occurrence of
// every pattern in a text - a dictionary's words in a sentence (LC 1065), banned phrases in a stream, motifs in a
// sequence. Its implementations run from the Aho-Corasick automaton, which reads the text once for all the
// patterns, through one single-pattern search per pattern, its search injected, and the patterns bucketed by length
// under a rolling hash, to every pattern compared at every position.
//
// Laws: FindAll reports each (start, pattern index) at which a pattern occurs exactly once, ordered by start and
// then by pattern index; a pattern given twice is two patterns, each reported. Patterns are nonempty; what an empty
// pattern reports is not part of the contract.
/// <summary>A fixed set of patterns, asked for every occurrence of each in a text.</summary>
public interface IMultiPatternMatcher
{
    /// <summary>The number of patterns, each numbered by its place in the order given.</summary>
    int PatternCount { get; }

    /// <summary>A pattern's length.</summary>
    /// <param name="patternIndex">The pattern's place in the order given.</param>
    /// <returns>Its length.</returns>
    int PatternLength(int patternIndex);

    /// <summary>Every occurrence of every pattern in a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>Each occurrence's start and pattern index, by start and then by pattern index.</returns>
    List<PatternMatch> FindAll(ReadOnlySpan<char> text);
}

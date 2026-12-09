using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.Algorithms.Prefixes;

// The consumer the prefix-set contract is written for (program S): a reading that uses what IPrefixSet promises
// and nothing more, written once and run unchanged over every implementation - the trie under any child store,
// the edge-map trie, the sorted array and the prefix closure. The shortest root of a word (LC 648's replacement)
// grows the word's prefixes a letter at a time: the first that is a key is the root, and the first that begins no
// key ends the search - the prefix query is what lets it stop early.
/// <summary>Readings of a prefix set that rely on its contract alone.</summary>
public static class PrefixReadings
{
    /// <summary>The shortest key of at least one letter that begins a word, or the word itself when none does.</summary>
    /// <typeparam name="TSet">The prefix set.</typeparam>
    /// <param name="roots">The keys that may begin the word.</param>
    /// <param name="word">The word.</param>
    /// <returns>The shortest root, or the word.</returns>
    public static string ShortestRootOf<TSet>(TSet roots, string word)
        where TSet : IPrefixSet
    {
        ArgumentNullException.ThrowIfNull(word);

        for (var length = 1; length <= word.Length; length++)
        {
            var prefix = word[..length];

            if (!roots.HasPrefix(prefix))
            {
                return word;
            }

            if (roots.HasKey(prefix))
            {
                return prefix;
            }
        }

        return word;
    }
}

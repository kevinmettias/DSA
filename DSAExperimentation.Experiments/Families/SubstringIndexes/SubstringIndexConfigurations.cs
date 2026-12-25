using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Experiments.Families.SubstringIndexes;

// The substring indexes (program S; phase 5): the sorted suffix array, the compressed suffix tree, the suffix
// automaton and the hashed text, each running SubstringIndexContractTests. The substring-index benchmark measures
// four query modes over concrete types, not one arm per configuration, so this family declares its law configurations
// only.
/// <summary>The substring index family's configurations.</summary>
[Family(typeof(ICountingSubstringIndex), LawSuite = "SubstringIndexContractTests")]
public static class SubstringIndexConfigurations
{
    /// <summary>The sorted suffix array.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The index.</returns>
    [Configuration("SortedSuffixArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static SuffixArrayIndex SortedSuffixArray(string text) => new(text);

    /// <summary>The compressed suffix tree.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The index.</returns>
    [Configuration("CompressedSuffixTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static SuffixTree CompressedSuffixTree(string text) => new(text);

    /// <summary>The suffix automaton.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The index.</returns>
    [Configuration("MinimalSuffixAutomaton", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static SuffixAutomaton MinimalSuffixAutomaton(string text) => new(text);

    /// <summary>The hashed text index.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The index.</returns>
    [Configuration("HashedText", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static HashedTextIndex HashedText(string text) => new(text);
}

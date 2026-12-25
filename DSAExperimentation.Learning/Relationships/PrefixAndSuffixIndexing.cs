using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The prefix-and-suffix-indexing family's curation (ARCHITECTURE 21.4): the one refinement in it,
// the suffix index refining the general trie once the keys are fixed to one text's suffixes. The
// source is the structure that states the fixed keys.
internal static class PrefixAndSuffixIndexingRelationships
{
    private const string SuffixTreeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Tries/SuffixTree.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(SuffixTextIndex), typeof(PrefixKeyIndex), SuffixTreeSource),
    ];
}

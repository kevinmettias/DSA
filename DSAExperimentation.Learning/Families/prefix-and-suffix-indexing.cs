using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The prefix-and-suffix-indexing family's definition (ARCHITECTURE 21.7): its prose is beside this
// record, and its study order runs from the trie of keys to the suffix index of one text.
internal sealed record PrefixAndSuffixIndexingFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.PrefixAndSuffixIndexing;

    public override string Title => "Prefix and suffix indexing";

    public override IReadOnlyList<Type> StudyOrder => [typeof(PrefixKeyIndex), typeof(SuffixTextIndex)];
}

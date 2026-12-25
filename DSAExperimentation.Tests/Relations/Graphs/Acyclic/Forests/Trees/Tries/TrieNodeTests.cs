using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A node's own state: whether a key ends on it. Its children are its store's, tested in AlphabetSlotsTests.
public sealed partial class TrieNodeTests
{
    [Fact]
    public void HasValue_NewNode_IsFalse() =>
        Assert.False(new TrieNode<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>, int>().HasValue);
}

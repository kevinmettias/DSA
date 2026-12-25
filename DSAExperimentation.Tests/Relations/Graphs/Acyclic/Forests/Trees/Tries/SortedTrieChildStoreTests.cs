using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The review's third trie capability: sorted enumeration. A slot or digit store can name the letter
// each rank is stored under, which is what a traversal promising alphabetic order needs and what a
// hashed store cannot answer.
public sealed partial class SortedTrieChildStoreTests
{
    [Fact]
    public void AlphabetSlots_NamesLettersInAlphabetOrder()
    {
        var node = new TrieNode<AlphabetSlots<EnglishLetters, DenseTrieLayout, int>, int>();
        node.Children.GetOrAddChildFor('c');
        node.Children.GetOrAddChildFor('a');

        Assert.Equal(['a', 'c'], LettersOf(node));
        Assert.Throws<ArgumentOutOfRangeException>(() => node.Children.LetterOfRank(2));
    }

    [Fact]
    public void AlphabetSlotsUnderPackedLayout_NamesTheSameLetters()
    {
        var node = new TrieNode<AlphabetSlots<EnglishLetters, PackedTrieLayout, int>, int>();
        node.Children.GetOrAddChildFor('z');
        node.Children.GetOrAddChildFor('b');
        node.Children.GetOrAddChildFor('m');

        Assert.Equal(['b', 'm', 'z'], LettersOf(node));
    }

    [Fact]
    public void BinarySlots_NamesDigitsZeroBeforeOne()
    {
        var node = new BitTrieNode();
        node.Children.GetOrAddChildFor(1);
        node.Children.GetOrAddChildFor(0);

        Assert.Equal(2, node.Children.Count);
        Assert.Equal(0, node.Children.LetterOfRank(0));
        Assert.Equal(1, node.Children.LetterOfRank(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => node.Children.LetterOfRank(2));
    }

    [Fact]
    public void BinarySlots_OnlyTheOneChild_NamesDigitOneAtRankZero()
    {
        var node = new BitTrieNode();
        node.Children.GetOrAddChildFor(1);

        Assert.Equal(1, node.Children.LetterOfRank(0));
    }

    private static char[] LettersOf<TLayout>(TrieNode<AlphabetSlots<EnglishLetters, TLayout, int>, int> node)
        where TLayout : struct, ITrieLayout
    {
        var letters = new char[node.Children.Count];

        for (var rank = 0; rank < letters.Length; rank++)
        {
            letters[rank] = node.Children.LetterOfRank(rank);
        }

        return letters;
    }
}

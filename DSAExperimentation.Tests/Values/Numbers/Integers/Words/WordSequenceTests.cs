using DSAExperimentation.Values.Numbers.Integers.Words;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.Words;

// The two places an integer can keep its words, held to the one contract.
public sealed partial class WordSequenceTests
{
    [Fact]
    public void Of_InAnArray_KeepsAnyNumberOfWords() => AssertKeeps<ArrayWords>(0, 1, 4, 5, 1_000);

    [Fact]
    public void Of_InFourWords_KeepsUpToFourAndRefusesMore()
    {
        AssertKeeps<FourWords>(0, 1, 2, 3, 4);
        Assert.Throws<OverflowException>(() => FourWords.Of([1, 2, 3, 4, 5]));
    }

    private static void AssertKeeps<TWords>(params int[] lengths)
        where TWords : struct, IWordSequence<TWords>
    {
        Assert.Equal(0, default(TWords).Length);

        foreach (var length in lengths)
        {
            uint[] words = [.. Enumerable.Range(1, length).Select(word => (uint)word)];
            var kept = TWords.Of(words);
            var read = Enumerable.Range(0, kept.Length).Select(kept.Get).ToArray();
            words.AsSpan().Clear();

            Assert.Equal(length, kept.Length);
            Assert.Equal(Enumerable.Range(1, length).Select(word => (uint)word), read);
            Assert.All(Enumerable.Range(0, length), index => Assert.Equal((uint)index + 1, kept.Get(index)));
        }
    }
}

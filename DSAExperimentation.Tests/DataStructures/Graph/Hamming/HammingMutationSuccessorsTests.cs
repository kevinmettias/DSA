using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Hamming;
using DSAExperimentation.DataStructures.Set;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Domain.Science.Dna;

namespace DSAExperimentation.Tests.DataStructures.Graph.Hamming;

// The generated-mutation relation: a value's successors are exactly the one-character mutations the
// allowed set holds, over the alphabet the witness is configured with, and never the value itself.
public sealed partial class HammingMutationSuccessorsTests
{
    [Fact]
    public void Successors_AreTheAllowedOneCharacterMutations()
    {
        var successors = new HammingMutationSuccessors<EnglishLowercase>(new Set<string>(["ab", "ac", "zz"]));

        Assert.Equal(["ab", "ac"], ValuesOf(successors.Successors("aa")));
    }

    [Fact]
    public void Successors_RespectsTheAlphabetItIsGiven()
    {
        // 'Z' is no mutation of "A" over the four DNA bases, whatever the allowed set holds.
        var successors = new HammingMutationSuccessors<DnaBases>(new Set<string>(["C", "Z"]));

        Assert.Equal(["C"], ValuesOf(successors.Successors("A")));
    }

    [Fact]
    public void Successors_NoAllowedMutation_IsEmpty()
        => Assert.Equal(0, new HammingMutationSuccessors<EnglishLowercase>(new Set<string>(["zz"])).Successors("aa").Count);

    private static string[] ValuesOf(ListChildren<string> children) =>
        Enumerable.Range(0, children.Count).Select(children.Get).ToArray();
}

using DSAExperimentation.Domain.Science.Biochemistry;
using DSAExperimentation.Domain.Science.Biology;

namespace DSAExperimentation.Tests.Domain.Science.Biochemistry;

// The names against the genetic code, which is written apart from them: the sixty-one codons that stand
// for an amino acid name exactly these twenty.
public sealed partial class AminoAcidsTests
{
    [Fact]
    public void All_TheGeneticCodesLetters_AreTheTwenty()
    {
        var codons = from first in "UCAG"
                     from second in "UCAG"
                     from third in "UCAG"
                     select $"{first}{second}{third}";
        var coded = codons.Select(MolecularBiology.Translate).Where(peptide => peptide.Length == 1).ToList();

        Assert.Equal(61, coded.Count);
        Assert.Equal(coded.Select(peptide => peptide[0]).Distinct().Order(), AminoAcids.All.Select(acid => acid.Letter));
        Assert.Equal(20, AminoAcids.Size);
    }

    [Fact]
    public void All_TheThreeNames_AreEachUnique()
    {
        Assert.Equal(20, AminoAcids.All.Select(acid => acid.Name).Distinct().Count());
        Assert.Equal(20, AminoAcids.All.Select(acid => acid.Abbreviation).Distinct().Count());
        Assert.All(AminoAcids.All, acid => Assert.Equal(3, acid.Abbreviation.Length));
    }

    [Theory]
    [InlineData("Trp", 'W', "tryptophan")]
    [InlineData("lys", 'K', "lysine")]
    [InlineData("ASN", 'N', "asparagine")]
    [InlineData("Glu", 'E', "glutamic acid")]
    public void TryFind_AThreeLetterCode_IsItsAminoAcid(string abbreviation, char letter, string name)
    {
        Assert.True(AminoAcids.TryFind(abbreviation, out var acid));
        Assert.Equal((letter, name), (acid.Letter, acid.Name));
        Assert.Equal(acid, AminoAcids.All[AminoAcids.IndexOf(letter)]);
    }

    [Fact]
    public void TryIndexOf_ALetterOfNone_IsFalse()
    {
        Assert.Equal("BJOUXZ", string.Concat(Enumerable.Range('A', 26).Select(code => (char)code).Where(letter => !AminoAcids.TryIndexOf(letter, out _))));
        Assert.False(AminoAcids.TryFind("Xaa", out _));
        Assert.Equal('Y', AminoAcids.LetterAt(19));
    }
}

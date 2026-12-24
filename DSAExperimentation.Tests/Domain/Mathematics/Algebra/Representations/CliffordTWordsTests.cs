using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class CliffordTWordsTests
{
    private const double SameTurn = 1e-9;

    // The list has the size that Matsumoto and Amano's theorem gives, no turn twice, and leaves out none: one more gate at the end of
    // a word with fewer gates T leads to a turn of the list.
    [Fact]
    public void NormalForms_ListEveryTurnOnce()
    {
        const int Most = 3;
        Assert.Equal([24, 96, 240, 528], Enumerable.Range(0, Most + 1).Select(most => CliffordTWords.NormalForms(most).Count));

        var forms = CliffordTWords.NormalForms(Most);
        var fewer = CliffordTWords.NormalForms(Most - 1);

        Assert.All(forms, form => Assert.Single(forms, other => (other.Turn.Inverse * form.Turn).Angle < SameTurn));
        Assert.All(fewer.SelectMany(form => "HSTst".Select(gate => CliffordTWords.Apply(form.Word + gate))), turn =>
            Assert.Contains(forms, form => (form.Turn.Inverse * turn).Angle < SameTurn));
    }

    [Fact]
    public void NormalForms_GiveTheTurnOfTheWordWithFewGatesT() => Assert.All(CliffordTWords.NormalForms(5), form =>
    {
        Assert.Equal(0, (CliffordTWords.Apply(form.Word).Inverse * form.Turn).Angle, 1e-14);
        Assert.InRange(form.Word.Count(gate => gate == 'T'), 0, 5);
    });

    [Fact]
    public void Apply_AWordAndItsInverse_ChangesNothing()
    {
        Assert.Equal("tHSsHT", CliffordTWords.Invert("tHSsHT"));
        Assert.Equal("stH", CliffordTWords.Invert("HTS"));
        Assert.Equal(0, CliffordTWords.Apply("HTSHTTHSTH" + CliffordTWords.Invert("HTSHTTHSTH")).Angle, 1e-14);
        Assert.Equal(0, CliffordTWords.Apply("TTTTTTTT").Angle, 1e-14);
        Assert.Throws<ArgumentException>(() => CliffordTWords.Apply("X"));
    }
}

using DSAExperimentation.Domain.Science.Chemistry;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

// Periodic-table identity facts, nested formula notation and equation balancing.
public sealed class ChemistryTests
{
    [Fact]
    public void Elements_HaveAll118Identities()
    {
        Assert.Equal(118, ChemicalElements.All.Count);
        Assert.Equal("Carbon", ChemicalElements.BySymbol("C")?.Name);
        Assert.Equal(26, ChemicalElements.ByAtomicNumber(26)?.AtomicNumber);
        Assert.Equal("Gold", ChemicalElements.ByName("GOLD")?.Name);
        Assert.Null(ChemicalElements.BySymbol("Xx"));
    }

    [Fact]
    public void ChemicalFormula_ParsesNestingAndBalancesEquations()
    {
        var water = ChemicalFormula.Parse("H2O");
        Assert.Equal(2, water["H"]);
        Assert.Equal(1, water["O"]);

        var hydroxide = ChemicalFormula.Parse("Ca(OH)2");
        Assert.Equal(1, hydroxide["Ca"]);
        Assert.Equal(2, hydroxide["O"]);
        Assert.Equal(2, hydroxide["H"]);

        var glucose = ChemicalFormula.Parse("C6H12O6");
        Assert.Equal(6, glucose["C"]);
        Assert.Equal(12, glucose["H"]);
        Assert.Equal(6, glucose["O"]);

        Assert.True(ChemicalFormula.IsBalanced("2H2 + O2 = 2H2O"));
        Assert.False(ChemicalFormula.IsBalanced("H2 + O2 = H2O"));
        Assert.Throws<FormatException>(() => ChemicalFormula.Parse("Xx2O"));
    }
}

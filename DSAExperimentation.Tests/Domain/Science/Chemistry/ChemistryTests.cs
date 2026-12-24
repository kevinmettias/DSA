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
        Assert.Equal(26, ChemicalElements.ByAtomicNumber(new AtomicNumber(26)).AtomicNumber.Value);
        Assert.Equal("Gold", ChemicalElements.ByName("GOLD")?.Name);
        Assert.Null(ChemicalElements.BySymbol("Xx"));
    }

    [Fact]
    public void AtomicNumber_EnforcesItsRangeAtConstruction()
    {
        Assert.Equal(1, new AtomicNumber(AtomicNumber.Min).Value);
        Assert.Equal(118, new AtomicNumber(AtomicNumber.Max).Value);
        Assert.Equal(new AtomicNumber(1), default);
        Assert.Equal("H", ChemicalElements.ByAtomicNumber(default).Symbol);
        Assert.Throws<ArgumentOutOfRangeException>(() => new AtomicNumber(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AtomicNumber(119));

        Assert.True(AtomicNumber.TryFrom(26, out var iron) && iron.Value == 26);
        Assert.False(AtomicNumber.TryFrom(0, out _));
        Assert.False(AtomicNumber.TryFrom(119, out _));
    }

    [Fact]
    public void Elements_ArePinnedByTheirIdentityLaw()
    {
        // The atomic number is the identity key and the array index is the position: they must agree,
        // so a hand-typed entry that drifts (a wrong symbol or name with the right number) cannot ship.
        var all = ChemicalElements.All;

        for (var index = 0; index < all.Count; index++)
        {
            Assert.Equal(index + 1, all[index].AtomicNumber.Value);
        }

        Assert.Equal(118, all.Select(element => element.Symbol).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(118, all.Select(element => element.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());

        foreach (var element in all)
        {
            Assert.Same(element, ChemicalElements.BySymbol(element.Symbol));
            Assert.Same(element, ChemicalElements.ByAtomicNumber(element.AtomicNumber));
            Assert.Same(element, ChemicalElements.ByName(element.Name));
        }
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

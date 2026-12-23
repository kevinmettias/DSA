using DSAExperimentation.Domain.Science.Chemistry;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

// Nuclide identity, decay facts and the derived-index projections over one store.
public sealed class IsotopesTests
{
    [Fact]
    public void Isotopes_ArePinnedByTheirIdentityLaw()
    {
        // (Element, MassNumber) is the identity; notation is derived, never stored; stability is a
        // closed discriminator. A hand-typed entry that drifts cannot ship.
        var all = Isotopes.All;
        Assert.Equal(16, all.Count);

        Assert.Equal(16, all.Select(isotope => (isotope.Element, isotope.MassNumber)).Distinct().Count());

        foreach (var isotope in all)
        {
            var element = ChemicalElements.ByAtomicNumber(isotope.Element);
            Assert.Equal($"{element.Symbol}-{isotope.MassNumber.Value}", isotope.Notation);

            if (isotope.Stability == Stability.Stable)
            {
                Assert.Null(isotope.DecayMode);
                Assert.Null(isotope.HalfLife);
            }
            else
            {
                Assert.NotNull(isotope.DecayMode);
                Assert.NotNull(isotope.HalfLife);
                Assert.True(isotope.HalfLife.Value.TotalSeconds > 0);
            }
        }
    }

    [Fact]
    public void ByElement_ReturnsOnlyThatElement()
    {
        var carbon = new AtomicNumber(6);
        var isotopes = Isotopes.ByElement(carbon);

        Assert.Equal(3, isotopes.Count);
        Assert.All(isotopes, isotope => Assert.Equal(carbon, isotope.Element));
        Assert.Empty(Isotopes.ByElement(new AtomicNumber(2))); // helium: in the elements, not the subset
    }

    [Fact]
    public void DerivedIndices_AreProjectionsOverTheOneStore()
    {
        Assert.Equal(10, Isotopes.Radioactive().Count);
        Assert.All(Isotopes.Radioactive(), isotope => Assert.Equal(Stability.Radioactive, isotope.Stability));

        var billionYears = HalfLife.FromYears(1_000_000_000);
        var longLived = Isotopes.ByHalfLifeAtLeast(billionYears);
        Assert.All(longLived, isotope =>
            Assert.True(isotope.HalfLife!.Value.CompareTo(billionYears) >= 0));
        Assert.Contains(longLived, isotope => isotope.Notation == "U-238");
        Assert.DoesNotContain(longLived, isotope => isotope.Notation == "C-14");
    }

    [Fact]
    public void ByElementAndMass_IsPartial()
    {
        var c14 = Isotopes.ByElementAndMass(new AtomicNumber(6), new MassNumber(14));
        Assert.NotNull(c14);
        Assert.Equal("C-14", c14!.Notation);
        Assert.Equal(Stability.Radioactive, c14.Stability);

        // C-15 is not in the curated subset: a valid range value but a miss in the membership set.
        Assert.Null(Isotopes.ByElementAndMass(new AtomicNumber(6), new MassNumber(15)));
    }

    [Fact]
    public void ByNotation_ResolvesAndMisses()
    {
        Assert.Equal("C-14", Isotopes.ByNotation("C-14")?.Notation);
        Assert.Equal(6, Isotopes.ByNotation("C-14")?.Element.Value);
        Assert.Null(Isotopes.ByNotation("Xx-1"));
    }

    [Fact]
    public void MassNumberAndHalfLife_EnforceTheirFacts()
    {
        Assert.Equal(14, new MassNumber(14).Value);
        Assert.Throws<ArgumentOutOfRangeException>(() => new MassNumber(0));

        Assert.True(HalfLife.FromYears(1).TotalSeconds > HalfLife.FromDays(1).TotalSeconds);
        Assert.Throws<ArgumentOutOfRangeException>(() => HalfLife.FromYears(-1));
    }
}

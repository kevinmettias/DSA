using DSAExperimentation.Domain.Science.Chemistry;
using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Values.Quantities;
using static DSAExperimentation.Domain.Science.Quantities.Units;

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
                Assert.True(isotope.HalfLife.Value.Duration > 0.0 * Second);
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

        var billionYears = new HalfLife(1e9 * JulianYear);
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

        Assert.True(new HalfLife(JulianYear).CompareTo(new HalfLife(Day)) > 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => new HalfLife(-1.0 * JulianYear));
    }

    // A mass number no one has set is the smallest one. A half-life no one has set is none, and is not taken for a short one.
    [Fact]
    public void DefaultValues_AreAMassNumberAndNoHalfLife()
    {
        Assert.Equal(1, default(MassNumber).Value);
        Assert.Equal(new MassNumber(1), default);
        Assert.Equal("H-1", Isotopes.ByElementAndMass(default, default)?.Notation);

        Assert.Throws<InvalidOperationException>(() => default(HalfLife).Duration);
        Assert.Throws<InvalidOperationException>(() => default(HalfLife).DecayRate);
        Assert.Throws<InvalidOperationException>(() => new HalfLife(Day).CompareTo(default));
        Assert.Throws<InvalidOperationException>(() => Isotopes.ByHalfLifeAtLeast(default));
        Assert.NotEqual(new HalfLife(Day), default);
    }

    [Fact]
    public void DecayRate_OfCarbon14_LeavesHalfAfterItsHalfLifeAndAQuarterAfterTwo()
    {
        var halfLife = Isotopes.ByNotation("C-14")!.HalfLife!.Value;

        Assert.Equal(0.5, ExponentialDecay.Remaining(halfLife.DecayRate, halfLife.Duration), 12);
        Assert.Equal(0.25, ExponentialDecay.Remaining(halfLife.DecayRate, 11_460.0 * JulianYear), 12);
    }
}

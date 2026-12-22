using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

// The Fermat inverse modulo 10^9 + 7, and modulo 7, where every inverse can be checked by hand. The
// extended Euclidean inverse agrees with Fermat's modulo 10^9 + 7, inverts every residue coprime to 12
// (1, 5, 7 and 11, each its own inverse), refuses a residue sharing a factor with the modulus, and
// modulo 1 is 0.
public sealed partial class ModularInverseTests
{
    private const long Prime = BillionSeven.Value;

    public static TheoryData<long> ValuesToInvert => new() { 2, 3, 12_345, 999_999_999, Prime + 5 };

    public static TheoryData<long, long> ResiduesModSevenToInverses => new() { { 1, 1 }, { 2, 4 }, { 3, 5 }, { 6, 6 } };

    [Theory]
    [MemberData(nameof(ValuesToInvert))]
    public void ByFermat_MultipliedByItsInput_IsOne(long value)
        => Assert.Equal(1, value % Prime * ModularInverse.ByFermat<BillionSeven>(value) % Prime);

    [Theory]
    [MemberData(nameof(ResiduesModSevenToInverses))]
    public void ByFermat_ModuloSeven_IsTheResidueThatMultipliesToOne(long residue, long inverse)
        => Assert.Equal(inverse, ModularInverse.ByFermat<Seven>(residue));

    // 20 / 4 == 5, computed as 20 * inverse(4) modulo the prime.
    [Fact]
    public void ByFermat_DividesExactlyWhereOrdinaryDivisionWould()
        => Assert.Equal(5, 20 * ModularInverse.ByFermat<BillionSeven>(4) % Prime);

    [Theory]
    [MemberData(nameof(ValuesToInvert))]
    public void ByExtendedEuclid_ModuloAPrime_IsTheFermatInverse(long value)
        => Assert.Equal(ModularInverse.ByFermat<BillionSeven>(value), ModularInverse.ByExtendedEuclid(value, Prime));

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(11)]
    public void ByExtendedEuclid_ModuloTwelve_InvertsEveryCoprimeResidue(long residue)
        => Assert.Equal(residue, ModularInverse.ByExtendedEuclid(residue, 12));

    [Fact]
    public void ByExtendedEuclid_AResidueSharingAFactor_Throws()
        => Assert.Throws<ArgumentException>(() => ModularInverse.ByExtendedEuclid(4, 6));

    [Fact]
    public void ByExtendedEuclid_ModuloOne_IsZero()
        => Assert.Equal(0, ModularInverse.ByExtendedEuclid(5, 1));

    private readonly struct BillionSeven : IPrimeModulus
    {
        public const long Value = 1_000_000_007;

        static long IModulus.Value => Value;
    }

    private readonly struct Seven : IPrimeModulus
    {
        public static long Value => 7;
    }
}

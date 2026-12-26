using DSAExperimentation.Operations.Modules.Algebras;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Modules.Representations;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Operations.Semirings.Rings;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Transformations.Permutations;

namespace DSAExperimentation.Tests.Operations.Modules.Free;

public sealed class GroupAlgebraTests
{
    private static readonly Permutation[] Permutations =
    [
        Permutation.Identity(3),
        Permutation.FromCycles(3, [0, 1]),
        Permutation.FromCycles(3, [1, 2]),
        Permutation.FromCycles(3, [0, 2]),
        Permutation.FromCycles(3, [0, 1, 2]),
        Permutation.FromCycles(3, [0, 2, 1]),
    ];

    [Fact]
    public void OverAnyGroup_IsAHopfAlgebra()
    {
        AssertHopfAlgebra<Permutation, long, SymmetricGroup<Three>, PrimeField<ModulusSeven>>(Permutations, [1, 6, 3]);
        AssertHopfAlgebra<int, int, BitwiseXor<int>, CheckedInteger<int>>([0, 1], [1, -1, 2]);
        AssertHopfAlgebra<int, int, Addition<int>, CheckedInteger<int>>([0, 1, -2, 5], [1, -3]);
    }

    // The coproduct keeps products, where pairs are multiplied component by component. DirectProduct is that group.
    [Fact]
    public void Coproduct_KeepsProducts()
    {
        var (left, right) = (Integers((1, 2), (-3, 0)), Integers((2, -1), (5, 3), (1, 0)));

        Assert.Equal(
            GroupAlgebra<int, int, Addition<int>, CheckedInteger<int>>.Coproduct(
                GroupAlgebra<int, int, Addition<int>, CheckedInteger<int>>.Multiply(left, right)),
            GroupAlgebra<(int First, int Second), int, DirectProduct<int, int, Addition<int>, Addition<int>>, CheckedInteger<int>>.Multiply(
                GroupAlgebra<int, int, Addition<int>, CheckedInteger<int>>.Coproduct(left),
                GroupAlgebra<int, int, Addition<int>, CheckedInteger<int>>.Coproduct(right)));
    }

    [Fact]
    public void Antipode_OverWholeNumbers_NegatesTheExponents() =>
        Assert.Equal(
            Integers((-5, 1), (2, -3)),
            GroupAlgebra<int, int, Addition<int>, CheckedInteger<int>>.Antipode(Integers((2, 3), (-5, -1))));

    // Over a field whose characteristic does not divide the order of the group, the algebra is a product of matrix rings, one
    // for each irreducible character χ and of the size χ(1). The element (χ(1)/|G|)·Σ χ(g⁻¹)g is 1 in the ring that belongs to
    // χ and 0 in the others, so these elements add up to 1, have the product 0, and each generates χ(1)² dimensions.
    [Fact]
    public void OverPermutationsOfThree_IsAProductOfMatrixRingsOfTheSizesOneOneTwo()
    {
        int[][] shapes = [[3], [2, 1], [1, 1, 1]];
        var units = shapes.Select(shape => Permuting(Permutations.Select(permutation => (
            PrimeField<ModulusSeven>.Multiply(
                PrimeField<ModulusSeven>.MultiplicativeInverse(6),
                SymmetricGroupCharacters.Value(shape, [1, 1, 1]) * SymmetricGroupCharacters.Value(shape, CycleType(permutation))),
            permutation)))).ToArray();

        Assert.Equal(Permuting([(1, Permutations[0])]), units.Aggregate(Algebra.Combine));

        foreach (var (first, second) in units.SelectMany(_ => units, (first, second) => (first, second)))
        {
            Assert.Equal(first.Equals(second) ? first : Algebra.Identity, Algebra.Multiply(first, second));
        }

        Assert.Equal([1, 4, 1], units.Select(unit => FieldElimination<long, PrimeField<ModulusSeven>>.Rank(
        [
            .. Permutations.Select(own => Algebra.Multiply(unit, Permuting([(1, own)])))
                .Select(product => Permutations.Select(basis => product.Terms.GetValueOrDefault(basis)).ToArray()),
        ])));
    }

    private static void AssertHopfAlgebra<Basis, Element, TGroup, TRing>(Basis[] group, Element[] coefficients)
        where Basis : notnull
        where Element : notnull
        where TGroup : struct, IGroup<Basis>
        where TRing : struct, ICommutativeRing<Element>
    {
        var random = new Random(2);
        FormalSum<Basis, Element>[] sample =
        [
            GroupAlgebra<Basis, Element, TGroup, TRing>.Identity,
            GroupAlgebra<Basis, Element, TGroup, TRing>.One,
            .. Enumerable.Range(0, 5).Select(_ => FreeModule<Basis, Element, TRing>.Sum(
                Enumerable.Range(0, 3).Select(_ => (coefficients[random.Next(coefficients.Length)], group[random.Next(group.Length)])))),
        ];

        RingLaws.Hold<FormalSum<Basis, Element>, GroupAlgebra<Basis, Element, TGroup, TRing>>(sample);
        AssertAntipode<FormalSum<Basis, Element>, FormalSum<(Basis First, Basis Second), Element>, Element, GroupAlgebra<Basis, Element, TGroup, TRing>, TRing>(
            sample);

        foreach (var value in sample)
        {
            var coproduct = GroupAlgebra<Basis, Element, TGroup, TRing>.Coproduct(value);

            // One half replaced by its counit, which is 1 for a group element, leaves the element.
            Assert.Equal(value, FreeModule<Basis, Element, TRing>.Sum(coproduct.Terms.Select(term => (term.Value, term.Key.First))));
            Assert.Equal(value, FreeModule<Basis, Element, TRing>.Sum(coproduct.Terms.Select(term => (term.Value, term.Key.Second))));

            // The antipode of one half times the other half.
            Assert.Equal(
                FreeModule<Basis, Element, TRing>.Sum((GroupAlgebra<Basis, Element, TGroup, TRing>.Counit(value), TGroup.Identity)),
                FreeModule<(Basis First, Basis Second), Element, TRing>.Extend<FormalSum<Basis, Element>, FreeModule<Basis, Element, TRing>>(
                    coproduct,
                    pair => GroupAlgebra<Basis, Element, TGroup, TRing>.Multiply(
                        GroupAlgebra<Basis, Element, TGroup, TRing>.Antipode(FreeModule<Basis, Element, TRing>.Of(pair.First)),
                        FreeModule<Basis, Element, TRing>.Of(pair.Second))));
        }
    }

    // What the contract says without naming the group: the counit keeps sums and products, and the antipode turns products round.
    private static void AssertAntipode<TElement, TTensor, TScalar, THopf, TRing>(TElement[] sample)
        where THopf : struct, IHopfAlgebra<TElement, TTensor, TScalar>
        where TRing : struct, ICommutativeRing<TScalar>
    {
        Assert.Equal(TRing.One, THopf.Counit(THopf.One));

        foreach (var (left, right) in sample.SelectMany(_ => sample, (left, right) => (left, right)))
        {
            Assert.Equal(TRing.Combine(THopf.Counit(left), THopf.Counit(right)), THopf.Counit(THopf.Combine(left, right)));
            Assert.Equal(TRing.Multiply(THopf.Counit(left), THopf.Counit(right)), THopf.Counit(THopf.Multiply(left, right)));
            Assert.Equal(THopf.Multiply(THopf.Antipode(right), THopf.Antipode(left)), THopf.Antipode(THopf.Multiply(left, right)));
            Assert.Equal(THopf.Coproduct(THopf.Combine(left, right)), THopf.Coproduct(THopf.Combine(right, left)));
        }
    }

    private static int[] CycleType(Permutation permutation) => Permutations.AsSpan().IndexOf(permutation) switch
    {
        0 => [1, 1, 1],
        < 4 => [2, 1],
        _ => [3],
    };

    private static FormalSum<Permutation, long> Permuting(IEnumerable<(long Coefficient, Permutation Permutation)> terms) =>
        FreeModule<Permutation, long, PrimeField<ModulusSeven>>.Sum(terms);

    private static FormalSum<int, int> Integers(params (int Coefficient, int Number)[] terms) =>
        FreeModule<int, int, CheckedInteger<int>>.Sum(terms);

    private static class Algebra
    {
        public static FormalSum<Permutation, long> Identity => GroupAlgebra<Permutation, long, SymmetricGroup<Three>, PrimeField<ModulusSeven>>.Identity;

        public static FormalSum<Permutation, long> Combine(FormalSum<Permutation, long> left, FormalSum<Permutation, long> right) =>
            GroupAlgebra<Permutation, long, SymmetricGroup<Three>, PrimeField<ModulusSeven>>.Combine(left, right);

        public static FormalSum<Permutation, long> Multiply(FormalSum<Permutation, long> left, FormalSum<Permutation, long> right) =>
            GroupAlgebra<Permutation, long, SymmetricGroup<Three>, PrimeField<ModulusSeven>>.Multiply(left, right);
    }

    private readonly struct Three : IPermutationDegree
    {
        public static int Degree => 3;
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}

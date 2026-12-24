using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class KleeneNotationTests
{
    private static readonly KleeneNotation Omega = KleeneNotation.Of(OrdinalCnF.Omega);
    private static readonly KleeneNotation EvenOmega = KleeneNotation.Limit("even", place => Finite(2 * place));

    // On one path through O the order of the notations is the order of the ordinals.
    [Fact]
    public void AlongOnePath_TheOrderIsThatOfTheOrdinals()
    {
        var random = new Random(217);
        var below = 0;
        for (var round = 0; round < 300; round++)
        {
            var (first, second) = (Some(random), Some(random));
            var isBelow = first.CompareTo(second) < 0;

            Assert.Equal(isBelow, KleeneNotation.Of(second).HasBelow(KleeneNotation.Of(first), 5));
            Assert.Null(KleeneNotation.Of(second).Fault(3));
            below += isBelow ? 1 : 0;
        }

        Assert.InRange(below, 100, 200);
    }

    [Fact]
    public void TheNumbers_AreTheTowersOfTwo()
    {
        Assert.Equal("1", KleeneNotation.Zero.ToString());
        Assert.Equal("2^(2^(1))", Finite(2).ToString());
        Assert.Equal("2^(3·5^[even])", EvenOmega.Successor().ToString());
    }

    // The numbers and the even numbers both climb to ω. The two notations are of one ordinal, but on different paths.
    [Fact]
    public void TwoNotationsOfOmega_AreNotComparable()
    {
        Assert.All(Enumerable.Range(0, 10), value =>
        {
            Assert.True(Omega.HasBelow(Finite(value), 12));
            Assert.True(EvenOmega.HasBelow(Finite(value), 12));
        });
        Assert.False(Omega.HasBelow(EvenOmega, 12) || EvenOmega.HasBelow(Omega, 12));
        Assert.False(EvenOmega.Successor().HasBelow(Omega, 12));
        Assert.True(EvenOmega.Successor().HasBelow(EvenOmega, 0));
        Assert.Null(EvenOmega.Fault(8));
    }

    [Fact]
    public void ASum_ClimbsAboveItsFirstPart()
    {
        Assert.Equal(Omega.Successor().Successor().ToString(), KleeneNotation.Add(Omega, Finite(2)).ToString());

        // 2 + ω is ω again, so all below it is finite, but ω + ω has ω below it.
        var absorbed = KleeneNotation.Add(Finite(2), EvenOmega);
        var doubled = KleeneNotation.Add(EvenOmega, EvenOmega);
        Assert.True(absorbed.HasBelow(Finite(2), 5) && absorbed.HasBelow(Finite(9), 5));
        Assert.False(absorbed.HasBelow(EvenOmega, 9) || absorbed.HasBelow(Omega, 9));
        Assert.True(doubled.HasBelow(EvenOmega, 5) && doubled.HasBelow(EvenOmega.Successor(), 5));
        Assert.Null(absorbed.Fault(5) ?? doubled.Fault(5));

        // Added again and again, ω climbs to ω².
        var square = KleeneNotation.Limit("square", place => Enumerable.Range(0, place)
            .Aggregate(KleeneNotation.Zero, (sum, _) => KleeneNotation.Add(sum, EvenOmega)));
        Assert.Null(square.Fault(4));
        Assert.True(square.HasBelow(square.Successor(), 4) is false && square.Successor().HasBelow(square, 4));
    }

    // A sequence that stays where it is, or that jumps to another path, gives no notation.
    [Fact]
    public void ASequenceThatDoesNotClimb_IsFound()
    {
        var still = KleeneNotation.Limit("still", place => Finite(Math.Min(place, 3)));
        var jump = KleeneNotation.Limit("jump", place => place == 0 ? EvenOmega : Omega.Successor());

        Assert.Null(still.Fault(4));
        Assert.Equal(3, still.Fault(5)?.Place);
        Assert.Equal("3·5^[jump]", jump.Successor().Fault(5)?.Limit.ToString());
    }

    private static KleeneNotation Finite(int value) => KleeneNotation.Of(OrdinalCnF.Finite(value));

    // ω² · a + ω · b + c, or one of these above ω^ω.
    private static OrdinalCnF Some(Random random)
    {
        var small = Enumerable.Range(0, 3).Aggregate(OrdinalCnF.Zero, (sum, power) => OrdinalCnF.Add(
            sum, OrdinalCnF.Multiply(OrdinalCnF.OmegaPower(OrdinalCnF.Finite(2 - power)), OrdinalCnF.Finite(random.Next(3)))));
        return random.Next(4) == 0 ? OrdinalCnF.Add(OrdinalCnF.OmegaPower(OrdinalCnF.Omega), small) : small;
    }
}

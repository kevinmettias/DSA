using System.Numerics;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules.Algebras;

// Generators that change the sign when two of them are exchanged, and whose squares are given numbers. Every product of
// generators is then a multiple of one in ascending order without repetition, which is a set of generators: the blades are
// written as bit sets. The product of two blades holds the generators that one of them has and the other has not. Each
// generator of the right blade has to pass the later ones of the left, which gives the sign, and each that both have gives its
// square. When all squares are 0, this is the exterior algebra.
//
// The elements are those of the group algebra of the bit sets under exclusive or. What is different is the factor.
/// <summary>The Clifford algebra of a diagonal quadratic form over a commutative ring.</summary>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TRing">Their ring.</typeparam>
public sealed class CliffordAlgebra<Element, TRing>
    where TRing : struct, ICommutativeRing<Element>
{
    private readonly Element[] _squares;

    /// <summary>Makes the algebra with one generator for each square.</summary>
    /// <param name="squares">The square of each generator, at most 32 of them.</param>
    public CliffordAlgebra(params IEnumerable<Element> squares)
    {
        ArgumentNullException.ThrowIfNull(squares);
        _squares = [.. squares];
        ArgumentOutOfRangeException.ThrowIfGreaterThan(_squares.Length, 32, nameof(squares));
    }

    /// <summary>The square of each generator.</summary>
    public IReadOnlyList<Element> Squares => _squares;

    /// <summary>The product of two elements, each a sum of blades.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>The product.</returns>
    public FormalSum<uint, Element> Multiply(FormalSum<uint, Element> left, FormalSum<uint, Element> right) =>
        FreeModule<uint, Element, TRing>.ExtendBilinearly(left, right, (first, second) => (Factor(first, second), first ^ second));

    private Element Factor(uint left, uint right)
    {
        if ((left | right) >> 1 >> (_squares.Length - 1) != 0)
        {
            throw new ArgumentException("A blade has a generator that the algebra does not have.", nameof(left));
        }

        var (factor, exchanges) = (TRing.One, 0);

        for (var rest = right; rest != 0; rest &= rest - 1)
        {
            var generator = BitOperations.TrailingZeroCount(rest);
            exchanges += BitOperations.PopCount(left >> generator >> 1);
            factor = (left >> generator & 1) != 0 ? TRing.Multiply(factor, _squares[generator]) : factor;
        }

        return int.IsOddInteger(exchanges) ? TRing.Invert(factor) : factor;
    }
}

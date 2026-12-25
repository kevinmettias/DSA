using System.Numerics;

namespace DSAExperimentation.Values.Quantities;

// 20 degrees Celsius is not twice 10, because the scale does not start where the temperature does. So a reading on such a
// scale is a plain number and only the scale turns it into a quantity. A unit that starts at zero needs no scale.
/// <summary>A scale of readings that starts somewhere else than at zero.</summary>
/// <typeparam name="TKind">What the scale measures.</typeparam>
/// <typeparam name="TNumber">The numbers.</typeparam>
/// <param name="Zero">The quantity that reads 0.</param>
/// <param name="Step">How much one step of the scale is.</param>
public readonly record struct UnitScale<TKind, TNumber>(Quantity<TKind, TNumber> Zero, Quantity<TKind, TNumber> Step)
    where TKind : IQuantityKind
    where TNumber :
        IAdditionOperators<TNumber, TNumber, TNumber>, ISubtractionOperators<TNumber, TNumber, TNumber>,
        IMultiplyOperators<TNumber, TNumber, TNumber>, IDivisionOperators<TNumber, TNumber, TNumber>
{
    /// <summary>The quantity that a reading stands for.</summary>
    /// <param name="reading">The number on the scale.</param>
    /// <returns>The quantity.</returns>
    public Quantity<TKind, TNumber> At(TNumber reading) => Zero + (reading * Step);

    /// <summary>What the scale shows for a quantity.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <returns>The number on the scale.</returns>
    public TNumber Read(Quantity<TKind, TNumber> quantity) => (quantity - Zero) / Step;
}

using System.Numerics;

namespace DSAExperimentation.Values.Quantities;

// What holds for every kind. Quantities of one kind are added, compared and scaled by a number, and dividing two of them
// leaves a number. Multiplying two kinds makes a third, which only their declarations can say, so those operators are
// written by the generator beside the kinds. Each operator asks the numbers for the one operation it uses.
/// <summary>The arithmetic of quantities of one kind.</summary>
public static class QuantityArithmetic
{
    extension<TKind, TNumber>(Quantity<TKind, TNumber>)
        where TKind : IQuantityKind
        where TNumber : IAdditionOperators<TNumber, TNumber, TNumber>
    {
        /// <summary>Adds two quantities of one kind.</summary>
        /// <param name="left">One quantity.</param>
        /// <param name="right">The other.</param>
        /// <returns>Their sum.</returns>
        public static Quantity<TKind, TNumber> operator +(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) =>
            new(left.Value + right.Value);
    }

    extension<TKind, TNumber>(Quantity<TKind, TNumber>)
        where TKind : IQuantityKind
        where TNumber : ISubtractionOperators<TNumber, TNumber, TNumber>
    {
        /// <summary>Subtracts a quantity from another of its kind.</summary>
        /// <param name="left">The quantity to subtract from.</param>
        /// <param name="right">The quantity to subtract.</param>
        /// <returns>The difference.</returns>
        public static Quantity<TKind, TNumber> operator -(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) =>
            new(left.Value - right.Value);
    }

    extension<TKind, TNumber>(Quantity<TKind, TNumber>)
        where TKind : IQuantityKind
        where TNumber : IUnaryNegationOperators<TNumber, TNumber>
    {
        /// <summary>Changes the sign.</summary>
        /// <param name="quantity">The quantity.</param>
        /// <returns>The same amount the other way.</returns>
        public static Quantity<TKind, TNumber> operator -(Quantity<TKind, TNumber> quantity) => new(-quantity.Value);
    }

    extension<TKind, TNumber>(Quantity<TKind, TNumber>)
        where TKind : IQuantityKind
        where TNumber : IMultiplyOperators<TNumber, TNumber, TNumber>
    {
        /// <summary>Multiplies a quantity by a number.</summary>
        /// <param name="factor">The number.</param>
        /// <param name="quantity">The quantity.</param>
        /// <returns>That many of the quantity.</returns>
        public static Quantity<TKind, TNumber> operator *(TNumber factor, Quantity<TKind, TNumber> quantity) =>
            new(factor * quantity.Value);

        /// <summary>Multiplies a quantity by a number.</summary>
        /// <param name="quantity">The quantity.</param>
        /// <param name="factor">The number.</param>
        /// <returns>That many of the quantity.</returns>
        public static Quantity<TKind, TNumber> operator *(Quantity<TKind, TNumber> quantity, TNumber factor) =>
            new(quantity.Value * factor);
    }

    extension<TKind, TNumber>(Quantity<TKind, TNumber>)
        where TKind : IQuantityKind
        where TNumber : IDivisionOperators<TNumber, TNumber, TNumber>
    {
        /// <summary>Divides a quantity by a number.</summary>
        /// <param name="quantity">The quantity.</param>
        /// <param name="divisor">The number.</param>
        /// <returns>The part.</returns>
        public static Quantity<TKind, TNumber> operator /(Quantity<TKind, TNumber> quantity, TNumber divisor) =>
            new(quantity.Value / divisor);

        /// <summary>Divides a quantity by another of its kind. With a unit as the divisor this reads the quantity in that unit.</summary>
        /// <param name="left">The quantity to divide.</param>
        /// <param name="right">The quantity to divide by.</param>
        /// <returns>How many of the second there are in the first.</returns>
        public static TNumber operator /(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) => left.Value / right.Value;
    }

    extension<TKind, TNumber>(Quantity<TKind, TNumber>)
        where TKind : IQuantityKind
        where TNumber : IComparisonOperators<TNumber, TNumber, bool>
    {
        /// <summary>Compares two quantities of one kind.</summary>
        /// <param name="left">One quantity.</param>
        /// <param name="right">The other.</param>
        /// <returns>True when the first is less.</returns>
        public static bool operator <(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) => left.Value < right.Value;

        /// <summary>Compares two quantities of one kind.</summary>
        /// <param name="left">One quantity.</param>
        /// <param name="right">The other.</param>
        /// <returns>True when the first is more.</returns>
        public static bool operator >(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) => left.Value > right.Value;

        /// <summary>Compares two quantities of one kind.</summary>
        /// <param name="left">One quantity.</param>
        /// <param name="right">The other.</param>
        /// <returns>True when the first is not more.</returns>
        public static bool operator <=(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) => left.Value <= right.Value;

        /// <summary>Compares two quantities of one kind.</summary>
        /// <param name="left">One quantity.</param>
        /// <param name="right">The other.</param>
        /// <returns>True when the first is not less.</returns>
        public static bool operator >=(Quantity<TKind, TNumber> left, Quantity<TKind, TNumber> right) => left.Value >= right.Value;
    }

    // For code that is generic over the kinds, where there is no declaration to have written an operator from.
    /// <summary>Multiplies two quantities whose kinds are type parameters.</summary>
    /// <typeparam name="TLeft">The kind of one factor.</typeparam>
    /// <typeparam name="TRight">The kind of the other.</typeparam>
    /// <typeparam name="TProduct">The kind of the product.</typeparam>
    /// <typeparam name="TNumber">The numbers.</typeparam>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other.</param>
    /// <returns>The product.</returns>
    public static Quantity<TProduct, TNumber> Multiply<TLeft, TRight, TProduct, TNumber>(
        Quantity<TLeft, TNumber> left, Quantity<TRight, TNumber> right)
        where TLeft : IQuantityKind
        where TRight : IQuantityKind
        where TProduct : IProduct<TLeft, TRight>
        where TNumber : IMultiplyOperators<TNumber, TNumber, TNumber> =>
        new(left.Value * right.Value);

    /// <summary>Multiplies a quantity by one of the reciprocal kind, where both kinds are type parameters.</summary>
    /// <typeparam name="TKind">The kind of one factor.</typeparam>
    /// <typeparam name="TReciprocal">The reciprocal kind.</typeparam>
    /// <typeparam name="TNumber">The numbers.</typeparam>
    /// <param name="reciprocal">The quantity of the reciprocal kind.</param>
    /// <param name="quantity">The other quantity.</param>
    /// <returns>A plain number.</returns>
    public static TNumber Cancel<TKind, TReciprocal, TNumber>(Quantity<TReciprocal, TNumber> reciprocal, Quantity<TKind, TNumber> quantity)
        where TKind : IQuantityKind
        where TReciprocal : IReciprocal<TKind>
        where TNumber : IMultiplyOperators<TNumber, TNumber, TNumber> =>
        reciprocal.Value * quantity.Value;
}

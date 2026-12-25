using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// One over the whole is one over the first and one over the second. Springs that hang from one another add up so, and
// conductors one behind the other, and so do the distances of an object and of its image to the focal length. The lens and
// the curved mirror have the same formula, with the image counted as positive on the side that the light goes to.
/// <summary>The law of two things that are passed one after the other.</summary>
public static class SeriesSum
{
    /// <summary>What the two are together.</summary>
    /// <typeparam name="TKind">The kind of quantity, such as a stiffness or a conductance.</typeparam>
    /// <param name="first">The first.</param>
    /// <param name="second">The second.</param>
    /// <returns>The whole, which is less than either if both are positive.</returns>
    public static Quantity<TKind, double> Of<TKind>(Quantity<TKind, double> first, Quantity<TKind, double> second)
        where TKind : IQuantityKind
    {
        ArgumentOutOfRangeException.ThrowIfZero(first.Value, nameof(first));
        ArgumentOutOfRangeException.ThrowIfZero(second.Value, nameof(second));

        return second / (first + second) * first;
    }

    /// <summary>What the second is when the whole and the first are known, such as the distance of an image.</summary>
    /// <typeparam name="TKind">The kind of quantity.</typeparam>
    /// <param name="whole">Both together, such as the focal length.</param>
    /// <param name="first">The first, such as the distance of the object.</param>
    /// <returns>The second. It is infinite when the first is the whole already, as for an object at the focus.</returns>
    public static Quantity<TKind, double> Other<TKind>(Quantity<TKind, double> whole, Quantity<TKind, double> first)
        where TKind : IQuantityKind => Of(whole, -first);
}

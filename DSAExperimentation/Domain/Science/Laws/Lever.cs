using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// A point between two others and two weights that balance there are the same thing. Read the one way it gives the shares: of
// the load on the two supports of a beam, or of the liquid and the solid in a melt. Read the other way it gives the mixture.
/// <summary>The law of the lever: two things and the point where they balance.</summary>
public static class Lever
{
    // How far outside the ends a point may lie because of rounding.
    private const double Rounding = 1e-9;

    /// <summary>The share of the second of two things in a mixture.</summary>
    /// <param name="mixture">Where the mixture lies.</param>
    /// <param name="first">Where the first thing lies.</param>
    /// <param name="second">Where the second thing lies.</param>
    /// <returns>A share from 0 to 1. What is left is the share of the first.</returns>
    /// <exception cref="ArgumentException">The two things lie in one place, so every share gives the same mixture.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The mixture does not lie between them.</exception>
    public static double ShareOfSecond(double mixture, double first, double second)
    {
        if (first == second)
        {
            throw new ArgumentException("The two ends of a lever are apart.", nameof(second));
        }

        var share = (mixture - first) / (second - first);
        return share is >= -Rounding and <= 1.0 + Rounding
            ? Math.Clamp(share, 0.0, 1.0)
            : throw new ArgumentOutOfRangeException(nameof(mixture), mixture, "A mixture lies between what it is made of.");
    }

    /// <summary>The share of the second of two things in a mixture.</summary>
    /// <typeparam name="TKind">The kind of quantity by which they differ.</typeparam>
    /// <param name="mixture">Where the mixture lies.</param>
    /// <param name="first">Where the first thing lies.</param>
    /// <param name="second">Where the second thing lies.</param>
    /// <returns>A share from 0 to 1. What is left is the share of the first.</returns>
    public static double ShareOfSecond<TKind>(Quantity<TKind, double> mixture, Quantity<TKind, double> first, Quantity<TKind, double> second)
        where TKind : IQuantityKind => ShareOfSecond(mixture.Value, first.Value, second.Value);

    /// <summary>Where a mixture lies.</summary>
    /// <typeparam name="TWeight">The kind of quantity by which the parts are counted, such as a flow.</typeparam>
    /// <typeparam name="TKind">The kind of quantity by which they differ, such as a concentration.</typeparam>
    /// <param name="firstWeight">How much there is of the first.</param>
    /// <param name="first">Where the first lies.</param>
    /// <param name="secondWeight">How much there is of the second.</param>
    /// <param name="second">Where the second lies.</param>
    /// <returns>The point where the two balance.</returns>
    /// <exception cref="ArgumentException">There is nothing to mix.</exception>
    public static Quantity<TKind, double> Mixture<TWeight, TKind>(
        Quantity<TWeight, double> firstWeight, Quantity<TKind, double> first, Quantity<TWeight, double> secondWeight, Quantity<TKind, double> second)
        where TWeight : IQuantityKind
        where TKind : IQuantityKind
    {
        ArgumentOutOfRangeException.ThrowIfNegative(firstWeight.Value, nameof(firstWeight));
        ArgumentOutOfRangeException.ThrowIfNegative(secondWeight.Value, nameof(secondWeight));
        if (firstWeight.Value + secondWeight.Value <= 0.0)
        {
            throw new ArgumentException("A mixture has some of at least one of its parts.", nameof(secondWeight));
        }

        return first + (secondWeight / (firstWeight + secondWeight) * (second - first));
    }
}

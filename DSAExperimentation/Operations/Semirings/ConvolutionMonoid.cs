using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Operations.Semirings;

// Convolution as something to combine many lists with, in a fold, a scan or a power. It is a monoid only over an exact
// semiring: with rounded entries the error of one entry grows with the number of pairs, so no fixed roundoff describes it.
/// <summary>Lists of entries under convolution.</summary>
/// <typeparam name="TSemiring">The algebra of the entries.</typeparam>
/// <typeparam name="Element">The type of the entries.</typeparam>
public readonly struct ConvolutionMonoid<TSemiring, Element> : IMonoid<Element[]>
    where TSemiring : struct, ISemiring<Element>
{
    /// <summary>The list with 1 at position 0 and nothing else.</summary>
    public static Element[] Identity => [TSemiring.One];

    /// <summary>Convolves two lists.</summary>
    /// <param name="left">The first list.</param>
    /// <param name="right">The second list.</param>
    /// <returns>One entry for each total of two positions.</returns>
    public static Element[] Combine(Element[] left, Element[] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return Convolution.Of<TSemiring, Element>(left, right);
    }
}

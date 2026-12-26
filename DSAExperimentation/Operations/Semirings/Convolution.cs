namespace DSAExperimentation.Operations.Semirings;

// Where the values of two independent choices are added up, the entry for a total collects every pair that gives it. That one
// step multiplies polynomials, counts by size, finds the law of a sum of independent numbers and joins two linear systems in a
// row, depending on what the entries are. It takes left.Length · right.Length products, and needs no subtraction, so it also
// serves where the entries are costs or truth values. Over a ring with the right roots, the Fourier transform is quicker.
/// <summary>The convolution of two lists: entry k adds up left[i] · right[k − i].</summary>
public static class Convolution
{
    /// <summary>Convolves two lists.</summary>
    /// <typeparam name="TSemiring">The algebra whose Multiply joins two entries and whose Add collects the pairs.</typeparam>
    /// <typeparam name="Element">The type of the entries.</typeparam>
    /// <param name="left">The entries of the first list, from position 0.</param>
    /// <param name="right">The entries of the second list, from position 0.</param>
    /// <returns>One entry for each total of two positions, or none when either list has none.</returns>
    public static Element[] Of<TSemiring, Element>(ReadOnlySpan<Element> left, ReadOnlySpan<Element> right)
        where TSemiring : struct, IRoundedSemiring<Element>
    {
        if (left.IsEmpty || right.IsEmpty)
        {
            return [];
        }

        var result = new Element[left.Length + right.Length - 1];
        result.AsSpan().Fill(TSemiring.Zero);

        for (var first = 0; first < left.Length; first++)
        {
            var totals = result.AsSpan(first, right.Length);

            for (var second = 0; second < totals.Length; second++)
            {
                totals[second] = TSemiring.Add(totals[second], TSemiring.Multiply(left[first], right[second]));
            }
        }

        return result;
    }
}

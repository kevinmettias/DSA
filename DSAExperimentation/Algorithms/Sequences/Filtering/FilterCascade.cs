using System.Numerics;

namespace DSAExperimentation.Algorithms.Sequences.Filtering;

// A sharp filter as one long recursion has its poles in the roots of one long polynomial, which move far when its
// numbers are rounded. Cut into pieces of two poles each it is the same filter and stays where it is.
/// <summary>Filters one after another.</summary>
/// <param name="sections">The filters, the first being the one samples go into.</param>
public sealed class FilterCascade(params IReadOnlyList<RecursiveFilter> sections)
{
    /// <summary>Takes the next sample.</summary>
    /// <param name="sample">What goes in.</param>
    /// <returns>What comes out.</returns>
    public double Next(double sample) => sections.Aggregate(sample, (value, section) => section.Next(value));

    /// <summary>Forgets all samples taken.</summary>
    public void Reset()
    {
        foreach (var section in sections)
        {
            section.Reset();
        }
    }

    /// <summary>Reads what the filters make of a steady wave.</summary>
    /// <param name="frequency">The wave's frequency as a part of the sample rate, up to a half.</param>
    /// <returns>How many times larger the wave comes out, and by how much later.</returns>
    public Complex Response(double frequency) => sections.Aggregate(Complex.One, (product, section) => product * section.Response(frequency));
}

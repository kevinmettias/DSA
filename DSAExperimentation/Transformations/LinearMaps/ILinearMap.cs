namespace DSAExperimentation.Transformations.LinearMaps;

// The iterative methods never look at a matrix's entries. All they ask is what it does to a vector, so a
// matrix of a million rows need not be written down when its rows follow a rule.
/// <summary>A linear map between coordinate spaces, known by what it does to a vector.</summary>
public interface ILinearMap
{
    /// <summary>How many coordinates an image has.</summary>
    int Rows { get; }

    /// <summary>How many coordinates a vector has.</summary>
    int Columns { get; }

    /// <summary>Applies the map to a vector.</summary>
    /// <param name="vector">The vector, with one entry per column.</param>
    /// <param name="image">Receives the image, one entry per row; it must not overlap the vector.</param>
    /// <exception cref="ArgumentException">Either span is of the wrong length, or the two overlap.</exception>
    void Apply(ReadOnlySpan<double> vector, Span<double> image);
}

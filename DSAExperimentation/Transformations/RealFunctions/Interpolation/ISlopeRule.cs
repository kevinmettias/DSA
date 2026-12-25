namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

/// <summary>Chooses how steep a curve through given points is at each of them.</summary>
public interface ISlopeRule
{
    /// <summary>Chooses the slopes.</summary>
    /// <param name="places">The places, two or more, each after the one before.</param>
    /// <param name="values">The value at each.</param>
    /// <returns>The slope at each.</returns>
    double[] Choose(ReadOnlySpan<double> places, ReadOnlySpan<double> values);
}

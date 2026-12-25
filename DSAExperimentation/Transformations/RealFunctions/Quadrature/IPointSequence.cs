namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

/// <summary>Points that fill the unit cube more and more evenly, however many of them are taken.</summary>
public interface IPointSequence
{
    /// <summary>How many coordinates a point has.</summary>
    int Dimension { get; }

    /// <summary>Writes the next point.</summary>
    /// <param name="point">Receives the coordinates, each from 0 up to but not 1.</param>
    void Next(Span<double> point);
}

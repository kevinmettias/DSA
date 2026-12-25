namespace DSAExperimentation.Transformations.LinearMaps;

/// <summary>A number of rows as a type, so that matrices of different sizes have different types.</summary>
public interface IMatrixSize
{
    /// <summary>The number of rows, at least 1.</summary>
    static abstract int Size { get; }
}

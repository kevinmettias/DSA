namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

/// <summary>A way to transform lines of one length only, such as one that is written out for it.</summary>
/// <typeparam name="TValue">The type of the values.</typeparam>
public interface IFixedFourierTransform<TValue> : IFourierTransform<TValue>
{
    /// <summary>Gets the length, the only one that the way takes.</summary>
    static abstract int Length { get; }
}

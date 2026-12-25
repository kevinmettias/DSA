namespace DSAExperimentation.Operations.Semirings.Rings.Residues;

/// <summary>The width of a machine word, as a type.</summary>
public interface IWordWidth
{
    /// <summary>The number of bits, from 1 to 64.</summary>
    static abstract int Bits { get; }
}

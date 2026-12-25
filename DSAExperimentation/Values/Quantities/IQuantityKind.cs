namespace DSAExperimentation.Values.Quantities;

// The kind is the type and not the unit. Energy and torque have the same unit in the SI, and so have a frequency and an
// angular velocity, but adding one to the other is a mistake. The dimension is what the SI can tell apart.
/// <summary>A kind of quantity, such as a length or a force, as a type that has no values of interest.</summary>
public interface IQuantityKind
{
    /// <summary>Gets the unit that a quantity of this kind is counted in, as a product of base units.</summary>
    static abstract string Unit { get; }

    /// <summary>Gets the powers of the SI's base dimensions in this kind.</summary>
    static abstract DimensionVector Dimension { get; }
}

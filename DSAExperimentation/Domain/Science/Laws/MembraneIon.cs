using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

/// <summary>A kind of ion with one charge on both sides of a wall.</summary>
/// <param name="Permeability">How easily the wall lets it pass, beside the others.</param>
/// <param name="Outside">The concentration outside.</param>
/// <param name="Inside">The concentration inside.</param>
/// <param name="IsNegative">Whether the charge is negative.</param>
public readonly record struct MembraneIon(
    double Permeability, Quantity<AmountConcentration, double> Outside, Quantity<AmountConcentration, double> Inside, bool IsNegative = false);

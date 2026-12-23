using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Domain.Science.Biochemistry;

/// <summary>Finite stoichiometric steady-state and membrane-transport witnesses.</summary>
public static class MetabolicModels
{
    /// <summary>Checks a flux vector for steady state S·v = 0.</summary>
    /// <param name="stoichiometry">The metabolite-by-reaction stoichiometric matrix.</param>
    /// <param name="fluxes">The reaction fluxes, one per column.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when every metabolite balance is zero.</returns>
    public static bool IsSteadyState(
        double[,] stoichiometry, IReadOnlyList<double> fluxes, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(fluxes);
        var rows = stoichiometry.GetLength(0);
        var columns = stoichiometry.GetLength(1);
        if (rows == 0 || columns != fluxes.Count)
        {
            throw new ArgumentException("Stoichiometry and flux dimensions are inconsistent.");
        }

        // Steady means the fluxes are orthogonal to every metabolite's row.
        double[] MetaboliteRow(int row) => [.. Enumerable.Range(0, columns).Select(column => stoichiometry[row, column])];
        return columns == 0
            || Enumerable.Range(0, rows).All(row => Math.Abs(EuclideanInnerProduct.InnerProduct(MetaboliteRow(row), fluxes)) <= tolerance);
    }

    /// <summary>The Goldman-Hodgkin-Katz membrane potential in millivolts.</summary>
    /// <param name="temperatureCelsius">The temperature in degrees Celsius.</param>
    /// <param name="potassiumPermeability">Potassium permeability.</param>
    /// <param name="potassiumOutside">Extracellular potassium.</param>
    /// <param name="potassiumInside">Intracellular potassium.</param>
    /// <param name="sodiumPermeability">Sodium permeability.</param>
    /// <param name="sodiumOutside">Extracellular sodium.</param>
    /// <param name="sodiumInside">Intracellular sodium.</param>
    /// <param name="chloridePermeability">Chloride permeability.</param>
    /// <param name="chlorideOutside">Extracellular chloride.</param>
    /// <param name="chlorideInside">Intracellular chloride.</param>
    /// <returns>The GHK voltage in millivolts.</returns>
    public static double GhkVoltageMv(
        double temperatureCelsius,
        double potassiumPermeability, double potassiumOutside, double potassiumInside,
        double sodiumPermeability, double sodiumOutside, double sodiumInside,
        double chloridePermeability, double chlorideOutside, double chlorideInside)
    {
        var concentrationValues = new[]
        {
            potassiumOutside, potassiumInside, sodiumOutside, sodiumInside, chlorideOutside, chlorideInside,
        };
        if (concentrationValues.Any(value => value <= 0)
            || potassiumPermeability < 0 || sodiumPermeability < 0 || chloridePermeability < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(temperatureCelsius));
        }

        var numerator = (potassiumPermeability * potassiumOutside)
            + (sodiumPermeability * sodiumOutside)
            + (chloridePermeability * chlorideInside);
        var denominator = (potassiumPermeability * potassiumInside)
            + (sodiumPermeability * sodiumInside)
            + (chloridePermeability * chlorideOutside);
        if (numerator <= 0 || denominator <= 0)
        {
            throw new ArgumentException("GHK numerator and denominator must be positive.");
        }

        var kelvin = temperatureCelsius + 273.15;
        return (8.314462618 * kelvin / 96485.33212) * Math.Log(numerator / denominator) * 1000.0;
    }
}

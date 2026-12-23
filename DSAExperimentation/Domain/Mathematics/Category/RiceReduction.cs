namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite halting-to-semantic-property reduction witness behind Rice's theorem.</summary>
public sealed class RiceReduction(bool propertyOnHalting, bool propertyOnDiverging)
{
    /// <summary>Whether the reduced program halts on the tracked input.</summary>
    public bool PropertyOnHalting => propertyOnHalting;

    /// <summary>Whether the reduced program diverges on the tracked input.</summary>
    public bool PropertyOnDiverging => propertyOnDiverging;

    /// <summary>True when the semantic property is nontrivial on the two reduced programs.</summary>
    public bool IsNontrivial => propertyOnHalting != propertyOnDiverging;

    /// <summary>Decides the property of the reduced program from the halting bit.</summary>
    /// <param name="halts">Whether the inner computation halts.</param>
    /// <returns>The semantic property value of the reduced program.</returns>
    public bool DecidesProperty(bool halts) => halts ? propertyOnHalting : propertyOnDiverging;
}

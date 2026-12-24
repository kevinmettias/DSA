namespace DSAExperimentation.Algorithms.Search.GameSearch.Weighing;

/// <summary>What goes into one pan: how many coins of each kind.</summary>
/// <param name="Either">Coins that may be heavy or light.</param>
/// <param name="Heavy">Coins that may only be heavy.</param>
/// <param name="Light">Coins that may only be light.</param>
/// <param name="Good">Coins known good.</param>
public readonly record struct PanLoad(int Either, int Heavy, int Light, int Good)
{
    /// <summary>How many coins the pan holds.</summary>
    public int Count => Either + Heavy + Light + Good;
}

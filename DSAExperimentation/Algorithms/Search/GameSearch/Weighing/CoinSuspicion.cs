namespace DSAExperimentation.Algorithms.Search.GameSearch.Weighing;

// What a balance has told so far of coins of which one is false, heavier or lighter than the rest. A coin
// that sat in a heavy pan can only be heavy, one in a light pan only light, and once the pans were level
// everything in them is known good. Which coins they are does not matter, only how many of each kind.
/// <summary>How many coins may still be the false one, by what they may be, and how many are known good.</summary>
/// <param name="Either">Coins that may be heavy or light, never yet weighed.</param>
/// <param name="Heavy">Coins that, if false, are heavy.</param>
/// <param name="Light">Coins that, if false, are light.</param>
/// <param name="Good">Coins known good.</param>
public readonly record struct CoinSuspicion(int Either, int Heavy, int Light, int Good)
{
    /// <summary>How many answers are still possible: a coin and which way it is false.</summary>
    public int Possibilities => (2 * Either) + Heavy + Light;
}

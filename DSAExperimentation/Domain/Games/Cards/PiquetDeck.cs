using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.Cards;

/// <summary>The piquet pack of 32, also skat's and belote's: the ace and the seven to the king.</summary>
public readonly struct PiquetDeck : ICardDeck
{
    /// <inheritdoc/>
    public static ImmutableArray<CardRank> Ranks { get; } =
        [CardRank.Ace, CardRank.Seven, CardRank.Eight, CardRank.Nine, CardRank.Ten, CardRank.Jack, CardRank.Queen, CardRank.King];

    /// <inheritdoc/>
    public static int Copies => 1;
}

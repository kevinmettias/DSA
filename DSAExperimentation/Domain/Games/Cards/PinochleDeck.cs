using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.Cards;

/// <summary>The pinochle pack of 48: the ace and the nine to the king, two of each.</summary>
public readonly struct PinochleDeck : ICardDeck
{
    private const int TwoOfEach = 2;

    /// <inheritdoc/>
    public static ImmutableArray<CardRank> Ranks { get; } =
        [CardRank.Ace, CardRank.Nine, CardRank.Ten, CardRank.Jack, CardRank.Queen, CardRank.King];

    /// <inheritdoc/>
    public static int Copies => TwoOfEach;
}

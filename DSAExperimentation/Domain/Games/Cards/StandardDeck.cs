using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.Cards;

/// <summary>The French pack of 52: thirteen ranks in each suit, one of each.</summary>
public readonly struct StandardDeck : ICardDeck
{
    /// <inheritdoc/>
    public static ImmutableArray<CardRank> Ranks { get; } = [.. Enum.GetValues<CardRank>()];

    /// <inheritdoc/>
    public static int Copies => 1;
}

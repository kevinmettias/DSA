using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.Cards;

/// <summary>What a pack is made of: every suit in some ranks, some number of times.</summary>
public interface ICardDeck
{
    /// <summary>The ranks each suit has.</summary>
    static abstract ImmutableArray<CardRank> Ranks { get; }

    /// <summary>How many of each card there are.</summary>
    static abstract int Copies { get; }
}

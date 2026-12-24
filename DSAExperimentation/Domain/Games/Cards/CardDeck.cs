using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.Cards;

// A pack in order is a table, copy by copy, suit by suit and rank by rank, so a card is also a number and
// a hand can be a set of them. Shuffling is an algorithm's, over whatever order it is given.
/// <summary>A pack's cards in order, and each one's number.</summary>
/// <typeparam name="TDeck">What the pack is made of, such as <see cref="StandardDeck"/>.</typeparam>
public static class CardDeck<TDeck>
    where TDeck : struct, ICardDeck
{
    /// <summary>Every card, copy by copy, by suit and then by rank.</summary>
    public static ImmutableArray<PlayingCard> Cards { get; } =
    [
        .. from copy in Enumerable.Range(0, TDeck.Copies)
           from suit in Enum.GetValues<CardSuit>()
           from rank in TDeck.Ranks
           select new PlayingCard(rank, suit),
    ];

    /// <summary>How many cards the pack has.</summary>
    public static int Count => Cards.Length;

    /// <summary>Finds a card's number, that of its first copy.</summary>
    /// <param name="card">The card.</param>
    /// <returns>Its place in <see cref="Cards"/>, or -1 when the pack has none.</returns>
    public static int NumberOf(PlayingCard card) => Cards.IndexOf(card);
}

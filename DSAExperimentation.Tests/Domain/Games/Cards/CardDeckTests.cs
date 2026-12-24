using DSAExperimentation.Domain.Games.Cards;

namespace DSAExperimentation.Tests.Domain.Games.Cards;

public sealed partial class CardDeckTests
{
    [Fact]
    public void Count_EachPack_IsTheOneSold()
    {
        Assert.Equal(52, CardDeck<StandardDeck>.Count);
        Assert.Equal(32, CardDeck<PiquetDeck>.Count);
        Assert.Equal(48, CardDeck<PinochleDeck>.Count);
    }

    [Fact]
    public void Cards_EachPack_HoldsEachCardTheSameNumberOfTimes()
    {
        Assert.Equal(52, CardDeck<StandardDeck>.Cards.Distinct().Count());
        Assert.Equal(26, CardDeck<StandardDeck>.Cards.Count(card => card.IsRed));
        Assert.All(CardDeck<PinochleDeck>.Cards.GroupBy(card => card), copies => Assert.Equal(2, copies.Count()));
        Assert.All(CardDeck<PiquetDeck>.Cards, card => Assert.True(card.Rank is CardRank.Ace or >= CardRank.Seven));
    }

    [Fact]
    public void NumberOf_ACard_IsItsPlace()
    {
        var deck = CardDeck<StandardDeck>.Cards;

        Assert.All(deck, card => Assert.Equal(card, deck[CardDeck<StandardDeck>.NumberOf(card)]));
        Assert.Equal(-1, CardDeck<PiquetDeck>.NumberOf(new PlayingCard(CardRank.Two, CardSuit.Clubs)));
    }

    [Fact]
    public void ToString_ACard_IsItsTwoLetters()
    {
        Assert.Equal("Th", new PlayingCard(CardRank.Ten, CardSuit.Hearts).ToString());
        Assert.Equal("As", new PlayingCard(CardRank.Ace, CardSuit.Spades).ToString());
        Assert.Equal("Kd", new PlayingCard(CardRank.King, CardSuit.Diamonds).ToString());
        Assert.Equal("2c", new PlayingCard(CardRank.Two, CardSuit.Clubs).ToString());
    }
}

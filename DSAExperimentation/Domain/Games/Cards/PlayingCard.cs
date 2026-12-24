namespace DSAExperimentation.Domain.Games.Cards;

/// <summary>A playing card: a rank in a suit.</summary>
/// <param name="Rank">The rank.</param>
/// <param name="Suit">The suit.</param>
public readonly record struct PlayingCard(CardRank Rank, CardSuit Suit)
{
    private const string RankLetters = "A23456789TJQK";
    private const string SuitLetters = "cdhs";

    /// <summary>Whether the card is red: a diamond or a heart.</summary>
    public bool IsRed => Suit is CardSuit.Diamonds or CardSuit.Hearts;

    /// <summary>Writes the card as card games are written down, rank first: "Th" is the ten of hearts.</summary>
    /// <returns>Two letters.</returns>
    public override string ToString() => $"{RankLetters[(int)Rank - 1]}{SuitLetters[(int)Suit]}";
}

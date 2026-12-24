namespace DSAExperimentation.Domain.Games.Cards;

// The ranks by the number each shows, the ace as 1. Whether an ace is high, and whether a ten outranks a
// king, is each game's rule and not the card's.
/// <summary>A playing card's rank, by the number it shows; the ace is 1.</summary>
public enum CardRank
{
    /// <summary>The ace.</summary>
    Ace = 1,

    /// <summary>The two.</summary>
    Two,

    /// <summary>The three.</summary>
    Three,

    /// <summary>The four.</summary>
    Four,

    /// <summary>The five.</summary>
    Five,

    /// <summary>The six.</summary>
    Six,

    /// <summary>The seven.</summary>
    Seven,

    /// <summary>The eight.</summary>
    Eight,

    /// <summary>The nine.</summary>
    Nine,

    /// <summary>The ten.</summary>
    Ten,

    /// <summary>The jack.</summary>
    Jack,

    /// <summary>The queen.</summary>
    Queen,

    /// <summary>The king.</summary>
    King,
}

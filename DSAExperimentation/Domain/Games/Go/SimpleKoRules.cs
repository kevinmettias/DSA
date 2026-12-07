namespace DSAExperimentation.Domain.Games.Go;

// The move legality of the Japanese and Korean traditions: suicide is forbidden, and only the simple
// ko rule bars repetition, so a longer cycle such as a triple ko is left to the rules' other
// provisions, which no move rule states.
/// <summary>Simple ko and no suicide.</summary>
public readonly struct SimpleKoRules : IGoRules
{
    /// <summary>No: a move must leave its own group a liberty, unless it captures.</summary>
    public static bool AllowsSuicide => false;

    /// <summary>No: only the position before the opponent's move is barred.</summary>
    public static bool UsesPositionalSuperko => false;
}

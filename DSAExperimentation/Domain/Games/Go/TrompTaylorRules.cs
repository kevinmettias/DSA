namespace DSAExperimentation.Domain.Games.Go;

// The Tromp-Taylor rules (John Tromp and Bill Taylor, 1995), Go's most concise complete statement:
// suicide is allowed, positional superko bars every earlier position, and the game is scored by area.
/// <summary>The Tromp-Taylor rules: suicide allowed, positional superko.</summary>
public readonly struct TrompTaylorRules : IGoRules
{
    /// <summary>Yes: a move may remove its own group.</summary>
    public static bool AllowsSuicide => true;

    /// <summary>Yes: no position of the game may recur.</summary>
    public static bool UsesPositionalSuperko => true;
}

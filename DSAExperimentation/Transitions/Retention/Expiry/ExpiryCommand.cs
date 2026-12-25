namespace DSAExperimentation.Transitions.Retention.Expiry;

// The three commands an expiring set answers, as a replayed script names them (program S; LC 1797's generate, renew
// and countUnexpiredTokens).
/// <summary>A command to an expiring set.</summary>
public enum ExpiryCommand
{
    /// <summary>Start a key's life now.</summary>
    Set,

    /// <summary>Restart a living key's life now.</summary>
    Renew,

    /// <summary>Count the keys alive now.</summary>
    Count,
}

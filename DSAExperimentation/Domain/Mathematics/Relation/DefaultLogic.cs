namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A finite default-logic rule: prerequisite, blocking condition and conclusion.</summary>
/// <param name="Prerequisite">The required fact.</param>
/// <param name="BlockedBy">The fact whose presence blocks the default.</param>
/// <param name="Conclusion">The concluded fact.</param>
public sealed record DefaultRule(string Prerequisite, string BlockedBy, string Conclusion);

/// <summary>Finite default-logic forward fixed-point extension.</summary>
public static class DefaultLogic
{
    /// <summary>Computes the least default extension by the blocking fixed point.</summary>
    /// <param name="facts">The initial facts.</param>
    /// <param name="defaults">The default rules.</param>
    /// <returns>The extension facts.</returns>
    public static IReadOnlySet<string> Extension(
        IEnumerable<string> facts, IReadOnlyList<DefaultRule> defaults)
    {
        ArgumentNullException.ThrowIfNull(facts);
        ArgumentNullException.ThrowIfNull(defaults);
        var extension = new HashSet<string>(facts, StringComparer.Ordinal);
        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var rule in defaults)
            {
                if (extension.Contains(rule.Prerequisite)
                    && !extension.Contains(rule.BlockedBy)
                    && extension.Add(rule.Conclusion))
                {
                    changed = true;
                }
            }
        }

        return extension;
    }
}

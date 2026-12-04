namespace DSAExperimentation.LeetCode;

// Names the roles of one strategy of a solution class (ARCHITECTURE 21.3), such as a reference that
// serves as an oracle, a composed strategy built from the library's primitives, or the interview answer.
// It sits on a strategy's method, never on its class, because two strategies of one problem routinely
// play different roles; a strategy may carry several roles at once. A restricted strategy (P1.8) is
// correct only on a declared subdomain and never counts as a complete solution. This is data the
// learning project reads; the LeetCode tier itself reads nothing from it.
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class StrategyRolesAttribute(StrategyRole roles) : Attribute
{
    private const string NoRoleMessage = "A strategy carries at least one defined role.";

    // Every bit this attribute may carry, so an undefined one is refused rather than read as no role.
    private const StrategyRole EveryRole =
        StrategyRole.Reference | StrategyRole.Composed | StrategyRole.Specialized
        | StrategyRole.Interview | StrategyRole.Optimized | StrategyRole.Experimental
        | StrategyRole.Restricted;

    // The roles the strategy plays, one or more of them.
    public StrategyRole Roles { get; } = RequireRoles(roles);

    private static StrategyRole RequireRoles(StrategyRole roles)
    {
        if (roles == StrategyRole.None || (roles & ~EveryRole) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(roles), roles, NoRoleMessage);
        }

        return roles;
    }
}

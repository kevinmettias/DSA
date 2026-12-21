using System.Reflection;

using DSAExperimentation.LeetCode;
using DSAExperimentation.LeetCode.Harness;

namespace DSAExperimentation.Learning.Model;

// A solution's strategies, discovered from the code (ARCHITECTURE 21.2): the public static methods a
// solution type declares, which is the shape every problem's strategies take (ARCHITECTURE 17.3), the
// roles one carries on its StrategyRoles attribute, and the domain it declares when it is restricted.
// Helpers are private, so a public static method is the strategy and no list of names is kept here.
// Roles are read as their names: the enum is the LeetCode tier's, and the learning project is the one
// place that reads it. A domain is read as the type its LeetCodeDomainAttribute names, through which
// the strategy's applicability is stated (ARCHITECTURE 21.5).
internal static class StrategySet
{
    internal static IReadOnlyList<string> NamesIn(Type solutionType) =>
        CatalogStrategy.Of(solutionType)
            .Select(strategy => strategy.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

    internal static IReadOnlyList<string> RolesOf(Type solutionType, string methodName)
    {
        var roles = StrategyOf(solutionType, methodName)
            ?.GetCustomAttribute<StrategyRolesAttribute>()
            ?.Roles;

        if (roles is not { } carried)
        {
            return [];
        }

        return RoleNamesOf(carried);
    }

    private static IReadOnlyList<string> RoleNamesOf(StrategyRole carried) =>
        Enum.GetValues<StrategyRole>()
            .Where(role => role != StrategyRole.None && (carried & role) == role)
            .Select(role => role.ToString())
            .ToList();

    // The domain one strategy declares through W1's LeetCodeDomainAttribute, or null when the strategy
    // answers the problem's every input. Its IsInDomain is the applicability the catalog reads, so a
    // page that names this type names the limit the strategy's verdict counts reflect.
    internal static Type? DomainOf(Type solutionType, string methodName) =>
        StrategyOf(solutionType, methodName)
            ?.GetCustomAttribute<LeetCodeDomainAttribute>()
            ?.Domain;

    private static MethodInfo? StrategyOf(Type solutionType, string methodName) =>
        StrategyMethodsOf(solutionType).FirstOrDefault(method => method.Name == methodName);

    private static IEnumerable<MethodInfo> StrategyMethodsOf(Type solutionType) =>
        solutionType
            .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName);
}

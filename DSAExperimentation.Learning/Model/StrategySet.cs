using System.Reflection;

using DSAExperimentation.LeetCode;

namespace DSAExperimentation.Learning.Model;

// A solution's strategies, discovered from the code (ARCHITECTURE 21.2): the public static methods a
// solution type declares, which is the shape every problem's strategies take (ARCHITECTURE 17.3), and
// the roles one carries on its StrategyRoles attribute. Helpers are private, so a public static method
// is the strategy and no list of names is kept here. Roles are read as their names: the enum is the
// LeetCode tier's, and the learning project is the one place that reads it.
internal static class StrategySet
{
    internal static IReadOnlyList<string> NamesIn(Type solutionType) =>
        StrategyMethodsOf(solutionType)
            .Select(method => method.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

    internal static IReadOnlyList<string> RolesOf(Type solutionType, string methodName)
    {
        var roles = StrategyMethodsOf(solutionType)
            .FirstOrDefault(method => method.Name == methodName)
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

    private static IEnumerable<MethodInfo> StrategyMethodsOf(Type solutionType) =>
        solutionType
            .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName);
}

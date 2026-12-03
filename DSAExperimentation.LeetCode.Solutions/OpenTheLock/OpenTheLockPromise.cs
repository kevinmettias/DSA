namespace DSAExperimentation.LeetCode.Solutions.OpenTheLock;

// LC 752's promise about its input: the target is not one of the deadends. The statement states "target
// will not be in the list deadends." LeetCode's judge never poses it. Seven of the dataset's cases put
// the target among the deadends - case 35's "0123", case 36's "9999", case 51's "4567", case 88's
// "5678", case 97's "8888", case 98's "9090" and case 99's "0000" - and a lock whose target is a
// deadend can never open, so each strategy answers -1 where LeetCode would not pose the input at all. A
// harness that runs them asks this first.
internal static class OpenTheLockPromise
{
    public static bool IsKeptBy(IEnumerable<string> deadends, string target) => !deadends.Contains(target);
}

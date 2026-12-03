namespace DSAExperimentation.LeetCode;

// States that one strategy of an enrolled solution may leave the inputs it is handed changed, as relinking
// a list or compacting an array in place does (ARCHITECTURE 17.13). It sits on the one overload the catalog
// binds; the generated benchmark then hands each of that arm's calls inputs of its own, while an arm that
// does not carry it is timed on the cases [GlobalSetup] read as they are. It is a statement about the code:
// a probe supports it and cannot prove the opposite, since a strategy that changed no catalog input may
// still write through one on an input no case exercises. So a strategy whose code stores into an input
// without restoring it on every path carries it even when no case showed the change.
[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
internal sealed class RewritesInputAttribute : Attribute
{
}

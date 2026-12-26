namespace DSAExperimentation.LeetCode;

// The roles a strategy may carry at once (ARCHITECTURE 21.3): roles are labels, not a kind, so one
// strategy can be both a reference and the interview answer. A reference is simple enough to serve as
// an oracle; a specialized one exploits stronger constraints; an interview strategy is what one would
// reconstruct in an interview; an optimized one is tuned for a stated workload; an experimental one
// tests a design hypothesis; and a restricted one is correct only on a declared subdomain of the
// problem's inputs, so it never counts as a complete solution. A role says what a strategy is for, which
// its code cannot say. That it is built from the library's parts is no role: the learning project reads
// that from the code. "Fastest" is a measured result, not a role, and provenance is recorded apart from
// roles. It is a flags set so a strategy states every role it has at once.
[Flags]
internal enum StrategyRole
{
    None = 0,
    Reference = 1,
    Specialized = 2,
    Interview = 4,
    Optimized = 8,
    Experimental = 16,
    Restricted = 32,
}

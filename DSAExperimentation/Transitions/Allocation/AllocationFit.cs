namespace DSAExperimentation.Transitions.Allocation;

// Which free run a contiguous request takes: the first one long enough in start order, or the
// smallest one long enough. The two rules return different starts for the same call sequence, which
// is what makes the selection a strategy rather than an implementation detail.
internal enum AllocationFit
{
    First,
    Best,
}

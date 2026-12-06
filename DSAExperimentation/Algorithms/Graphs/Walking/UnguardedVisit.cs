namespace DSAExperimentation.Algorithms.Graphs.Walking;

// The tree-only guard: ITreeTopology already promises unique ancestry, so every
// child is visited unconditionally. Stateless, so the constrained call through this
// should cost nothing beyond what a hardcoded "if (true)" would.
internal readonly struct UnguardedVisit<TNode> : IVisitGuard<TNode>
    where TNode : notnull
{
    public bool ShouldVisit(TNode node) => true;
}

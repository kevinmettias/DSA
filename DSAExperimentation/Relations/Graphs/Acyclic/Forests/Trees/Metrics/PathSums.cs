namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

/// <summary>The sums over the paths of a subtree, the state <see cref="PathSumAlgebra{TNode, TSemiring, TValue, TWeight}"/> folds.</summary>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <param name="Downward">The sum over the paths that begin at the subtree's root and go down.</param>
/// <param name="Anywhere">The sum over all paths in the subtree, each counted in one direction only.</param>
public readonly record struct PathSums<TValue>(TValue Downward, TValue Anywhere);

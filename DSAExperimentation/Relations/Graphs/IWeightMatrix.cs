namespace DSAExperimentation.Relations.Graphs;

// A weight for every pair of a source and a target, read one entry at a time. It is the dense
// counterpart of IWeightedSuccessors: where that one is asked which edges leave a vertex, this one is
// asked the weight between two, and answers for every pair, the absent edges included, with whatever the
// caller's algebra uses for "no edge".
//
// The sources and the targets are counted apart, because a weighted relation runs between two sets and
// need not run from a set to itself: a rectangular matrix is the general case and a square one, where a
// source and a target are the same vertex, the special one (Program Y, proof B). Nothing here says the
// entries of a row are related: a row that must add up to one is the Markov chain's own rule.
/// <summary>A table of weights, one for every pair of a source and a target.</summary>
/// <typeparam name="TValue">The weight each pair carries.</typeparam>
public interface IWeightMatrix<TValue>
{
    /// <summary>The number of sources, and so the number of rows.</summary>
    int SourceCount { get; }

    /// <summary>The number of targets, and so the number of columns.</summary>
    int TargetCount { get; }

    /// <summary>The weight from a source to a target.</summary>
    /// <param name="from">The source the edge leaves, below <see cref="SourceCount"/>.</param>
    /// <param name="to">The target the edge enters, below <see cref="TargetCount"/>.</param>
    /// <returns>The entry of the table, which may be the algebra's "no edge".</returns>
    TValue Weight(int from, int to);
}

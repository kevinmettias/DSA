namespace DSAExperimentation.Algorithms.Graphs.Paths;

// How a search turns a vertex into its frontier's key and back (program S, S2): the identity dimension of
// a decrease-key frontier. A dense universe keys a vertex by its index, so the frontier can be an array
// heap over ints; a vertex can also be its own key, for a frontier on property maps.
internal interface IFrontierKeying<TVertex, TKey>
    where TVertex : notnull
    where TKey : notnull
{
    TKey KeyOf(TVertex vertex);

    TVertex VertexOf(TKey key);
}

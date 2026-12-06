namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// A value vertex for the weighted instance path: its identity is EqualityComparer's, so a distance
// map, a settled set or a disjoint-set key needs no boxed key and no map entry of the algorithm's
// own.
internal readonly record struct TableVertex(int Id);

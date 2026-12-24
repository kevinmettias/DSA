namespace DSAExperimentation.Learning.Corpus;

// A finitely generated abelian group: Rank copies of the integers and one finite cyclic group for each
// order in Torsion.
internal sealed record HomologyGroup(int Rank, IReadOnlyList<int> Torsion);

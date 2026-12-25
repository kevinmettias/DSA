namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

/// <summary>Repairs one vertex at a time, for a schedule that says which.</summary>
public interface IVertexSettler
{
    /// <summary>Repairs a vertex whose children are up to date, and tells its parents when its result came out different.</summary>
    /// <param name="vertex">The vertex.</param>
    void Settle(int vertex);
}

namespace DSAExperimentation.Relations.Structures;

/// <summary>A signature names the relation symbols interpreted by structures.</summary>
public interface ISignature
{
    /// <summary>The relation symbol names.</summary>
    IReadOnlyList<string> RelationNames { get; }
}

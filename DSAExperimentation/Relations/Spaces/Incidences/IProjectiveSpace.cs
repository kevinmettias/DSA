namespace DSAExperimentation.Relations.Spaces.Incidences;

/// <summary>A finite projective space incidence structure.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TLine">The line type.</typeparam>
public interface IProjectiveSpace<TPoint, TLine> : IIncidenceStructure<TPoint, TLine>;

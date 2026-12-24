namespace DSAExperimentation.Learning.Corpus;

// The elliptic curves over a finite field that all have the same number of points, as LMFDB describes
// them. FrobeniusPolynomial is [1, -t, q]. PointCounts[n - 1] counts the points over the extension of
// degree n. Curves holds the equations LMFDB prints, and CurveCount says how many curves there are that
// no change of coordinates turns into each other.
internal sealed record IsogenyClass(
    string Label,
    int FieldSize,
    IReadOnlyList<int> FrobeniusPolynomial,
    bool IsSupersingular,
    IReadOnlyList<long> PointCounts,
    int CurveCount,
    IReadOnlyList<string> Curves);

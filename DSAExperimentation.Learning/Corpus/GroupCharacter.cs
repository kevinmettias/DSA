namespace DSAExperimentation.Learning.Corpus;

// One row of a finite group's character table, as LMFDB gives it. The group is named by its order and its
// number among the groups of that order, so 6.1 is S3. Values holds one value for each conjugacy class,
// each a sum of terms Coefficient times the Power-th power of the RootOrder-th root of unity.
internal sealed record GroupCharacter(
    string Group,
    int GroupOrder,
    string Label,
    int RootOrder,
    IReadOnlyList<IReadOnlyList<CyclotomicTerm>> Values);
